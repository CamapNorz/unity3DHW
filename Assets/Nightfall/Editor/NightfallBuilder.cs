using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Nightfall.Editor
{
    public class NightfallImporter : AssetPostprocessor
    {
        void OnPreprocessModel()
        {
            if (!assetPath.StartsWith("Assets/Nightfall/Resources/Models/")) return;
            var importer = (ModelImporter)assetImporter;
            importer.animationType = ModelImporterAnimationType.Legacy;
            importer.importAnimation = true;
        }
    }
    [InitializeOnLoad]
    public static class NightfallBuilder
    {
        const string Root = "Assets/Nightfall/Generated";
        public const string ScenePath = Root + "/Nightfall_v03.unity";
        static string lastCommand = "";
        static NightfallBuilder() { EditorApplication.delayCall += AutoBuild; EditorApplication.update += Poll; }
        static void AutoBuild()
        {
            if (EditorApplication.isCompiling || EditorApplication.isUpdating) { EditorApplication.delayCall += AutoBuild; return; }
            if (!File.Exists(ScenePath) && !EditorApplication.isPlaying) Build();
        }
        static void Poll()
        {
            if (EditorApplication.isCompiling || EditorApplication.isUpdating) return;
            if(EditorApplication.isPlaying && SurvivorGame.Instance && SurvivorGame.Instance.phase==SurvivorGame.Phase.Welcome && SessionState.GetBool("NightfallVerifyPending",false)) {
                SessionState.SetBool("NightfallVerifyPending",false);
                SurvivorGame.Instance.gameObject.AddComponent<NightfallVerification>();
            }
            if (EditorApplication.isPlaying && SurvivorGame.Instance && SurvivorGame.Instance.phase == SurvivorGame.Phase.Welcome && SessionState.GetBool("NightfallRestartCheck",false)) {
                var g=SurvivorGame.Instance;
                bool clean=g.elapsed==0 && g.kills==0 && g.level==1 && g.enemies.Count==0 && g.player.health==100 && Time.timeScale==1;
                File.AppendAllText("NightfallVerification/PlayMode-results-v03.txt",(clean?"PASS ":"FAIL ")+"Restart reloads clean welcome state\n");
                SessionState.SetBool("NightfallRestartCheck",false);
            }
            string commandPath = "Nightfall-command.txt";
            if (!File.Exists(commandPath)) return;
            string command;
            try { command = File.ReadAllText(commandPath).Trim(); } catch(IOException) { return; }
            if (command == lastCommand) return;
            lastCommand = command;
            try {
                if (command.EndsWith("play") && !EditorApplication.isPlaying) { EditorSceneManager.OpenScene(ScenePath); EditorApplication.isPlaying = true; }
                if (command.EndsWith("stop")) EditorApplication.isPlaying = false;
                if (command.EndsWith("show")) {
                    var type = typeof(UnityEditor.Editor).Assembly.GetType("UnityEditor.GameView");
                    var view = (EditorWindow)ScriptableObject.CreateInstance(type);
                    view.titleContent = new GUIContent("Nightfall Preview");
                    view.Show(); view.Focus();
                }
                if(command.EndsWith("cleanup")) {
                    foreach(var window in Resources.FindObjectsOfTypeAll<EditorWindow>())
                        if(window.GetType().Name=="GameView" && window.position.width<500) window.Close();
                }
                if (command.EndsWith("inspect")) {
                    var g=UnityEngine.Object.FindAnyObjectByType<SurvivorGame>();
                    string text=$"Instance={(SurvivorGame.Instance?"set":"null")} game={(g?"set":"null")}\n";
                    if(g){text+=$"player={g.player.transform.position} phase={g.phase}\n";foreach(var r in g.player.GetComponentsInChildren<Renderer>())text+=$"renderer={r.name} enabled={r.enabled} bounds={r.bounds} scale={r.transform.lossyScale} materials={r.sharedMaterials.Length}\n";}
                    File.WriteAllText("Nightfall-inspection.txt",text);
                }
                if (command.EndsWith("start") && SurvivorGame.Instance) SurvivorGame.Instance.StartRun();
                if (command.EndsWith("test") && SurvivorGame.Instance) SurvivorGame.Instance.gameObject.AddComponent<NightfallVerification>();
                if(command.EndsWith("verify")) {
                    SessionState.SetBool("NightfallVerifyPending",true);
                    if(EditorApplication.isPlaying && SurvivorGame.Instance) SurvivorGame.Instance.Restart();
                    else { EditorSceneManager.OpenScene(ScenePath); EditorApplication.isPlaying=true; }
                }
                if (command.EndsWith("snapshot") && SurvivorGame.Instance) {
                    var g = SurvivorGame.Instance;
                    File.WriteAllText("Nightfall-snapshot.txt",$"phase={g.phase} time={g.elapsed:F2} hp={g.player.health} kills={g.kills} shots={g.shots} enemies={g.enemies.Count} pos={g.player.transform.position} level={g.level}");
                }
                if (command.EndsWith("capture") && SurvivorGame.Instance) ScreenCapture.CaptureScreenshot("NightfallVerification/Game-preview-v03.png");
            } catch (Exception e) { Debug.LogException(e); }
        }
        [MenuItem("Nightfall/Open playable scene")]
        static void Open() { if (!EditorApplication.isPlaying) EditorSceneManager.OpenScene(ScenePath); }
        [MenuItem("Nightfall/Build scene v03")]
        public static void Build()
        {
            Directory.CreateDirectory(Root);
            var previous = SceneManager.GetActiveScene();
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Additive);
            SceneManager.SetActiveScene(scene);
            try {
                var paths = AssetDatabase.FindAssets("t:Model",new[]{"Assets/Nightfall/Resources/Models"}).Select(AssetDatabase.GUIDToAssetPath).ToArray();
                foreach (var path in paths) {
                    var importer = AssetImporter.GetAtPath(path) as ModelImporter;
                    if (importer && importer.animationType != ModelImporterAnimationType.Legacy) { importer.animationType = ModelImporterAnimationType.Legacy; importer.SaveAndReimport(); }
                }
                Material floor = Material("Obsidian",new Color(.13f,.12f,.17f));
                Material alt = Material("Slate",new Color(.17f,.16f,.21f));
                Material stone = Material("Grave stone",new Color(.3f,.29f,.34f));
                Material trim = Material("Silver",new Color(.44f,.4f,.51f));
                Material gold = Material("Relic gold",new Color(.9f,.58f,.21f),true);
                Material bolt = Material("Crimson",new Color(1,.18f,.3f),true);
                Material xp = Material("Soul violet",new Color(.56f,.3f,1),true);
                var world = new GameObject("Infinite moonlit courtyard").AddComponent<SurvivorWorld>();
                world.ground=Material("Ground v03",new Color(.22f,.20f,.24f));
                world.alternateGround=Material("Ground alternate v03",new Color(.235f,.215f,.255f));
                world.stone=stone;world.wood=Material("Ash bark v03",new Color(.19f,.14f,.18f));world.flame=gold;
                var moon = new GameObject("Moonlight").AddComponent<Light>();moon.type=LightType.Directional;moon.color=new Color(.66f,.7f,1);moon.intensity=1.4f;moon.shadows=LightShadows.Soft;moon.transform.rotation=Quaternion.Euler(48,-35,0);
                RenderSettings.ambientMode=UnityEngine.Rendering.AmbientMode.Flat;RenderSettings.ambientLight=new Color(.38f,.34f,.44f);
                RenderSettings.fog=true;RenderSettings.fogColor=new Color(.035f,.035f,.07f);RenderSettings.fogMode=FogMode.ExponentialSquared;RenderSettings.fogDensity=.025f;
                RenderSettings.skybox=null;
                var player = new GameObject("Medea - survivor").AddComponent<SurvivorActor>();
                GameObject playerModel = Model(paths.First(p=>p.Contains("player/")&&p.EndsWith("@Fast Run.fbx")),1.9f,new Color(.65f,.48f,.66f),true);
                UnityEngine.Object.Instantiate(playerModel,player.transform);
                var marker=SurvivorGame.Shape(PrimitiveType.Cylinder,"Player marker",xp,player.transform);marker.transform.localPosition=new Vector3(0,.07f,0);marker.transform.localScale=new Vector3(1.2f,.025f,1.2f);
                var camera=new GameObject("Main Camera").AddComponent<Camera>();camera.tag="MainCamera";camera.orthographic=false;camera.fieldOfView=56;camera.clearFlags=CameraClearFlags.SolidColor;camera.backgroundColor=new Color(.035f,.035f,.07f);camera.nearClipPlane=.1f;camera.farClipPlane=65;camera.transform.position=new Vector3(0,11,-14);camera.transform.LookAt(Vector3.up*.8f);camera.gameObject.AddComponent<AudioListener>();var follow=camera.gameObject.AddComponent<SurvivorCamera>();follow.target=player.transform;follow.offset=new Vector3(0,11,-14);world.target=player.transform;
                var game=new GameObject("Nightfall - game systems").AddComponent<SurvivorGame>();game.player=player;game.projectileMaterial=bolt;game.pickupMaterial=xp;game.ringMaterial=gold;
                game.enemyModels=new[]{Model(paths.First(p=>p.Contains("Warrok")&&p.EndsWith("@Zombie Walk.fbx")),1.9f,new Color(.48f,.4f,.48f)),Model(paths.First(p=>p.Contains("Vampire")&&p.EndsWith("@Zombie Run.fbx")),1.9f,new Color(.68f,.3f,.38f)),Model(paths.First(p=>p.Contains("Mutant")&&p.EndsWith("@Zombie Running.fbx")),2.2f,new Color(.44f,.37f,.6f))};
                game.chestModel=Model(paths.First(p=>p.EndsWith("Chest.fbx")),.8f,new Color(.75f,.46f,.2f));
                game.gameObject.AddComponent<SurvivorHUD>();
                EditorSceneManager.SaveScene(scene,ScenePath);
                // Preserve the original scene file and use a separate startup scene.
                if(previous.IsValid()) EditorSceneManager.CloseScene(previous,true);
                EditorBuildSettings.scenes = new[]{new EditorBuildSettingsScene(ScenePath,true)}.Concat(EditorBuildSettings.scenes.Where(s=>s.path!=ScenePath)).ToArray();
                AssetDatabase.SaveAssets();
                File.WriteAllText("Nightfall-build.txt","Scene generated successfully: "+ScenePath+"\nCharacter animations: Legacy\nModels: Medea, Warrok, Vampire, Mutant, Chest\nOriginal source assets preserved\n");
            } catch(Exception ex) { File.WriteAllText("Nightfall-build-error.txt",ex.ToString()); Debug.LogException(ex); }
        }
        static Material Material(string name,Color color,bool glow=false)
        {
            string path=Root+"/"+name+".mat";
            var m=AssetDatabase.LoadAssetAtPath<Material>(path);if(m)return m;
            m=new Material(Shader.Find("Universal Render Pipeline/Lit"));m.name=name;m.SetColor("_BaseColor",color);m.SetFloat("_Smoothness",.22f);
            if(glow){m.EnableKeyword("_EMISSION");m.SetColor("_EmissionColor",color*2);}
            AssetDatabase.CreateAsset(m,path);return m;
        }
        static GameObject Model(string path,float height,Color fallback,bool player=false)
        {
            string name=Path.GetFileNameWithoutExtension(path).Replace("@","_")+"_v03";string prefabPath=Root+"/"+name+".prefab";
            var existing=AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath);if(existing)return existing;
            // These Mixamo motion FBXs contain skeletons only; use the T-Pose FBX for the mesh.
            string meshPath=path.Contains("@") ? path.Substring(0,path.IndexOf('@'))+"@T-Pose.fbx" : path;
            var root=new GameObject(name);var visual=UnityEngine.Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>(meshPath),root.transform);
            foreach(var anim in visual.GetComponentsInChildren<Animator>()) UnityEngine.Object.DestroyImmediate(anim);
            var renderers=visual.GetComponentsInChildren<Renderer>();var bounds=new Bounds();bool first=true;
            if(renderers.Length==0) throw new Exception("No renderable mesh in "+meshPath);
            foreach(var r in renderers){if(first){bounds=r.bounds;first=false;}else bounds.Encapsulate(r.bounds);}
            float scale=height/Mathf.Max(.001f,bounds.size.y);visual.transform.localScale*=scale;visual.transform.localPosition-=new Vector3(bounds.center.x,bounds.min.y,bounds.center.z)*scale;
            int mi=0;
            foreach(var r in renderers){
                var mats=r.sharedMaterials;
                for(int j=0;j<mats.Length;j++){
                    var original=mats[j];var m=Material(name+"_"+mi++,fallback);
                    if(original){Texture tex=original.mainTexture;if(tex){m.SetTexture("_BaseMap",tex);m.SetColor("_BaseColor",Color.white);}}
                    if(path.EndsWith("Chest.fbx")){var tex=AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Nightfall/Resources/Models/chest/textures/SundukMat_albedo.jpg");m.SetTexture("_BaseMap",tex);m.SetColor("_BaseColor",Color.white);}
                    mats[j]=m;
                }r.sharedMaterials=mats;
            }
            var animation=visual.GetComponent<Animation>();if(!animation)animation=visual.AddComponent<Animation>();
            var driver=visual.AddComponent<SurvivorAnimation>();
            var move=AssetDatabase.LoadAllAssetsAtPath(path).OfType<AnimationClip>().FirstOrDefault(c=>!c.name.StartsWith("__"));
            if(move){var clip=UnityEngine.Object.Instantiate(move);clip.legacy=true;clip.wrapMode=WrapMode.Loop;MakeInPlace(clip,visual.transform);AssetDatabase.CreateAsset(clip,Root+"/"+name+"_move.anim");driver.movementClip=clip;animation.clip=clip;animation.playAutomatically=false;}
            if(player){string idlePath=path.Replace("@Fast Run.fbx","@Idle.fbx");var idle=AssetDatabase.LoadAllAssetsAtPath(idlePath).OfType<AnimationClip>().FirstOrDefault(c=>!c.name.StartsWith("__"));if(idle){var clip=UnityEngine.Object.Instantiate(idle);clip.legacy=true;clip.wrapMode=WrapMode.Loop;MakeInPlace(clip,visual.transform);AssetDatabase.CreateAsset(clip,Root+"/"+name+"_idle.anim");driver.idleClip=clip;animation.clip=clip;}}
            var prefab=PrefabUtility.SaveAsPrefabAsset(root,prefabPath);UnityEngine.Object.DestroyImmediate(root);return prefab;
        }
        static void MakeInPlace(AnimationClip clip,Transform root)
        {
            foreach(var binding in AnimationUtility.GetCurveBindings(clip)) {
                if(binding.path=="mixamorig:Hips" && (binding.propertyName=="m_LocalPosition.x" || binding.propertyName=="m_LocalPosition.z")) {
                    var hips=root.Find(binding.path);
                    if(hips) AnimationUtility.SetEditorCurve(clip,binding,AnimationCurve.Constant(0,clip.length,binding.propertyName.EndsWith(".x") ? hips.localPosition.x : hips.localPosition.z));
                }
            }
        }
    }
}
