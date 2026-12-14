#if UNITY_EDITOR
using System;
using System.Collections;
using System.IO;
using UnityEngine;
using UnityEngine.SceneManagement;
namespace Nightfall.Lessons
{
    public sealed class FlowJourneyVerification:MonoBehaviour
    {
        public string OutputFolder="NightfallVerification/V13";
        IEnumerator Start()
        {
            yield return null;
            string report=OutputFolder+"/SceneJourney-"+DateTime.Now.ToString("yyyyMMdd-HHmmss")+".txt";
            File.WriteAllText(report,"Title-game-pause-result scene journey\n");
            var runner=new GameObject("Scene journey runner");DontDestroyOnLoad(runner);
            var verifier=runner.AddComponent<JourneyRunner>();verifier.Report=report;verifier.Begin();
        }
        public sealed class JourneyRunner:MonoBehaviour
        {
            public string Report;int errors;
            void Check(bool ok,string message)=>File.AppendAllText(Report,(ok?"PASS ":"FAIL ")+message+"\n");
            void Log(string message,string trace,LogType type){if(type==LogType.Error||type==LogType.Exception){errors++;File.AppendAllText(Report,"ERROR "+message+"\n");}}
            public void Begin(){StartCoroutine(Run());}
            IEnumerator Ready(bool title){float deadline=Time.realtimeSinceStartup+15;while(Time.realtimeSinceStartup<deadline&&(title?!TitleMenu.Instance:!LessonSession.Instance))yield return null;yield return null;yield return null;}
            IEnumerator Run()
            {
                Application.logMessageReceived+=Log;
                Time.timeScale=1;SceneManager.LoadScene("Assets/Nightfall/Lessons/Generated/Nightfall_Title_v13.unity");yield return Ready(true);
                Check(TitleMenu.Instance&&SceneManager.GetActiveScene().buildIndex==0&&!GameManager.Instance,"Build index zero opens independent title without gameplay manager");
                TitleMenu.Instance.DifficultyButtons[2].onClick.Invoke();Check(TitleMenu.Instance.Selected==HuntDifficulty.BloodMoon,"Title selects tactical Blood Moon difficulty");
                TitleMenu.Instance.DifficultyButtons[0].onClick.Invoke();TitleMenu.Instance.StartButton.onClick.Invoke();yield return Ready(false);
                var s=LessonSession.Instance;Check(s.State==LessonSession.Phase.Playing&&Time.timeScale==1,"Start button loads gameplay and starts battle exactly once");
                s.VerificationRun=true;s.spawner.enabled=false;s.Arsenal.AutomaticEnabled=false;foreach(var w in s.weapons)w.enabled=false;
                var enemy=GameManager.Instance.GetEnemyPool().Spawn(s.player.transform.position+Vector3.forward*8);enemy.GetComponent<EnemyUnit>().TakeDamage(9999);
                Check(s.Kills==1&&GameManager.Instance.KillCount==1,"Fresh battle tracks a valid kill");
                s.GetComponent<GameFlowController>().Pause();yield return null;Check(s.State==LessonSession.Phase.Paused&&Time.timeScale==0&&SurvivorInterface.Instance.PausePanel.activeInHierarchy,"Manual pause displays native UGUI panel at timescale zero");
                SurvivorInterface.Instance.PauseReturnToTitleButton.onClick.Invoke();yield return Ready(true);Check(TitleMenu.Instance&&!GameManager.Instance&&Time.timeScale==1,"Pause return unloads gameplay and restores title time");
                TitleMenu.Instance.StartButton.onClick.Invoke();yield return Ready(false);s=LessonSession.Instance;s.VerificationRun=true;s.spawner.enabled=false;
                Check(s.Kills==0&&GameManager.Instance.KillCount==0&&s.player.CurrentExperience==0&&s.player.CurrentHealth==100,"Second title entry resets kills, experience and health");
                s.player.TakeDamage(99999);yield return null;Check(s.State==LessonSession.Phase.Defeat&&Time.timeScale==0&&SurvivorInterface.Instance.ResultPanel.activeInHierarchy,"Death opens result and freezes gameplay");
                Check(SurvivorInterface.Instance.ResultKillsText.text=="0"&&SurvivorInterface.Instance.ResultTimeText.text.Contains(":"),"Result displays kill count and battle time");
                SurvivorInterface.Instance.RestartButton.onClick.Invoke();yield return Ready(false);s=LessonSession.Instance;Check(s.State==LessonSession.Phase.Welcome&&s.Kills==0&&s.player.CurrentHealth==100,"Result restart reloads a clean gameplay welcome");
                s.StartRun();s.player.TakeDamage(99999);yield return null;SurvivorInterface.Instance.ResultReturnToTitleButton.onClick.Invoke();yield return Ready(true);
                Check(TitleMenu.Instance&&Time.timeScale==1,"Result return button completes full loop to functional title");Check(errors==0,"No scene journey runtime errors");File.AppendAllText(Report,"COMPLETE\n");Application.logMessageReceived-=Log;Destroy(gameObject);
            }
        }
    }
}
#endif
