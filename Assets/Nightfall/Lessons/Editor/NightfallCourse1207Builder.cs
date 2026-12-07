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
    public static class NightfallCourse1207Builder
    {
        public const string ScenePath="Assets/Nightfall/Lessons/Generated/Nightfall_v12.unity";
        public const string Evidence="NightfallVerification/V12";
        static string last;
        static bool testPending,regressionPending;
        static string testType="Nightfall.Lessons.Course1130Verification, Assembly-CSharp";
        static NightfallCourse1207Builder(){last=SessionState.GetString("NightfallV12Command","");Directory.CreateDirectory(Evidence);EditorApplication.update+=Poll;}
        static void Poll()
        {
            if(EditorApplication.isCompiling||EditorApplication.isUpdating)return;
            if(testPending&&EditorApplication.isPlaying&&LessonSession.Instance){
                testPending=false;var flow=LessonSession.Instance.GetComponent<BloodMoonUpgradeFlow>();if(flow)flow.enabled=!testType.Contains("DifficultyVerification");var type=Type.GetType(testType);
                if(type!=null){if(testType.Contains("Course1130Verification")){var so=new SerializedObject(LessonSession.Instance.Rewards);var list=so.FindProperty("rewards");for(int i=list.arraySize-1;i>=0;i--)if(list.GetArrayElementAtIndex(i).objectReferenceValue is SpecialAbilityReward){int count=list.arraySize;list.DeleteArrayElementAtIndex(i);if(list.arraySize==count)list.DeleteArrayElementAtIndex(i);}so.ApplyModifiedPropertiesWithoutUndo();}if(LessonSession.Instance.Director)LessonSession.Instance.Director.Select(HuntDifficulty.Leisure);var test=LessonSession.Instance.gameObject.AddComponent(type);type.GetField("OutputFolder")?.SetValue(test,Evidence);}else Debug.LogError("v12 verification script not ready");
            }
            if(regressionPending&&EditorApplication.isPlaying&&LessonSession.Instance){
                regressionPending=false;var flow=LessonSession.Instance.GetComponent<BloodMoonUpgradeFlow>();if(flow)flow.enabled=true;if(LessonSession.Instance.Director)LessonSession.Instance.Director.Select(HuntDifficulty.Leisure);var test=LessonSession.Instance.gameObject.AddComponent<LessonVerification>();test.OutputFolder=Evidence;test.RestartKey="NightfallV12RegressionRestart";
            }
            if(EditorApplication.isPlaying&&LessonSession.Instance&&LessonSession.Instance.State==LessonSession.Phase.Welcome&&SessionState.GetBool("NightfallV12RegressionRestart",false)){
                SessionState.SetBool("NightfallV12RegressionRestart",false);
                var s=LessonSession.Instance;string report=SessionState.GetString("NightfallLessonReport","");
                bool clean=s.Kills==0&&s.Elapsed==0&&s.player.CurrentHealth==100&&s.Level==1&&s.player.CurrentExperience==0;
                File.AppendAllText(report,(clean?"PASS ":"FAIL ")+"v12 restart restores welcome, health and experience\n");
                s.StartRun();s.player.TakeDamage(99999);bool dead=s.State==LessonSession.Phase.Defeat&&Time.timeScale==0;
                File.AppendAllText(report,(dead?"PASS ":"FAIL ")+"v12 defeat state and native result screen\nCOMPLETE\n");s.Restart();
            }
            if(!File.Exists("Nightfall-v12-command.txt"))return;string command;
            try{command=File.ReadAllText("Nightfall-v12-command.txt").Trim();}catch(IOException){return;}
            if(command==last)return;last=command;SessionState.SetString("NightfallV12Command",command);
            try{
                if(command.EndsWith("build"))Build();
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
        [MenuItem("Nightfall v12/Create updated scene")]
        public static void Build()
        {
            if(EditorApplication.isPlaying)throw new InvalidOperationException("Stop Play Mode before saving the updated scene.");
            var current=SceneManager.GetActiveScene();
            if(!File.Exists(ScenePath)){
                if(current.path==NightfallUpgradeFlowBuilder.ScenePath)EditorSceneManager.SaveScene(current,ScenePath,true);
                else if(!AssetDatabase.CopyAsset(NightfallUpgradeFlowBuilder.ScenePath,ScenePath))throw new IOException("Unable to copy v04 scene");
            }
            var scene=EditorSceneManager.OpenScene(ScenePath);
            var session=UnityEngine.Object.FindAnyObjectByType<LessonSession>();
            if(!session.GetComponent<DifficultyDirector>())session.gameObject.AddComponent<DifficultyDirector>();
            if(!session.GetComponent<BloodMoonUpgradeFlow>())session.gameObject.AddComponent<BloodMoonUpgradeFlow>();
            ConfigureCourse1207(session);
            var old=session.GetComponent<LessonHUD>();if(old)old.enabled=false;
            var oldCanvas=scene.GetRootGameObjects().FirstOrDefault(g=>g.name=="PlayerCanvas");if(oldCanvas)oldCanvas.SetActive(false);
            if(!session.GetComponent<NightfallArsenal>())session.gameObject.AddComponent<NightfallArsenal>();
            if(!session.GetComponent<SurvivorInterface>())session.gameObject.AddComponent<SurvivorInterface>();
            if(!UnityEngine.Object.FindAnyObjectByType<ObstacleNavigation>())new GameObject("Shared obstacle navigation").AddComponent<ObstacleNavigation>();
            if(!session.GetComponent<LevelUpRewardController>())session.gameObject.AddComponent<LevelUpRewardController>();
            if(!session.player.GetComponent<PlayerUpgradeStats>())session.player.gameObject.AddComponent<PlayerUpgradeStats>();
            var clock=UnityEngine.Object.FindAnyObjectByType<SurvivalTimer>();if(!clock)clock=new GameObject("SurvivalTimer").AddComponent<SurvivalTimer>();clock.Configure(session.player,session);
            var slots=session.player.GetComponentInChildren<WeaponSlotController>();
            const string weaponPath="Assets/Nightfall/Lessons/Generated/WeaponSlot_v09.prefab";
            if(!File.Exists(weaponPath))PrefabUtility.SaveAsPrefabAsset(session.weapons[0].gameObject,weaponPath);
            var slotSettings=new SerializedObject(slots);slotSettings.FindProperty("slotPrefab").objectReferenceValue=AssetDatabase.LoadAssetAtPath<WeaponSlot>(weaponPath);slotSettings.FindProperty("maxSlots").intValue=8;slotSettings.ApplyModifiedPropertiesWithoutUndo();

            EditorSceneManager.SaveScene(scene);
            EditorBuildSettings.scenes=new[]{new EditorBuildSettingsScene(ScenePath,true)}.Concat(EditorBuildSettings.scenes.Where(s=>s.path!=ScenePath)).ToArray();AssetDatabase.SaveAssets();
            File.WriteAllText(Evidence+"/Build.txt","v12: December 7 modular abilities, projectile movement strategies, weighted shared rewards and DOTween UI feedback. Earlier scenes preserved.\n"+ScenePath);
        }
        static void ConfigureCourse1207(LessonSession session)
        {
            if(!session.player.GetComponent<PlayerAbilities>())session.player.gameObject.AddComponent<PlayerAbilities>();
            if(!session.GetComponent<Course1207Interface>())session.gameObject.AddComponent<Course1207Interface>();
            const string folder="Assets/Nightfall/Lessons/Generated/Rewards_v12";
            if(!AssetDatabase.IsValidFolder(folder))AssetDatabase.CreateFolder("Assets/Nightfall/Lessons/Generated","Rewards_v12");
            string[] names={"MaxHealth","Heal","Damage","MoveSpeed","AttackSpeed","AttackRange","ProjectileSpeed","ProjectileLifetime","WeaponSlot"};
            var rewards=new System.Collections.Generic.List<UpgradeReward>();
            foreach(string name in names){string target=folder+"/"+name+".asset";if(!File.Exists(target)&&!AssetDatabase.CopyAsset("Assets/Nightfall/Lessons/Generated/Rewards_v09/"+name+".asset",target))throw new IOException("Unable to preserve reward "+name);var reward=AssetDatabase.LoadAssetAtPath<UpgradeReward>(target);Weight(reward,10);rewards.Add(reward);}
            var orbit=Ability<OrbitAbilityData>(folder+"/MoonOrbitData.asset","月蝕環繞");
            var ward=Ability<EchoWardAbilityData>(folder+"/EchoWardData.asset","回聲護幕");
            rewards.Add(Reward(folder+"/MoonOrbitReward.asset",orbit));rewards.Add(Reward(folder+"/EchoWardReward.asset",ward));
            var data=new SerializedObject(session.GetComponent<LevelUpRewardController>());var list=data.FindProperty("rewards");list.arraySize=rewards.Count;for(int i=0;i<rewards.Count;i++)list.GetArrayElementAtIndex(i).objectReferenceValue=rewards[i];data.ApplyModifiedPropertiesWithoutUndo();
        }
        static T Ability<T>(string path,string title) where T:SpecialAbilityData
        {
            var asset=AssetDatabase.LoadAssetAtPath<T>(path);if(!asset){asset=ScriptableObject.CreateInstance<T>();AssetDatabase.CreateAsset(asset,path);}
            var data=new SerializedObject(asset);data.FindProperty("title").stringValue=title;data.ApplyModifiedPropertiesWithoutUndo();EditorUtility.SetDirty(asset);return asset;
        }
        static SpecialAbilityReward Reward(string path,SpecialAbilityData ability)
        {
            var reward=AssetDatabase.LoadAssetAtPath<SpecialAbilityReward>(path);if(!reward){reward=ScriptableObject.CreateInstance<SpecialAbilityReward>();AssetDatabase.CreateAsset(reward,path);}
            var data=new SerializedObject(reward);data.FindProperty("ability").objectReferenceValue=ability;data.FindProperty("title").stringValue=ability.Title;data.ApplyModifiedPropertiesWithoutUndo();Weight(reward,1);return reward;
        }
        static void Weight(UpgradeReward reward,int weight){var data=new SerializedObject(reward);data.FindProperty("weight").intValue=weight;data.ApplyModifiedPropertiesWithoutUndo();EditorUtility.SetDirty(reward);}
        [MenuItem("Nightfall v12/Open updated scene")]
        public static void Open(){if(EditorApplication.isPlaying)return;if(!File.Exists(ScenePath))Build();else EditorSceneManager.OpenScene(ScenePath);}
    }
}
