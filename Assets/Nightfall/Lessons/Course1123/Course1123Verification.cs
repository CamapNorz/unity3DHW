#if UNITY_EDITOR
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using UnityEngine;
using UnityEngine.UI;
namespace Nightfall.Lessons
{
    public sealed class Course1123Verification:MonoBehaviour
    {
        string report;int errors;
        void Check(bool ok,string text)=>File.AppendAllText(report,(ok?"PASS ":"FAIL ")+text+"\n");
        void Log(string message,string trace,LogType type){if(type==LogType.Error||type==LogType.Exception){errors++;File.AppendAllText(report,"ERROR "+message+"\n"+trace+"\n");}}
        void OnDestroy(){Application.logMessageReceived-=Log;}
        IEnumerator Start()
        {
            report="NightfallVerification/V08/Course1123-"+DateTime.Now.ToString("yyyyMMdd-HHmmss")+".txt";File.WriteAllText(report,"November 23 level-up reward checks\n");Application.logMessageReceived+=Log;
            var s=LessonSession.Instance;s.VerificationRun=true;yield return null;yield return null;
            var player=s.player;var r=s.Rewards;var stats=r.Stats;var move=player.GetComponent<PlayerMovement>();var ui=SurvivorInterface.Instance;
            Check(r&&stats&&r.gameObject.activeSelf,"Reward controller stays active outside the hidden modal");
            Check(stats.HealthDelta==20&&stats.DamageDelta==2&&stats.MoveSpeedDelta==.5f,"All three Inspector deltas match the lesson");
            s.StartRun();s.spawner.enabled=false;s.Arsenal.AutomaticEnabled=false;foreach(var w in s.weapons)w.enabled=false;
            player.TakeDamage(40);float hp=player.CurrentHealth,max=player.MaxHealth,speed=move.MoveSpeed;
            var events=new List<int>();player.LevelChanged+=events.Add;Time.timeScale=.4f;player.AddExperience(18);
            Check(events.SequenceEqual(new[]{2,3,4})&&r.PendingRewards==3,"A real multi-level EXP gain emits one event and reward per level");
            Check(s.State==LessonSession.Phase.Upgrade&&Time.timeScale==0&&!GameManager.Instance.IsGameOver,"Level-up opens a battle overlay without entering Game Over");
            int pending=r.PendingRewards;s.ApplyLevelRewards();s.ApplyLevelRewards();Check(r.PendingRewards==pending,"Legacy polling cannot duplicate event-driven rewards");
            int[] choices=(int[])s.Choices.Clone();s.SelectRewardCategory(true);s.SelectRewardCategory(false);s.SelectRewardCategory(true);yield return null;
            Check(s.Choices.SequenceEqual(choices)&&r.PendingRewards==3,"Switching categories neither rerolls spells nor consumes a reward");
            Check(ui.Canvas.GetComponentsInChildren<Text>().Any(t=>t.text.Contains("生命強化"))&&Fits(ui),"Three basic-stat controls and comparisons are readable");
            ui.UpgradeButtons[0].onClick.Invoke();
            Check(player.MaxHealth==max+20&&player.CurrentHealth==hp+20&&stats.DamageBonus==0&&move.MoveSpeed==speed,"Health button increases max and current HP by 20 only");
            Check(r.PendingRewards==2&&s.State==LessonSession.Phase.Upgrade&&Time.timeScale==0,"First of three selections keeps combat frozen");
            ui.UpgradeButtons[1].onClick.Invoke();Check(stats.DamageBonus==2&&r.PendingRewards==1&&Time.timeScale==0,"Damage button applies only its delta and consumes one choice");
            ui.UpgradeButtons[2].onClick.Invoke();Check(move.MoveSpeed==speed+.5f&&s.MoveSpeed==move.MoveSpeed,"Move button changes the actual movement module and HUD value");
            Check(r.PendingRewards==0&&s.State==LessonSession.Phase.Playing&&Mathf.Approximately(Time.timeScale,.4f),"Last choice restores the exact pre-upgrade time scale");
            player.AddExperience(player.RequiredExperience-player.CurrentExperience);s.SelectRewardCategory(true);ui.UpgradeButtons[1].onClick.Invoke();
            Check(stats.DamageBonus==4&&stats.Ranks[1]==2,"Selecting the same basic reward repeatedly accumulates correctly");
            // Exercise the existing weapon Fire path and its actual projectile pool.
            var pool=GameManager.Instance.GetEnemyPool();var target=pool.Spawn(player.transform.position+Vector3.right*9);target.GetComponent<EnemyMovement>().SetMoveSpeed(0);
            if(target.TryGetComponent<EnemyGrowthModule>(out var growth))growth.PromoteBoss(1000);target.GetComponent<EnemyUnit>().SetMaxHealth(1000,true);
            var weapon=s.weapons[0];var template=(Projectile)typeof(WeaponSlot).GetField("projectileTemplate",BindingFlags.NonPublic|BindingFlags.Instance).GetValue(weapon);float original=template.Damage;
            var fire=typeof(WeaponSlot).GetMethod("Fire",BindingFlags.NonPublic|BindingFlags.Instance);var bullets=GameManager.Instance.GetProjectilePool();
            fire.Invoke(weapon,new object[]{target.transform});var shot=FindObjectsByType<Projectile>(FindObjectsSortMode.None).First(p=>p.gameObject.activeInHierarchy&&p!=template);float firedDamage=shot.Damage;
            Check(firedDamage==original+4&&template.Damage==original,"Weapon firing applies template damage plus bonus without mutating the template");
            player.AddExperience(player.RequiredExperience-player.CurrentExperience);s.SelectRewardCategory(true);ui.UpgradeButtons[1].onClick.Invoke();
            Check(stats.DamageBonus==6&&shot.Damage==firedDamage,"New upgrades do not retroactively change an airborne projectile");
            bullets.Recycle(shot);bool reused=false,accurate=true;
            for(int i=0;i<40&&!reused;i++){
                fire.Invoke(weapon,new object[]{target.transform});var current=FindObjectsByType<Projectile>(FindObjectsSortMode.None).First(p=>p.gameObject.activeInHierarchy&&p!=template);
                accurate&=current.Damage==original+6;reused=current==shot;bullets.Recycle(current);
            }
            Check(reused&&accurate&&template.Damage==original,"The same pooled projectile receives fresh damage without stacking");target.ReturnToPool();
            // One real enemy kill crosses an EXP boundary: accounting must survive
            // the synchronous level-up pause inside the enemy death event chain.
            int needed=player.RequiredExperience-player.CurrentExperience;player.AddExperience(needed-1);int kills=s.Kills;
            var victim=pool.Spawn(player.transform.position+Vector3.right*9);victim.GetComponent<EnemyUnit>().TakeDamage(99999);
            Check(s.Kills==kills+1&&r.PendingRewards==1&&s.State==LessonSession.Phase.Upgrade,"A killing blow that levels up still counts the kill exactly once");
            s.SelectRewardCategory(false);s.Choices[0]=0;float multiplier=s.DamageMultiplier;ui.UpgradeButtons[0].onClick.Invoke();
            Check(Mathf.Approximately(s.DamageMultiplier,multiplier*1.3f)&&r.PendingRewards==0,"The original spell reward consumes the same shared reward budget");
            yield return null;Check(Fits(ui),"Battle HUD remains readable after both reward categories");
            player.AddExperience(player.RequiredExperience-player.CurrentExperience);int awarded=s.Upgrades;int ended=0;GameManager.Instance.GameOverStarted+=()=>ended++;
            player.TakeDamage(99999);yield return null;
            Check(s.State==LessonSession.Phase.Defeat&&r.PendingRewards==0&&Time.timeScale==0,"Death during a reward clears choices and keeps result pause");
            ui.UpgradeButtons[0].onClick.Invoke();s.Choose(1);GameManager.Instance.BeginGameOver();
            Check(s.Upgrades==awarded&&ended==1&&Time.timeScale==0,"Stale clicks and duplicate Game Over cannot grant rewards or resume battle");
            Destroy(r);yield return null;Check(Time.timeScale==0,"Destroying the controller after Game Over does not unpause the result");
            Check(errors==0,"No runtime errors during November 23 checks");File.AppendAllText(report,"COMPLETE\n");s.Restart();
        }
        bool Fits(SurvivorInterface ui){Canvas.ForceUpdateCanvases();return ui.Canvas.GetComponentsInChildren<Text>().All(t=>string.IsNullOrEmpty(t.text)||t.preferredHeight<=t.rectTransform.rect.height+2);}
    }
}
#endif
