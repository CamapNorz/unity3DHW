#if UNITY_EDITOR
using System;
using System.Collections;
using System.IO;
using System.Linq;
using UnityEngine;
namespace Nightfall.Lessons
{
    public sealed class Course1214Verification:MonoBehaviour
    {
        public string OutputFolder="NightfallVerification/V13";string report;int errors;
        void Check(bool ok,string message)=>File.AppendAllText(report,(ok?"PASS ":"FAIL ")+message+"\n");
        void Log(string message,string trace,LogType type){if(type==LogType.Error||type==LogType.Exception){errors++;File.AppendAllText(report,"ERROR "+message+"\n");}}
        void OnDestroy(){Application.logMessageReceived-=Log;}
        IEnumerator Start()
        {
            yield return null;report=OutputFolder+"/Course1214-"+DateTime.Now.ToString("yyyyMMdd-HHmmss")+".txt";File.WriteAllText(report,"December 14 pooled feedback runtime checks\n");Application.logMessageReceived+=Log;
            var s=LessonSession.Instance;s.VerificationRun=true;s.StartRun();s.spawner.enabled=false;s.Arsenal.AutomaticEnabled=false;foreach(var w in s.weapons)w.enabled=false;
            var pool=GameManager.Instance.GetEnemyPool();var member=pool.Spawn(s.player.transform.position+Vector3.forward*8);var unit=member.GetComponent<EnemyUnit>();var feedback=member.GetComponent<EnemyHitFeedback>();
            unit.SetMaxHealth(30,true);int events=0;bool beforeDeath=false;unit.Damaged+=(amount,lethal)=>{events++;if(lethal)beforeDeath=!member.IsAvailable;};
            Check(unit.TakeDamage(0)==0&&unit.TakeDamage(-2)==0&&events==0,"Zero and negative damage emit no feedback");
            unit.TakeDamage(7);var number=feedback.LastNumber;
            Check(events==1&&feedback.LastAmount==7&&number&&number.Amount==7&&number.Label.text=="7","Actual damage reaches TMP digits exactly once");
            Check(feedback.FlashActive,"A surviving hit starts a flash tween");float y=number.transform.position.y,alpha=number.Label.alpha;
            yield return new WaitForSeconds(.08f);Check(number&&number.transform.position.y>y&&number.Label.alpha<alpha,"Damage number rises and fades");
            unit.TakeDamage(2);Check(feedback.FlashActive,"Repeated hit restarts flash");yield return new WaitForSeconds(.18f);Check(!feedback.FlashActive,"Flash finishes and restores property blocks");
            s.Pause();float clock=s.Elapsed;var p=number?number.transform.position:Vector3.zero;yield return new WaitForSecondsRealtime(.15f);Check(s.Elapsed==clock&&(!number||number.transform.position==p),"Manual pause freezes battle clock and damage animation");s.Resume();
            float remaining=unit.CurrentHealth;int kills=GameManager.Instance.KillCount,experience=s.player.CurrentExperience;
            unit.TakeDamage(999);var ghost=feedback.LastDeath;
            Check(beforeDeath&&member.IsAvailable,"Lethal Damaged event precedes immediate pool recycling");
            Check(feedback.LastAmount==remaining,"Overkill displays remaining health rather than raw damage");
            Check(ghost&&ghost.transform.parent==null,"Death ghost survives independently after enemy recycle");
            Check(ghost&&!ghost.GetComponentInChildren<EnemyUnit>()&&!ghost.GetComponentInChildren<Collider>()&&!ghost.GetComponentInChildren<Rigidbody>()&&!ghost.GetComponentInChildren<EnemyPoolMember>(),"Death prefab contains no gameplay or physics components");
            Check(!feedback.FlashActive,"Pool deactivation cancels flash");
            Check(GameManager.Instance.KillCount==kills+1&&s.Kills==GameManager.Instance.KillCount&&s.player.CurrentExperience==experience+1,"Valid death counts once and retains original experience award");
            int count=events;unit.TakeDamage(3);Check(events==count,"Repeated damage on a dead pooled unit is ignored");
            var scale=ghost.transform.localScale;yield return new WaitForSeconds(.12f);Check(ghost&&ghost.transform.localScale.sqrMagnitude<scale.sqrMagnitude,"Independent death visual shrinks");
            yield return new WaitForSeconds(.7f);Check(!ghost&&DamageNumber.ActiveCount==0&&DeathVisual.ActiveCount==0,"Completed DOTween effects clean up all temporary visuals");
            var recycled=pool.Spawn(s.player.transform.position+Vector3.forward*9);var next=recycled.GetComponent<EnemyHitFeedback>();int previous=next.FeedbackCount;recycled.GetComponent<EnemyUnit>().TakeDamage(1);Check(next.FeedbackCount==previous+1,"Re-enabled pooled enemy has exactly one feedback subscription");pool.Recycle(recycled);
            var flow=s.GetComponent<GameFlowController>();var ui=SurvivorInterface.Instance;
            Check(flow.CanReturnToTitle&&ui.PauseReturnToTitleButton&&ui.ResultReturnToTitleButton,"Pause and result expose valid return-to-title navigation");
            s.player.AddExperience(s.player.RequiredExperience-s.player.CurrentExperience);Check(s.State==LessonSession.Phase.Upgrade,"Normal difficulty retains explicit upgrade state");flow.Pause();flow.Resume();Check(s.State==LessonSession.Phase.Upgrade&&Time.timeScale==0,"Manual pause/resume cannot dismiss an upgrade modal");
            Check(errors==0,"No runtime errors or exceptions");File.AppendAllText(report,"COMPLETE\n");
        }
    }
}
#endif
