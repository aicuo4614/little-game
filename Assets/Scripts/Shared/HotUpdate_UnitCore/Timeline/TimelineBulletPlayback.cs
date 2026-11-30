using System.Collections.Generic;
using UnityEngine;

/// <summary>绝对时间弹道采样（对齐 Demo TimelineBulletPlayback，适配 3D 子弹与特效）。</summary>
public sealed class TimelineBulletPlayback
{
    private readonly TimelineClipPlayBulletConfig config;
    private readonly BattleUnitTimelineActor sourceActor;
    private readonly List<BattleUnitTimelineActor> source;
    private readonly List<BattleUnitTimelineActor> target;
    private readonly TimelineEffectPlayback effect;
    private Vector3 start;
    private Vector3 end;
    private bool flightStarted;
    private readonly float flyDuration;
    private readonly Transform billboardVisual;
    private readonly Quaternion initialVisualRotation;
    private Vector3 visualDirection;

    public TimelineBulletPlayback(
        TimelineClipPlayBulletConfig config,
        BattleUnitTimelineActor sourceActor,
        BattleUnitTimelineActor target,
        GameObject instance,
        EffectPointLightData lightData = null,
        bool incrementalEffects = false)
    {
        this.config = config;
        this.sourceActor = sourceActor;
        source = new List<BattleUnitTimelineActor> { sourceActor };
        this.target = new List<BattleUnitTimelineActor> { target };
        effect = new TimelineEffectPlayback(instance, lightData, incrementalEffects);

        if (config.FacingType == TimelineBulletFacingType.CameraBillboard && instance.transform.childCount > 0)
        {
            billboardVisual = instance.transform.GetChild(0);
            initialVisualRotation = billboardVisual.localRotation;
        }

        TimelineActorTransform.Apply(instance.transform, source, config.StartData, sourceActor.Root.position);
        start = instance.transform.position;
        end = TargetPoint();
        flyDuration = Mathf.Max(
            TimelineClipPlayBulletUtil.MinFlyDuration,
            config.Duration - Mathf.Max(0f, config.MoveDelayTime));
    }

    public GameObject Instance => effect.Instance;
    public string ClipKey => config.ClipKey;
    public string EffectPath => config.Path;
    public bool IndependentWorldScale => config.StartData.UseOriginalScale;
    public Vector3 ConfiguredScale => config.StartData.OffsetScale;
    public Vector3 LaunchPosition => start;
    public Vector3 Destination => TargetPoint();
    public float FlightDuration => flyDuration;
    public Vector3 CurrentSourcePoint => sourceActor.GetPoint(config.StartData, sourceActor.Root.position);

    public bool TryGetRenderBounds(out Bounds bounds)
    {
        bounds = new Bounds();
        bool found = false;
        foreach (var renderer in Instance.GetComponentsInChildren<Renderer>())
        {
            if (!renderer.enabled || !renderer.gameObject.activeInHierarchy) continue;
            if (!found) { bounds = renderer.bounds; found = true; }
            else bounds.Encapsulate(renderer.bounds);
        }
        return found;
    }

    public Vector2 ProjectedBoundsSize(Camera camera, int width, int height)
    {
        if (!camera || !TryGetRenderBounds(out var bounds)) return Vector2.zero;
        var min = Vector2.one * float.PositiveInfinity;
        var max = Vector2.one * float.NegativeInfinity;
        for (int i = 0; i < 8; i++)
        {
            var point = bounds.center + Vector3.Scale(bounds.extents,
                new Vector3((i & 1) == 0 ? -1 : 1, (i & 2) == 0 ? -1 : 1, (i & 4) == 0 ? -1 : 1));
            var viewport = camera.WorldToViewportPoint(point);
            min = Vector2.Min(min, viewport); max = Vector2.Max(max, viewport);
        }
        return Vector2.Scale(max - min, new Vector2(width, height));
    }

