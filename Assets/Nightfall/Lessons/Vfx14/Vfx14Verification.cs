#if UNITY_EDITOR
using System;
using System.Collections;
using System.IO;
using System.Linq;
using UnityEngine;
namespace Nightfall.Lessons
{
    public sealed class Vfx14Verification:MonoBehaviour
    {
        public string OutputFolder="NightfallVerification/V14";string report;int errors;
        void Check(bool ok,string message)=>File.AppendAllText(report,(ok?"PASS ":"FAIL ")+message+"\n");
        void Log(string message,string trace,LogType type){if(type==LogType.Error||type==LogType.Exception){errors++;File.AppendAllText(report,"ERROR "+message+"\n"+trace+"\n");}}
        void OnDestroy(){Application.logMessageReceived-=Log;}
        IEnumerator Start()
        {
            yield return null;report=OutputFolder+"/Vfx14-"+DateTime.Now.ToString("yyyyMMdd-HHmmss")+".txt";File.WriteAllText(report,"v14 layered visual and lifecycle verification\n");Application.logMessageReceived+=Log;
            var s=LessonSession.Instance;s.VerificationRun=true;s.Director.Select(HuntDifficulty.Leisure);s.StartRun();s.spawner.enabled=false;s.Arsenal.AutomaticEnabled=false;foreach(var w in s.weapons)w.enabled=false;
            var director=NightfallVfxDirector.Instance;var art=director.profile;
            Check(NightfallVfxDirector.Ready&&art.blood&&art.sigil&&art.crescent&&art.lance&&art.energy&&art.smoke,"Scene owns all generated textures and shared materials");
            Check(art.blood.shader.isSupported&&art.sigil.shader.isSupported,"Custom energy shader is supported by the current graphics API");
            Check(art.quad&&art.crystal&&art.rock&&art.halo,"Reusable quad, crystal, meteor and halo meshes are serialized");
            var random=UnityEngine.Random.state;NightfallSpellVfx.Ring(s.player.transform.position,6,NightfallSpellVfx.Crimson,.75f);Check(UnityEngine.Random.state.Equals(random),"Cosmetic creation does not consume gameplay random state");
            yield return null;var wave=director.GetComponentsInChildren<NightfallLayeredEffect>().First(e=>e.Kind==NightfallLayeredEffect.Style.Wave);
            Check(wave.GetComponentsInChildren<MeshRenderer>().Length>=4&&wave.GetComponentInChildren<ParticleSystem>(),"Blood wave uses multiple image/mesh layers and real particles");
            float age=wave.Age;s.Pause();yield return new WaitForSecondsRealtime(.2f);Check(wave.Age==age,"Pause freezes visual animation age");s.Resume();
            yield return new WaitForSeconds(1);int allocated=director.CreatedCount;
            for(int i=0;i<10;i++){var fx=director.Play(NightfallLayeredEffect.Style.Wave,s.player.transform.position,2,Color.red,.1f);fx.Release();}
            Check(director.CreatedCount==allocated,"Repeated same-style casts reuse a visual actor");
            for(int i=0;i<120;i++)NightfallSpellVfx.Ring(s.player.transform.position,2,NightfallSpellVfx.Ice,.15f);
            Check(director.CreatedCount<=art.maximumEffects&&director.ActiveCount<=art.maximumEffects,"Burst stress respects the configured cosmetic actor cap");
            var pool=GameManager.Instance.GetEnemyPool();var member=pool.Spawn(s.player.transform.position+Vector3.forward*3);var unit=member.GetComponent<EnemyUnit>();unit.SetMaxHealth(1000,true);
            var movement=member.GetComponent<EnemyMovement>();typeof(EnemyMovement).GetField("moveSpeed",System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance).SetValue(movement,0f);
            NightfallSpellVfx.Field(s.player.transform.position,5,1.3f,s.Arsenal);float hp=unit.CurrentHealth;yield return new WaitForSeconds(.15f);Check(unit.CurrentHealth<hp,"Persistent enhanced field retains actual damage ticks under visual stress");
            for(int i=0;i<100;i++)NightfallSpellVfx.Ring(s.player.transform.position,2,NightfallSpellVfx.Crimson,.15f);
            float current=unit.CurrentHealth;yield return new WaitForSeconds(.65f);Check(unit.CurrentHealth<current,"Replacing cosmetic actors never cancels field damage controller");
            yield return new WaitForSeconds(.8f);hp=unit.CurrentHealth;NightfallSpellVfx.Meteor(member.transform.position,2,42,s.Arsenal);yield return new WaitForSeconds(.2f);Check(unit.CurrentHealth==hp,"New meteor visuals do not advance delayed damage");
            yield return new WaitForSeconds(.65f);Check(unit.CurrentHealth==hp-42,"Enhanced meteor retains original 0.75 second impact damage");
            var template=s.weapons[0].GetComponentsInChildren<Projectile>(true).First();var projectile=GameManager.Instance.GetProjectilePool().Spawn(template,s.player.transform.position+Vector3.up*3,Quaternion.identity);
            yield return null;var visual=projectile.GetComponent<ArcaneProjectileVisual>();Check(visual&&visual.Trail,"Scene projectile has a crystal head and ribbon trail");
            GameManager.Instance.GetProjectilePool().Recycle(projectile);yield return null;Check(visual.Trail.positionCount==0&&!visual.Trail.emitting,"Pool return clears ribbon positions and emission");
            member.ReturnToPool();yield return new WaitForSeconds(1.2f);Check(director.ActiveCount==0&&NightfallSpellVfx.ActiveCount==0,"All transient effects and gameplay controllers finish cleanly");
            var profile=UnityEngine.Object.FindAnyObjectByType<UnityEngine.Rendering.Volume>().sharedProfile;Check(profile.TryGet<UnityEngine.Rendering.Universal.Bloom>(out var bloom)&&bloom.intensity.value<=.6f,"Bloom has a controlled intensity budget");
            Check(errors==0,"No runtime errors or exceptions");File.AppendAllText(report,"COMPLETE\n");s.Pause();
        }
    }
}
#endif
