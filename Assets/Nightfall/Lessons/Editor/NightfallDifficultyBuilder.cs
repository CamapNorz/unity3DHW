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
    public static class NightfallDifficultyBuilder
    {
        public const string ScenePath="Assets/Nightfall/Lessons/Generated/Nightfall_v10.unity";
        public const string Evidence="NightfallVerification/V10";
        static string last;
        static bool testPending,regressionPending;
        static string testType="Nightfall.Lessons.Course1130Verification, Assembly-CSharp";
        static NightfallDifficultyBuilder(){last=SessionState.GetString("NightfallV10Command","");Directory.CreateDirectory(Evidence);EditorApplication.update+=Poll;}
        static void Poll()
        {
            if(EditorApplication.isCompiling||EditorApplication.isUpdating)return;
            if(testPending&&EditorApplication.isPlaying&&LessonSession.Instance){
                testPending=false;var type=Type.GetType(testType);
                if(type!=null){if(LessonSession.Instance.Director)LessonSession.Instance.Director.Select(HuntDifficulty.Leisure);var test=LessonSession.Instance.gameObject.AddComponent(type);type.GetField("OutputFolder")?.SetValue(test,Evidence);}else Debug.LogError("v10 verification script not ready");
            }
            if(regressionPending&&EditorApplication.isPlaying&&LessonSession.Instance){
                regressionPending=false;if(LessonSession.Instance.Director)LessonSession.Instance.Director.Select(HuntDifficulty.Leisure);var test=LessonSession.Instance.gameObject.AddComponent<LessonVerification>();test.OutputFolder=Evidence;test.RestartKey="NightfallV10RegressionRestart";
            }
            if(EditorApplication.isPlaying&&LessonSession.Instance&&LessonSession.Instance.State==LessonSession.Phase.Welcome&&SessionState.GetBool("NightfallV10RegressionRestart",false)){
                SessionState.SetBool("NightfallV10RegressionRestart",false);
                var s=LessonSession.Instance;string report=SessionState.GetString("NightfallLessonReport","");
                bool clean=s.Kills==0&&s.Elapsed==0&&s.player.CurrentHealth==100&&s.Level==1&&s.player.CurrentExperience==0;
                File.AppendAllText(report,(clean?"PASS ":"FAIL ")+"v10 restart restores welcome, health and experience\n");
                s.StartRun();s.player.TakeDamage(99999);bool dead=s.State==LessonSession.Phase.Defeat&&Time.timeScale==0;
                File.AppendAllText(report,(dead?"PASS ":"FAIL ")+"v10 defeat state and native result screen\nCOMPLETE\n");s.Restart();
            }
            if(!File.Exists("Nightfall-v10-command.txt"))return;string command;
            try{command=File.ReadAllText("Nightfall-v10-command.txt").Trim();}catch(IOException){return;}
            if(command==last)return;last=command;SessionState.SetString("NightfallV10Command",command);
            try{
                if(command.EndsWith("build"))Build();
                else if(command.EndsWith("regression")){Open();regressionPending=true;EditorApplication.isPlaying=true;}
                else if(command.EndsWith("growth")){Open();testType="Nightfall.Lessons.Course1109Verification, Assembly-CSharp";testPending=true;EditorApplication.isPlaying=true;}
                else if(command.EndsWith("arsenal")){Open();testType="Nightfall.Lessons.ArsenalVerification, Assembly-CSharp";testPending=true;EditorApplication.isPlaying=true;}
                else if(command.EndsWith("hunt")||command.EndsWith("moon")){SessionState.SetInt("NightfallSmokeTier",command.EndsWith("moon")?2:1);Open();testType="Nightfall.Lessons.DifficultySmoke, Assembly-CSharp";testPending=true;EditorApplication.isPlaying=true;}
                else if(command.EndsWith("difficulty")){Open();testType="Nightfall.Lessons.DifficultyVerification, Assembly-CSharp";testPending=true;EditorApplication.isPlaying=true;}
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
        [MenuItem("Nightfall v10/Create updated scene")]
        public static void Build()
        {
            if(EditorApplication.isPlaying)throw new InvalidOperationException("Stop Play Mode before saving the updated scene.");
            var current=SceneManager.GetActiveScene();
            if(!File.Exists(ScenePath)){
                if(current.path==NightfallCourse1130Builder.ScenePath)EditorSceneManager.SaveScene(current,ScenePath,true);
                else if(!AssetDatabase.CopyAsset(NightfallCourse1130Builder.ScenePath,ScenePath))throw new IOException("Unable to copy v04 scene");
            }
            var scene=EditorSceneManager.OpenScene(ScenePath);
            var session=UnityEngine.Object.FindAnyObjectByType<LessonSession>();
            if(!session.GetComponent<DifficultyDirector>())session.gameObject.AddComponent<DifficultyDirector>();
            var old=session.GetComponent<LessonHUD>();if(old)old.enabled=false;
            var oldCanvas=scene.GetRootGameObjects().FirstOrDefault(g=>g.name=="PlayerCanvas");if(oldCanvas)oldCanvas.SetActive(false);
            if(!session.GetComponent<NightfallArsenal>())session.gameObject.AddComponent<NightfallArsenal>();
            if(!session.GetComponent<SurvivorInterface>())session.gameObject.AddComponent<SurvivorInterface>();
            if(!UnityEngine.Object.FindAnyObjectByType<ObstacleNavigation>())new GameObject("Shared obstacle navigation").AddComponent<ObstacleNavigation>();
            if(!session.GetComponent<LevelUpRewardController>())session.gameObject.AddComponent<LevelUpRewardController>();
            if(!session.player.GetComponent<PlayerUpgradeStats>())session.player.gameObject.AddComponent<PlayerUpgradeStats>();
            var pool=UnityEngine.Object.FindAnyObjectByType<EnemyPool>();
            var poolSettings=new SerializedObject(pool);var template=poolSettings.FindProperty("enemyPrefab");
            const string enemyPath="Assets/Nightfall/Lessons/Generated/Enemy_v10.prefab";
            if(!File.Exists(enemyPath)&&!AssetDatabase.CopyAsset(AssetDatabase.GetAssetPath(template.objectReferenceValue),enemyPath))throw new IOException("Enemy prefab copy failed");
            var enemy=PrefabUtility.LoadPrefabContents(enemyPath);
            if(!enemy.GetComponent<TacticalEnemy>())enemy.AddComponent<TacticalEnemy>();
            if(!enemy.GetComponent<EnemyGrowthModule>())enemy.AddComponent<EnemyGrowthModule>();
            PrefabUtility.SaveAsPrefabAsset(enemy,enemyPath);PrefabUtility.UnloadPrefabContents(enemy);
            template.objectReferenceValue=AssetDatabase.LoadAssetAtPath<EnemyPoolMember>(enemyPath);poolSettings.ApplyModifiedPropertiesWithoutUndo();
            var clock=UnityEngine.Object.FindAnyObjectByType<SurvivalTimer>();if(!clock)clock=new GameObject("SurvivalTimer").AddComponent<SurvivalTimer>();clock.Configure(session.player,session);
            var slots=session.player.GetComponentInChildren<WeaponSlotController>();
            const string weaponPath="Assets/Nightfall/Lessons/Generated/WeaponSlot_v09.prefab";
            if(!File.Exists(weaponPath))PrefabUtility.SaveAsPrefabAsset(session.weapons[0].gameObject,weaponPath);
            var slotSettings=new SerializedObject(slots);slotSettings.FindProperty("slotPrefab").objectReferenceValue=AssetDatabase.LoadAssetAtPath<WeaponSlot>(weaponPath);slotSettings.FindProperty("maxSlots").intValue=8;slotSettings.ApplyModifiedPropertiesWithoutUndo();

            EditorSceneManager.SaveScene(scene);
            EditorBuildSettings.scenes=new[]{new EditorBuildSettingsScene(ScenePath,true)}.Concat(EditorBuildSettings.scenes.Where(s=>s.path!=ScenePath)).ToArray();AssetDatabase.SaveAssets();
            File.WriteAllText(Evidence+"/Build.txt","v10: selectable Leisure / Hunt / Blood Moon; telegraphed tactical enemies and anti-camping marks. Base stats preserved. Earlier scenes preserved.\n"+ScenePath);
        }
        [MenuItem("Nightfall v10/Open updated scene")]
        public static void Open(){if(EditorApplication.isPlaying)return;if(!File.Exists(ScenePath))Build();else EditorSceneManager.OpenScene(ScenePath);}
    }
}
