#if UNITY_EDITOR
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.UI;

namespace Nightfall.Lessons
{
    public sealed class ArsenalVerification:MonoBehaviour
    {
        public string OutputFolder="NightfallVerification/V06";
        string report;int errors;
        LessonSession s;NightfallArsenal a;
        readonly List<EnemyPoolMember> members=new List<EnemyPoolMember>();
        void Error(string message,string trace,LogType type){if(type==LogType.Error||type==LogType.Exception){errors++;File.AppendAllText(report,"ERROR "+message+"\n"+trace+"\n");}}
        void Check(bool ok,string message)=>File.AppendAllText(report,(ok?"PASS ":"FAIL ")+message+"\n");
        void OnDestroy(){Application.logMessageReceived-=Error;}
        IEnumerator Start()
        {
            report=OutputFolder+"/Arsenal-"+DateTime.Now.ToString("yyyyMMdd-HHmmss")+".txt";File.WriteAllText(report,"Arsenal gameplay verification\n");Application.logMessageReceived+=Error;
            s=LessonSession.Instance;a=s.Arsenal;s.VerificationRun=true;yield return null;
            Check(a&&s.UpgradeRanks.Length==14,"Fourteen upgrade ranks and arsenal attached to v06");
            Check(SurvivorInterface.Instance.SkillButtons.Length==3,"Three native skill controls created");
            Check(!a.TryCast(0),"Welcome rejects skill casts");
            s.StartRun();a.AutomaticEnabled=false;s.spawner.enabled=false;foreach(var w in s.weapons)w.enabled=false;
            foreach(var e in GameManager.Instance.Enemies.ToArray())e.GetComponent<EnemyPoolMember>().ReturnToPool();
            // Seven actual level-up choices, including all new attacks/passives.
            for(int id=7;id<14;id++){
                s.player.AddExperience(s.player.RequiredExperience-s.player.CurrentExperience);s.ApplyLevelRewards();
                Check(s.Choices.Distinct().Count()==3&&s.Choices.All(x=>x>=0&&x<14),"Expanded pool offers three distinct valid choices "+id);
                s.Choices[0]=id;SurvivorInterface.Instance.RefreshChoices();yield return null;
                Check(Fits(),"New upgrade text fits "+id);
                SurvivorInterface.Instance.UpgradeButtons[0].onClick.Invoke();Check(s.UpgradeRanks[id]==1&&s.State==LessonSession.Phase.Playing,"Native choice unlocks new upgrade "+id);
            }
            yield return null;
            Check(Mathf.Approximately(a.Power,1.2f)&&Mathf.Approximately(a.Area,1.12f)&&Mathf.Approximately(a.Duration,1.2f),"Skill power, range and duration passives change actual combat values");
            var e0=Spawn(new Vector3(3,0,0));var e1=Spawn(new Vector3(4,0,0));var e2=Spawn(new Vector3(0,0,3.6f));yield return null;
            var hp=e0.CurrentHealth;Check(a.TryCast(0)&&e0.CurrentHealth<hp&&e2.CurrentHealth<1000,"Bloodmoon burst damages multiple nearby enemies");
            hp=e0.CurrentHealth;Check(!a.TryCast(0)&&e0.CurrentHealth==hp&&a.SkillCasts[0]==1,"Cooldown rejects repeated burst without extra damage");
            hp=e2.CurrentHealth;float lineHP=e0.CurrentHealth;Check(a.TryCast(1)&&e0.CurrentHealth<lineHP&&e2.CurrentHealth==hp,"Thunder lance pierces aligned enemies and excludes off-axis target");
            Check(a.TryCast(2),"Eclipse field starts successfully");yield return new WaitForSeconds(.1f);
            for(int i=0;i<80;i++)NightfallSpellVfx.Ring(s.player.transform.position,1,NightfallSpellVfx.Ice,.2f);
            Check(NightfallSpellVfx.ActiveCount<=72&&FindObjectsByType<NightfallSpellVfx>(FindObjectsSortMode.None).Any(f=>f.gameObject.activeSelf&&f.name=="Eclipse sanctuary"),"Cosmetic effect budget preserves persistent gameplay fields");
            hp=e0.CurrentHealth;float cd=a.Cooldowns[2];s.Pause();yield return new WaitForSecondsRealtime(.35f);
            Check(!a.TryCast(1)&&a.Cooldowns[2]==cd&&e0.CurrentHealth==hp,"Pause freezes cooldown, field damage and rejects casting");s.Resume();
            yield return new WaitForSeconds(.65f);Check(e0.CurrentHealth<hp,"Eclipse field applies repeated damage ticks");
            yield return new WaitForSeconds(6.2f);
            hp=e0.CurrentHealth;a.CastAutomatic(0);Check(e0.CurrentHealth<hp&&e1.CurrentHealth<1000&&a.AutoCasts[0]==1,"Chain lightning damages multiple distinct targets");
            hp=e0.CurrentHealth;a.CastAutomatic(1);Check(e0.CurrentHealth<hp&&e0.GetComponent<EnemyMovement>().SpeedMultiplier<1,"Frost pulse damages and applies movement slow");
            hp=e0.CurrentHealth;a.CastAutomatic(2);Check(e0.CurrentHealth==hp,"Meteor telegraph does not cause damage early");yield return new WaitForSeconds(.9f);
            Check(e0.CurrentHealth<hp,"Meteor impact applies delayed area damage");
            hp=e0.CurrentHealth;a.CastAutomatic(3);Check(e0.CurrentHealth<hp&&a.AutoCasts[3]==1,"Reaper crescent applies directional area damage");
            yield return new WaitForSeconds(2.7f);Check(e0.GetComponent<EnemyMovement>().SpeedMultiplier==1,"Frost slow expires without permanently changing speed");
            Check(a.Cooldowns[0]==0&&a.TryCast(0),"Skill becomes usable again after its cooldown");
            yield return null;
            // Exercise real Input System key edges in upgrade mode. That key
            // must select one reward without leaking into a combat skill.
            s.player.AddExperience(s.player.RequiredExperience-s.player.CurrentExperience);s.ApplyLevelRewards();s.Choices[0]=0;
            int casts=a.SkillCasts.Sum();var keyboard=Keyboard.current;
            InputSystem.QueueStateEvent(keyboard,new KeyboardState(Key.Digit1));yield return null;yield return null;
            InputSystem.QueueStateEvent(keyboard,new KeyboardState());yield return null;
            Check(s.State==LessonSession.Phase.Playing&&a.SkillCasts.Sum()==casts,"Upgrade digit selects reward without leaking into skill cast");
            a.Cooldowns[1]=0;int before=a.SkillCasts[1];InputSystem.QueueStateEvent(keyboard,new KeyboardState(Key.Digit2));yield return null;yield return null;
            InputSystem.QueueStateEvent(keyboard,new KeyboardState());yield return null;
            Check(a.SkillCasts[1]==before+1,"Combat digit 2 dispatches the actual skill through Input System");
            // The automatic scheduler, rather than just direct method calls.
            int auto=a.AutoCasts.Sum();a.AutomaticEnabled=true;yield return new WaitForSeconds(.2f);a.AutomaticEnabled=false;
            Check(a.AutoCasts.Sum()>auto,"Unlocked attacks fire from the automatic scheduler");
            for(int id=7;id<14;id++)s.UpgradeRanks[id]=5;
            s.player.AddExperience(s.player.RequiredExperience-s.player.CurrentExperience);s.ApplyLevelRewards();
            Check(s.Choices.All(x=>x<7),"Max-rank new upgrades are removed from random offers");s.Choices[0]=0;s.Choose(0);
            foreach(var m in members)if(m&&m.gameObject.activeSelf)m.ReturnToPool();
            var recycled=GameManager.Instance.GetEnemyPool().Spawn(s.player.transform.position+Vector3.right*7);
            Check(recycled.GetComponent<EnemyMovement>().SpeedMultiplier==1,"Pooled enemies reset any previous slow");recycled.ReturnToPool();
            yield return new WaitForSeconds(2);
            Check(NightfallSpellVfx.ActiveCount==0,"Transient spell geometry cleans itself up after combat");
            Check(Fits(),"Battle skill names and cooldown labels fit");
            s.Finish(false);Check(!a.TryCast(0),"Defeat rejects skill casts");
            Check(errors==0,"No runtime errors during arsenal verification");File.AppendAllText(report,"COMPLETE\n");s.Restart();
        }
        EnemyUnit Spawn(Vector3 offset){var m=GameManager.Instance.GetEnemyPool().Spawn(s.player.transform.position+offset);members.Add(m);var e=m.GetComponent<EnemyUnit>();if(m.TryGetComponent<EnemyGrowthModule>(out var growth))growth.PromoteBoss(1000);e.SetMaxHealth(1000,true);var move=m.GetComponent<EnemyMovement>();typeof(EnemyMovement).GetField("moveSpeed",System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic).SetValue(move,0f);typeof(EnemyAttackModule).GetField("contactDamage",System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic).SetValue(m.GetComponent<EnemyAttackModule>(),0f);return e;}
        bool Fits(){Canvas.ForceUpdateCanvases();return SurvivorInterface.Instance.Canvas.GetComponentsInChildren<Text>().All(t=>string.IsNullOrEmpty(t.text)||t.preferredHeight<=t.rectTransform.rect.height+2);}
    }
}
#endif
