#if UNITY_EDITOR
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using UnityEngine;
namespace Nightfall.Lessons
{
    public sealed class Course1207Verification:MonoBehaviour
    {
        public string OutputFolder="NightfallVerification/V12";
        const BindingFlags Fields=BindingFlags.Instance|BindingFlags.NonPublic;
        string report;int errors;LessonSession s;LevelUpRewardController rewards;PlayerAbilities abilities;
        readonly List<UnityEngine.Object> temporary=new List<UnityEngine.Object>();
        void Check(bool ok,string message)=>File.AppendAllText(report,(ok?"PASS ":"FAIL ")+message+"\n");
        void Log(string message,string trace,LogType type){if(type==LogType.Error||type==LogType.Exception){errors++;File.AppendAllText(report,"ERROR "+message+"\n"+trace+"\n");}}
        void OnDestroy(){Application.logMessageReceived-=Log;foreach(var item in temporary)if(item)Destroy(item);}
        void Pool(IEnumerable<UpgradeReward> values)=>typeof(LevelUpRewardController).GetField("rewards",Fields).SetValue(rewards,values.ToList());
        void Weight(UpgradeReward value,int weight)=>typeof(UpgradeReward).GetField("weight",Fields).SetValue(value,weight);
        void Grant(){s.player.AddExperience(s.player.RequiredExperience-s.player.CurrentExperience);s.SelectRewardCategory(true);}
        void Spell(){s.SelectRewardCategory(false);s.Choices[0]=0;s.Choose(0);}
        IEnumerator Start()
        {
            yield return null;report=OutputFolder+"/Course1207-"+DateTime.Now.ToString("yyyyMMdd-HHmmss")+".txt";
            File.WriteAllText(report,"December 7 abilities, weighted rewards, movement strategy and DOTween runtime checks\n");Application.logMessageReceived+=Log;
            s=LessonSession.Instance;rewards=s.Rewards;abilities=s.player.GetComponent<PlayerAbilities>();s.VerificationRun=true;
            var original=((List<UpgradeReward>)typeof(LevelUpRewardController).GetField("rewards",Fields).GetValue(rewards)).ToArray();
            Check(original.Length==11&&original.OfType<SpecialAbilityReward>().Count()==2,"Eleven shared rewards retain nine ordinary items and add two special abilities");
            Check(original.Where(r=>!(r is SpecialAbilityReward)).All(r=>r.Weight==10)&&original.OfType<SpecialAbilityReward>().All(r=>r.Weight==1),"Copied v12 ordinary weights are 10 and special weights are 1");
            Check(abilities&&rewards.Stats.Abilities==abilities&&s.player.Abilities==abilities,"PlayerUnit, stats and manager share the same ability component");
            Check(typeof(UpgradeReward).IsAssignableFrom(typeof(SpecialAbilityData)),"Standalone ability-data revision directly inherits the reward base");
            Check(UnityEditor.AssetDatabase.LoadAssetAtPath<UpgradeReward>("Assets/Nightfall/Lessons/Generated/Rewards_v09/Damage.asset").Weight==1,"Untouched v09 assets retain default equal weight without rewriting their files");
            Check(abilities.ActiveCount==0,"A fresh run begins without acquired special abilities");
            s.StartRun();s.spawner.enabled=false;s.Arsenal.AutomaticEnabled=false;foreach(var w in s.weapons)w.enabled=false;
            float hp=s.player.CurrentHealth;Check(s.player.TakeDamage(10)==10&&s.player.CurrentHealth==hp-10,"Damage is unchanged when no special ability is acquired");s.player.RestoreFullHealth();
            var clones=original.OfType<StatUpgradeReward>().Where(r=>r.Stat!=UpgradeStat.Heal).Take(3).Select(r=>Instantiate(r)).ToArray();foreach(var c in clones)temporary.Add(c);
            Weight(clones[0],6);Weight(clones[1],3);Weight(clones[2],1);
            var randomState=UnityEngine.Random.state;UnityEngine.Random.InitState(1207);int[] counts=new int[3];
            for(int i=0;i<6000;i++)counts[RewardWeightedPicker.PickIndex(clones)]++;
            UnityEngine.Random.state=randomState;
            File.AppendAllText(report,"OBSERVATION 6000 seeded first draws, weights 6:3:1 = "+string.Join(",",counts)+"\n");
            Check(counts[0]>3360&&counts[0]<3840&&counts[1]>1560&&counts[1]<2040&&counts[2]>360&&counts[2]<840,"Seeded first-draw distribution follows 6:3:1 within declared broad bounds");
            Weight(clones[1],0);Weight(clones[2],0);Check(Enumerable.Range(0,200).All(_=>RewardWeightedPicker.PickIndex(clones)==0),"Zero-weight rewards never appear in a weighted pick");
            Weight(clones[0],0);Check(RewardWeightedPicker.PickIndex(clones)==-1,"An all-zero picker returns no index");
            Weight(clones[0],int.MaxValue);Weight(clones[1],int.MaxValue);Check(RewardWeightedPicker.PickIndex(clones)>=0,"Summed large weights do not overflow a signed integer");
            foreach(var c in clones)Weight(c,1);Pool(new UpgradeReward[]{clones[0],clones[1],clones[2],clones[0],null});Grant();yield return null;
            Check(rewards.AssetChoices.Count==3&&rewards.AssetChoices.Distinct().Count()==3,"The real draw filters nulls and duplicates, then samples without replacement");Spell();
            Weight(clones[1],0);Weight(clones[2],0);Pool(clones);Grant();yield return null;
            Check(rewards.AssetChoices.Count==1&&SurvivorInterface.Instance.UpgradeButtons.Count(b=>b.gameObject.activeSelf)==1,"A singleton positive pool renders exactly one real choice card");Spell();
            Weight(clones[0],0);Time.timeScale=.4f;Grant();yield return null;
            Check(rewards.PendingRewards==0&&s.State==LessonSession.Phase.Playing&&Mathf.Approximately(Time.timeScale,.4f),"An all-zero pool skips its remaining budget and restores the captured time scale");Time.timeScale=1;
            var orbitReward=original.OfType<SpecialAbilityReward>().Single(r=>r.Title.Contains("環繞"));var wardReward=original.OfType<SpecialAbilityReward>().Single(r=>r!=orbitReward);
            var orbit=(SpecialAbilityData)typeof(SpecialAbilityReward).GetField("ability",Fields).GetValue(orbitReward);var ward=(SpecialAbilityData)typeof(SpecialAbilityReward).GetField("ability",Fields).GetValue(wardReward);
            Check(orbit.IsValid&&ward.IsValid&&orbitReward.CanApply(rewards.Stats),"Generated ability data and wrapper reward references are valid");
            Pool(new[]{orbitReward});Grant();yield return null;
            var ui=SurvivorInterface.Instance;var card=ui.UpgradeButtons[0].GetComponent<UpgradeRewardCard>();
            Check(card.IsConfigured&&card.EffortText.text.Contains(orbitReward.Title)&&card.GetComponentInChildren<SurvivorIcon>().symbol==orbit.Glyph,"The actual native reward card binds the ability title and description");
            var tween=ui.UpgradeButtons[0].GetComponent<RewardCardTween>();Check(tween&&Time.timeScale==0,"DOTween card animation is attached to the paused reward UI");
            yield return new WaitForSecondsRealtime(.3f);Check(!tween.Animating&&(tween.transform.localScale-Vector3.one).sqrMagnitude<.0001f,"DOTween finishes at normal scale while gameplay time is paused");
            yield return new WaitForEndOfFrame();ScreenCapture.CaptureScreenshot(OutputFolder+"/Ability-card-"+DateTime.Now.ToString("yyyyMMdd-HHmmss")+".png");yield return new WaitForSecondsRealtime(.2f);
            int upgrades=s.Upgrades;ui.UpgradeButtons[0].onClick.Invoke();Check(abilities.ActiveCount==1&&s.Upgrades==upgrades+1&&rewards.PendingRewards==0,"Choosing an ability uses the existing queue and consumes one reward");
            Check(!orbitReward.CanApply(rewards.Stats)&&!orbit.CanApply(rewards.Stats),"Acquisition excludes both wrapper and direct-data duplicates");
            var copy=Instantiate(orbit);temporary.Add(copy);Check(!abilities.CanAcquire(copy),"Another data asset of the same ability type cannot bypass duplicate prevention");
            Pool(new UpgradeReward[]{orbitReward,original[0],original[2],original[3]});Grant();Check(rewards.AssetChoices.Count==3&&rewards.AssetChoices.All(r=>r!=orbitReward),"Acquired special abilities are removed before drawing ordinary rewards");Spell();
            Func<float,float> subtract=d=>d-2,half=d=>d*.5f;abilities.Context.IncomingDamage+=subtract;abilities.Context.IncomingDamage+=half;
            Check(s.player.TakeDamage(10)==4,"Incoming-damage modifiers run sequentially in subscription order");abilities.Context.IncomingDamage-=subtract;abilities.Context.IncomingDamage-=half;
            Func<float,float> negative=d=>-5;abilities.Context.IncomingDamage+=negative;Check(s.player.TakeDamage(10)==0,"Final incoming damage is clamped at zero");abilities.Context.IncomingDamage-=negative;s.player.RestoreFullHealth();
            int spawnEvents=0,damageEvents=0;float actualEvent=0;bool killEvent=false;
            Action<Projectile,float> spawned=(p,m)=>spawnEvents++;Action<EnemyUnit,float,bool> dealt=(e,d,k)=>{damageEvents++;actualEvent=d;killEvent=k;};abilities.Context.ProjectileSpawned+=spawned;abilities.Context.DamageDealt+=dealt;
            var enemy=GameManager.Instance.GetEnemyPool().Spawn(s.player.transform.position+Vector3.right*5);var unit=enemy.GetComponent<EnemyUnit>();unit.SetMaxHealth(10000,true);enemy.GetComponent<EnemyMovement>().SetMoveSpeed(0);enemy.GetComponent<Rigidbody>().constraints=RigidbodyConstraints.FreezeAll;
            var weapon=s.weapons[0];var fire=typeof(WeaponSlot).GetMethod("Fire",Fields);var template=(Projectile)typeof(WeaponSlot).GetField("projectileTemplate",Fields).GetValue(weapon);var pool=GameManager.Instance.GetProjectilePool();
            for(int i=0;i<4;i++)fire.Invoke(weapon,new object[]{enemy.transform});
            var shots=FindObjectsByType<Projectile>().Where(p=>p.gameObject.activeInHierarchy).ToArray();
            Check(spawnEvents==4&&shots.Length==4&&shots.All(p=>p.OwnerContext==abilities.Context),"Every real weapon shot publishes exactly one player-owned spawn event");
            Check(shots.Count(p=>p.Movement is OrbitProjectileMovement)==1&&shots.Count(p=>p.Movement is LinearProjectileMovement)==3,"The ability replaces exactly every fourth shot strategy, preserving the other shots");
            Check(shots.All(p=>p.Damage==template.Damage+rewards.Stats.DamageBonus),"Movement replacement leaves the existing damage formula intact");
            var orbitShot=shots.Single(p=>p.Movement is OrbitProjectileMovement);yield return new WaitForFixedUpdate();yield return new WaitForFixedUpdate();
            Check(orbitShot.transform.position.y>s.player.transform.position.y+.5f,"The orbit strategy advances the actual Rigidbody above the ground");
            foreach(var shot in shots)pool.Recycle(shot);Check(orbitShot.Movement==null&&orbitShot.OwnerContext==null,"Pool return clears movement strategy and owner context");
            bool reused=false;for(int i=0;i<80&&!reused;i++){var p=pool.Spawn(template,s.player.transform.position+Vector3.up*15,Quaternion.identity);p.SetMovement(new LinearProjectileMovement(Vector3.right*5));reused=p==orbitShot;if(reused)Check(p.Movement is LinearProjectileMovement&&p.OwnerContext==null,"The same recycled orbit shot can become a clean owner-free linear shot");pool.Recycle(p);}Check(reused,"The reuse check exercised the same pooled instance");
            var probe=pool.Spawn(template,s.player.transform.position+Vector3.up*15,Quaternion.identity);probe.BindOwner(abilities.Context);probe.SetDamage(7);probe.DamageMultiplier=1;damageEvents=0;float before=unit.CurrentHealth;
            typeof(Projectile).GetMethod("TryHit",Fields).Invoke(probe,new object[]{enemy.GetComponentInChildren<Collider>()});
            Check(damageEvents==1&&actualEvent==7&&unit.CurrentHealth==before-7&&!killEvent,"Player projectile hit reports actual damage once and an accurate kill flag");
            unit.TakeDamage(2);Check(damageEvents==1,"Unattributed enemy damage does not masquerade as player projectile damage");
            unit.SetMaxHealth(3,true);probe=pool.Spawn(template,s.player.transform.position+Vector3.up*15,Quaternion.identity);probe.BindOwner(abilities.Context);probe.SetDamage(1000);probe.DamageMultiplier=1;
            typeof(Projectile).GetMethod("TryHit",Fields).Invoke(probe,new object[]{enemy.GetComponentInChildren<Collider>()});Check(actualEvent==3&&killEvent,"Overkill reports only actual remaining health and the real kill");
            var spellEnemy=GameManager.Instance.GetEnemyPool().Spawn(s.player.transform.position+Vector3.right*3);spellEnemy.GetComponent<EnemyUnit>().SetMaxHealth(5,true);spellEnemy.GetComponent<EnemyMovement>().SetMoveSpeed(0);damageEvents=0;s.Arsenal.TryCast(0);Check(damageEvents==1&&actualEvent==5&&killEvent,"Existing active spells also publish player-owned actual damage and kills");
            Check(ward.TryApply(rewards.Stats)&&abilities.ActiveCount==2,"The supplied direct-data reward base also acquires a distinct ability");
            Check(Mathf.Abs(s.player.TakeDamage(10)-6.5f)<.001f&&s.player.TakeDamage(10)==10,"Ward modifies one real hit, then respects its cooldown");
            abilities.Context.PublishTick(6);Check(Mathf.Abs(s.player.TakeDamage(10)-6.5f)<.001f,"The generic Tick hook recharges the ward runtime");
            abilities.Context.PublishTick(5.8f);abilities.Context.PublishDamageDealt(unit,1,true);Check(Mathf.Abs(s.player.TakeDamage(10)-6.5f)<.001f,"The actual-damage kill hook shortens the ward runtime cooldown");
            abilities.enabled=false;Check(abilities.ActiveCount==0&&s.player.TakeDamage(10)==10,"Disabling the ability component clears runtimes and their modifiers");abilities.enabled=true;
            Check(abilities.CanAcquire(orbit)&&abilities.CanAcquire(ward),"Disabled runtimes leave no stale acquisition records");
            int ticks=0;Action<float> tick=dt=>ticks++;abilities.Context.Tick+=tick;s.Pause();yield return new WaitForSecondsRealtime(.2f);Check(ticks==0,"Ability ticks freeze during an explicit battle pause");s.Resume();yield return new WaitForSeconds(.1f);Check(ticks>0,"Ability ticks resume with real battle frames");abilities.Context.Tick-=tick;
            abilities.Context.ProjectileSpawned-=spawned;abilities.Context.DamageDealt-=dealt;Pool(original);
            Check(errors==0,"No runtime errors during December 7 feature checks");File.AppendAllText(report,"COMPLETE\n");
        }
    }
}
#endif
