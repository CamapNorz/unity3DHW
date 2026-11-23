#if UNITY_EDITOR
using System;
using System.Collections;
using System.IO;
using UnityEngine;
namespace Nightfall.Lessons
{
    public sealed class ArsenalGallery:MonoBehaviour
    {
        string folder;
        IEnumerator Start()
        {
            folder="NightfallVerification/V06/Spells-"+DateTime.Now.ToString("yyyyMMdd-HHmmss");Directory.CreateDirectory(folder);
            var s=LessonSession.Instance;var a=s.Arsenal;s.VerificationRun=true;a.AutomaticEnabled=false;
            yield return Shot("01-Welcome");s.StartRun();s.spawner.enabled=false;foreach(var w in s.weapons)w.enabled=false;
            for(int i=0;i<12;i++){
                var p=s.player.transform.position+Quaternion.Euler(0,i*30,0)*Vector3.forward*(3+i%3);
                var m=GameManager.Instance.GetEnemyPool().Spawn(p);m.GetComponent<EnemyUnit>().SetMaxHealth(2000,true);
                typeof(EnemyMovement).GetField("moveSpeed",System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic).SetValue(m.GetComponent<EnemyMovement>(),0f);
                typeof(EnemyAttackModule).GetField("contactDamage",System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic).SetValue(m.GetComponent<EnemyAttackModule>(),0f);
            }
            for(int i=0;i<3;i++){a.TryCast(i);yield return new WaitForSeconds(.13f);yield return Shot("0"+(i+2)+"-Skill-"+(i+1));}
            for(int i=0;i<4;i++){s.UpgradeRanks[7+i]=1;a.CastAutomatic(i);yield return new WaitForSeconds(i==2?.78f:.14f);yield return Shot("0"+(i+5)+"-Auto-"+(i+1));}
            s.player.AddExperience(s.player.RequiredExperience);s.ApplyLevelRewards();s.Choices[0]=7;s.Choices[1]=8;s.Choices[2]=9;SurvivorInterface.Instance.RefreshChoices();yield return new WaitForSecondsRealtime(.3f);yield return Shot("09-Upgrades");
            File.WriteAllText(folder+"/README.txt","Actual Unity spell screenshots with staged stationary high-health enemies and selected demo ranks. These are effect previews, not a normal progression run.");s.Restart();
        }
        IEnumerator Shot(string name){yield return new WaitForEndOfFrame();ScreenCapture.CaptureScreenshot(folder+"/"+name+".png");yield return new WaitForSecondsRealtime(.1f);}
    }
}
#endif
