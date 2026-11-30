#if UNITY_EDITOR
using System;
using System.Collections;
using System.IO;
using UnityEngine;
using UnityEditor;
namespace Nightfall.Lessons
{
    // Live spawning, automatic attacks, ordinary drops; only reward choices are automated.
    public sealed class DifficultySmoke:MonoBehaviour
    {
        public string OutputFolder="NightfallVerification/V10";
        int errors;
        void Log(string message,string trace,LogType type){if(type==LogType.Error||type==LogType.Exception)errors++;}
        void OnDestroy(){Application.logMessageReceived-=Log;}
        IEnumerator Start()
        {
            yield return null;Application.logMessageReceived+=Log;
            var s=LessonSession.Instance;var d=s.Director;
            var tier=(HuntDifficulty)SessionState.GetInt("NightfallSmokeTier",1);d.Select(tier);
            string prefix=OutputFolder+"/"+tier+"-idle-"+DateTime.Now.ToString("yyyyMMdd-HHmmss");
            yield return new WaitForSecondsRealtime(.4f);yield return new WaitForEndOfFrame();ScreenCapture.CaptureScreenshot(prefix+"-menu.png");
            s.player.GetComponent<PlayerMovement>().enabled=false;s.StartRun();float minimum=100,damageObserved=0,previous=100;
            float limit=Time.realtimeSinceStartup+50;bool shot=false;
            while(Time.realtimeSinceStartup<limit&&s.Elapsed<35&&s.State!=LessonSession.Phase.Defeat){
                if(s.State==LessonSession.Phase.Upgrade){s.SelectRewardCategory(false);s.Choose(0);}
                float hp=s.player.CurrentHealth;damageObserved+=Mathf.Max(0,previous-hp);previous=hp;minimum=Mathf.Min(minimum,hp);
                if(!shot&&s.Elapsed>9.7f){shot=true;yield return new WaitForEndOfFrame();ScreenCapture.CaptureScreenshot(prefix+"-threats.png");}
                yield return null;
            }
            File.WriteAllText(prefix+".txt","Actual idle run with ordinary spawning, auto-attacks and drops; first spell reward chosen automatically; no movement or active skill input.\nTier="+tier+"\nBattleSeconds="+s.Elapsed+"\nKills="+s.Kills+"\nMinimumHP="+minimum+"\nObservedHealthLoss="+damageObserved+"\nMarks="+d.MarksCreated+"\nBolts="+d.BoltsCreated+"\nFinalState="+s.State+"\n"+(damageObserved>0?"PASS ":"FAIL ")+"Idle play takes actual damage\n"+(d.MarksCreated>0?"PASS ":"FAIL ")+"Director creates actual threats during ordinary play\n"+(errors==0?"PASS ":"FAIL ")+"No runtime errors\nCOMPLETE\n");
            if(s.State==LessonSession.Phase.Playing)s.Pause();
        }
    }
}
#endif
