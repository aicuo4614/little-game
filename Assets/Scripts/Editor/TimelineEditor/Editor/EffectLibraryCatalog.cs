using System;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using Newtonsoft.Json.Linq;
using UnityEditor;
using UnityEngine;

/// <summary>Read-only library queries never open or mutate a skill document.</summary>
internal static class EffectLibraryCatalog
{
    internal static string Root => Path.GetFullPath(Path.Combine(Application.dataPath,"../ArtLibrary/Effects"));
    internal static JArray Read(string file) => JArray.Parse(File.ReadAllText(Path.Combine(Root,file)));
    internal static object Query(JObject args)
    {
        string action=(string)args["action"]??"search";
        if(action=="groups")
        {
            var cards=Read("groups.json").OfType<JObject>();var wanted=(string)args["id"];
            if(wanted!=null)return cards.FirstOrDefault(g=>(string)g["id"]==wanted)??throw new ArgumentException("Unknown group: "+wanted);
            string text=(string)args["query"]??"";
            var found=cards.Where(g=>(g.ToString()).IndexOf(text,StringComparison.OrdinalIgnoreCase)>=0).ToArray();
            int start=Math.Max(0,(int?)args["offset"]??0),count=Mathf.Clamp((int?)args["limit"]??8,1,100);
            return new {total=found.Length,offset=start,items=found.Skip(start).Take(count).ToArray()};
        }
        var file=Path.Combine(Root,"effects.json");var data=File.ReadAllBytes(file);
        var rows=JArray.Parse(System.Text.Encoding.UTF8.GetString(data)).OfType<JObject>();
        if(action=="detail")
        {
            var id=(string)args["id"];
            return rows.FirstOrDefault(e=>(string)e["id"]==id)??throw new ArgumentException("Unknown effect id: "+id);
        }
        if(action=="prepared_status")
        {
            string id=(string)args["id"];var entry=rows.FirstOrDefault(e=>(string)e["id"]==id)??throw new ArgumentException("Unknown effect id");
            string address=(string)entry["runtimeAddress"];
            if(string.IsNullOrEmpty(address))throw new InvalidOperationException("No prepared runtime address");
            string path=EditorTimelineAssetPathUtil.ResolveEffectPrefabAssetPath(address);
            var prefab=EditorTimelineAssetPathUtil.LoadEffectPrefab(address);
            if(!prefab)throw new InvalidOperationException("Runtime prefab not resolvable: "+address);
            return new {id,address,path,particles=prefab.GetComponentsInChildren<ParticleSystem>(true).Length,
                missingScripts=prefab.GetComponentsInChildren<Transform>(true).Sum(t=>GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(t.gameObject)),
                colliders=prefab.GetComponentsInChildren<Collider>(true).Length,rigidBodies=prefab.GetComponentsInChildren<Rigidbody>(true).Length,
                materials=prefab.GetComponentsInChildren<Renderer>(true).SelectMany(r=>r.sharedMaterials).Select(m=>new {name=m?m.name:null,shader=m&&m.shader?m.shader.name:null,supported=m&&m.shader&&m.shader.isSupported}).ToArray(),
                editorLibraryDependencies=AssetDatabase.GetDependencies(path,true).Where(p=>p.StartsWith("Assets/Editor/EffectLibrary/",StringComparison.OrdinalIgnoreCase)).ToArray()};
        }
        if(action!="search")throw new ArgumentException("action supports search, detail, groups");
        string query=(string)args["query"]??"",pack=(string)args["pack"],group=(string)args["group"];
        var tokens=query.Split(new[]{' ','\t','\r','\n'},StringSplitOptions.RemoveEmptyEntries);
        rows=rows.Where(e=>(pack==null||(string)e["pack"]==pack)&&(group==null||(string)e["groupId"]==group));
        if((bool?)args["includeReferences"]!=true)rows=rows.Where(e=>(string)e["role"]!="reference");
        if((bool?)args["reviewed"]==true)rows=rows.Where(e=>(string)e["evidence"]?["visualReview"]=="reviewed");
        var matches=rows.Where(e=>tokens.All(t=>(((string)e["searchText"]??(string)e["name"]??"")+" "+((string)e["reviewSearchText"]??"")).IndexOf(t,StringComparison.OrdinalIgnoreCase)>=0))
            .OrderByDescending(e=>tokens.Sum(t=>((string)e["name"]??"").IndexOf(t,StringComparison.OrdinalIgnoreCase)>=0?4:1)
                +(string.IsNullOrEmpty((string)e["runtimeAddress"])?0:20)+((string)e["evidence"]?["visualReview"]=="reviewed"?20:0)
                -((string)e["selectionStatus"]=="preview-blocked"?1000:(string)e["selectionStatus"]=="needs-adaptation"?100:0))
            .ThenBy(e=>(string)e["id"],StringComparer.Ordinal).ToArray();
        int offset=Math.Max(0,(int?)args["offset"]??0),limit=Mathf.Clamp((int?)args["limit"]??8,1,100);
        string hash;using(var sha=SHA256.Create())hash=BitConverter.ToString(sha.ComputeHash(data)).Replace("-","").ToLowerInvariant();
        var groupIndex=Read("groups.json").OfType<JObject>().ToDictionary(g=>(string)g["id"]);
        return new {catalogHash=hash,total=matches.Length,offset,items=matches.Skip(offset).Take(limit).Select(e=>
        {
            var item=new JObject(new[]{"id","name","pack","role","sourceCollection","selectionStatus","qualityFlags","groupId","themes","forms","stages","description","particleSystems","previewStrip","runtimeAddress","evidence"}.Select(k=>new JProperty(k,e[k]?.DeepClone())));
            if(groupIndex.TryGetValue((string)e["groupId"]??"",out var card)){item["groupDescription"]=card["description"]?.DeepClone();item["groupVisualReview"]=card["visualReview"]?.DeepClone();item["usageConstraints"]=card["usageConstraints"]?.DeepClone();}
            return item;
        }).ToArray()};
    }
}

