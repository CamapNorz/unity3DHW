#if UNITY_EDITOR
using System;
using System.Collections;
using System.IO;
using System.Linq;
using System.Reflection;
using UnityEngine;
using UnityEngine.UI;
namespace Nightfall.Lessons
{
    public sealed class Course1109Verification:MonoBehaviour
    {
        public string OutputFolder="NightfallVerification/V07";
        string report;int errors;LessonSession s;SurvivalTimer clock;
        void Check(bool ok,string description)=>File.AppendAllText(report,(ok?"PASS ":"FAIL ")+description+"\n");
        void Log(string message,string trace,LogType type){if(type==LogType.Error||type==LogType.Exception){errors++;File.AppendAllText(report,"ERROR "+message+"\n"+trace+"\n");}}
        void OnDestroy(){Application.logMessageReceived-=Log;}
        IEnumerator Start()
        {
            report=OutputFolder+"/Course1109-"+DateTime.Now.ToString("yyyyMMdd-HHmmss")+".txt";File.WriteAllText(report,"November 9 curriculum runtime checks\n");Application.logMessageReceived+=Log;
            s=LessonSession.Instance;clock=s.SurvivalClock;s.VerificationRun=true;yield return null;
            var label=SurvivorInterface.Instance.Canvas.GetComponentsInChildren<Text>().First(t=>t.name=="Timer");var display=label.GetComponent<SurvivalTimerUI>();
            Check(FindObjectsByType<SurvivalTimer>(FindObjectsSortMode.None).Length==1&&display,"Single independent timer with native Text presenter");
            Check(clock.ElapsedSeconds==0&&!clock.IsRunning&&label.text=="00:00","Welcome begins at 00:00 without counting menu time");
            s.StartRun();s.spawner.enabled=false;s.Arsenal.AutomaticEnabled=false;foreach(var w in s.weapons)w.enabled=false;
            yield return new WaitForSeconds(.4f);Check(clock.IsRunning&&clock.ElapsedSeconds>.3f&&s.Elapsed==clock.ElapsedSeconds,"Playing accumulates deltaTime and session reads the same source");
            s.Pause();float frozen=clock.ElapsedSeconds;int refreshes=display.RefreshCount;yield return new WaitForSecondsRealtime(.3f);
            Check(clock.ElapsedSeconds==frozen&&display.RefreshCount==refreshes,"Pause freezes timer and avoids redundant UI text writes");s.Resume();
            var pool=GameManager.Instance.GetEnemyPool();var member=pool.Spawn(s.player.transform.position+Vector3.right*12);var unit=member.GetComponent<EnemyUnit>();var growth=member.GetComponent<EnemyGrowthModule>();var move=member.GetComponent<EnemyMovement>();var attack=member.GetComponent<EnemyAttackModule>();move.enabled=false;
            Check(growth&&growth.AppliedLevel==1&&unit.CurrentHealth==unit.MaxHealth,"Actual pooled prefab contains initialized growth module");
            float h=growth.BaseHealth,d=growth.BaseDamage,v=growth.BaseSpeed;unit.TakeDamage(7);float wounded=unit.CurrentHealth;
            for(int level=2;level<=10;level++){
                s.player.AddExperience(s.player.RequiredExperience-s.player.CurrentExperience);s.ApplyLevelRewards();yield return null;
                int n=level-1,c=n/3,r=n%3;
                Check(growth.AppliedLevel==level&&Mathf.Approximately(unit.MaxHealth,h+(c+(r>=1?1:0))*5)&&Mathf.Approximately(attack.ContactDamage,d+(c+(r>=2?1:0)))&&Mathf.Approximately(move.MoveSpeed,v+c*.2f),"Level "+level+" follows health then damage then speed cycle");
                Check(unit.CurrentHealth==wounded,"Live growth does not refill wounded enemy at level "+level);
                while(s.State==LessonSession.Phase.Upgrade){s.Choices[0]=0;s.Choose(0);}
            }
            float expected=unit.MaxHealth;member.ReturnToPool();
            bool stable=true;
            for(int i=0;i<65;i++){
                var spawned=pool.Spawn(s.player.transform.position+Vector3.right*12);var enemy=spawned.GetComponent<EnemyUnit>();
                stable&=enemy.MaxHealth==expected&&enemy.CurrentHealth==expected&&spawned.GetComponent<EnemyGrowthModule>().AppliedLevel==10;spawned.ReturnToPool();
            }
            Check(stable,"All 65 pool reuse cycles remain level-derived and start full");
            Check(pool.CreatedCount==30,"Repeated growth verification reuses the prewarmed pool");
            var newborn=pool.Spawn(s.player.transform.position+Vector3.right*12);var newbornGrowth=newborn.GetComponent<EnemyGrowthModule>();var newbornMove=newborn.GetComponent<EnemyMovement>();
            newbornMove.SetMoveSpeed(-3);newborn.GetComponent<EnemyAttackModule>().SetContactDamage(-2);Check(newbornMove.MoveSpeed==0&&newborn.GetComponent<EnemyAttackModule>().ContactDamage==0,"Public speed and damage setters clamp negative inputs");newborn.ReturnToPool();
            float before=clock.ElapsedSeconds;var doomed=pool.Spawn(s.player.transform.position+Vector3.right*12);doomed.GetComponent<EnemyUnit>().TakeDamage(99999);yield return null;
            Check(clock.IsRunning&&clock.ElapsedSeconds>=before,"Enemy death and recycling leave survival timer running");
            Check(SurvivalTimerUI.Format(0)=="00:00"&&SurvivalTimerUI.Format(30)=="00:30"&&SurvivalTimerUI.Format(90)=="01:30"&&SurvivalTimerUI.Format(205)=="03:25","All supplied MM:SS examples format correctly");
            // Controlled boundary setup, followed by ordinary frame accumulation.
            typeof(SurvivalTimer).GetField("elapsedSeconds",BindingFlags.Instance|BindingFlags.NonPublic).SetValue(clock,89.15f);yield return new WaitForSeconds(1.05f);yield return null;
            Check(clock.ElapsedSeconds>=90&&label.text=="01:30","Actual timer accumulation crosses the 90-second UI boundary (injected starting time)");
            Vector2 anchored=label.rectTransform.anchoredPosition;var controller=s.player.GetComponent<CharacterController>();controller.enabled=false;s.player.transform.position+=Vector3.forward;controller.enabled=true;yield return null;
            Check(label.rectTransform.anchoredPosition==anchored&&label.alignment==TextAnchor.MiddleCenter,"Timer stays anchored top-center during player movement");
            int stopEvents=0;float stopped=-1;clock.TimerStopped+=value=>{stopEvents++;stopped=value;};s.player.TakeDamage(99999);float final=clock.ElapsedSeconds;yield return new WaitForSecondsRealtime(.3f);clock.StopTimer();
            Check(s.State==LessonSession.Phase.Defeat&&!clock.IsRunning&&clock.ElapsedSeconds==final,"Player Died event stops clock and preserves final time");
            Check(stopEvents==1&&stopped==final,"TimerStopped emits the final result exactly once");
            Check(label.text==SurvivalTimerUI.Format(final),"HUD retains the final survival time after death");
            Check(errors==0,"No runtime errors during November 9 checks");File.AppendAllText(report,"COMPLETE\n");s.Restart();
        }
    }
}
#endif
