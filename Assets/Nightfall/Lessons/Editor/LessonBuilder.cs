using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Nightfall.Lessons.Editor
{
    [InitializeOnLoad]
    public static class LessonBuilder
    {
        public const string Root="Assets/Nightfall/Lessons/Generated";
        public const string ScenePath=Root+"/Nightfall_v04.unity";
        public const string Evidence="NightfallVerification/CourseAudit_v04";
        static string command;
        static bool pending;
        static LessonBuilder(){EditorApplication.update+=Poll;command=SessionState.GetString("NightfallLessonCommand","");}
        static void Poll()
        {
            if(EditorApplication.isCompiling||EditorApplication.isUpdating)return;
            if(pending&&EditorApplication.isPlaying&&LessonSession.Instance){pending=false;LessonSession.Instance.gameObject.AddComponent<LessonVerification>();}
            if(EditorApplication.isPlaying&&LessonSession.Instance&&LessonSession.Instance.State==LessonSession.Phase.Welcome&&SessionState.GetBool("NightfallLessonRestart",false)){
                SessionState.SetBool("NightfallLessonRestart",false);
                var s=LessonSession.Instance;bool clean=s.Kills==0&&s.Elapsed==0&&s.Level==1&&s.player.RequiredExperience==5&&s.player.CurrentHealth==100&&GameManager.Instance.EnemyCount==0;
                string report=SessionState.GetString("NightfallLessonReport","");
                File.AppendAllText(report,(clean?"PASS ":"FAIL ")+"Restart restores fresh welcome, health, EXP and pool state\n");
                s.StartRun();s.player.TakeDamage(99999);
                bool dead=s.State==LessonSession.Phase.Defeat&&GameManager.Instance.IsGameOver&&s.player!=null&&Time.timeScale==0;
                File.AppendAllText(report,(dead?"PASS ":"FAIL ")+"Player death stops movement and weapons, enters defeat and preserves references\nCOMPLETE\n");
                s.Restart();
                if(Application.isBatchMode)EditorApplication.delayCall+=()=>EditorApplication.Exit(clean?0:1);
            }
            if(!File.Exists("Nightfall-course-command.txt"))return;
            string value;try{value=File.ReadAllText("Nightfall-course-command.txt").Trim();}catch(IOException){return;}
            if(value==command)return;command=value;SessionState.SetString("NightfallLessonCommand",value);
            try{
                if(value.EndsWith("build"))Build();
                else if(value.EndsWith("verify"))RunValidation();
                else if(value.EndsWith("play")){Open();EditorApplication.isPlaying=true;}
                else if(value.EndsWith("stop"))EditorApplication.isPlaying=false;
                else if(value.EndsWith("start")&&LessonSession.Instance)LessonSession.Instance.StartRun();
                else if(value.EndsWith("restart")&&LessonSession.Instance)LessonSession.Instance.Restart();
                else if(value.EndsWith("capture"))ScreenCapture.CaptureScreenshot(Evidence+"/Preview-"+DateTime.Now.ToString("HHmmss")+".png");
            }catch(Exception ex){File.WriteAllText(Evidence+"/Command-error.txt",ex.ToString());Debug.LogException(ex);}
        }
        [MenuItem("Nightfall Lessons/Open Nightfall v04")]
        public static void Open(){if(!EditorApplication.isPlaying)EditorSceneManager.OpenScene(ScenePath);}
        [MenuItem("Nightfall Lessons/Run curriculum verification")]
        public static void RunValidation(){if(!File.Exists(ScenePath))Build();Open();pending=true;EditorApplication.isPlaying=true;}
        [MenuItem("Nightfall Lessons/Build Nightfall v04")]
        public static void Build()
        {
            if(EditorApplication.isPlaying)throw new InvalidOperationException("Stop Play Mode before generation.");
            Directory.CreateDirectory(Root);Directory.CreateDirectory(Evidence);
            EnsureTag("Enemy");int obstacleLayer=EnsureLayer("NightfallObstacle");
            Material stone=Mat("Stone",new Color(.34f,.31f,.4f));
            Material floor=Mat("Floor",new Color(.22f,.2f,.25f));
            Material dark=Mat("Ash wood",new Color(.17f,.12f,.18f));
            Material red=Mat("Crimson",new Color(1,.15f,.28f),true);
            Material violet=Mat("Soul",new Color(.55f,.32f,1),true);
            Material gold=Mat("Amber",new Color(1,.5f,.18f),true);
            var obstacles=new GameObject[3];
            for(int i=0;i<3;i++){
                var root=new GameObject(new[]{"Memorial","BrokenColumn","AshTree"}[i]);
                if(i==0){Box("Headstone",root.transform,new Vector3(0,.7f,0),new Vector3(1,1.4f,.45f),stone);Box("Base",root.transform,new Vector3(0,.15f,0),new Vector3(1.4f,.3f,.9f),stone);}
                if(i==1){var column=SurvivorGame.Shape(PrimitiveType.Cylinder,"Column",stone,root.transform);column.transform.localPosition=Vector3.up*1.4f;column.transform.localScale=new Vector3(.85f,1.4f,.85f);Box("Crown",root.transform,new Vector3(0,2.8f,0),new Vector3(1.2f,.2f,1.2f),stone);}
                if(i==2){Box("Trunk",root.transform,new Vector3(0,1.5f,0),new Vector3(.28f,3,.28f),dark);for(int j=-1;j<=1;j+=2){var branch=Box("Branch",root.transform,new Vector3(j*.48f,2.3f,0),new Vector3(1.4f,.16f,.16f),dark);branch.transform.localRotation=Quaternion.Euler(0,0,j*45);}}
                var collider=root.AddComponent<BoxCollider>();collider.size=new Vector3(i==2?.6f:1.4f,i==0?1.4f:3,i==0?.9f:1);collider.center=Vector3.up*collider.size.y*.5f;
                foreach(var t in root.GetComponentsInChildren<Transform>())t.gameObject.layer=obstacleLayer;
                obstacles[i]=Save(root,root.name);
            }
            var groundRoot=new GameObject("Ground_16m");
            var baseFloor=Box("GroundMesh",groundRoot.transform,new Vector3(0,-.2f,0),new Vector3(16,.4f,16),floor);baseFloor.GetComponent<Collider>().enabled=true;
            var node=new GameObject("ObstacleNode");node.transform.SetParent(groundRoot.transform,false);
            var obstacleNode=node.AddComponent<GroundObstacleNode>();SetArray(obstacleNode,"obstaclePrefabs",obstacles);Set(obstacleNode,"edgePadding",2);Set(obstacleNode,"randomSeed",8191);Set(obstacleNode,"playerSafeRadius",0f);
            var ground=Save(groundRoot,"Ground");
            var playerVisual=Model("Medea By M. Arrebola_Fast Run_v03",true);
            var enemyVisuals=new[]{Model("Warrok W Kurniawan_Zombie Walk_v03",false),Model("Vampire A Lusth_Zombie Run_v03",false),Model("Mutant_Zombie Running_v03",false)};
            var enemyRoot=new GameObject("Night creature");enemyRoot.tag="Enemy";
            var rb=enemyRoot.AddComponent<Rigidbody>();rb.constraints=RigidbodyConstraints.FreezeRotation;rb.collisionDetectionMode=CollisionDetectionMode.Continuous;rb.interpolation=RigidbodyInterpolation.Interpolate;
            var capsule=enemyRoot.AddComponent<CapsuleCollider>();capsule.height=1.8f;capsule.center=Vector3.up*.9f;capsule.radius=.38f;
            var status=enemyRoot.AddComponent<EnemyStatus>();Set(status,"maxHealth",30f);var unit=enemyRoot.AddComponent<EnemyUnit>();Set(unit,"status",status);
            enemyRoot.AddComponent<EnemyPoolMember>();var move=enemyRoot.AddComponent<EnemyMovement>();Set(move,"moveSpeed",2.55f);Set(move,"stopDistance",.05f);Set(move,"rotateTowardTarget",false);
            var pivot=new GameObject("VisualRoot");pivot.transform.SetParent(enemyRoot.transform,false);
            var visuals=enemyVisuals.Select(p=>UnityEngine.Object.Instantiate(p,pivot.transform)).ToArray();
            for(int i=0;i<visuals.Length;i++)visuals[i].SetActive(i==0);
            var movementAnimation=enemyRoot.AddComponent<EnemyMovementAnimation>();Set(movementAnimation,"animator",visuals[0].GetComponentInChildren<Animator>());Set(movementAnimation,"turnRoot",pivot.transform);
            var attack=enemyRoot.AddComponent<EnemyAttackModule>();Set(attack,"contactDamage",9f);Set(attack,"attackInterval",1.2f);
            enemyRoot.AddComponent<DeadModule>();var feedback=enemyRoot.AddComponent<LessonEnemyFeedback>();feedback.visuals=visuals;
            var healthCanvas=Canvas("EnemyHealthCanvas",enemyRoot.transform,RenderMode.WorldSpace);
            var rect=(RectTransform)healthCanvas.transform;rect.sizeDelta=new Vector2(120,12);rect.localPosition=Vector3.up*2.45f;rect.localScale=Vector3.one*.01f;
            var enemyBar=Slider("EnemyHP_Slider",rect,Vector2.zero,new Vector2(120,12),new Color(.9f,.23f,.3f));var healthUI=healthCanvas.gameObject.AddComponent<EnemyHealthUI>();Set(healthUI,"enemyUnit",unit);Set(healthUI,"healthSlider",enemyBar);
            var enemyPrefab=Save(enemyRoot,"Enemy");
            var bulletA=Bullet("CrimsonBolt",red);var bulletB=Bullet("AmberBolt",gold);
            var previous=SceneManager.GetActiveScene();var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Additive);SceneManager.SetActiveScene(scene);
            RenderSettings.ambientMode=UnityEngine.Rendering.AmbientMode.Flat;RenderSettings.ambientLight=new Color(.38f,.34f,.44f);RenderSettings.skybox=null;RenderSettings.fog=true;RenderSettings.fogColor=new Color(.035f,.035f,.07f);RenderSettings.fogMode=FogMode.ExponentialSquared;RenderSettings.fogDensity=.025f;
            var sun=new GameObject("Moonlight").AddComponent<Light>();sun.type=LightType.Directional;sun.color=new Color(.66f,.7f,1);sun.intensity=1.4f;sun.shadows=LightShadows.Soft;sun.transform.rotation=Quaternion.Euler(48,-35,0);
            var player=new GameObject("Medea - Player");player.tag="Player";
            var cc=player.AddComponent<CharacterController>();cc.height=1.9f;cc.center=Vector3.up*.95f;cc.radius=.34f;cc.stepOffset=.25f;
            var playerStatus=player.AddComponent<PlayerStatus>();var pu=player.AddComponent<PlayerUnit>();Set(pu,"status",playerStatus);player.AddComponent<PlayerMovement>().SetMoveSpeed(6);player.AddComponent<DeadModule>();
            var visual=UnityEngine.Object.Instantiate(playerVisual,player.transform);visual.name="VisualRoot";
            var pa=player.AddComponent<PlayerMovementAnimation>();Set(pa,"animator",visual.GetComponentInChildren<Animator>());Set(pa,"turnRoot",visual.transform);
            var marker=SurvivorGame.Shape(PrimitiveType.Cylinder,"Player marker",violet,player.transform);marker.transform.localPosition=Vector3.up*.045f;marker.transform.localScale=new Vector3(1.1f,.015f,1.1f);
            var slots=new GameObject("WeaponSlotController");slots.transform.SetParent(player.transform,false);var weapons=new WeaponSlot[2];
            for(int i=0;i<2;i++){
                var go=new GameObject("WeaponSlot "+(i+1));go.transform.SetParent(slots.transform,false);var slot=go.AddComponent<WeaponSlot>();weapons[i]=slot;
                var template=UnityEngine.Object.Instantiate(i==0?bulletA:bulletB,go.transform);template.SetActive(false);
                var fire=new GameObject("FirePoint").transform;fire.SetParent(go.transform,false);Box("Spell emitter",go.transform,Vector3.zero,new Vector3(.2f,.15f,.35f),i==0?red:gold);
                Set(slot,"projectileTemplate",template.GetComponent<Projectile>());Set(slot,"firePoint",fire);Set(slot,"attackRange",12f);Set(slot,"projectileSpeed",22f);Set(slot,"attackInterval",i==0?.46f:.58f);
            }
            var layout=slots.AddComponent<WeaponSlotController>();Set(layout,"radius",.72f);Set(layout,"height",1f);layout.RefreshSlots();layout.ApplyLayout();
            var pool=new GameObject("EnemyPool").AddComponent<EnemyPool>();Set(pool,"enemyPrefab",enemyPrefab.GetComponent<EnemyPoolMember>());Set(pool,"initialCapacity",30);Set(pool,"maxCapacity",40);
            var projectilePool=new GameObject("ProjectilePool").AddComponent<ProjectilePool>();Set(projectilePool,"initialCapacity",24);Set(projectilePool,"maxCapacity",80);
            var manager=new GameObject("GameManager").AddComponent<GameManager>();Set(manager,"player",pu);Set(manager,"enemyPool",pool);Set(manager,"projectilePool",projectilePool);
            var world=new GameObject("InfiniteGroundController").AddComponent<InfiniteGroundController>();Set(world,"groundPrefab",ground);Set(world,"target",player.transform);Set(world,"tileSize",16f);Set(world,"viewRadius",2);Set(world,"preloadRings",1);
            var spawner=new GameObject("EnemySpawner").AddComponent<EnemySpawner>();Set(spawner,"groundController",world);Set(spawner,"spawnHeight",.04f);Set(spawner,"spawnRadius",17f);
            var camera=new GameObject("Main Camera").AddComponent<Camera>();camera.tag="MainCamera";camera.fieldOfView=56;camera.nearClipPlane=.1f;camera.farClipPlane=65;camera.clearFlags=CameraClearFlags.SolidColor;camera.backgroundColor=RenderSettings.fogColor;camera.transform.position=new Vector3(0,11,-14);camera.transform.LookAt(Vector3.up*.8f);camera.gameObject.AddComponent<AudioListener>();Set(camera.gameObject.AddComponent<CameraFollow>(),"target",player.transform);
            var session=new GameObject("NIGHTFALL - curriculum systems").AddComponent<LessonSession>();session.player=pu;session.spawner=spawner;session.weapons=weapons;session.soulMaterial=violet;session.wardMaterial=gold;session.chestModel=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Nightfall/Generated/Chest_v02.prefab");session.gameObject.AddComponent<LessonHUD>();
            MakeHUD(session);
            if(!EditorSceneManager.SaveScene(scene,ScenePath))throw new IOException("Scene save failed");
            EditorBuildSettings.scenes=new[]{new EditorBuildSettingsScene(ScenePath,true)}.Concat(EditorBuildSettings.scenes.Where(s=>s.path!=ScenePath)).ToArray();AssetDatabase.SaveAssets();
            if(previous.IsValid())EditorSceneManager.CloseScene(previous,true);
            File.WriteAllText(Evidence+"/Build.txt","Built "+ScenePath+"\nSix-deck curriculum integration. Prior scenes and resources retained.\n");
        }
        static GameObject Model(string originalName,bool player)
        {
            var source=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Nightfall/Generated/"+originalName+".prefab");
            var root=UnityEngine.Object.Instantiate(source);root.name=originalName.Replace("v03","v04");
            foreach(var a in root.GetComponentsInChildren<SurvivorAnimation>(true))UnityEngine.Object.DestroyImmediate(a);
            var legacy=root.GetComponentInChildren<Animation>();var rig=legacy.gameObject;UnityEngine.Object.DestroyImmediate(legacy);
            var controllerPath=Root+"/"+root.name+".controller";var controller=AssetDatabase.LoadAssetAtPath<AnimatorController>(controllerPath);
            if(!controller){
                controller=AnimatorController.CreateAnimatorControllerAtPath(controllerPath);
                foreach(string stateName in new[]{"Idle","Run"}){
                    string suffix=stateName=="Run"?"move":"idle";
                    var clip=AssetDatabase.LoadAssetAtPath<AnimationClip>("Assets/Nightfall/Generated/"+originalName+"_"+suffix+".anim");
                    bool hold=clip==null;if(!clip)clip=AssetDatabase.LoadAssetAtPath<AnimationClip>("Assets/Nightfall/Generated/"+originalName+"_move.anim");
                    var copy=UnityEngine.Object.Instantiate(clip);copy.legacy=false;copy.name=stateName;
                    if(hold)foreach(var binding in AnimationUtility.GetCurveBindings(copy)){var curve=AnimationUtility.GetEditorCurve(copy,binding);AnimationUtility.SetEditorCurve(copy,binding,AnimationCurve.Constant(0,1,curve.Evaluate(0)));}
                    var settings=AnimationUtility.GetAnimationClipSettings(copy);settings.loopTime=true;AnimationUtility.SetAnimationClipSettings(copy,settings);
                    AssetDatabase.CreateAsset(copy,Root+"/"+root.name+"_"+stateName+".anim");var state=controller.layers[0].stateMachine.AddState(stateName);state.motion=copy;if(stateName=="Idle")controller.layers[0].stateMachine.defaultState=state;
                }
            }
            var animator=rig.AddComponent<Animator>();animator.runtimeAnimatorController=controller;animator.applyRootMotion=false;animator.cullingMode=AnimatorCullingMode.AlwaysAnimate;
            foreach(var skin in root.GetComponentsInChildren<SkinnedMeshRenderer>())skin.updateWhenOffscreen=true;
            return Save(root,root.name);
        }
        static GameObject Bullet(string name,Material material)
        {
            var root=new GameObject(name);var mesh=SurvivorGame.Shape(PrimitiveType.Sphere,"Core",material,root.transform);mesh.transform.localScale=Vector3.one*.25f;
            var collider=root.AddComponent<SphereCollider>();collider.isTrigger=true;collider.radius=.16f;
            var rb=root.AddComponent<Rigidbody>();rb.useGravity=false;rb.collisionDetectionMode=CollisionDetectionMode.ContinuousDynamic;
            var projectile=root.AddComponent<Projectile>();Set(projectile,"damage",15f);Set(projectile,"lifetime",1.6f);
            var trail=root.AddComponent<TrailRenderer>();trail.sharedMaterial=material;trail.time=.14f;trail.startWidth=.16f;trail.endWidth=0;
            return Save(root,name);
        }
        static void MakeHUD(LessonSession session)
        {
            var canvas=Canvas("PlayerCanvas",null,RenderMode.ScreenSpaceOverlay);var scaler=canvas.gameObject.AddComponent<CanvasScaler>();scaler.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize;scaler.referenceResolution=new Vector2(1280,720);scaler.matchWidthOrHeight=.5f;
            var panel=Rect("PlayerHUD",canvas.transform,Vector2.zero,new Vector2(1280,92));var bg=panel.gameObject.AddComponent<Image>();bg.color=new Color(.035f,.045f,.08f,.96f);bg.raycastTarget=false;
            Text("Title",panel,new Vector2(28,12),new Vector2(280,30),20).text="N I G H T F A L L";
            var hp=Slider("PlayerHP_Slider",panel,new Vector2(28,52),new Vector2(260,14),new Color(.82f,.19f,.31f));
            var hpText=Text("HP_Text",panel,new Vector2(302,45),new Vector2(180,25),14);
            var exp=Slider("EXP_Slider",panel,new Vector2(952,53),new Vector2(275,10),new Color(.5f,.35f,.95f));
            var expText=Text("EXP_Text",panel,new Vector2(952,65),new Vector2(260,25),13);
            var levelText=Text("Level_Text",panel,new Vector2(952,16),new Vector2(110,28),20);
            var native=panel.gameObject.AddComponent<PlayerHUD>();Set(native,"player",session.player);Set(native,"healthSlider",hp);Set(native,"healthText",hpText);Set(native,"experienceSlider",exp);Set(native,"experienceText",expText);Set(native,"levelText",levelText);
            var header=panel.gameObject.AddComponent<LessonHeader>();header.timerText=Text("Timer",panel,new Vector2(525,20),new Vector2(260,35),20);header.killsText=Text("Kills",panel,new Vector2(1080,16),new Vector2(150,28),20);
        }
        static Canvas Canvas(string name,Transform parent,RenderMode mode){var go=new GameObject(name,typeof(RectTransform),typeof(Canvas));go.transform.SetParent(parent,false);var canvas=go.GetComponent<Canvas>();canvas.renderMode=mode;return canvas;}
        static RectTransform Rect(string name,Transform parent,Vector2 position,Vector2 size){var go=new GameObject(name,typeof(RectTransform));var r=(RectTransform)go.transform;r.SetParent(parent,false);r.anchorMin=r.anchorMax=r.pivot=new Vector2(0,1);r.anchoredPosition=new Vector2(position.x,-position.y);r.sizeDelta=size;return r;}
        static Text Text(string name,Transform parent,Vector2 position,Vector2 size,int font){var r=Rect(name,parent,position,size);var text=r.gameObject.AddComponent<Text>();text.font=Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");text.fontSize=font;text.color=new Color(.86f,.85f,.92f);text.raycastTarget=false;return text;}
        static Slider Slider(string name,Transform parent,Vector2 position,Vector2 size,Color color){var r=Rect(name,parent,position,size);var slider=r.gameObject.AddComponent<Slider>();var bg=r.gameObject.AddComponent<Image>();bg.color=new Color(.16f,.13f,.22f);bg.raycastTarget=false;var fill=Rect("Fill",r,Vector2.zero,size);fill.anchorMin=Vector2.zero;fill.anchorMax=Vector2.one;fill.pivot=Vector2.one*.5f;fill.sizeDelta=Vector2.zero;fill.anchoredPosition=Vector2.zero;var image=fill.gameObject.AddComponent<Image>();image.color=color;image.raycastTarget=false;slider.fillRect=fill;slider.minValue=0;slider.maxValue=1;slider.value=1;slider.interactable=false;slider.transition=Selectable.Transition.None;return slider;}
        static GameObject Box(string name,Transform parent,Vector3 position,Vector3 scale,Material material){var go=SurvivorGame.Shape(PrimitiveType.Cube,name,material,parent);go.transform.localPosition=position;go.transform.localScale=scale;return go;}
        static GameObject Save(GameObject go,string name){var prefab=PrefabUtility.SaveAsPrefabAsset(go,Root+"/"+name+".prefab");UnityEngine.Object.DestroyImmediate(go);return prefab;}
        static Material Mat(string name,Color color,bool glow=false){string path=Root+"/"+name+".mat";var material=AssetDatabase.LoadAssetAtPath<Material>(path);if(material)return material;material=new Material(Shader.Find("Universal Render Pipeline/Lit"));material.SetColor("_BaseColor",color);material.SetFloat("_Smoothness",.2f);if(glow){material.EnableKeyword("_EMISSION");material.SetColor("_EmissionColor",color*1.5f);}AssetDatabase.CreateAsset(material,path);return material;}
        static void EnsureTag(string name){var so=new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset")[0]);var tags=so.FindProperty("tags");if(Enumerable.Range(0,tags.arraySize).Any(i=>tags.GetArrayElementAtIndex(i).stringValue==name))return;tags.InsertArrayElementAtIndex(tags.arraySize);tags.GetArrayElementAtIndex(tags.arraySize-1).stringValue=name;so.ApplyModifiedPropertiesWithoutUndo();}
        static int EnsureLayer(string name){int index=LayerMask.NameToLayer(name);if(index>=0)return index;var so=new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset")[0]);var layers=so.FindProperty("layers");for(int i=8;i<32;i++)if(layers.GetArrayElementAtIndex(i).stringValue==""){layers.GetArrayElementAtIndex(i).stringValue=name;so.ApplyModifiedPropertiesWithoutUndo();return i;}throw new Exception("No free layer");}
        public static void Set(UnityEngine.Object obj,string field,object value){var so=new SerializedObject(obj);var p=so.FindProperty(field);if(p==null)throw new Exception("Missing field "+obj.GetType().Name+"."+field);if(value is UnityEngine.Object reference)p.objectReferenceValue=reference;else if(value is bool b)p.boolValue=b;else if(value is string s)p.stringValue=s;else if(value is int n){if(p.propertyType==SerializedPropertyType.Float)p.floatValue=n;else p.intValue=n;}else if(value is float f)p.floatValue=f;so.ApplyModifiedPropertiesWithoutUndo();}
        static void SetArray(UnityEngine.Object obj,string field,GameObject[] values){var so=new SerializedObject(obj);var p=so.FindProperty(field);p.arraySize=values.Length;for(int i=0;i<values.Length;i++)p.GetArrayElementAtIndex(i).objectReferenceValue=values[i];so.ApplyModifiedPropertiesWithoutUndo();}
    }
}
