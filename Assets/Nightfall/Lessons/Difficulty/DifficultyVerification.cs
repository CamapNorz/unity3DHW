#if UNITY_EDITOR
using System;
using System.Collections;
using System.IO;
using System.Reflection;
using UnityEngine;

namespace Nightfall.Lessons
{
    public sealed class DifficultyVerification : MonoBehaviour
    {
        public string OutputFolder="NightfallVerification/V10";
        LessonSession s;DifficultyDirector d;string report;int errors;
        const BindingFlags Fields=BindingFlags.Instance|BindingFlags.NonPublic;
        void Check(bool ok,string label)=>File.AppendAllText(report,(ok?"PASS ":"FAIL ")+label+"\n");
        void Log(string message,string trace,LogType type){if(type==LogType.Error||type==LogType.Exception){errors++;File.AppendAllText(report,"ERROR "+message+"\n"+trace+"\n");}}
        void OnDestroy(){Application.logMessageReceived-=Log;}
        void Tier(HuntDifficulty tier){typeof(DifficultyDirector).GetField("<Selected>k__BackingField",Fields).SetValue(d,tier);d.Begin();}
        void Move(Vector3 p){var controller=s.player.GetComponent<CharacterController>();if(controller)controller.enabled=false;s.player.transform.position=p;if(controller)controller.enabled=true;Physics.SyncTransforms();}
        void Clear(){foreach(var t in FindObjectsByType<EnemyThreat>())Destroy(t.gameObject);}
        IEnumerator Start()
        {
            yield return null;report=OutputFolder+"/Difficulty-"+DateTime.Now.ToString("yyyyMMdd-HHmmss")+".txt";
            File.WriteAllText(report,"Difficulty runtime checks. Controlled attacks and shortened windows; not full-duration endurance.\n");Application.logMessageReceived+=Log;
            s=LessonSession.Instance;d=s.Director;s.VerificationRun=true;
            Check(d&&d.Selected==HuntDifficulty.Leisure,"Default mode is the original easiest rules");
            var ui=SurvivorInterface.Instance;Check(ui.DifficultyButtons.Length==3,"Welcome has three native selectable difficulty buttons");
            ui.DifficultyButtons[1].onClick.Invoke();Check(d.Selected==HuntDifficulty.Hunt,"Hunt button selects the tactical rules");
            ui.DifficultyButtons[2].onClick.Invoke();Check(d.Selected==HuntDifficulty.BloodMoon,"Blood Moon button selects crossfire rules");
            ui.DifficultyButtons[0].onClick.Invoke();s.StartRun();s.spawner.enabled=false;s.Arsenal.AutomaticEnabled=false;foreach(var w in s.weapons)w.enabled=false;
            Check(!d.Select(HuntDifficulty.Hunt)&&d.Selected==HuntDifficulty.Leisure,"Difficulty cannot change during a run");
            yield return null;Check(!ui.DifficultyButtons[0].interactable,"Welcome buttons are locked during play");
            var pool=GameManager.Instance.GetEnemyPool();var e=pool.Spawn(s.player.transform.position+Vector3.right*10);d.ConfigureSpawn(e,0);
            Check(e.GetComponent<TacticalEnemy>().Role==0,"Easy pool spawn has no special enemy behavior");
            float baseHp=e.GetComponent<EnemyUnit>().MaxHealth;float baseSpeed=e.GetComponent<EnemyMovement>().MoveSpeed;float hp=s.player.CurrentHealth;
            d.Mark(s.player.transform.position,2);d.Bolt(s.player.transform.position,Vector3.forward);yield return new WaitForSeconds(8.5f);
            Check(d.MarksCreated==0&&d.BoltsCreated==0&&EnemyThreat.LiveCount==0,"Easy generates no added marks or bolts, even when idle");
            e.ReturnToPool();s.player.RestoreFullHealth();
            Tier(HuntDifficulty.Hunt);e=pool.Spawn(s.player.transform.position+Vector3.right*10);d.ConfigureSpawn(e,3);
            Check(e.GetComponent<TacticalEnemy>().Role==1,"Hunt composition includes a charger");
            Check(e.GetComponent<EnemyUnit>().MaxHealth==baseHp&&e.GetComponent<EnemyMovement>().MoveSpeed==baseSpeed,"Higher tier preserves base enemy HP and movement stats");
            d.ConfigureSpawn(e,5);Check(e.GetComponent<TacticalEnemy>().Role==2,"Hunt composition includes a ranged caster");
            e.ReturnToPool();Check(e.GetComponent<TacticalEnemy>().Role==0,"Pooling clears special role and pending attack");
            Vector3 origin=s.player.transform.position;d.Mark(origin,2);yield return new WaitForSeconds(1);
            Check(s.player.CurrentHealth==100,"Ground mark has a safe warning window");
            s.Pause();int live=EnemyThreat.LiveCount;yield return new WaitForSecondsRealtime(1.6f);
            Check(s.player.CurrentHealth==100&&EnemyThreat.LiveCount==live,"Pause freezes threat lifetime and damage");s.Resume();
            yield return new WaitForSeconds(.6f);Check(s.player.CurrentHealth<100,"Remaining inside the armed mark deals real damage");
            hp=s.player.CurrentHealth;s.player.Heal(100);Check(d.HealingSuppressed&&s.player.CurrentHealth==hp,"Armed mark blocks healing so a strong lifesteal build must move");
            var pickup=s.DropPickup(s.player.transform.position,false);yield return new WaitForSeconds(.1f);Check(pickup&&pickup.isActiveAndEnabled,"Suppressed healing leaves soul pickups available instead of consuming them");
            s.player.RestoreFullHealth();Move(origin+Vector3.right*4);yield return new WaitForSeconds(.8f);Check(s.player.CurrentHealth==100,"Leaving the mark stops damage");Clear();yield return null;
            s.player.TakeDamage(10);s.player.Heal(10);Check(!d.HealingSuppressed&&s.player.CurrentHealth==100,"Leaving the mark restores ordinary healing");if(pickup)Destroy(pickup.gameObject);
            d.Mark(s.player.transform.position,2);Move(origin+Vector3.forward*5);yield return new WaitForSeconds(1.7f);Check(s.player.CurrentHealth==100,"Moving during the warning completely avoids the mark");Clear();yield return null;
            Vector3 p=s.player.transform.position;d.Bolt(p-Vector3.forward*3,Vector3.forward);yield return new WaitForSeconds(.55f);Check(s.player.CurrentHealth==88,"Enemy bolt uses swept player collision for actual damage");Clear();s.player.RestoreFullHealth();yield return null;
            // Clear, repeatable geometry isolates projectile blocking from streamed obstacles.
            var wall=GameObject.CreatePrimitive(PrimitiveType.Cube);wall.name="Verification bolt wall";wall.layer=LayerMask.NameToLayer("NightfallObstacle");wall.transform.position=p-Vector3.forward*1.5f+Vector3.up;wall.transform.localScale=new Vector3(4,3,.4f);Physics.SyncTransforms();
            d.Bolt(p-Vector3.forward*3,Vector3.forward);yield return new WaitForSeconds(.6f);Check(s.player.CurrentHealth==100&&EnemyThreat.LiveCount==0,"Obstacles block enemy bolts before they hit the player");Destroy(wall);yield return null;
            Tier(HuntDifficulty.Hunt);int marks=d.MarksCreated;yield return new WaitForSeconds(8.2f);Check(d.MarksCreated==marks+1,"Hunt director punishes standing still with a telegraphed mark");Move(p+Vector3.right*4);Clear();yield return null;s.player.RestoreFullHealth();
            Tier(HuntDifficulty.Hunt);marks=d.MarksCreated;float until=Time.time+8.3f;Vector3 center=s.player.transform.position;
            while(Time.time<until){float a=Time.time*2;Move(center+new Vector3(Mathf.Cos(a)*3,0,Mathf.Sin(a)*3));yield return null;}
            Check(d.MarksCreated==marks,"Continuous movement avoids Hunt anti-camping marks");
            Tier(HuntDifficulty.BloodMoon);marks=d.MarksCreated;until=Time.time+8.3f;
            while(Time.time<until){float a=Time.time*2;Move(center+new Vector3(Mathf.Cos(a)*3,0,Mathf.Sin(a)*3));yield return null;}
            Check(d.MarksCreated==marks+3,"Blood Moon adds a three-mark pattern even while moving");Clear();yield return null;
            for(int i=0;i<70;i++)d.Mark(center,1);Check(EnemyThreat.LiveCount==56,"Threat population is bounded under a stress burst");Clear();yield return null;
            Tier(HuntDifficulty.Hunt);e=pool.Spawn(s.player.transform.position+Vector3.forward*6);d.ConfigureSpawn(e,3);var tactic=e.GetComponent<TacticalEnemy>();
            typeof(TacticalEnemy).GetField("nextAttack",Fields).SetValue(tactic,Time.time);yield return null;
            Check(tactic.WindingUp,"Charger warns before moving");Vector3 v;Check(tactic.TryDrive(out v)&&v==Vector3.zero,"Charge windup holds its ground");
            Move(s.player.transform.position+Vector3.right*4);yield return new WaitForSeconds(1.15f);Check(tactic.TryDrive(out v)&&v.magnitude>10&&Mathf.Abs(v.x)<.2f,"Charge direction stays locked after the player sidesteps");e.ReturnToPool();
            Tier(HuntDifficulty.BloodMoon);e=pool.Spawn(s.player.transform.position+Vector3.forward*8);d.ConfigureSpawn(e,5);tactic=e.GetComponent<TacticalEnemy>();int bolts=d.BoltsCreated;typeof(TacticalEnemy).GetField("nextAttack",Fields).SetValue(tactic,Time.time);yield return new WaitForSeconds(1.2f);
            Check(d.BoltsCreated==bolts+3,"Blood Moon caster fires a three-bolt fan");e.ReturnToPool();Clear();yield return null;
            d.Mark(s.player.transform.position,2);s.player.AddExperience(s.player.RequiredExperience);hp=s.player.CurrentHealth;yield return new WaitForSecondsRealtime(1.6f);Check(s.State==LessonSession.Phase.Upgrade&&s.player.CurrentHealth==hp,"Upgrade overlay also freezes enemy threats");s.SelectRewardCategory(false);s.Choose(0);
            s.player.TakeDamage(99999);yield return null;yield return null;Check(EnemyThreat.LiveCount==0&&Time.timeScale==0,"Defeat clears all extra threats and preserves result pause");
            Check(errors==0,"No runtime errors or exceptions during difficulty checks");File.AppendAllText(report,"COMPLETE\n");
        }
    }
}
#endif