public class EffectLibraryBrowser : EditorWindow
{
    string query="",error="";Vector2 listScroll,detailScroll;JObject selected,selectedGroup;JArray items=new JArray();int total,offset;Texture2D strip;
    [MenuItem("Little Game/Skills/AI特效知识库")]
    public static void Open(){var window=GetWindow<EffectLibraryBrowser>("AI特效知识库");window.minSize=new Vector2(850,500);window.Search();}
    void OnDisable(){if(strip)DestroyImmediate(strip);}
    void Search()
    {
        try{var result=JObject.FromObject(EffectLibraryCatalog.Query(new JObject{["query"]=query,["offset"]=offset,["limit"]=40}));items=(JArray)result["items"];total=(int)result["total"];error="";}
        catch(Exception e){error=e.Message;items=new JArray();}
    }
    void Select(JObject row)
    {
        selected=(JObject)EffectLibraryCatalog.Query(new JObject{["action"]="detail",["id"]=row["id"]});
        selectedGroup=(JObject)EffectLibraryCatalog.Query(new JObject{["action"]="groups",["id"]=selected["groupId"]});
        if(strip)DestroyImmediate(strip);strip=null;
        var path=(string)selected["previewStrip"];
        if(!string.IsNullOrEmpty(path)&&File.Exists(path)){strip=new Texture2D(2,2);strip.LoadImage(File.ReadAllBytes(path));}
    }
    void OnGUI()
    {
        EditorGUILayout.HelpBox("按主题、形状和阶段检索。待观察标签不等于视觉说明；运行地址为空的素材尚不能直接用于正式技能。此窗口不修改技能草稿。",MessageType.Info);
        EditorGUILayout.BeginHorizontal();query=EditorGUILayout.TextField("查找",query);
        if(GUILayout.Button("搜索",GUILayout.Width(65))){offset=0;Search();}
        if(GUILayout.Button("刷新",GUILayout.Width(65)))Search();EditorGUILayout.EndHorizontal();
        if(error.Length>0)EditorGUILayout.HelpBox(error,MessageType.Error);
        EditorGUILayout.LabelField($"共 {total} 项，显示 {offset+1}～{Math.Min(offset+40,total)}；支持：水系 命中、剑斩、毒雾、光环、施法 等关键词组合");
        EditorGUILayout.BeginHorizontal();EditorGUILayout.BeginVertical(GUILayout.Width(310));
        listScroll=EditorGUILayout.BeginScrollView(listScroll);
        foreach(JObject row in items)
        {
            if(GUILayout.Button((string)row["name"]+"\n"+(string)row["pack"]+" / "+(string)row["evidence"]?["visualReview"],GUILayout.Height(46)))Select(row);
        }
        EditorGUILayout.EndScrollView();EditorGUILayout.BeginHorizontal();
        using(new EditorGUI.DisabledScope(offset==0))if(GUILayout.Button("上一页")){offset=Math.Max(0,offset-40);Search();}
        using(new EditorGUI.DisabledScope(offset+40>=total))if(GUILayout.Button("下一页")){offset+=40;Search();}
        EditorGUILayout.EndHorizontal();EditorGUILayout.EndVertical();
        detailScroll=EditorGUILayout.BeginScrollView(detailScroll);
        if(selected!=null)
        {
            EditorGUILayout.SelectableLabel((string)selected["name"],EditorStyles.boldLabel,GUILayout.Height(24));
            if(strip){float width=Math.Max(300,position.width-350);GUILayout.Label(strip,GUILayout.Width(width),GUILayout.Height(width*strip.height/strip.width));}
            EditorGUILayout.LabelField("视觉说明",EditorStyles.boldLabel);
            EditorGUILayout.LabelField((string)selected["description"]??(string)selectedGroup?["description"]??"待实际观察，尚无可用视觉说明。",EditorStyles.wordWrappedLabel);
            if(selectedGroup?["usageConstraints"] is JArray constraints)foreach(var constraint in constraints)EditorGUILayout.LabelField("• "+(string)constraint,EditorStyles.wordWrappedLabel);
            if(GUILayout.Button("复制EffectId"))EditorGUIUtility.systemCopyBuffer=(string)selected["id"];
            if(!string.IsNullOrEmpty((string)selected["runtimeAddress"])&&GUILayout.Button("复制运行逻辑名"))EditorGUIUtility.systemCopyBuffer=(string)selected["runtimeAddress"];
            EditorGUILayout.TextArea(selected.ToString(),GUILayout.MinHeight(250));
        }
        EditorGUILayout.EndScrollView();EditorGUILayout.EndHorizontal();
    }
}
