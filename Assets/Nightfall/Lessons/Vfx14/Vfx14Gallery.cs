#if UNITY_EDITOR
using System;
using System.Collections;
using System.IO;
using System.Reflection;
using UnityEngine;
namespace Nightfall.Lessons
{
    public sealed class Vfx14Gallery:MonoBehaviour
    {
        public string OutputFolder="NightfallVerification/V14";
        const BindingFlags Private=BindingFlags.NonPublic|BindingFlags.Instance;
        string folder,frames;int frame;
        IEnumerator Start()
        {
            yield return null;folder=OutputFolder+"/Gallery-"+DateTime.Now.ToString("yyyyMMdd-HHmmss");frames="../artifacts/nightfall-v14-frames-"+DateTime.Now.ToString("yyyyMMdd-HHmmss");Directory.CreateDirectory(folder);Directory.CreateDirectory(frames);
            var s=LessonSession.Instance;s.VerificationRun=true;s.StartRun();s.spawner.enabled=false;s.Arsenal.AutomaticEnabled=false;foreach(var weapon in s.weapons)weapon.enabled=false;
            for(int i=0;i<9;i++){
                float a=i*Mathf.PI*2/9;var m=GameManager.Instance.GetEnemyPool().Spawn(s.player.transform.position+new Vector3(Mathf.Cos(a),0,Mathf.Sin(a))*(4+i%2));
                m.GetComponent<EnemyUnit>().SetMaxHealth(9000,true);typeof(EnemyMovement).GetField("moveSpeed",Private).SetValue(m.GetComponent<EnemyMovement>(),0f);typeof(EnemyAttackModule).GetField("contactDamage",Private).SetValue(m.GetComponent<EnemyAttackModule>(),0f);
            }
            yield return new WaitForSeconds(.3f);
            for(int i=0;i<3;i++){s.Arsenal.TryCast(i);yield return Film(1.2f,i==0?"01-BloodMoon":i==1?"02-ThunderLance":"03-Eclipse",i==2?.5f:.18f);if(i==2)yield return Film(4,"03-Eclipse",99);yield return new WaitForSeconds(.25f);}
            for(int i=0;i<4;i++){s.UpgradeRanks[7+i]=1;s.Arsenal.CastAutomatic(i);yield return Film(i==2?1.5f:.9f,new[]{"04-ChainLightning","05-Frost","06-Meteor","07-Crescent"}[i],i==2?.65f:.15f);yield return new WaitForSeconds(.5f);}
            File.WriteAllText(folder+"/README.txt","Actual Unity v14 VFX gallery: staged stationary high-health enemies and granted spell ranks. Not a natural progression run.\nFrames="+frames+"\nFramesRecorded="+frame+"\nCOMPLETE\n");s.Pause();
        }
        IEnumerator Film(float duration,string title,float shotTime)
        {
            float elapsed=0,nextFrame=0;bool shot=false;
            while(elapsed<duration){
                yield return new WaitForEndOfFrame();
                if(elapsed>=nextFrame){var texture=ScreenCapture.CaptureScreenshotAsTexture();File.WriteAllBytes(frames+"/"+(frame++).ToString("D5")+".jpg",texture.EncodeToJPG(78));Destroy(texture);nextFrame=elapsed+.05f;}
                if(!shot&&elapsed>=shotTime){shot=true;ScreenCapture.CaptureScreenshot(folder+"/"+title+".png");}
                elapsed+=Time.deltaTime;
            }
        }
    }
}
#endif
