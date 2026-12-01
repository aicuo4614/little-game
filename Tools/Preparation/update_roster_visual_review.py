"""Attach actual Unity preview evidence to the editable roster; never edit runtime tables."""
import hashlib
import json
from collections import Counter
from pathlib import Path

ROOT = Path(__file__).resolve().parents[2]
REPORT = ROOT / 'Reports/Design/20261201-unit-roster'
unity = REPORT / 'unity'
roster_path = REPORT / 'expanded-roster.json'
roster = json.loads(roster_path.read_text(encoding='utf-8-sig'))
trials = json.loads((unity / 'trials.json').read_text(encoding='utf-8-sig'))
samples = {s['id']: s for s in trials['samples']}
mapping = {
    'E01': ('ElfSilverShield', '头盔和肩甲有独立网格，区别于金甲盾卫；仍需独立定位。'),
    'E02': ('ElfCavalry', '可考虑ElfShield到ElfCavalry表现升星；具体星级未定。'),
    'E03': ('ElfSpearman', '枪盾步兵明确；普通刺击与格挡定位待设计。'),
    'E04': ('ElfArcher', '绿兜帽木精灵弓手；与E05优先按同身份升星方案比较。'),
    'E05': ('ElfMountedArcher', '与E04外观高度连续，仅骑乘不足以确认独立身份。'),
    'E06': ('ElfHighMage', '金甲蓝宝石法杖；输出法师候选。'),
    'E07': ('ElfWoodMage', '绿色月牙法杖，与E06杖头和肩甲不同；治疗并非源包技能。'),
    'S04': ('Turtle', '普通海龟可保留；TitanTurtle科技装甲不推荐作为当前风格升星。'),
    'S05': ('FishMerman', '三叉戟投掷动作已采样；可所有星级保留持械鱼人。'),
    'S06': ('SharkHumanoid', '步行海盗鲨鱼，帽、条纹衫、钩手明确。'),
    'S07': ('OctopusFace', '王冠章鱼，当前可见身体与王冠均不需Cutout。'),
    'B04': ('CatBolt', '电系猫兽，当前身体暗部偏暗，待调可读性。'),
    'B05': ('DogBowwow', 'DogPup/DogBark/DogBowwow三阶段可作同一战犬成长。'),
    'B06': ('Burrow', 'Burrow/MoleRat/MoleRatKing三阶段可作同一掘地兽成长。'),
    'O06': ('OrcShaman', '绿皮獠牙、红袍和法杖明确，法师职业与技能仍是草案。'),
}


def evidence(trial_id, note):
    sample = samples[trial_id]
    images = {action: f'Reports/Design/20261201-unit-roster/unity/{trial_id}-{action}.png'
              for action in ['idle', 'attack', 'walk']}
    for image in images.values():
        if not (ROOT / image).is_file():
            raise FileNotFoundError(image)
    return {
        'status': 'isolated_editor_material_and_pose_review',
        'trialId': trial_id, 'sourcePrefab': sample['source'], 'trialPrefab': sample['prefab'],
        'images': images, 'sampledActions': sample['sampledActions'],
        'triangles': sample['triangles'], 'renderers': sample['renderers'],
        'observations': note, 'runtimeIntegrated': False,
        'fullAnimationAcceptance': False, 'userAppearanceApproval': 'pending',
    }


for candidate in roster['candidates']:
    if candidate['id'] in mapping:
        trial_id, note = mapping[candidate['id']]
        candidate['availability'] = 'local_package_visual_trial'
        candidate['visualReview'] = evidence(trial_id, note)
        if candidate['id'] in ['E04', 'E05']:
            candidate['identityReview'] = 'possible_one_hero_star_forms; do_not_assume_two_distinct_heroes'

