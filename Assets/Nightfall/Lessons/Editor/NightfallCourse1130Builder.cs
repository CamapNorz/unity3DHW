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
    public static class NightfallCourse1130Builder
    {
        public const string ScenePath="Assets/Nightfall/Lessons/Generated/Nightfall_v09.unity";
        public const string Evidence="NightfallVerification/V09";
        static string last;
        static bool testPending,regressionPending;
        static string testType="Nightfall.Lessons.Course1130Verification, Assembly-CSharp";
        static NightfallCourse1130Builder(){last=SessionState.GetString("NightfallV09Command","");Directory.CreateDirectory(Evidence);EditorApplication.update+=Poll;}
        static void Poll()
        {
            if(EditorApplication.isCompiling||EditorApplication.isUpdating)return;
            if(testPending&&EditorApplication.isPlaying&&LessonSession.Instance){
                testPending=false;var type=Type.GetType(testType);
                if(type!=null){var test=LessonSession.Instance.gameObject.AddComponent(type);type.GetField("OutputFolder")?.SetValue(test,Evidence);}else Debug.LogError("v09 verification script not ready");
            }
            if(regressionPending&&EditorApplication.isPlaying&&LessonSession.Instance){
                regressionPending=false;var test=LessonSession.Instance.gameObject.AddComponent<LessonVerification>();test.OutputFolder=Evidence;test.RestartKey="NightfallV09RegressionRestart";
            }
            if(EditorApplication.isPlaying&&LessonSession.Instance&&LessonSession.Instance.State==LessonSession.Phase.Welcome&&SessionState.GetBool("NightfallV09RegressionRestart",false)){
                SessionState.SetBool("NightfallV09RegressionRestart",false);
                var s=LessonSession.Instance;string report=SessionState.GetString("NightfallLessonReport","");
                bool clean=s.Kills==0&&s.Elapsed==0&&s.player.CurrentHealth==100&&s.Level==1&&s.player.CurrentExperience==0;
                File.AppendAllText(report,(clean?"PASS ":"FAIL ")+"v09 restart restores welcome, health and experience\n");
                s.StartRun();s.player.TakeDamage(99999);bool dead=s.State==LessonSession.Phase.Defeat&&Time.timeScale==0;
                File.AppendAllText(report,(dead?"PASS ":"FAIL ")+"v09 defeat state and native result screen\nCOMPLETE\n");s.Restart();
            }
            if(!File.Exists("Nightfall-v09-command.txt"))return;string command;
            try{command=File.ReadAllText("Nightfall-v09-command.txt").Trim();}catch(IOException){return;}
            if(command==last)return;last=command;SessionState.SetString("NightfallV09Command",command);
            try{
                if(command.EndsWith("build"))Build();
                else if(command.EndsWith("regression")){Open();regressionPending=true;EditorApplication.isPlaying=true;}
                else if(command.EndsWith("growth")){Open();testType="Nightfall.Lessons.Course1109Verification, Assembly-CSharp";testPending=true;EditorApplication.isPlaying=true;}
                else if(command.EndsWith("arsenal")){Open();testType="Nightfall.Lessons.ArsenalVerification, Assembly-CSharp";testPending=true;EditorApplication.isPlaying=true;}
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
        [MenuItem("Nightfall v09/Create updated scene")]
        public static void Build()
        {
            if(EditorApplication.isPlaying)throw new InvalidOperationException("Stop Play Mode before saving the updated scene.");
            var current=SceneManager.GetActiveScene();
            if(!File.Exists(ScenePath)){
                if(current.path==NightfallCourse1123Builder.ScenePath)EditorSceneManager.SaveScene(current,ScenePath,true);
                else if(!AssetDatabase.CopyAsset(NightfallCourse1123Builder.ScenePath,ScenePath))throw new IOException("Unable to copy v04 scene");
            }
            var scene=EditorSceneManager.OpenScene(ScenePath);
            var session=UnityEngine.Object.FindAnyObjectByType<LessonSession>();
            var old=session.GetComponent<LessonHUD>();if(old)old.enabled=false;
            var oldCanvas=scene.GetRootGameObjects().FirstOrDefault(g=>g.name=="PlayerCanvas");if(oldCanvas)oldCanvas.SetActive(false);
            if(!session.GetComponent<NightfallArsenal>())session.gameObject.AddComponent<NightfallArsenal>();
            if(!session.GetComponent<SurvivorInterface>())session.gameObject.AddComponent<SurvivorInterface>();
            if(!UnityEngine.Object.FindAnyObjectByType<ObstacleNavigation>())new GameObject("Shared obstacle navigation").AddComponent<ObstacleNavigation>();
            if(!session.GetComponent<LevelUpRewardController>())session.gameObject.AddComponent<LevelUpRewardController>();
            if(!session.player.GetComponent<PlayerUpgradeStats>())session.player.gameObject.AddComponent<PlayerUpgradeStats>();
            var pool=UnityEngine.Object.FindAnyObjectByType<EnemyPool>();
            var poolSettings=new SerializedObject(pool);var template=poolSettings.FindProperty("enemyPrefab");
            const string enemyPath="Assets/Nightfall/Lessons/Generated/Enemy_v09.prefab";
            if(!File.Exists(enemyPath)&&!AssetDatabase.CopyAsset(AssetDatabase.GetAssetPath(template.objectReferenceValue),enemyPath))throw new IOException("Enemy prefab copy failed");
            var enemy=PrefabUtility.LoadPrefabContents(enemyPath);
            if(!enemy.GetComponent<EnemyGrowthModule>())enemy.AddComponent<EnemyGrowthModule>();
            PrefabUtility.SaveAsPrefabAsset(enemy,enemyPath);PrefabUtility.UnloadPrefabContents(enemy);
            template.objectReferenceValue=AssetDatabase.LoadAssetAtPath<EnemyPoolMember>(enemyPath);poolSettings.ApplyModifiedPropertiesWithoutUndo();
            var clock=UnityEngine.Object.FindAnyObjectByType<SurvivalTimer>();if(!clock)clock=new GameObject("SurvivalTimer").AddComponent<SurvivalTimer>();clock.Configure(session.player,session);
            var slots=session.player.GetComponentInChildren<WeaponSlotController>();
            const string weaponPath="Assets/Nightfall/Lessons/Generated/WeaponSlot_v09.prefab";
            if(!File.Exists(weaponPath))PrefabUtility.SaveAsPrefabAsset(session.weapons[0].gameObject,weaponPath);
            var slotSettings=new SerializedObject(slots);slotSettings.FindProperty("slotPrefab").objectReferenceValue=AssetDatabase.LoadAssetAtPath<WeaponSlot>(weaponPath);slotSettings.FindProperty("maxSlots").intValue=8;slotSettings.ApplyModifiedPropertiesWithoutUndo();
            ConfigureRewards(session.Rewards?session.Rewards:session.GetComponent<LevelUpRewardController>());
            EditorSceneManager.SaveScene(scene);
            EditorBuildSettings.scenes=new[]{new EditorBuildSettingsScene(ScenePath,true)}.Concat(EditorBuildSettings.scenes.Where(s=>s.path!=ScenePath)).ToArray();AssetDatabase.SaveAssets();
            File.WriteAllText(Evidence+"/Build.txt","v09: November 30 expandable ScriptableObject rewards, icon cards and eight weapon slots. Earlier scenes preserved.\n"+ScenePath);
        }
        static void ConfigureRewards(LevelUpRewardController controller)
        {
            const string path="Assets/Nightfall/Lessons/Generated/Rewards_v09";
            if(!AssetDatabase.IsValidFolder(path))AssetDatabase.CreateFolder("Assets/Nightfall/Lessons/Generated","Rewards_v09");
            string[] titles={"生命強化","立即回血","傷害強化","移動強化","攻速強化","射程強化","彈速強化","子彈存活時間"};float[] deltas={20,30,2,.5f,10,1,20,20};
            var list=new System.Collections.Generic.List<UpgradeReward>();
            for(int i=0;i<8;i++){
                string file=path+"/"+((UpgradeStat)i)+".asset";var reward=AssetDatabase.LoadAssetAtPath<StatUpgradeReward>(file);
                if(!reward){reward=ScriptableObject.CreateInstance<StatUpgradeReward>();var settings=new SerializedObject(reward);settings.FindProperty("title").stringValue=titles[i];settings.FindProperty("stat").enumValueIndex=i;settings.FindProperty("delta").floatValue=deltas[i];settings.ApplyModifiedPropertiesWithoutUndo();AssetDatabase.CreateAsset(reward,file);}
                list.Add(reward);
            }
            string slotFile=path+"/WeaponSlot.asset";var slotReward=AssetDatabase.LoadAssetAtPath<WeaponSlotUpgradeReward>(slotFile);
            if(!slotReward){slotReward=ScriptableObject.CreateInstance<WeaponSlotUpgradeReward>();var title=new SerializedObject(slotReward);title.FindProperty("title").stringValue="武器槽位";title.ApplyModifiedPropertiesWithoutUndo();AssetDatabase.CreateAsset(slotReward,slotFile);}list.Add(slotReward);
            var data=new SerializedObject(controller);data.FindProperty("expandableRewards").boolValue=true;var rewards=data.FindProperty("rewards");if(rewards.arraySize==0){rewards.arraySize=list.Count;for(int i=0;i<list.Count;i++)rewards.GetArrayElementAtIndex(i).objectReferenceValue=list[i];}data.ApplyModifiedPropertiesWithoutUndo();
            string example=path+"/CombinedExample.asset";if(!File.Exists(example))AssetDatabase.CreateAsset(ScriptableObject.CreateInstance<ExampleCombinedReward>(),example);
        }
        [MenuItem("Nightfall v09/Open updated scene")]
        public static void Open(){if(EditorApplication.isPlaying)return;if(!File.Exists(ScenePath))Build();else EditorSceneManager.OpenScene(ScenePath);}
    }
}
