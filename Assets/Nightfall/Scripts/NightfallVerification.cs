#if UNITY_EDITOR
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace Nightfall
{
    // Runs the actual runtime systems inside the open editor, then reloads a clean game.
    public class NightfallVerification : MonoBehaviour
    {
        readonly List<string> checks = new List<string>();
        readonly List<string> errors = new List<string>();
        void OnEnable() { Application.logMessageReceived += Log; }
        void OnDisable() { Application.logMessageReceived -= Log; }
        void Log(string condition,string stack,LogType type) { if(type==LogType.Error||type==LogType.Exception||type==LogType.Assert)errors.Add(condition); }
        void Check(bool ok,string label) { checks.Add((ok?"PASS ":"FAIL ")+label); }
        IEnumerator Start()
        {
            var g=SurvivorGame.Instance;
            Check(g && g.player && g.enemyModels.Length==3,"Scene references and three enemy archetypes");
            Check(g.player.GetComponentInChildren<SkinnedMeshRenderer>()!=null,"Player has renderable character mesh");
            foreach(var model in g.enemyModels)Check(model.GetComponentInChildren<SkinnedMeshRenderer>()!=null,"Enemy mesh "+model.name);
            Check(g.phase==SurvivorGame.Phase.Welcome,"Welcome state");
            var world=FindAnyObjectByType<SurvivorWorld>();
            Check(world&&world.HasGround(g.player.transform.position),"Ground generated under player");
            Check(world&&world.ActiveCount==49&&world.AllocatedCount==49,"Fixed 49 chunk pool");
            Check(!Camera.main.orthographic,"Perspective 3D camera");
            g.StartRun();Check(g.IsRunning && Time.timeScale==1,"Start run");
            g.player.useTestInput=true;g.player.testInput=Vector2.right;Vector3 start=g.player.transform.position;
            yield return new WaitForSeconds(.5f);
            Check(g.player.transform.position.x>start.x+2,"Player movement");
            var animation=g.player.GetComponentInChildren<SurvivorAnimation>();
            Check(animation&&animation.IsMoving&&animation.MovementPlaying,"Movement animation state plays after prefab load");
            var leg=animation.transform.Find("mixamorig:Hips/mixamorig:LeftUpLeg/mixamorig:LeftLeg");
            Quaternion legBefore=leg ? leg.localRotation : Quaternion.identity;
            yield return new WaitForSeconds(.17f);
            Check(leg&&Quaternion.Angle(legBefore,leg.localRotation)>.5f,"Running changes actual leg bone pose");
            g.player.testInput=Vector2.zero;yield return new WaitForSeconds(.2f);
            Check(!animation.IsMoving&&animation.GetComponent<Animation>().IsPlaying("idle"),"Stopping blends to idle");
            g.player.transform.position=new Vector3(24,0,24);g.player.testInput=Vector2.one;
            yield return new WaitForSeconds(.15f);
            Check(g.player.transform.position.x>24&&g.player.transform.position.z>24,"Player moves beyond old arena bounds");
            g.player.testInput=Vector2.zero;
            for(int i=0;i<20;i++) {
                g.player.transform.position=new Vector3((i%2==0?1:-1)*i*83,0,(i%3==0?-1:1)*i*71);
                yield return null;
                world.Refresh();
            }
            Check(world.HasGround(g.player.transform.position)&&world.ActiveCount==49&&world.AllocatedCount==49,"Long travel and teleport recycle chunks with no growth");
            var distantEnemy=g.SpawnEnemy(1);
            Check(Vector3.Distance(distantEnemy.transform.position,g.player.transform.position)>18,"Enemy spawn follows player far from origin");
            distantEnemy.health=10000;distantEnemy.transform.position=Vector3.zero;
            yield return null;
            Check(Vector3.Distance(distantEnemy.transform.position,g.player.transform.position)<45,"Distant enemy recycled near player");
            var animationBounds=g.player.GetComponentInChildren<SkinnedMeshRenderer>().bounds;
            Check(Vector3.Distance(animationBounds.center,g.player.transform.position)<3,"Animated mesh stays attached to player");
            g.player.testInput=Vector2.zero;g.player.transform.position=Vector3.zero;
            yield return null;world.Refresh();
            Check(world.HasGround(Vector3.zero),"Returning to origin regenerates ground");
            float t=g.elapsed;g.TogglePause();yield return new WaitForSecondsRealtime(.15f);
            Check(g.phase==SurvivorGame.Phase.Paused&&Mathf.Abs(g.elapsed-t)<.001f,"Pause freezes timer");g.TogglePause();Check(g.IsRunning,"Resume");
            float hp=g.player.health;g.player.Damage(10);g.player.Damage(10);
            Check(Mathf.Approximately(g.player.health,hp-10),"Damage and invulnerability");g.player.Heal(999);Check(g.player.health==g.player.maxHealth,"Heal cap");
            var e=g.SpawnEnemy(0);e.transform.position=new Vector3(6,0,0);float distance=Vector3.Distance(e.transform.position,g.player.transform.position);
            yield return new WaitForSeconds(.3f);
            Check(e&&Vector3.Distance(e.transform.position,g.player.transform.position)<distance,"Enemy pursues player");
            e.health=1;e.transform.position=new Vector3(3,0,0);int kills=g.kills;int shots=g.shots;g.Fire();
            yield return new WaitForSeconds(.25f);
            Check(g.shots>shots,"Automatic weapon creates projectile");Check(g.kills>kills,"Projectile collision kills enemy");Check(g.pickups.Count>0,"Enemy drops soul pickup");
            int oldXP=g.xp;var pickup=g.Drop(g.player.transform.position,1);
            yield return new WaitForSeconds(.1f);
            Check(!pickup&&g.xp>oldXP,"Pickup collects experience");
            g.AddExperience(g.RequiredXP-g.xp);
            Check(g.phase==SurvivorGame.Phase.Upgrade&&Time.timeScale==0,"Level up pauses and offers choice");
            Check(g.choices[0]!=g.choices[1]&&g.choices[1]!=g.choices[2]&&g.choices[0]!=g.choices[2],"Three distinct upgrades");
            for(int i=0;i<7;i++){
                if(g.phase!=SurvivorGame.Phase.Upgrade)g.AddExperience(g.RequiredXP-g.xp);
                g.choices[0]=i;
                float damage=g.attackDamage,interval=g.attackInterval,speed=g.player.speed,magnet=g.magnet,max=g.player.maxHealth;int bolts=g.bolts,aura=g.auraLevel;
                g.Choose(0);
                bool changed=i==0?g.attackDamage>damage:i==1?g.attackInterval<interval:i==2?g.bolts>bolts:i==3?g.player.speed>speed:i==4?g.magnet>magnet:i==5?g.auraLevel>aura:g.player.maxHealth>max;
                Check(changed&&g.IsRunning,"Upgrade "+SurvivorGame.UpgradeNames[i]);
            }
            var auraEnemy=g.SpawnEnemy(1);auraEnemy.transform.position=new Vector3(2,0,0);auraEnemy.health=10000;float enemyHP=auraEnemy.health;
            yield return new WaitForSeconds(.6f);Check(auraEnemy&&auraEnemy.health<enemyHP,"Blood ward damages nearby enemy");
            g.player.health=30;var chestGO=new GameObject("Test relic chest");chestGO.transform.position=g.player.transform.position;
            var chest=chestGO.AddComponent<SurvivorPickup>();chest.chest=true;g.pickups.Add(chest);
            yield return new WaitForSeconds(.1f);Check(!chest&&g.player.health>30,"Relic chest heals and collects");while(g.phase==SurvivorGame.Phase.Upgrade)g.Choose(0);
            g.elapsed=g.duration;
            yield return null;
            var boss=g.enemies.Find(x=>x.boss);Check(boss&&boss.health>=1000,"Final boss spawns at five minutes");if(boss)boss.Hit(99999);
            Check(g.phase==SurvivorGame.Phase.Won&&Time.timeScale==0,"Boss defeat wins run");
            g.StartRun();
            g.player.transform.position=new Vector3(-20,0,-20);
            foreach(var survivorEnemy in g.enemies){survivorEnemy.speed=0;survivorEnemy.transform.position=new Vector3(20,0,20);}
            foreach(var soul in g.pickups)soul.transform.position=new Vector3(20,.35f,20);
            yield return new WaitForSeconds(.7f);g.player.Damage(99999);
            Check(g.phase==SurvivorGame.Phase.Lost&&g.player.health==0,"Player death ends run");
            Check(errors.Count==0,"No runtime errors during verification");
            Directory.CreateDirectory("NightfallVerification");
            File.WriteAllLines("NightfallVerification/PlayMode-results-v03.txt",checks);
            File.WriteAllLines("NightfallVerification/Runtime-errors-v03.txt",errors);
            UnityEditor.SessionState.SetBool("NightfallRestartCheck",true);
            g.Restart();
        }
    }
}
#endif
