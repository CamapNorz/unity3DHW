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
    public static class NightfallArsenalBuilder
    {
        public const string ScenePath="Assets/Nightfall/Lessons/Generated/Nightfall_v06.unity";
        public const string Evidence="NightfallVerification/V06";
        static string last;
        static bool testPending,regressionPending;
        static NightfallArsenalBuilder(){last=SessionState.GetString("NightfallV06Command","");Directory.CreateDirectory(Evidence);EditorApplication.update+=Poll;}
        static void Poll()
        {
            if(EditorApplication.isCompiling||EditorApplication.isUpdating)return;
            if(testPending&&EditorApplication.isPlaying&&LessonSession.Instance){
                testPending=false;var type=Type.GetType("Nightfall.Lessons.ArsenalVerification, Assembly-CSharp");
                if(type!=null)LessonSession.Instance.gameObject.AddComponent(type);else Debug.LogError("v06 verification script not ready");
            }
            if(regressionPending&&EditorApplication.isPlaying&&LessonSession.Instance){
                regressionPending=false;var test=LessonSession.Instance.gameObject.AddComponent<LessonVerification>();test.OutputFolder=Evidence;test.RestartKey="NightfallV06RegressionRestart";
            }
            if(EditorApplication.isPlaying&&LessonSession.Instance&&LessonSession.Instance.State==LessonSession.Phase.Welcome&&SessionState.GetBool("NightfallV06RegressionRestart",false)){
                SessionState.SetBool("NightfallV06RegressionRestart",false);
                var s=LessonSession.Instance;string report=SessionState.GetString("NightfallLessonReport","");
                bool clean=s.Kills==0&&s.Elapsed==0&&s.player.CurrentHealth==100&&s.Level==1&&s.player.CurrentExperience==0;
                File.AppendAllText(report,(clean?"PASS ":"FAIL ")+"v06 restart restores welcome, health and experience\n");
                s.StartRun();s.player.TakeDamage(99999);bool dead=s.State==LessonSession.Phase.Defeat&&Time.timeScale==0;
                File.AppendAllText(report,(dead?"PASS ":"FAIL ")+"v06 defeat state and native result screen\nCOMPLETE\n");s.Restart();
            }
            if(!File.Exists("Nightfall-v06-command.txt"))return;string command;
            try{command=File.ReadAllText("Nightfall-v06-command.txt").Trim();}catch(IOException){return;}
            if(command==last)return;last=command;SessionState.SetString("NightfallV06Command",command);
            try{
                if(command.EndsWith("build"))Build();
                else if(command.EndsWith("regression")){Open();regressionPending=true;EditorApplication.isPlaying=true;}
                else if(command.EndsWith("verify")){Open();testPending=true;EditorApplication.isPlaying=true;}
                else if(command.EndsWith("play")){Open();EditorApplication.isPlaying=true;}
                else if(command.EndsWith("stop"))EditorApplication.isPlaying=false;
                else if(command.EndsWith("start")&&LessonSession.Instance)LessonSession.Instance.StartRun();
                else if(command.EndsWith("restart")&&LessonSession.Instance)LessonSession.Instance.Restart();
                else if(command.EndsWith("capture"))ScreenCapture.CaptureScreenshot(Evidence+"/Preview-"+DateTime.Now.ToString("yyyyMMdd-HHmmss")+".png");
                else if(command.EndsWith("gallery")&&LessonSession.Instance){var type=Type.GetType("Nightfall.Lessons.ArsenalGallery, Assembly-CSharp");if(type!=null)LessonSession.Instance.gameObject.AddComponent(type);}
                File.WriteAllText(Evidence+"/Command-status.txt",command+" OK");
            }catch(Exception ex){File.WriteAllText(Evidence+"/Command-error-"+DateTime.Now.ToString("HHmmss")+".txt",ex.ToString());Debug.LogException(ex);}
        }
        [MenuItem("Nightfall v06/Create updated scene")]
        public static void Build()
        {
            if(EditorApplication.isPlaying)throw new InvalidOperationException("Stop Play Mode before saving the updated scene.");
            var current=SceneManager.GetActiveScene();
            if(!File.Exists(ScenePath)){
                if(current.path==NightfallUpdateBuilder.ScenePath)EditorSceneManager.SaveScene(current,ScenePath,true);
                else if(!AssetDatabase.CopyAsset(NightfallUpdateBuilder.ScenePath,ScenePath))throw new IOException("Unable to copy v04 scene");
            }
            var scene=EditorSceneManager.OpenScene(ScenePath);
            var session=UnityEngine.Object.FindAnyObjectByType<LessonSession>();
            var old=session.GetComponent<LessonHUD>();if(old)old.enabled=false;
            var oldCanvas=scene.GetRootGameObjects().FirstOrDefault(g=>g.name=="PlayerCanvas");if(oldCanvas)oldCanvas.SetActive(false);
            if(!session.GetComponent<NightfallArsenal>())session.gameObject.AddComponent<NightfallArsenal>();
            if(!session.GetComponent<SurvivorInterface>())session.gameObject.AddComponent<SurvivorInterface>();
            if(!UnityEngine.Object.FindAnyObjectByType<ObstacleNavigation>())new GameObject("Shared obstacle navigation").AddComponent<ObstacleNavigation>();
            EditorSceneManager.SaveScene(scene);
            EditorBuildSettings.scenes=new[]{new EditorBuildSettingsScene(ScenePath,true)}.Concat(EditorBuildSettings.scenes.Where(s=>s.path!=ScenePath)).ToArray();AssetDatabase.SaveAssets();
            File.WriteAllText(Evidence+"/Build.txt","v06: fourteen upgrades, four new automatic attacks, three innate skills and shared spell effects. Earlier scenes preserved.\n"+ScenePath);
        }
        [MenuItem("Nightfall v06/Open updated scene")]
        public static void Open(){if(EditorApplication.isPlaying)return;if(!File.Exists(ScenePath))Build();else EditorSceneManager.OpenScene(ScenePath);}
    }
}
