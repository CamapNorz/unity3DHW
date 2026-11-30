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
    public sealed class Course1130Verification:MonoBehaviour
    {
        public string OutputFolder="NightfallVerification/V09";
        string report;int errors;LessonSession s;LevelUpRewardController r;PlayerUpgradeStats stats;
        readonly List<UnityEngine.Object> temporary=new List<UnityEngine.Object>();
        const BindingFlags Fields=BindingFlags.Instance|BindingFlags.NonPublic;
        void Check(bool ok,string message)=>File.AppendAllText(report,(ok?"PASS ":"FAIL ")+message+"\n");
        void Log(string message,string trace,LogType type){if(type==LogType.Error||type==LogType.Exception){errors++;File.AppendAllText(report,"ERROR "+message+"\n"+trace+"\n");}}
        void OnDestroy(){Application.logMessageReceived-=Log;foreach(var item in temporary)if(item)Destroy(item);}
        void Pool(IEnumerable<UpgradeReward> rewards)=>typeof(LevelUpRewardController).GetField("rewards",Fields).SetValue(r,rewards.ToList());
        void Grant(){s.player.AddExperience(s.player.RequiredExperience-s.player.CurrentExperience);s.SelectRewardCategory(true);}
        StatUpgradeReward Make(UpgradeStat stat,float delta){var reward=ScriptableObject.CreateInstance<StatUpgradeReward>();temporary.Add(reward);typeof(StatUpgradeReward).GetField("stat",Fields).SetValue(reward,stat);typeof(StatUpgradeReward).GetField("delta",Fields).SetValue(reward,delta);return reward;}
        void Spell(){s.SelectRewardCategory(false);s.Choices[0]=0;s.Choose(0);}
        IEnumerator Start()
        {
            report=OutputFolder+"/Course1130-"+DateTime.Now.ToString("yyyyMMdd-HHmmss")+".txt";File.WriteAllText(report,"Expandable rewards and weapon slots runtime checks\n");Application.logMessageReceived+=Log;
            s=LessonSession.Instance;r=s.Rewards;s.VerificationRun=true;yield return null;yield return null;stats=r.Stats;
            var original=((List<UpgradeReward>)typeof(LevelUpRewardController).GetField("rewards",Fields).GetValue(r)).ToArray();
            Check(r.UsesRewardAssets&&original.Length==9&&original.Distinct().Count()==9,"Nine distinct persistent reward assets are configured");
            Check(original.OfType<StatUpgradeReward>().Count()==8&&original.OfType<WeaponSlotUpgradeReward>().Count()==1,"Default pool contains eight stat rewards and one slot reward");
            s.StartRun();s.spawner.enabled=false;s.Arsenal.AutomaticEnabled=false;foreach(var w in s.weapons)w.enabled=false;
            var health=original.OfType<StatUpgradeReward>().First(a=>a.Stat==UpgradeStat.MaxHealth);var heal=original.OfType<StatUpgradeReward>().First(a=>a.Stat==UpgradeStat.Heal);
            Check(!heal.CanApply(stats),"Full health excludes immediate healing");
            s.player.TakeDamage(40);Check(heal.CanApply(stats),"Wounded player becomes eligible for healing");
            float hp=s.player.CurrentHealth,max=s.player.MaxHealth;Pool(new[]{health});Time.timeScale=.4f;Grant();yield return null;
            var ui=SurvivorInterface.Instance;
            Check(r.AssetChoices.Count==1&&ui.UpgradeButtons.Count(b=>b.gameObject.activeSelf)==1,"A singleton pool shows exactly one real card");
            Check(ui.UpgradeButtons[0].GetComponent<UpgradeRewardCard>().IsConfigured,"Card contains Button, Img_Icon and Text_Effort references");
            ui.UpgradeButtons[0].onClick.Invoke();Check(s.player.MaxHealth==max+20&&s.player.CurrentHealth==hp+20&&Mathf.Approximately(Time.timeScale,.4f),"Health asset applies its delta and restores the captured time scale");
            var duplicate=Make(UpgradeStat.Damage,5);var damage=original.OfType<StatUpgradeReward>().First(a=>a.Stat==UpgradeStat.Damage);
            Pool(new UpgradeReward[]{damage,damage,null,duplicate});Grant();yield return null;
            Check(r.AssetChoices.Count==2&&r.AssetChoices.Distinct().Count()==2&&ui.UpgradeButtons.Count(b=>b.gameObject.activeSelf)==2,"Duplicates and nulls are removed while distinct same-stat assets remain eligible");
            var choices=r.AssetChoices.ToArray();s.SelectRewardCategory(false);s.SelectRewardCategory(true);Check(r.AssetChoices.SequenceEqual(choices),"Category switching preserves the drawn asset identities");Spell();
            Pool(original);Grant();yield return null;Check(r.AssetChoices.Count==3&&r.AssetChoices.Distinct().Count()==3,"Default pool draws three assets without replacement");Spell();
            // Repeated generic assets exercise the same controller without stat-specific branches.
            foreach(var reward in original.OfType<StatUpgradeReward>()){
                if(reward.Stat==UpgradeStat.Heal)s.player.TakeDamage(35);
                Pool(new[]{reward});Grant();yield return null;float beforeDamage=stats.DamageBonus,beforeMove=s.player.GetComponent<PlayerMovement>().MoveSpeed;
                ui.UpgradeButtons[0].onClick.Invoke();
                Check(r.PendingRewards==0&&s.State==LessonSession.Phase.Playing,"Stat asset applies through the generic choice path: "+reward.Stat);
                if(reward.Stat==UpgradeStat.Damage)Check(stats.DamageBonus==beforeDamage+2,"Damage assets add a fixed bonus");
                if(reward.Stat==UpgradeStat.MoveSpeed)Check(s.player.GetComponent<PlayerMovement>().MoveSpeed==beforeMove+.5f,"Move-speed assets update the actual movement module");
            }
            stats.IncreaseAttackSpeed(10);stats.IncreaseProjectileSpeed(20);stats.IncreaseProjectileLifetime(20);
            Check(Mathf.Abs(stats.AttackIntervalMultiplier-.81f)<.0001f&&Mathf.Abs(stats.ProjectileSpeedMultiplier-1.44f)<.0001f&&Mathf.Abs(stats.ProjectileLifetimeMultiplier-1.44f)<.0001f,"Repeated percentages compound independently and correctly");
            var weapon=s.weapons[0];var template=(Projectile)typeof(WeaponSlot).GetField("projectileTemplate",Fields).GetValue(weapon);var find=typeof(WeaponSlot).GetMethod("FindNearestTarget",Fields);var fire=typeof(WeaponSlot).GetMethod("Fire",Fields);
            var target=GameManager.Instance.GetEnemyPool().Spawn(weapon.transform.position+Vector3.right*(weapon.EffectiveAttackRange+1.2f));target.GetComponent<Rigidbody>().constraints=RigidbodyConstraints.FreezeAll;
            target.GetComponent<EnemyGrowthModule>().PromoteBoss(10000);target.GetComponent<EnemyUnit>().SetMaxHealth(10000,true);
            Check(find.Invoke(weapon,null)==null,"Target outside the effective search range is ignored");stats.IncreaseRange(2);
            Check(find.Invoke(weapon,null)!=null,"Range bonus changes actual target acquisition");
            float interval=weapon.AttackInterval;int shots=weapon.ShotsFired;Time.timeScale=1;weapon.enabled=true;yield return new WaitForSeconds(interval*2.6f);weapon.enabled=false;
            Check(weapon.ShotsFired>=shots+3,"The real automatic firing scheduler uses the upgraded interval");
            var bulletPool=GameManager.Instance.GetProjectilePool();foreach(var p in FindObjectsByType<Projectile>(FindObjectsSortMode.None))if(p.gameObject.activeInHierarchy)bulletPool.Recycle(p);
            float baseDamage=template.Damage,baseLife=template.Lifetime;fire.Invoke(weapon,new object[]{target.transform});var bullet=FindObjectsByType<Projectile>(FindObjectsSortMode.None).First(p=>p.gameObject.activeInHierarchy);
            Check(bullet.Damage==baseDamage+stats.DamageBonus&&Mathf.Abs(bullet.Lifetime-baseLife*1.44f)<.0001f,"Actual pooled shots receive template-derived damage and lifetime");
            Check(Mathf.Abs(bullet.GetComponent<Rigidbody>().linearVelocity.magnitude-weapon.EffectiveProjectileSpeed)<.01f,"Actual Rigidbody projectile speed includes the multiplier");
            float airborneLife=bullet.Lifetime;stats.IncreaseProjectileLifetime(20);Check(bullet.Lifetime==airborneLife&&template.Lifetime==baseLife&&template.Damage==baseDamage,"Upgrades leave airborne shots and source templates untouched");
            bullet.SetLifetime(.1f);yield return new WaitForSeconds(.15f);Check(!bullet.gameObject.activeSelf,"SetLifetime resets the countdown and returns expired shots to the pool");
            bool reused=false,clean=true;for(int i=0;i<40&&!reused;i++){fire.Invoke(weapon,new object[]{target.transform});var shot=FindObjectsByType<Projectile>(FindObjectsSortMode.None).First(p=>p.gameObject.activeInHierarchy);clean&=Mathf.Abs(shot.Lifetime-baseLife*stats.ProjectileLifetimeMultiplier)<.0001f;reused=shot==bullet;bulletPool.Recycle(shot);}
            Check(reused&&clean,"The same recycled shot is recalculated from its template without lifetime stacking");
            var slots=stats.WeaponSlots;int initial=slots.SlotCount;var slotReward=original.OfType<WeaponSlotUpgradeReward>().Single();
            var prefab=typeof(WeaponSlotController).GetField("slotPrefab",Fields).GetValue(slots);typeof(WeaponSlotController).GetField("slotPrefab",Fields).SetValue(slots,null);Check(!slotReward.CanApply(stats),"Missing weapon prefab excludes slot rewards");typeof(WeaponSlotController).GetField("slotPrefab",Fields).SetValue(slots,prefab);
            Check(initial==2&&slots.MaxSlots==8&&slotReward.TryApply(stats)&&slots.SlotCount==3,"A slot reward creates one direct child and counts the initial slots");yield return null;
            foreach(var w in s.weapons)w.enabled=false;var newWeapon=s.weapons.Last();
            Check(Mathf.Abs(newWeapon.AttackInterval-weapon.AttackInterval)<.0001f&&Mathf.Abs(newWeapon.EffectiveAttackRange-weapon.EffectiveAttackRange)<.0001f,"New weapons inherit current attack-speed and range bonuses");
            foreach(var p in FindObjectsByType<Projectile>(FindObjectsSortMode.None))if(p.gameObject.activeInHierarchy)bulletPool.Recycle(p);
            fire.Invoke(newWeapon,new object[]{target.transform});var newShot=FindObjectsByType<Projectile>(FindObjectsSortMode.None).First(p=>p.gameObject.activeInHierarchy);
            Check(newShot.Damage==baseDamage+stats.DamageBonus&&Mathf.Abs(newShot.Lifetime-baseLife*stats.ProjectileLifetimeMultiplier)<.0001f&&Mathf.Abs(newShot.GetComponent<Rigidbody>().linearVelocity.magnitude-weapon.EffectiveProjectileSpeed)<.01f,"New weapons inherit damage, projectile-speed and lifetime bonuses");bulletPool.Recycle(newShot);
            while(slots.CanAddSlot)slots.TryAddSlot();yield return null;foreach(var w in s.weapons)w.enabled=false;
            Check(slots.SlotCount==8&&s.weapons.Length==8&&!slots.TryAddSlot()&&!slotReward.CanApply(stats),"Eight-slot cap rejects further additions and filters its reward");
            var positions=s.weapons.Select(w=>w.transform.localPosition).ToArray();float radius=(float)typeof(WeaponSlotController).GetField("radius",Fields).GetValue(slots);var angles=positions.Select(p=>Mathf.Repeat(Mathf.Atan2(p.x,p.z)*Mathf.Rad2Deg,360)).OrderBy(a=>a).ToArray();Check(positions.Distinct().Count()==8&&positions.All(p=>Mathf.Abs(new Vector2(p.x,p.z).magnitude-radius)<.001f)&&Enumerable.Range(0,8).All(i=>Mathf.Abs(Mathf.Repeat(angles[(i+1)%8]-angles[i],360)-45)<.01f),"Expanded weapons retain the configured radius and equal non-overlapping angular spacing");
            target.ReturnToPool();Pool(new[]{duplicate});Grant();float bonus=stats.DamageBonus;r.ChooseAsset(0);Check(stats.DamageBonus==bonus+5,"An additional same-stat asset works without editing the controller");
            var combined=ScriptableObject.CreateInstance<ExampleCombinedReward>();temporary.Add(combined);Pool(new[]{combined});Grant();bonus=stats.DamageBonus;float speed=s.MoveSpeed;r.ChooseAsset(0);Check(stats.DamageBonus==bonus+1&&Mathf.Abs(s.MoveSpeed-speed-.2f)<.0001f,"A polymorphic combined reward applies both effects through the same queue");
            var failure=ScriptableObject.CreateInstance<VerificationReward>();temporary.Add(failure);failure.Allow=true;failure.Fail=true;Pool(new[]{failure});Grant();int pending=r.PendingRewards;r.ChooseAsset(0);Check(r.PendingRewards==0&&s.State==LessonSession.Phase.Playing,"Failed application re-filters the now-empty pool without trapping pause");
            failure.Allow=true;Pool(new UpgradeReward[]{failure,health});Grant();pending=r.PendingRewards;r.ChooseAsset(r.AssetChoices.ToList().IndexOf(failure));Check(r.PendingRewards==pending&&r.AssetChoices.Count==1&&r.AssetChoices[0]==health&&Time.timeScale==0,"A failed reward preserves its budget and redraws an eligible alternative");r.ChooseAsset(0);
            Pool(new UpgradeReward[0]);float previous=Time.timeScale;Grant();Check(r.PendingRewards==0&&s.State==LessonSession.Phase.Playing&&Time.timeScale==previous,"An empty reward pool skips safely and restores time");
            var reentrant=ScriptableObject.CreateInstance<VerificationReward>();temporary.Add(reentrant);reentrant.Allow=true;reentrant.Controller=r;Pool(new[]{reentrant});Grant();int count=s.Upgrades;bonus=stats.DamageBonus;r.ChooseAsset(0);Check(s.Upgrades==count+1&&stats.DamageBonus==bonus+1,"Reentrant reward callbacks cannot consume a second reward");
            var card=ui.UpgradeButtons[0].GetComponent<UpgradeRewardCard>();var sprite=Sprite.Create(Texture2D.whiteTexture,new Rect(0,0,1,1),Vector2.one*.5f);temporary.Add(sprite);typeof(UpgradeReward).GetField("icon",Fields).SetValue(reentrant,sprite);card.Bind(reentrant);
            Check(card.IconImage.enabled&&card.IconImage.sprite==sprite&&card.EffortText.text.Contains(reentrant.Description),"Part 2 card binds the asset sprite and effect text");card.Bind(null);Check(!card.IconImage.enabled&&card.EffortText.text==""&&!card.ChoiceButton.interactable,"Binding an empty card clears sprite, text and interaction");
            stats.IncreaseAttackSpeed(99);stats.IncreaseAttackSpeed(99);Check(stats.AttackIntervalMultiplier==.01f&&weapon.AttackInterval>=.01f&&!Make(UpgradeStat.AttackSpeed,10).CanApply(stats),"Attack speed is clamped and capped speed rewards are excluded");
            Pool(new[]{health});Time.timeScale=.6f;int level=s.Level;int required=s.player.RequiredExperience;s.player.AddExperience(required+Mathf.CeilToInt(required*1.1f));s.SelectRewardCategory(true);Check(s.Level==level+2&&r.PendingRewards==2&&Time.timeScale==0,"Multiple level events remain queued with data-driven rewards");r.ChooseAsset(0);Check(r.PendingRewards==1&&Time.timeScale==0,"Choosing one asset leaves the remaining upgrade paused");
            s.player.TakeDamage(99999);count=s.Upgrades;r.ChooseAsset(0);Check(r.PendingRewards==0&&s.State==LessonSession.Phase.Defeat&&Time.timeScale==0&&s.Upgrades==count,"Game Over clears asset choices and rejects stale reward callbacks");
            Check(errors==0,"No runtime errors during November 30 checks");File.AppendAllText(report,"COMPLETE\n");s.Restart();
        }
    }
    public sealed class VerificationReward:UpgradeReward
    {
        public bool Allow,Fail;public LevelUpRewardController Controller;
        public override string Description=>"Verification reward";
        public override bool CanApply(PlayerUpgradeStats stats)=>Allow&&base.CanApply(stats);
        public override bool TryApply(PlayerUpgradeStats stats){if(Fail){Allow=false;return false;}if(Controller)Controller.ChooseAsset(0);stats.IncreaseDamage(1);return true;}
    }
}
#endif
