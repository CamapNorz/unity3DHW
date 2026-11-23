#if UNITY_EDITOR
using System;
using System.Collections;
using System.IO;
using UnityEngine;
namespace Nightfall.Lessons
{
    public sealed class Course1123Gallery:MonoBehaviour
    {
        string folder;
        IEnumerator Start()
        {
            folder="NightfallVerification/V08/UI-"+DateTime.Now.ToString("yyyyMMdd-HHmmss");Directory.CreateDirectory(folder);
            var s=LessonSession.Instance;s.VerificationRun=true;s.StartRun();s.spawner.enabled=false;s.Arsenal.AutomaticEnabled=false;foreach(var w in s.weapons)w.enabled=false;
            s.player.AddExperience(18);yield return Shot("01-Spell-rewards");
            s.SelectRewardCategory(true);yield return Shot("02-Basic-rewards");
            SurvivorInterface.Instance.UpgradeButtons[0].onClick.Invoke();yield return Shot("03-Pending-rewards");
            s.player.TakeDamage(99999);yield return Shot("04-Result-priority");
            File.WriteAllText(folder+"/README.txt","Actual Unity UI states with controlled EXP gain and player death for visual verification; not a full survival run.");s.Restart();
        }
        IEnumerator Shot(string name){yield return new WaitForSecondsRealtime(.35f);yield return new WaitForEndOfFrame();ScreenCapture.CaptureScreenshot(folder+"/"+name+".png");yield return new WaitForSecondsRealtime(.15f);}
    }
}
#endif
