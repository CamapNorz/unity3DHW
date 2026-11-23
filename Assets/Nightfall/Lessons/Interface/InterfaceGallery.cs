#if UNITY_EDITOR
using System;
using System.Collections;
using System.IO;
using UnityEngine;
namespace Nightfall.Lessons
{
    public class InterfaceGallery:MonoBehaviour
    {
        string folder;
        IEnumerator Start()
        {
            folder="NightfallVerification/V05/UI-"+DateTime.Now.ToString("yyyyMMdd-HHmmss");Directory.CreateDirectory(folder);
            var s=LessonSession.Instance;s.VerificationRun=true;
            yield return Shot("01-Welcome");s.StartRun();yield return new WaitForSecondsRealtime(3);
            yield return Shot("02-Battle");s.spawner.enabled=false;
            for(int i=0;i<5;i++){var e=GameManager.Instance.GetEnemyPool().Spawn(s.player.transform.position+Vector3.right*6);e.GetComponent<EnemyUnit>().TakeDamage(99999);}
            s.ApplyLevelRewards();yield return Shot("03-Upgrade");
            while(s.State==LessonSession.Phase.Upgrade)s.Choose(0);s.Pause();yield return Shot("04-Pause");
            s.Finish(false);yield return Shot("05-Defeat");s.Finish(true);yield return Shot("06-Victory");
            File.WriteAllText(folder+"/README.txt","Screenshots from the actual Unity Game view. Gallery exercises real UI states, including controlled victory/defeat display for visual QA. Not a full five-minute survival run.\n"+Screen.width+"x"+Screen.height);
            s.Restart();
        }
        IEnumerator Shot(string name){yield return new WaitForSecondsRealtime(.35f);yield return new WaitForEndOfFrame();ScreenCapture.CaptureScreenshot(folder+"/"+name+".png");yield return new WaitForSecondsRealtime(.2f);}
    }
}
#endif
