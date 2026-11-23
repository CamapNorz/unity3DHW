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
    public static class NightfallCourse1109Builder
    {
        public const string ScenePath="Assets/Nightfall/Lessons/Generated/Nightfall_v07.unity";
        public const string Evidence="NightfallVerification/V07";
        static string last;
        static bool testPending,regressionPending;
        static string testType="Nightfall.Lessons.Course1109Verification, Assembly-CSharp";
        static NightfallCourse1109Builder(){last=SessionState.GetString("NightfallV07Command","");Directory.CreateDirectory(Evidence);EditorApplication.update+=Poll;}
        static void Poll()
        {
            if(EditorApplication.isCompiling||EditorApplication.isUpdating)return;
            if(testPending&&EditorApplication.isPlaying&&LessonSession.Instance){
                testPending=false;var type=Type.GetType(testType);
                if(type!=null){var test=LessonSession.Instance.gameObject.AddComponent(type);type.GetField("OutputFolder")?.SetValue(test,Evidence);}else Debug.LogError("v06 verification script not ready");
            }
            if(regressionPending&&EditorApplication.isPlaying&&LessonSession.Instance){
                regressionPending=false;var test=LessonSession.Instance.gameObject.AddComponent<LessonVerification>();test.OutputFolder=Evidence;test.RestartKey="NightfallV07RegressionRestart";
            }
            if(EditorApplication.isPlaying&&LessonSession.Instance&&LessonSession.Instance.State==LessonSession.Phase.Welcome&&SessionState.GetBool("NightfallV07RegressionRestart",false)){
                SessionState.SetBool("NightfallV07RegressionRestart",false);
                var s=LessonSession.Instance;string report=SessionState.GetString("NightfallLessonReport","");
                bool clean=s.Kills==0&&s.Elapsed==0&&s.player.CurrentHealth==100&&s.Level==1&&s.player.CurrentExperience==0;
                File.AppendAllText(report,(clean?"PASS ":"FAIL ")+"v07 restart restores welcome, health and experience\n");
                s.StartRun();s.player.TakeDamage(99999);bool dead=s.State==LessonSession.Phase.Defeat&&Time.timeScale==0;
                File.AppendAllText(report,(dead?"PASS ":"FAIL ")+"v07 defeat state and native result screen\nCOMPLETE\n");s.Restart();
            }
            if(!File.Exists("Nightfall-v07-command.txt"))return;string command;
            try{command=File.ReadAllText("Nightfall-v07-command.txt").Trim();}catch(IOException){return;}
            if(command==last)return;last=command;SessionState.SetString("NightfallV07Command",command);
            try{
                if(command.EndsWith("build"))Build();
                else if(command.EndsWith("regression")){Open();regressionPending=true;EditorApplication.isPlaying=true;}
                else if(command.EndsWith("arsenal")){Open();testType="Nightfall.Lessons.ArsenalVerification, Assembly-CSharp";testPending=true;EditorApplication.isPlaying=true;}
                else if(command.EndsWith("verify")){Open();testType="Nightfall.Lessons.Course1109Verification, Assembly-CSharp";testPending=true;EditorApplication.isPlaying=true;}
                else if(command.EndsWith("play")){Open();EditorApplication.isPlaying=true;}
                else if(command.EndsWith("stop"))EditorApplication.isPlaying=false;
                else if(command.EndsWith("start")&&!command.EndsWith("restart")&&LessonSession.Instance)LessonSession.Instance.StartRun();
                else if(command.EndsWith("restart")&&LessonSession.Instance)LessonSession.Instance.Restart();
                else if(command.EndsWith("capture"))ScreenCapture.CaptureScreenshot(Evidence+"/Preview-"+DateTime.Now.ToString("yyyyMMdd-HHmmss")+".png");
                else if(command.EndsWith("gallery")&&LessonSession.Instance){var type=Type.GetType("Nightfall.Lessons.ArsenalGallery, Assembly-CSharp");if(type!=null)LessonSession.Instance.gameObject.AddComponent(type);}
                File.WriteAllText(Evidence+"/Command-status.txt",command+" OK");
            }catch(Exception ex){File.WriteAllText(Evidence+"/Command-error-"+DateTime.Now.ToString("HHmmss")+".txt",ex.ToString());Debug.LogException(ex);}
        }
        [MenuItem("Nightfall v07/Create updated scene")]
        public static void Build()
        {
            if(EditorApplication.isPlaying)throw new InvalidOperationException("Stop Play Mode before saving the updated scene.");
            var current=SceneManager.GetActiveScene();
            if(!File.Exists(ScenePath)){
                if(current.path==NightfallArsenalBuilder.ScenePath)EditorSceneManager.SaveScene(current,ScenePath,true);
                else if(!AssetDatabase.CopyAsset(NightfallArsenalBuilder.ScenePath,ScenePath))throw new IOException("Unable to copy v04 scene");
            }
            var scene=EditorSceneManager.OpenScene(ScenePath);
            var session=UnityEngine.Object.FindAnyObjectByType<LessonSession>();
            var old=session.GetComponent<LessonHUD>();if(old)old.enabled=false;
            var oldCanvas=scene.GetRootGameObjects().FirstOrDefault(g=>g.name=="PlayerCanvas");if(oldCanvas)oldCanvas.SetActive(false);
            if(!session.GetComponent<NightfallArsenal>())session.gameObject.AddComponent<NightfallArsenal>();
            if(!session.GetComponent<SurvivorInterface>())session.gameObject.AddComponent<SurvivorInterface>();
            if(!UnityEngine.Object.FindAnyObjectByType<ObstacleNavigation>())new GameObject("Shared obstacle navigation").AddComponent<ObstacleNavigation>();
            var pool=UnityEngine.Object.FindAnyObjectByType<EnemyPool>();
            var poolSettings=new SerializedObject(pool);var template=poolSettings.FindProperty("enemyPrefab");
            const string enemyPath="Assets/Nightfall/Lessons/Generated/Enemy_v07.prefab";
            if(!File.Exists(enemyPath)&&!AssetDatabase.CopyAsset(AssetDatabase.GetAssetPath(template.objectReferenceValue),enemyPath))throw new IOException("Enemy prefab copy failed");
            var enemy=PrefabUtility.LoadPrefabContents(enemyPath);
            if(!enemy.GetComponent<EnemyGrowthModule>())enemy.AddComponent<EnemyGrowthModule>();
            PrefabUtility.SaveAsPrefabAsset(enemy,enemyPath);PrefabUtility.UnloadPrefabContents(enemy);
            template.objectReferenceValue=AssetDatabase.LoadAssetAtPath<EnemyPoolMember>(enemyPath);poolSettings.ApplyModifiedPropertiesWithoutUndo();
            var clock=UnityEngine.Object.FindAnyObjectByType<SurvivalTimer>();if(!clock)clock=new GameObject("SurvivalTimer").AddComponent<SurvivalTimer>();clock.Configure(session.player,session);
            EditorSceneManager.SaveScene(scene);
            EditorBuildSettings.scenes=new[]{new EditorBuildSettingsScene(ScenePath,true)}.Concat(EditorBuildSettings.scenes.Where(s=>s.path!=ScenePath)).ToArray();AssetDatabase.SaveAssets();
            File.WriteAllText(Evidence+"/Build.txt","v07: November 9 enemy growth and independent survival timer. Original scenes and enemy prefab preserved.\n"+ScenePath);
        }
        [MenuItem("Nightfall v07/Open updated scene")]
        public static void Open(){if(EditorApplication.isPlaying)return;if(!File.Exists(ScenePath))Build();else EditorSceneManager.OpenScene(ScenePath);}
    }
}
