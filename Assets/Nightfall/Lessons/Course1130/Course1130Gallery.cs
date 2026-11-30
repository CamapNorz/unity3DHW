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
    public sealed class Course1130Gallery:MonoBehaviour
    {
        string folder;
        IEnumerator Start()
        {
            folder="NightfallVerification/V09/UI-"+DateTime.Now.ToString("yyyyMMdd-HHmmss");Directory.CreateDirectory(folder);
            var s=LessonSession.Instance;var r=s.Rewards;s.VerificationRun=true;s.StartRun();s.spawner.enabled=false;s.Arsenal.AutomaticEnabled=false;foreach(var w in s.weapons)w.enabled=false;
            var field=typeof(LevelUpRewardController).GetField("rewards",BindingFlags.Instance|BindingFlags.NonPublic);var original=((List<UpgradeReward>)field.GetValue(r)).ToArray();
            s.player.AddExperience(18);s.SelectRewardCategory(true);yield return Shot("01-Asset-rewards");
            field.SetValue(r,new List<UpgradeReward>{original.OfType<WeaponSlotUpgradeReward>().Single()});r.DrawChoices();s.NotifyRewardChoicesChanged();yield return Shot("02-Single-choice");
            while(r.PendingRewards>0)r.ChooseAsset(0);
            while(r.Stats.WeaponSlots.CanAddSlot){s.player.AddExperience(s.player.RequiredExperience-s.player.CurrentExperience);s.SelectRewardCategory(true);r.ChooseAsset(0);}
            foreach(var w in s.weapons)w.enabled=false;yield return Shot("03-Eight-weapons");
            field.SetValue(r,original.OfType<StatUpgradeReward>().Where(a=>a.Stat==UpgradeStat.MaxHealth||a.Stat==UpgradeStat.Damage).Cast<UpgradeReward>().ToList());
            s.player.AddExperience(s.player.RequiredExperience-s.player.CurrentExperience);s.SelectRewardCategory(true);yield return Shot("04-Two-choices");
            s.player.TakeDamage(99999);yield return Shot("05-Result-priority");
            File.WriteAllText(folder+"/README.txt","Actual Unity UI captures with controlled EXP, temporary reward pools and death for visual verification. Not a natural progression or full survival run.");s.Restart();
        }
        IEnumerator Shot(string name){yield return new WaitForSecondsRealtime(.35f);yield return new WaitForEndOfFrame();ScreenCapture.CaptureScreenshot(folder+"/"+name+".png");yield return new WaitForSecondsRealtime(.15f);}
    }
}
#endif