    public object Diagnostics(Camera camera, int width, int height)
    {
        bool hasBounds = TryGetRenderBounds(out var bounds);
        var pixels = ProjectedBoundsSize(camera, width, height);
        Transform visual = null;
        foreach (Transform child in Instance.transform)
            if (child.gameObject.activeInHierarchy) { visual = child; break; }
        return new { clipKey = ClipKey, effectPath = EffectPath, active = Instance.activeInHierarchy,
            independentWorldScale = IndependentWorldScale, configuredScale = V(ConfiguredScale),
            rootWorldScale = V(Instance.transform.lossyScale),
            visualLocalScale = visual ? V(visual.localScale) : null,
            visualWorldScale = visual ? V(visual.lossyScale) : null,
            launchPosition = V(LaunchPosition), currentSourcePoint = V(CurrentSourcePoint),
            destination = V(Destination), position = V(Instance.transform.position), flightDuration = FlightDuration,
            worldBoundsSize = hasBounds ? V(bounds.size) : null,
            projectedBoundsPixels = new[] { pixels.x, pixels.y }, referenceWidth = width, referenceHeight = height,
            measurement = "renderer AABB including trails; not luminous-core diameter" };
    }
    private static float[] V(Vector3 value) => new[] { value.x, value.y, value.z };

    public void Release()
    {
        if (billboardVisual)
        {
            billboardVisual.localRotation = initialVisualRotation;
        }

        effect.Release();
    }

    public void AlignVisual(Camera camera)
    {
        if (billboardVisual && camera)
        {
            TimelineBulletVisualUtil.Align(
                billboardVisual,
                Instance.transform.position,
                camera,
                visualDirection,
                config.BillboardAngleOffset);
        }
    }

    public void Sample(float time)
    {
        var transform = Instance.transform;
        visualDirection = end - start;
        if (!flightStarted && (time < config.MoveDelayTime || TimelineClipPlayBulletUtil.NeedPerFrameStartApply(config.StartData)))
        {
            TimelineActorTransform.Apply(transform, source, config.StartData, sourceActor.Root.position);
            start = transform.position;
        }

        if (time < config.MoveDelayTime)
        {
            if (TimelineClipPlayBulletUtil.NeedsDelayScaleLerp(config))
            {
                transform.localScale = TimelineClipPlayBulletUtil.EvaluateDelayScale(config, time);
            }
        }
        else
        {
            if (!flightStarted)
            {
                flightStarted = true;
                end = TargetPoint();
                transform.SetParent(null, true);
                if (TimelineClipPlayBulletUtil.NeedsDelayScaleLerp(config))
                {
                    transform.localScale = config.StartData.OffsetScale;
                }
            }

            // 规则的 TrackTarget 语义：保持已排程的到达时刻，终点跟随仍存活的目标挂点。
            var destination = TargetPoint();
            var flightTime = Mathf.Max(0f, time - config.MoveDelayTime);
            transform.position = TimelineClipPlayBulletUtil.EvaluatePosition(config, start, destination, flightTime, flyDuration);
            var previous = TimelineClipPlayBulletUtil.EvaluatePosition(
                config, start, destination, Mathf.Max(0f, flightTime - 0.001f), flyDuration);
            var direction = transform.position - previous;
            visualDirection = direction.sqrMagnitude > 0.00000001f ? direction : destination - start;
            var signs = transform.localScale;
            direction = Vector3.Scale(direction, new Vector3(Mathf.Sign(signs.x), Mathf.Sign(signs.y), Mathf.Sign(signs.z)));
            if (direction.sqrMagnitude > 0.00000001f)
            {
                transform.rotation = Quaternion.LookRotation(direction, Vector3.up);
            }

            Instance.SetActive(flightTime < flyDuration);
        }

        effect.Sample(time, config.Duration);
    }

    private Vector3 TargetPoint()
    {
        TimelineActorTransform.Evaluate(target, config.EndData, sourceActor.Root.position, out var point, out _, out _);
        return point;
    }
}
