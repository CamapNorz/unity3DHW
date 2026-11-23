#if UNITY_EDITOR
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

namespace Nightfall.Lessons
{
    public class NightfallUpdateVerification:MonoBehaviour
    {
        string report;int errors;
        LessonSession session;ObstacleNavigation navigation;EnemyPool pool;
        readonly List<GameObject> testObstacles=new List<GameObject>();
        void OnEnable(){Application.logMessageReceived+=Capture;}
        void OnDisable(){Application.logMessageReceived-=Capture;}
        void Capture(string message,string stack,LogType type){if(type!=LogType.Error&&type!=LogType.Exception&&type!=LogType.Assert)return;errors++;if(report!=null)File.AppendAllText(report.Replace("Checks-","Errors-"),message+"\n"+stack+"\n");}
        void Check(bool value,string name){File.AppendAllText(report,(value?"PASS ":"FAIL ")+name+"\n");}
        IEnumerator Start()
        {
            Directory.CreateDirectory("NightfallVerification/V05");report="NightfallVerification/V05/Checks-"+DateTime.Now.ToString("yyyyMMdd-HHmmss")+".txt";
            File.WriteAllText(report,"Navigation and native interface checks\n");
            session=LessonSession.Instance;navigation=ObstacleNavigation.Instance;pool=GameManager.Instance.GetEnemyPool();session.VerificationRun=true;
            yield return null;yield return null;
            var ui=SurvivorInterface.Instance;
            Check(ui&&ui.Canvas&&ui.StartButton,"Native canvas and start control created");
            Check(session.State==LessonSession.Phase.Welcome&&Time.timeScale==0,"Welcome pauses gameplay");
            Check(ui.HealthBar&&ui.ExperienceBar&&!ui.HealthBar.interactable&&!ui.ExperienceBar.interactable,"Native course HP and EXP sliders preserved");
            var body=ui.Canvas.GetComponentsInChildren<Text>().First(t=>t.text.Contains("暗夜"));body.font.RequestCharactersInTexture("暗夜狩獵覺醒",24);
            Check(body.font.HasCharacter('獵'),"Traditional Chinese glyphs available");
            Check(NoTextOverflow(ui),"Welcome text fits its layout");
            ui.StartButton.onClick.Invoke();yield return null;
            Check(session.State==LessonSession.Phase.Playing&&!ui.Overlay.gameObject.activeSelf,"Start button enters unobstructed battle HUD");
            session.spawner.enabled=false;foreach(var weapon in session.weapons)weapon.enabled=false;
            // Temporarily hide streamed scenery for deterministic obstacle layouts.
            foreach(var node in FindObjectsByType<GroundObstacleNode>(FindObjectsSortMode.None))foreach(Transform child in node.transform)child.gameObject.SetActive(false);
            Sync();
            var points=new List<Vector3>();
            Check(navigation.FindPath(new Vector3(-6,0,0),new Vector3(6,0,0),points)&&points.Count==1,"Direct clear pursuit skips grid search work");
            Obstacle(Vector3.zero,new Vector3(1,3,10));Sync();
            bool planned=navigation.FindPath(new Vector3(-7,0,0),new Vector3(7,0,0),points);
            Check(planned&&points.Count>=2&&points.Any(p=>Mathf.Abs(p.z)>5),"A-star plans around both edges of a blocking wall");
            Vector3 prior=new Vector3(-7,0,0);bool clear=true;foreach(var p in points){clear&=navigation.Clear(prior,p);prior=p;}
            Check(clear&&navigation.LastExpansions<=navigation.maxExpansions,"Smoothed path does not cut obstacle corners and search is bounded");
            yield return Pursue("Rigidbody enemy physically rounds a long wall",new Vector3(-7,0,0),new Vector3(7,0,0),8);
            ClearObstacles();
            Obstacle(new Vector3(0,0,-2.5f),new Vector3(7,3,1));Obstacle(new Vector3(-3,0,.5f),new Vector3(1,3,6));Obstacle(new Vector3(3,0,.5f),new Vector3(1,3,6));Sync();
            yield return Pursue("Enemy exits the outside of a U-shaped obstacle and enters its opening",new Vector3(0,0,-7),Vector3.zero,11);
            ClearObstacles();
            Obstacle(new Vector3(-1.7f,0,0),new Vector3(1,3,8));Obstacle(new Vector3(1.7f,0,0),new Vector3(1,3,8));Sync();
            yield return Pursue("Enemy passes a narrow walkable corridor",new Vector3(0,0,-7),new Vector3(0,0,7),7);
            ClearObstacles();Obstacle(Vector3.zero,new Vector3(1,3,10));Sync();
            MovePlayer(new Vector3(7,0,0));var moving=Borrow(new Vector3(-7,0,0));
            yield return new WaitForSeconds(.7f);int paths=moving.GetComponent<EnemyMovement>().RepathCount;
            MovePlayer(new Vector3(7,0,-3));float until=Time.time+8;
            while(Time.time<until&&Vector3.Distance(moving.transform.position,session.player.transform.position)>1.25f)yield return null;
            Check(Vector3.Distance(moving.transform.position,session.player.transform.position)<1.3f&&moving.GetComponent<EnemyMovement>().RepathCount>paths,"Moving target triggers replanning without teleporting enemy");
            moving.ReturnToPool();ClearObstacles();
            // A closed room is intentionally unreachable: return cleanly rather
            // than spin forever or move through solid walls.
            Obstacle(new Vector3(0,0,-3),new Vector3(7,3,1));Obstacle(new Vector3(0,0,3),new Vector3(7,3,1));Obstacle(new Vector3(-3,0,0),new Vector3(1,3,7));Obstacle(new Vector3(3,0,0),new Vector3(1,3,7));Sync();
            Check(!navigation.FindPath(new Vector3(0,0,-7),Vector3.zero,points)&&navigation.LastExpansions<=navigation.maxExpansions,"Unreachable enclosure returns a bounded failure");
            ClearObstacles();int revision=navigation.Revision;Obstacle(Vector3.zero,new Vector3(1,3,10));Sync();
            Check(navigation.Revision>revision&&navigation.FindPath(new Vector3(-7,0,0),new Vector3(7,0,0),points),"Newly streamed obstacles invalidate shared occupancy cache");
            var timer=System.Diagnostics.Stopwatch.StartNew();for(int i=0;i<40;i++)navigation.FindPath(new Vector3(-7,0,i*.02f),new Vector3(7,0,0),points);timer.Stop();
            File.AppendAllText(report,$"METRIC 40 shared-grid queries: {timer.Elapsed.TotalMilliseconds:0.0} ms\n");
            Check(timer.Elapsed.TotalMilliseconds<1500,"Repeated path queries stay within a bounded CPU budget");
            MovePlayer(new Vector3(7,0,0));var swarm=new List<EnemyPoolMember>();
            for(int i=0;i<24;i++)swarm.Add(Borrow(new Vector3(-7-(i%4)*.8f,0,-3+(i/4)*1.1f)));
            float swarmDeadline=Time.time+18;
            while(Time.time<swarmDeadline&&swarm.Any(e=>e.transform.position.x<=1))yield return new WaitForSeconds(.25f);
            int crossed=swarm.Count(e=>e.transform.position.x>1);
            foreach(var enemy in swarm.Where(e=>e.transform.position.x<=1))File.AppendAllText(report,$"STALLED {enemy.transform.position} paths={enemy.GetComponent<EnemyMovement>().RepathCount}\n");
            File.AppendAllText(report,$"METRIC Swarm past wall: {crossed}/{swarm.Count}\n");
            Check(crossed==24,"All 24 enemies round the wall within the group traversal budget");
            Check(pool.CreatedCount<=40&&swarm.All(e=>e.gameObject.activeSelf),"Swarm remains pooled and alive during navigation");
            foreach(var enemy in swarm)enemy.ReturnToPool();ClearObstacles();MovePlayer(Vector3.zero);Sync();
            session.player.AddExperience(session.player.RequiredExperience);session.ApplyLevelRewards();yield return null;
            Check(session.State==LessonSession.Phase.Upgrade&&Time.timeScale==0&&ui.UpgradeButtons.Length==3,"Level-up shows exactly three native choices and freezes combat");
            session.Choices[0]=0;session.Choices[1]=2;session.Choices[2]=6;ui.RefreshChoices();yield return null;
            Check(ui.UpgradeButtons.All(b=>b.interactable)&&ui.Canvas.GetComponentsInChildren<SurvivorIcon>().Length>=5,"Upgrade options have real controls and vector item icons");
            Check(ui.Canvas.GetComponentsInChildren<Text>().Any(t=>t.text.Contains("→")),"Upgrade options show actual before and after values");
            Check(NoTextOverflow(ui),"Upgrade names, descriptions and comparisons fit");
            float damage=session.DamageMultiplier;ui.UpgradeButtons[0].onClick.Invoke();yield return null;
            Check(session.DamageMultiplier>damage&&session.State==LessonSession.Phase.Playing&&session.UpgradeRanks[0]==1,"Native upgrade button applies chosen power and resumes");
            session.Pause();yield return null;Check(ui.ResumeButton.gameObject.activeInHierarchy&&Time.timeScale==0,"Pause menu is visible and independent of game time");
            Check(NoTextOverflow(ui),"Pause menu text fits");ui.ResumeButton.onClick.Invoke();yield return null;
            Check(session.State==LessonSession.Phase.Playing,"Native resume button works");
            session.Finish(false);yield return null;Check(ui.RestartButton.gameObject.activeInHierarchy&&NoTextOverflow(ui),"Defeat screen shows readable run summary and restart action");
            session.Finish(true);yield return null;Check(ui.RestartButton.gameObject.activeInHierarchy&&NoTextOverflow(ui),"Victory screen uses the same consistent summary layout");
            Check(errors==0,"No runtime errors during navigation and UI checks");File.AppendAllText(report,"COMPLETE\n");
            ui.RestartButton.onClick.Invoke();
        }
        bool NoTextOverflow(SurvivorInterface ui){Canvas.ForceUpdateCanvases();bool ok=true;foreach(var t in ui.Canvas.GetComponentsInChildren<Text>()){if(string.IsNullOrEmpty(t.text))continue;if(t.preferredHeight>t.rectTransform.rect.height+2){ok=false;File.AppendAllText(report,$"OVERFLOW {t.name}: {t.preferredHeight:0.0}/{t.rectTransform.rect.height:0.0}\n");}}return ok;}
        void MovePlayer(Vector3 position){var cc=session.player.GetComponent<CharacterController>();cc.enabled=false;session.player.transform.position=position+Vector3.up*.03f;cc.enabled=true;Physics.SyncTransforms();}
        EnemyPoolMember Borrow(Vector3 position){var member=pool.Spawn(position+Vector3.up*.04f);var flags=System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic;typeof(EnemyAttackModule).GetField("contactDamage",flags).SetValue(member.GetComponent<EnemyAttackModule>(),0f);typeof(EnemyMovement).GetField("moveSpeed",flags).SetValue(member.GetComponent<EnemyMovement>(),3.5f);return member;}
        IEnumerator Pursue(string name,Vector3 from,Vector3 target,float timeout){MovePlayer(target);var member=Borrow(from);float until=Time.time+timeout;while(Time.time<until&&Vector3.Distance(member.transform.position,session.player.transform.position)>1.2f)yield return null;float distance=Vector3.Distance(member.transform.position,session.player.transform.position);Check(distance<1.3f,name+$" (remaining {distance:0.00}m)");member.ReturnToPool();}
        void Obstacle(Vector3 center,Vector3 size){var go=GameObject.CreatePrimitive(PrimitiveType.Cube);go.name="Navigation test wall";go.layer=LayerMask.NameToLayer("NightfallObstacle");go.transform.position=center+Vector3.up*(size.y*.5f);go.transform.localScale=size;testObstacles.Add(go);}
        void Sync(){Physics.SyncTransforms();navigation.RefreshObstacles(true);}
        void ClearObstacles(){foreach(var obstacle in testObstacles){obstacle.SetActive(false);Destroy(obstacle);}testObstacles.Clear();Sync();}
    }
}
#endif