reserve = {
    'id': 'E08', 'race': '精灵', 'job': '射手', 'name': '日耀弓卫',
    'source': samples['ElfHighArcher']['source'],
    'look': '头盔、护腕与宝石扣弓手，头部网格不同于绿兜帽木精灵；身体和弓仍共用。',
    'work': '替补提案；确认轮廓及独立技能定位后，才可补合并E04/E05留下的射手缺口。',
    'availability': 'local_package_visual_trial', 'decision': 'reserve_proposal',
    'starAppearance': 'same_model_allowed', 'userNotes': '',
    'visualReview': evidence('ElfHighArcher', '已出实际图，但不是已确认的新身份；仅换头盔的区分度仍需审阅。'),
}
human_images = {action: f'Reports/Design/20261201-unit-roster/unity/ExistingHumanArcher-{action}.png'
                for action in ['idle', 'attack', 'walk']}
for image in human_images.values():
    if not (ROOT / image).is_file(): raise FileNotFoundError(image)
human_reserve = {
    'id': 'H10', 'race': '人类', 'job': '射手', 'name': '翎羽猎手',
    'source': 'Assets/Package_Unit/Low/Base/Archer/Archer.prefab',
    'look': '人类脸、金发绿兜帽、独立TinyHero身体与弓箭模型；不同于KayKit游侠。',
    'work': '优先补位提案；已有外观和绑点资产，新的角色技能、费用和招募身份仍待设计。',
    'availability': 'local_source_visual_review', 'decision': 'reserve_proposal',
    'starAppearance': 'same_model_allowed', 'userNotes': '',
    'visualReview': {'status': 'existing_asset_pose_review', 'trialId': 'ExistingHumanArcher',
                     'images': human_images, 'runtimeIntegratedAsNewHero': False,
                     'userAppearanceApproval': 'pending', 'fullAnimationAcceptance': False},
}
previous_reserves = {c['id']: c for c in roster.get('reserveCandidates', [])}
for proposal in [human_reserve, reserve]:
    existing = previous_reserves.get(proposal['id'], {})
    for field in ['name', 'race', 'job', 'look', 'work', 'decision', 'starAppearance', 'userNotes']:
        if field in existing: proposal[field] = existing[field]
roster['reserveCandidates'] = [human_reserve, reserve]
roster['counts']['availability'] = dict(Counter(c['availability'] for c in roster['candidates']))
plan = [c for c in roster['candidates'] if c['id'] != 'E05'] + [human_reserve]
roster['identityPlanOptions'] = [{
    'id': 'merge_wood_archer_and_use_human_reserve', 'status': 'proposed_not_approved',
    'description': 'E04/E05按一名步行到骑射英雄；优先以已有不同模型H10人类弓手补射手位，保留E08为备选。角色身份和技能仍待确认。',
    'candidateCount': len(plan),
    'raceCounts': dict(Counter(c['race'] for c in plan)),
    'jobCounts': dict(Counter(c['job'] for c in plan)),
    'minimumSatisfiedNumerically': all(n >= 6 for n in Counter(c['race'] for c in plan).values())
    and all(n >= 6 for n in Counter(c['job'] for c in plan).values()),
    'allIdentitiesAccepted': False,
}]
roster_path.write_text(json.dumps(roster, ensure_ascii=False, indent=2), encoding='utf-8')

manifest = json.loads((REPORT / 'trial-source-manifest.json').read_text(encoding='utf-8'))
imported = []
for row in manifest['files']:
    path = ROOT / row['destination']
    imported.append({'path': row['destination'], 'bytes': path.stat().st_size,
                     'sha256': hashlib.sha256(path.read_bytes()).hexdigest()})
(unity / 'imported-files.json').write_text(json.dumps(imported, ensure_ascii=False, indent=2), encoding='utf-8')
print(json.dumps({'primaryCandidates': len(roster['candidates']), 'visualCandidates': len(mapping),
                  'reserveCandidates': len(roster['reserveCandidates']), 'trialForms': len(samples), 'sourceAssets': manifest['assetCount'],
                  'sourceBytes': sum(r['bytes'] for r in imported), 'identityPlan': roster['identityPlanOptions'][0]},
                 ensure_ascii=False))
