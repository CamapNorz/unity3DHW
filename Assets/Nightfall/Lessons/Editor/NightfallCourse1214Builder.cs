using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Nightfall.Lessons.Editor
{
    [InitializeOnLoad]
    public static class NightfallCourse1214Builder
    {
        public const string ScenePath="Assets/Nightfall/Lessons/Generated/Nightfall_v13.unity";
        public const string Evidence="NightfallVerification/V13";
        static string last;
        static bool testPending,regressionPending;
        static string testType="Nightfall.Lessons.Course1130Verification, Assembly-CSharp";
        static NightfallCourse1214Builder(){last=SessionState.GetString("NightfallV13Command","");Directory.CreateDirectory(Evidence);EditorApplication.update+=Poll;}
        static void Poll()
        {
            if(EditorApplication.isCompiling||EditorApplication.isUpdating)return;
            if(testPending&&EditorApplication.isPlaying&&LessonSession.Instance){
                testPending=false;var flow=LessonSession.Instance.GetComponent<BloodMoonUpgradeFlow>();if(flow)flow.enabled=!testType.Contains("DifficultyVerification");var type=Type.GetType(testType);
                if(type!=null){if(testType.Contains("Course1130Verification")){var so=new SerializedObject(LessonSession.Instance.Rewards);var list=so.FindProperty("rewards");for(int i=list.arraySize-1;i>=0;i--)if(list.GetArrayElementAtIndex(i).objectReferenceValue is SpecialAbilityReward){int count=list.arraySize;list.DeleteArrayElementAtIndex(i);if(list.arraySize==count)list.DeleteArrayElementAtIndex(i);}so.ApplyModifiedPropertiesWithoutUndo();}if(LessonSession.Instance.Director)LessonSession.Instance.Director.Select(HuntDifficulty.Leisure);var test=LessonSession.Instance.gameObject.AddComponent(type);type.GetField("OutputFolder")?.SetValue(test,Evidence);}else Debug.LogError("v13 verification script not ready");
            }
            if(regressionPending&&EditorApplication.isPlaying&&LessonSession.Instance){
                regressionPending=false;var flow=LessonSession.Instance.GetComponent<BloodMoonUpgradeFlow>();if(flow)flow.enabled=true;if(LessonSession.Instance.Director)LessonSession.Instance.Director.Select(HuntDifficulty.Leisure);var test=LessonSession.Instance.gameObject.AddComponent<LessonVerification>();test.OutputFolder=Evidence;test.RestartKey="NightfallV13RegressionRestart";
            }
            if(EditorApplication.isPlaying&&LessonSession.Instance&&LessonSession.Instance.State==LessonSession.Phase.Welcome&&SessionState.GetBool("NightfallV13RegressionRestart",false)){
                SessionState.SetBool("NightfallV13RegressionRestart",false);
                var s=LessonSession.Instance;string report=SessionState.GetString("NightfallLessonReport","");
                bool clean=s.Kills==0&&s.Elapsed==0&&s.player.CurrentHealth==100&&s.Level==1&&s.player.CurrentExperience==0;
                File.AppendAllText(report,(clean?"PASS ":"FAIL ")+"v13 restart restores welcome, health and experience\n");
                s.StartRun();s.player.TakeDamage(99999);bool dead=s.State==LessonSession.Phase.Defeat&&Time.timeScale==0;
                File.AppendAllText(report,(dead?"PASS ":"FAIL ")+"v13 defeat state and native result screen\nCOMPLETE\n");s.Restart();
            }
            if(!File.Exists("Nightfall-v13-command.txt"))return;string command;
            try{command=File.ReadAllText("Nightfall-v13-command.txt").Trim();}catch(IOException){return;}
            if(command==last)return;last=command;SessionState.SetString("NightfallV13Command",command);
            try{
                if(command.EndsWith("build"))Build();
                else if(command.EndsWith("title")){EditorSceneManager.OpenScene(TitleScenePath);EditorApplication.isPlaying=true;}
                else if(command.EndsWith("feedback")){Open();testType="Nightfall.Lessons.Course1214Verification, Assembly-CSharp";testPending=true;EditorApplication.isPlaying=true;}
                else if(command.EndsWith("journey")){Open();testType="Nightfall.Lessons.FlowJourneyVerification, Assembly-CSharp";testPending=true;EditorApplication.isPlaying=true;}
                else if(command.EndsWith("regression")){Open();regressionPending=true;EditorApplication.isPlaying=true;}
                else if(command.EndsWith("growth")){Open();testType="Nightfall.Lessons.Course1109Verification, Assembly-CSharp";testPending=true;EditorApplication.isPlaying=true;}
                else if(command.EndsWith("arsenal")){Open();testType="Nightfall.Lessons.ArsenalVerification, Assembly-CSharp";testPending=true;EditorApplication.isPlaying=true;}
                else if(command.EndsWith("hunt")||command.EndsWith("moon")){SessionState.SetInt("NightfallSmokeTier",command.EndsWith("moon")?2:1);Open();testType="Nightfall.Lessons.DifficultySmoke, Assembly-CSharp";testPending=true;EditorApplication.isPlaying=true;}
                else if(command.EndsWith("flow")){Open();testType="Nightfall.Lessons.UpgradeFlowVerification, Assembly-CSharp";testPending=true;EditorApplication.isPlaying=true;}
                else if(command.EndsWith("difficulty")){Open();testType="Nightfall.Lessons.DifficultyVerification, Assembly-CSharp";testPending=true;EditorApplication.isPlaying=true;}
                else if(command.EndsWith("course")){Open();testType="Nightfall.Lessons.Course1207Verification, Assembly-CSharp";testPending=true;EditorApplication.isPlaying=true;}
                else if(command.EndsWith("verify")){Open();testType="Nightfall.Lessons.Course1130Verification, Assembly-CSharp";testPending=true;EditorApplication.isPlaying=true;}
                else if(command.EndsWith("play")){Open();EditorApplication.isPlaying=true;}
                else if(command.EndsWith("stop"))EditorApplication.isPlaying=false;
                else if(command.EndsWith("start")&&!command.EndsWith("restart")&&LessonSession.Instance)LessonSession.Instance.StartRun();
                else if(command.EndsWith("restart")&&LessonSession.Instance)LessonSession.Instance.Restart();
                else if(command.EndsWith("capture"))ScreenCapture.CaptureScreenshot(Evidence+"/Preview-"+DateTime.Now.ToString("yyyyMMdd-HHmmss")+".png");
                else if(command.EndsWith("gallery")&&LessonSession.Instance){var type=Type.GetType("Nightfall.Lessons.Course1130Gallery, Assembly-CSharp");if(type!=null)LessonSession.Instance.gameObject.AddComponent(type);}
                File.WriteAllText(Evidence+"/Command-status.txt",command+" OK");
            }catch(Exception ex){File.WriteAllText(Evidence+"/Command-error-"+DateTime.Now.ToString("HHmmss")+".txt",ex.ToString());Debug.LogException(ex);}
        }
        public const string TitleScenePath="Assets/Nightfall/Lessons/Generated/Nightfall_Title_v13.unity";
        [MenuItem("Nightfall v13/Create updated scene")]
        public static void Build()
        {
            if(EditorApplication.isPlaying)throw new InvalidOperationException("Stop Play Mode before building");
            const string root="Assets/Nightfall/Lessons/Generated/";
            const string fontPath="Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF.asset";
            if(!AssetDatabase.LoadAssetAtPath<TMPro.TMP_FontAsset>(fontPath)){
                var package=UnityEditor.PackageManager.PackageInfo.FindForAssetPath("Packages/com.unity.ugui");
                AssetDatabase.ImportPackage(Path.Combine(package.resolvedPath,"Package Resources/TMP Essential Resources.unitypackage"),false);
            }
            var font=AssetDatabase.LoadAssetAtPath<TMPro.TMP_FontAsset>(fontPath);
            if(!font)throw new InvalidOperationException("TMP Essentials font is required");
            if(!File.Exists(ScenePath)&&!AssetDatabase.CopyAsset(NightfallCourse1207Builder.ScenePath,ScenePath))throw new IOException("Cannot copy v12 scene");
            var scene=EditorSceneManager.OpenScene(ScenePath);
            var session=UnityEngine.Object.FindAnyObjectByType<LessonSession>();
            if(!session.GetComponent<GameFlowController>())session.gameObject.AddComponent<GameFlowController>();
            var digits=new GameObject("DamageNumber",typeof(TMPro.TextMeshPro),typeof(DamageNumber));
            var text=digits.GetComponent<TMPro.TextMeshPro>();text.font=font;text.fontSize=4.2f;text.alignment=TMPro.TextAlignmentOptions.Center;text.color=new Color(1,.84f,.6f);text.text="12";text.rectTransform.sizeDelta=new Vector2(3,1);
            var number=new SerializedObject(digits.GetComponent<DamageNumber>());number.FindProperty("label").objectReferenceValue=text;number.ApplyModifiedPropertiesWithoutUndo();
            var numberPrefab=PrefabUtility.SaveAsPrefabAsset(digits,root+"DamageNumber_v13.prefab").GetComponent<DamageNumber>();UnityEngine.Object.DestroyImmediate(digits);
            const string enemyPath=root+"Enemy_v13.prefab";
            if(!File.Exists(enemyPath))AssetDatabase.CopyAsset(root+"Enemy_v10.prefab",enemyPath);
            var enemy=PrefabUtility.LoadPrefabContents(enemyPath);var models=enemy.GetComponent<LessonEnemyFeedback>().visuals;
            var ghosts=new DeathVisual[models.Length];
            for(int i=0;i<models.Length;i++){
                var ghost=new GameObject("DeathVisual_"+i,typeof(DeathVisual));var model=UnityEngine.Object.Instantiate(models[i],ghost.transform);model.name=models[i].name;model.SetActive(true);
                foreach(var c in model.GetComponentsInChildren<Component>(true))if(c&&!(c is Transform)&&!(c is Renderer)&&!(c is MeshFilter))UnityEngine.Object.DestroyImmediate(c);
                ghosts[i]=PrefabUtility.SaveAsPrefabAsset(ghost,root+"DeathVisual_v13_"+i+".prefab").GetComponent<DeathVisual>();UnityEngine.Object.DestroyImmediate(ghost);
            }
            var feedback=enemy.GetComponent<EnemyHitFeedback>();if(!feedback)feedback=enemy.AddComponent<EnemyHitFeedback>();
            var data=new SerializedObject(feedback);data.FindProperty("damageNumberPrefab").objectReferenceValue=numberPrefab;var list=data.FindProperty("deathVisualPrefabs");list.arraySize=ghosts.Length;for(int i=0;i<ghosts.Length;i++)list.GetArrayElementAtIndex(i).objectReferenceValue=ghosts[i];data.ApplyModifiedPropertiesWithoutUndo();
            PrefabUtility.SaveAsPrefabAsset(enemy,enemyPath);PrefabUtility.UnloadPrefabContents(enemy);
            var pool=new SerializedObject(GameObject.FindAnyObjectByType<EnemyPool>());pool.FindProperty("enemyPrefab").objectReferenceValue=AssetDatabase.LoadAssetAtPath<EnemyPoolMember>(enemyPath);pool.ApplyModifiedPropertiesWithoutUndo();
            EditorSceneManager.SaveScene(scene);
            var titleScene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);new GameObject("TitleMenu").AddComponent<TitleMenu>();
            var camera=new GameObject("Title camera",typeof(Camera)).GetComponent<Camera>();camera.clearFlags=CameraClearFlags.SolidColor;camera.backgroundColor=new Color(.025f,.02f,.042f);camera.gameObject.tag="MainCamera";
            EditorSceneManager.SaveScene(titleScene,TitleScenePath);
            EditorBuildSettings.scenes=new[]{new EditorBuildSettingsScene(TitleScenePath,true),new EditorBuildSettingsScene(ScenePath,true)}.Concat(EditorBuildSettings.scenes.Where(s=>s.path!=ScenePath&&s.path!=TitleScenePath)).ToArray();AssetDatabase.SaveAssets();
            EditorSceneManager.OpenScene(ScenePath);
            File.WriteAllText(Evidence+"/Build.txt","December 14: independent title, scene navigation, pooled damage feedback, TMP numbers and pure visual death ghosts.\n"+TitleScenePath+"\n"+ScenePath);
        }
        [MenuItem("Nightfall v13/Open title scene")]
        public static void OpenTitle(){if(!EditorApplication.isPlaying)EditorSceneManager.OpenScene(TitleScenePath);}
        [MenuItem("Nightfall v13/Open updated scene")]
        public static void Open(){if(EditorApplication.isPlaying)return;if(!File.Exists(ScenePath))Build();else EditorSceneManager.OpenScene(ScenePath);}
    }
}
