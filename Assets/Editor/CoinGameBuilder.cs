using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
using System.Collections.Generic;
public static class CoinGameBuilder{
    const string Root="Assets/CoinCatchDeluxeGenerated";
    static Color C(float r,float g,float b)=>new Color(r,g,b);
    [MenuItem("Tools/Coin Game/Build Game")]
    [MenuItem("Tools/Coin Game/Build Deluxe Game")]
    public static void Build(){
        if(EditorApplication.isPlaying){Debug.LogWarning("Exit Play Mode first.");return;}
        if(!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;
        if(!AssetDatabase.IsValidFolder(Root))AssetDatabase.CreateFolder("Assets","CoinCatchDeluxeGenerated");
        var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
        var d=new GameObject("Director").AddComponent<CoinDirector>();
        var cam=new GameObject("Main Camera").AddComponent<Camera>();cam.tag="MainCamera";cam.orthographic=true;cam.orthographicSize=6.15f;cam.transform.position=new Vector3(0,8.0f,-24);cam.transform.LookAt(new Vector3(0,4.65f,0));cam.clearFlags=CameraClearFlags.SolidColor;cam.backgroundColor=C(.055f,.11f,.16f);cam.gameObject.AddComponent<AudioListener>();
        RenderSettings.ambientMode=UnityEngine.Rendering.AmbientMode.Flat;RenderSettings.ambientLight=C(.52f,.59f,.65f);RenderSettings.fog=false;
        LightAt("Key / warm",new Vector3(30,-35,0),C(1,.88f,.72f),2.1f,true);LightAt("Fill / cool",new Vector3(18,145,0),C(.52f,.79f,1),1.3f,false);
        var navy=Mat("Stage navy",C(.055f,.13f,.19f),0,.35f);var teal=Mat("Jade ceramic",C(.045f,.48f,.45f),.16f,.65f);var inner=Mat("Celadon glaze",C(.48f,.87f,.76f),.12f,.65f);var gold=Mat("Brass trim",C(.95f,.65f,.21f),.55f,.55f);var dark=Mat("Deep teal",C(.025f,.16f,.19f),.12f,.4f);
        var stage=new GameObject("Environment");
        Part(stage.transform,"Backdrop",PrimitiveType.Cube,new Vector3(0,5,4),new Vector3(29,18,.3f),navy);
        var panel=Mat("Backdrop panels",C(.075f,.18f,.24f),0,.2f);var line=Mat("Backdrop accents",C(.11f,.28f,.31f),0,.25f);
        for(int i=-4;i<=4;i++){Part(stage.transform,"Wall panel",PrimitiveType.Cube,new Vector3(i*2.65f,4.8f,3.79f),new Vector3(2.5f,12,.1f),panel);Part(stage.transform,"Panel inlay",PrimitiveType.Cube,new Vector3(i*2.65f-1.15f,4.8f,3.70f),new Vector3(.025f,12,.025f),line);}
        Part(stage.transform,"Main platform",PrimitiveType.Cube,new Vector3(0,-.49f,0),new Vector3(23,.55f,5),dark);
        Part(stage.transform,"Platform top",PrimitiveType.Cube,new Vector3(0,-.19f,0),new Vector3(23,.08f,4.8f),panel);
        Part(stage.transform,"Front brass edge",PrimitiveType.Cube,new Vector3(0,-.25f,-2.45f),new Vector3(23,.055f,.055f),gold);
        for(int i=-7;i<=7;i++)Part(stage.transform,"Lane marking",PrimitiveType.Cube,new Vector3(i,-.135f,-1.75f),new Vector3(.035f,.015f,.27f),line);
        var p=new GameObject("Bowl Player");p.transform.position=new Vector3(0,-.13f,0);var controller=p.AddComponent<CoinPlayer>();controller.director=d;d.player=controller;
        var rb=p.AddComponent<Rigidbody>();rb.isKinematic=true;rb.useGravity=false;var box=p.AddComponent<BoxCollider>();box.isTrigger=true;box.center=new Vector3(0,.87f,0);box.size=new Vector3(1.82f,.32f,1.35f);
        // Closed cross-section: outside rises, lip turns inward, interior descends to a sealed bottom.
        var profile=new[]{new Vector2(0,.11f),new Vector2(.43f,.11f),new Vector2(.54f,.15f),new Vector2(.65f,.23f),new Vector2(.78f,.35f),new Vector2(.91f,.52f),new Vector2(1.01f,.71f),new Vector2(1.07f,.87f),new Vector2(1.07f,.94f),new Vector2(1.02f,.97f),new Vector2(.96f,.94f),new Vector2(.94f,.85f),new Vector2(.86f,.67f),new Vector2(.72f,.48f),new Vector2(.55f,.33f),new Vector2(.32f,.26f),new Vector2(0,.26f)};
        MeshPart(p.transform,"Hollow ceramic bowl",Lathe("BowlShell",profile,96,10),new[]{teal,inner},Vector3.zero);
        MeshPart(p.transform,"Rounded brass rim",Torus("BowlRim",1.035f,.047f),new[]{gold},new Vector3(0,.935f,0));
        MeshPart(p.transform,"Decorative lower band",Torus("BowlBand",.64f,.022f),new[]{gold},new Vector3(0,.23f,0));
        Part(p.transform,"Foot ring",PrimitiveType.Cylinder,new Vector3(0,.065f,0),new Vector3(.98f,.065f,.98f),dark);
        // Small enamel eyes make the bowl a readable 3D mascot, without an obstructing body.
        var white=Mat("Enamel",C(.92f,.97f,.93f),0,.55f);var pupil=Mat("Ink",C(.018f,.035f,.05f),0,.5f);
        for(int s=-1;s<=1;s+=2){Part(p.transform,"Eye",PrimitiveType.Sphere,new Vector3(s*.24f,.60f,-.91f),new Vector3(.16f,.19f,.075f),white);Part(p.transform,"Pupil",PrimitiveType.Sphere,new Vector3(s*.24f,.60f,-.948f),new Vector3(.075f,.10f,.033f),pupil);}
        var f=new GameObject("Factory").AddComponent<CoinFactory>();f.director=d;d.factory=f;
        f.gold=Coin("Gold",1000,C(1,.67f,.12f),C(1,.88f,.39f));f.silver=Coin("Silver",100,C(.59f,.71f,.81f),C(.90f,.96f,1));f.copper=Coin("Copper",10,C(.65f,.27f,.12f),C(.94f,.57f,.32f));
        string path=Root+"/CoinCatchDeluxe.unity";EditorSceneManager.SaveScene(scene,path);var scenes=new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);if(!scenes.Exists(x=>x.path==path))scenes.Add(new EditorBuildSettingsScene(path,true));EditorBuildSettings.scenes=scenes.ToArray();AssetDatabase.SaveAssets();Selection.activeGameObject=p;Debug.Log("Coin Catch Deluxe created. Press Play.");
    }
    static void LightAt(string name,Vector3 e,Color c,float intensity,bool shadows){var l=new GameObject(name).AddComponent<Light>();l.type=LightType.Directional;l.transform.rotation=Quaternion.Euler(e);l.color=c;l.intensity=intensity;l.shadows=shadows?LightShadows.Soft:LightShadows.None;}
    static Material Mat(string name,Color c,float metal,float smooth){string path=Root+"/"+name+".mat";var m=AssetDatabase.LoadAssetAtPath<Material>(path);if(!m){var s=Shader.Find("Universal Render Pipeline/Lit");if(!s)s=Shader.Find("Standard");m=new Material(s);AssetDatabase.CreateAsset(m,path);}m.color=c;if(m.HasProperty("_Metallic"))m.SetFloat("_Metallic",metal);if(m.HasProperty("_Smoothness"))m.SetFloat("_Smoothness",smooth);if(m.HasProperty("_Glossiness"))m.SetFloat("_Glossiness",smooth);EditorUtility.SetDirty(m);return m;}
    static GameObject Part(Transform parent,string name,PrimitiveType type,Vector3 pos,Vector3 scale,Material mat){var o=GameObject.CreatePrimitive(type);o.name=name;o.transform.SetParent(parent,false);o.transform.localPosition=pos;o.transform.localScale=scale;o.GetComponent<Renderer>().sharedMaterial=mat;Object.DestroyImmediate(o.GetComponent<Collider>());return o;}
    static Mesh SaveMesh(string name,Mesh mesh){string path=Root+"/"+name+".asset";var old=AssetDatabase.LoadAssetAtPath<Mesh>(path);if(old){EditorUtility.CopySerialized(mesh,old);Object.DestroyImmediate(mesh);EditorUtility.SetDirty(old);return old;}AssetDatabase.CreateAsset(mesh,path);return mesh;}
    static GameObject MeshPart(Transform parent,string name,Mesh m,Material[] mats,Vector3 pos){var o=new GameObject(name);o.transform.SetParent(parent,false);o.transform.localPosition=pos;o.AddComponent<MeshFilter>().sharedMesh=m;o.AddComponent<MeshRenderer>().sharedMaterials=mats;return o;}
    static Mesh Lathe(string name,Vector2[] profile,int n,int split){var vertices=new List<Vector3>();var a=new List<int>();var b=new List<int>();for(int j=0;j<profile.Length;j++)for(int i=0;i<n;i++){float t=2*Mathf.PI*i/n;vertices.Add(new Vector3(profile[j].x*Mathf.Cos(t),profile[j].y,profile[j].x*Mathf.Sin(t)));}for(int j=0;j<profile.Length-1;j++)for(int i=0;i<n;i++){int p=j*n+i,q=(j+1)*n+i,r=j*n+(i+1)%n,s=(j+1)*n+(i+1)%n;var list=j<split?a:b;list.AddRange(new[]{p,q,r,r,q,s});}var m=new Mesh{name=name};m.SetVertices(vertices);m.subMeshCount=b.Count>0?2:1;m.SetTriangles(a,0);if(b.Count>0)m.SetTriangles(b,1);m.RecalculateNormals();m.RecalculateBounds();return SaveMesh(name,m);}
    static Mesh Torus(string name,float radius,float tube){var p=new Vector2[25];for(int i=0;i<p.Length;i++){float t=-2*Mathf.PI*i/(p.Length-1);p[i]=new Vector2(radius+tube*Mathf.Cos(t),tube*Mathf.Sin(t));} // reverse to outward orientation
        System.Array.Reverse(p);return Lathe(name,p,80,99);}
    static FallingCoin Coin(string name,int value,Color baseColor,Color accent){var o=new GameObject(name+" Coin");var v=new GameObject("Spinning minted coin");v.transform.SetParent(o.transform,false);var face=new GameObject("Coin geometry");face.transform.SetParent(v.transform,false);face.transform.localRotation=Quaternion.Euler(90,0,0);
        var m=Mat(name+" metal",baseColor,.45f,.55f);var rim=Mat(name+" relief",accent,.40f,.55f);
        Part(face.transform,"Coin disc",PrimitiveType.Cylinder,Vector3.zero,new Vector3(.76f,.068f,.76f),m);
        var ring=Torus("CoinRim",.333f,.018f);
        foreach(int sign in new[]{-1,1}){MeshPart(face.transform,"Raised edge",ring,new[]{rim},new Vector3(0,sign*.069f,0));
            var emblem=Part(face.transform,"Diamond stamp",PrimitiveType.Cube,new Vector3(0,sign*.074f,0),new Vector3(.23f,.025f,.23f),rim);emblem.transform.localRotation=Quaternion.Euler(0,45,0);
            for(int j=0;j<8;j++){float t=j*Mathf.PI/4;Part(face.transform,"Mint dot",PrimitiveType.Sphere,new Vector3(.26f*Mathf.Cos(t),sign*.075f,.26f*Mathf.Sin(t)),new Vector3(.035f,.023f,.035f),rim);}}
        var col=o.AddComponent<SphereCollider>();col.radius=.34f;col.isTrigger=true;var rb=o.AddComponent<Rigidbody>();rb.isKinematic=true;rb.useGravity=false;var c=o.AddComponent<FallingCoin>();c.value=value;c.visual=v.transform;var prefab=PrefabUtility.SaveAsPrefabAsset(o,Root+"/"+name+"Coin.prefab");Object.DestroyImmediate(o);return prefab.GetComponent<FallingCoin>();}
}
