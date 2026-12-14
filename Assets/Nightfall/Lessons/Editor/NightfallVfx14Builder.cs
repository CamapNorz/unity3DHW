using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
namespace Nightfall.Lessons.Editor
{
    [InitializeOnLoad]
    public static class NightfallVfx14Builder
    {
        public const string ScenePath="Assets/Nightfall/Lessons/Generated/Nightfall_v14.unity";
        public const string TitlePath="Assets/Nightfall/Lessons/Generated/Nightfall_Title_v14.unity";
        public const string Root="Assets/Nightfall/Lessons/Vfx14/";
        public const string Evidence="NightfallVerification/V14";
        static string last;static string pending;
        static NightfallVfx14Builder(){last=SessionState.GetString("NightfallV14Command","");EditorApplication.update+=Poll;}
        static void Poll()
        {
            if(EditorApplication.isCompiling||EditorApplication.isUpdating)return;
            if(pending!=null&&EditorApplication.isPlaying&&LessonSession.Instance){var type=Type.GetType("Nightfall.Lessons."+pending+", Assembly-CSharp");pending=null;if(type==null)throw new InvalidOperationException("Verification class unavailable");if(LessonSession.Instance.Director)LessonSession.Instance.Director.Select(HuntDifficulty.Leisure);var test=LessonSession.Instance.gameObject.AddComponent(type);type.GetField("OutputFolder")?.SetValue(test,Evidence);}
            if(!File.Exists("Nightfall-v14-command.txt"))return;string command;try{command=File.ReadAllText("Nightfall-v14-command.txt").Trim();}catch(IOException){return;}
            if(command==last)return;last=command;SessionState.SetString("NightfallV14Command",command);Directory.CreateDirectory(Evidence);
            try{
                if(command.EndsWith("build"))Build();
                else if(command.EndsWith("stop"))EditorApplication.isPlaying=false;
                else if(command.EndsWith("title")){EditorSceneManager.OpenScene(TitlePath);EditorApplication.isPlaying=true;}
                else if(command.EndsWith("gallery"))Run("Vfx14Gallery");
                else if(command.EndsWith("verify"))Run("Vfx14Verification");
                else if(command.EndsWith("arsenal"))Run("ArsenalVerification");
                else if(command.EndsWith("course"))Run("Course1207Verification");
                else if(command.EndsWith("flow"))Run("UpgradeFlowVerification");
                else if(command.EndsWith("feedback"))Run("Course1214Verification");
                else if(command.EndsWith("capture"))ScreenCapture.CaptureScreenshot(Evidence+"/Preview-"+DateTime.Now.ToString("yyyyMMdd-HHmmss")+".png");
                File.WriteAllText(Evidence+"/Command-status.txt",command+" OK");
            }catch(Exception ex){File.WriteAllText(Evidence+"/Command-error-"+DateTime.Now.ToString("HHmmss")+".txt",ex.ToString());Debug.LogException(ex);}
        }
        static void Run(string type){if(EditorApplication.isPlaying)throw new InvalidOperationException("Stop Play Mode before verification");EditorSceneManager.OpenScene(ScenePath);pending=type;EditorApplication.isPlaying=true;}
        [MenuItem("Nightfall v14/Create visual upgrade")]
        public static void Build()
        {
            if(EditorApplication.isPlaying)throw new InvalidOperationException("Stop Play Mode before building");
            var shader=Shader.Find("Nightfall/Layered Energy");if(!shader)throw new InvalidOperationException("Energy shader not compiled");
            var profile=Asset<NightfallVfxProfile>(Root+"NightfallVfxProfile.asset");
            foreach(string name in new[]{"BloodShockwave","EclipseSigil","CrescentSlash","LightningLance"}){var importer=(TextureImporter)AssetImporter.GetAtPath(Root+"Art/"+name+"_v01.png");importer.textureType=TextureImporterType.Default;importer.alphaIsTransparency=true;importer.wrapMode=TextureWrapMode.Clamp;importer.mipmapEnabled=true;importer.maxTextureSize=1024;importer.textureCompression=TextureImporterCompression.CompressedHQ;importer.SaveAndReimport();}
            profile.blood=Material("Blood",shader,AssetDatabase.LoadAssetAtPath<Texture2D>(Root+"Art/BloodShockwave_v01.png"));
            profile.sigil=Material("Eclipse",shader,AssetDatabase.LoadAssetAtPath<Texture2D>(Root+"Art/EclipseSigil_v01.png"));
            profile.crescent=Material("Crescent",shader,AssetDatabase.LoadAssetAtPath<Texture2D>(Root+"Art/CrescentSlash_v01.png"));
            profile.lance=Material("Lightning Lance",shader,AssetDatabase.LoadAssetAtPath<Texture2D>(Root+"Art/LightningLance_v01.png"));
            profile.brightness=1.45f;
            profile.energy=Material("Filament",shader,Texture2D.whiteTexture);
            var soft=AssetDatabase.LoadAssetAtPath<Texture2D>(Root+"SoftParticle.asset");
            if(!soft){soft=new Texture2D(64,64,TextureFormat.RGBA32,true);soft.name="Soft radial falloff";soft.wrapMode=TextureWrapMode.Clamp;for(int y=0;y<64;y++)for(int x=0;x<64;x++){float r=new Vector2((x-31.5f)/31.5f,(y-31.5f)/31.5f).magnitude;soft.SetPixel(x,y,new Color(1,1,1,Mathf.Pow(Mathf.Max(0,1-r*r),3)));}soft.Apply();AssetDatabase.CreateAsset(soft,Root+"SoftParticle.asset");}
            profile.smoke=Material("Mist and debris",shader,soft,true);
            profile.quad=MeshAsset("Quad",Quad);profile.crystal=MeshAsset("Crystal",Crystal);profile.rock=MeshAsset("MeteorRock",Rock);profile.halo=MeshAsset("Halo",Halo);
            EditorUtility.SetDirty(profile);AssetDatabase.SaveAssets();
            if(!File.Exists(ScenePath)&&!AssetDatabase.CopyAsset(NightfallCourse1214Builder.ScenePath,ScenePath))throw new IOException("Cannot copy gameplay scene");
            var scene=EditorSceneManager.OpenScene(ScenePath);var session=UnityEngine.Object.FindAnyObjectByType<LessonSession>();
            var director=session.GetComponent<NightfallVfxDirector>();if(!director)director=session.gameObject.AddComponent<NightfallVfxDirector>();director.profile=profile;
            SetScene(session.GetComponent<GameFlowController>(),"titleScene",TitlePath);
            foreach(var slot in session.player.GetComponentsInChildren<WeaponSlot>(true))UpgradeTemplate(slot);
            const string slotPath="Assets/Nightfall/Lessons/Generated/WeaponSlot_v14.prefab";
            if(!File.Exists(slotPath))AssetDatabase.CopyAsset("Assets/Nightfall/Lessons/Generated/WeaponSlot_v09.prefab",slotPath);
            var slotRoot=PrefabUtility.LoadPrefabContents(slotPath);UpgradeTemplate(slotRoot.GetComponent<WeaponSlot>());PrefabUtility.SaveAsPrefabAsset(slotRoot,slotPath);PrefabUtility.UnloadPrefabContents(slotRoot);
            var slots=new SerializedObject(session.player.GetComponentInChildren<WeaponSlotController>());slots.FindProperty("slotPrefab").objectReferenceValue=AssetDatabase.LoadAssetAtPath<WeaponSlot>(slotPath);slots.ApplyModifiedPropertiesWithoutUndo();
            var volume=UnityEngine.Object.FindAnyObjectByType<Volume>();
            if(!volume)volume=new GameObject("V14 bloom",typeof(Volume)).GetComponent<Volume>();volume.isGlobal=true;
            var grading=Asset<VolumeProfile>(Root+"VfxAtmosphere.asset");grading.components.RemoveAll(component=>!component);var bloom=grading.TryGet<Bloom>(out var current)?current:grading.Add<Bloom>();bloom.active=true;bloom.threshold.Override(1.05f);bloom.intensity.Override(.45f);bloom.scatter.Override(.6f);if(!AssetDatabase.Contains(bloom))AssetDatabase.AddObjectToAsset(bloom,grading);EditorUtility.SetDirty(bloom);volume.sharedProfile=grading;EditorUtility.SetDirty(grading);
            Camera.main.GetUniversalAdditionalCameraData().renderPostProcessing=true;Camera.main.allowHDR=true;
            EditorSceneManager.SaveScene(scene);
            if(!File.Exists(TitlePath))AssetDatabase.CopyAsset(NightfallCourse1214Builder.TitleScenePath,TitlePath);
            var title=EditorSceneManager.OpenScene(TitlePath);SetScene(UnityEngine.Object.FindAnyObjectByType<TitleMenu>(),"gameplayScene",ScenePath);EditorSceneManager.SaveScene(title);
            EditorBuildSettings.scenes=new[]{new EditorBuildSettingsScene(TitlePath,true),new EditorBuildSettingsScene(ScenePath,true)}.Concat(EditorBuildSettings.scenes.Where(s=>s.path!=ScenePath&&s.path!=TitlePath)).ToArray();AssetDatabase.SaveAssets();EditorSceneManager.OpenScene(ScenePath);
            Directory.CreateDirectory(Evidence);File.WriteAllText(Evidence+"/Build.txt","v14 layered VFX, generated RGBA art, crystals, debris, pooled visual actors, projectile ribbons and controlled bloom. Gameplay timings preserved.\n"+ScenePath);
        }
        static void UpgradeTemplate(WeaponSlot slot){var so=new SerializedObject(slot);var projectile=(Projectile)so.FindProperty("projectileTemplate").objectReferenceValue;if(projectile&&!projectile.GetComponent<ArcaneProjectileVisual>())projectile.gameObject.AddComponent<ArcaneProjectileVisual>();}
        static void SetScene(UnityEngine.Object obj,string field,string value){var so=new SerializedObject(obj);so.FindProperty(field).stringValue=value;so.ApplyModifiedPropertiesWithoutUndo();}
        static T Asset<T>(string path)where T:ScriptableObject{var a=AssetDatabase.LoadAssetAtPath<T>(path);if(!a){a=ScriptableObject.CreateInstance<T>();AssetDatabase.CreateAsset(a,path);}return a;}
        static Material Material(string name,Shader shader,Texture texture,bool alpha=false){string path=Root+name+".mat";var m=AssetDatabase.LoadAssetAtPath<Material>(path);if(!m){m=new Material(shader);AssetDatabase.CreateAsset(m,path);}m.SetTexture("_BaseMap",texture);m.SetColor("_Tint",Color.white);m.SetFloat("_Intensity",1);m.SetFloat("_SrcBlend",5);m.SetFloat("_DstBlend",alpha?10:1);m.renderQueue=alpha?2990:3000;EditorUtility.SetDirty(m);return m;}
        static Mesh MeshAsset(string name,Func<Mesh> create){var mesh=AssetDatabase.LoadAssetAtPath<Mesh>(Root+name+".asset");if(!mesh){mesh=create();mesh.name=name;AssetDatabase.CreateAsset(mesh,Root+name+".asset");}return mesh;}
        static Mesh BuildMesh(Vector3[] vertices,int[] triangles,Vector2[] uv=null,Color[] colors=null){var mesh=new Mesh();mesh.vertices=vertices;mesh.triangles=triangles;mesh.uv=uv??vertices.Select(v=>new Vector2(v.x*.5f+.5f,v.z*.5f+.5f)).ToArray();mesh.colors=colors??vertices.Select(_=>Color.white).ToArray();mesh.RecalculateNormals();mesh.RecalculateBounds();return mesh;}
        static Mesh Quad()=>BuildMesh(new[]{new Vector3(-.5f,-.5f,0),new Vector3(.5f,-.5f,0),new Vector3(.5f,.5f,0),new Vector3(-.5f,.5f,0)},new[]{0,1,2,0,2,3},new[]{Vector2.zero,Vector2.right,Vector2.one,Vector2.up});
        static Mesh Crystal()=>BuildMesh(new[]{Vector3.up,Vector3.down,new Vector3(.5f,0,0),new Vector3(0,0,.5f),new Vector3(-.5f,0,0),new Vector3(0,0,-.5f)},new[]{0,2,3,0,3,4,0,4,5,0,5,2,1,3,2,1,4,3,1,5,4,1,2,5});
        static Mesh Rock(){var m=Crystal();var v=m.vertices;for(int i=0;i<v.Length;i++)v[i]=Vector3.Scale(v[i],new Vector3(1.2f,.6f,1.5f))*(.8f+.3f*Mathf.Abs(Mathf.Sin(i*7)));m.vertices=v;m.RecalculateNormals();m.RecalculateBounds();return m;}
        static Mesh Halo(){const int n=128;var v=new Vector3[(n+1)*3];var c=new Color[v.Length];var tri=new int[n*12];for(int i=0;i<=n;i++){float a=i*Mathf.PI*2/n;for(int j=0;j<3;j++){v[i*3+j]=new Vector3(Mathf.Cos(a),0,Mathf.Sin(a))*(.965f+j*.0175f);c[i*3+j]=new Color(1,1,1,j==1?1:0);}}int k=0;for(int i=0;i<n;i++)for(int j=0;j<2;j++){int x=i*3+j;tri[k++]=x;tri[k++]=x+3;tri[k++]=x+1;tri[k++]=x+1;tri[k++]=x+3;tri[k++]=x+4;}return BuildMesh(v,tri,null,c);}
        [MenuItem("Nightfall v14/Open title scene")]
        public static void OpenTitle(){if(!EditorApplication.isPlaying)EditorSceneManager.OpenScene(TitlePath);}
    }
}
