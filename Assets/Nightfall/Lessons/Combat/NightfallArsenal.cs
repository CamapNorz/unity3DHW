using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Nightfall.Lessons
{
    [DefaultExecutionOrder(-40)]
    public sealed class NightfallArsenal:MonoBehaviour
    {
        public static readonly string[] SkillNames={"血月震爆","雷獄貫槍","日蝕領域"};
        static readonly float[] BaseCooldown={9,7,18};
        static readonly float[] AutoIntervals={2.7f,4.5f,5.2f,2.2f};
        public readonly float[] Cooldowns=new float[3];
        public readonly int[] SkillCasts=new int[3],AutoCasts=new int[4];
        public bool AutomaticEnabled=true;
        public float Power=>1+.2f*session.UpgradeRanks[11];
        public float Area=>1+.12f*session.UpgradeRanks[12];
        public float Duration=>1+.2f*session.UpgradeRanks[13];
        public float Cooldown(int id)=>BaseCooldown[id]*(1-.07f*session.UpgradeRanks[11]);
        public float DamageDealt { get; private set; }
        public int HitCount { get; private set; }
        LessonSession session;
        readonly float[] automaticTimers=new float[4];
        readonly List<EnemyUnit> targets=new List<EnemyUnit>();
        readonly HashSet<EnemyUnit> chainHits=new HashSet<EnemyUnit>();
        void Awake(){session=GetComponent<LessonSession>();}
        void Update()
        {
            if(session.State!=LessonSession.Phase.Playing||(session.LastChoiceFrame==Time.frameCount&&!session.LiveUpgrades))return;
            for(int i=0;i<3;i++)Cooldowns[i]=Mathf.Max(0,Cooldowns[i]-Time.deltaTime);
            var k=Keyboard.current;
            if(k!=null){
                if(k.digit1Key.wasPressedThisFrame||k.numpad1Key.wasPressedThisFrame)TryCast(0);
                if(k.digit2Key.wasPressedThisFrame||k.numpad2Key.wasPressedThisFrame)TryCast(1);
                if(k.digit3Key.wasPressedThisFrame||k.numpad3Key.wasPressedThisFrame)TryCast(2);
            }
            if(!AutomaticEnabled)return;
            for(int i=0;i<4;i++){
                int rank=session.UpgradeRanks[7+i];if(rank==0)continue;
                automaticTimers[i]-=Time.deltaTime;
                if(automaticTimers[i]<=0&&Nearest(Origin,14)){
                    automaticTimers[i]=AutoIntervals[i]*(1-.06f*(rank-1));CastAutomatic(i);
                }
            }
        }
        Vector3 Origin=>session.player.transform.position;
        public bool TryCast(int id)
        {
            if(id<0||id>=3||session.State!=LessonSession.Phase.Playing||Cooldowns[id]>.001f)return false;
            Cooldowns[id]=Cooldown(id);SkillCasts[id]++;
            Vector3 p=Origin;
            if(id==0){
                NightfallSpellVfx.Ring(p,6*Area,NightfallSpellVfx.Crimson,.75f);
                NightfallSpellVfx.Burst(p+Vector3.up,6*Area,NightfallSpellVfx.Crimson,32);
                DamageCircle(p,6*Area,65*Power*session.DamageMultiplier,0);
            }else if(id==1){
                var target=Nearest(p,15);Vector3 d=target?target.transform.position-p:session.player.transform.forward;d.y=0;if(d.sqrMagnitude<.01f)d=Vector3.forward;d.Normalize();
                Vector3 end=p+d*15;
                NightfallSpellVfx.Beam(p+Vector3.up,end+Vector3.up,NightfallSpellVfx.Ice,1.1f,.55f);
                NightfallSpellVfx.Lightning(p+Vector3.up,end+Vector3.up);
                Snapshot();foreach(var e in targets)if(e&&!e.IsDead&&SegmentDistance(e.transform.position,p,end)<1.3f*Area)Hit(e,95*Power*session.DamageMultiplier);
            }else{
                NightfallSpellVfx.Field(p,5*Area,5*Duration,this);
            }
            return true;
        }
        public void CastAutomatic(int id)
        {
            if(id<0||id>3||session.State!=LessonSession.Phase.Playing)return;
            int rank=session.UpgradeRanks[7+id];if(rank==0)return;
            Vector3 p=Origin;var first=Nearest(p,14);if(!first)return;AutoCasts[id]++;
            float damage=(1+.35f*(rank-1))*session.DamageMultiplier;
            if(id==0){
                chainHits.Clear();Vector3 from=p+Vector3.up;
                for(int jump=0;jump<3+rank;jump++){
                    var target=Nearest(from,jump==0?14:5*Area,chainHits);if(!target)break;
                    chainHits.Add(target);Vector3 to=target.transform.position+Vector3.up;
                    NightfallSpellVfx.Lightning(from,to);Hit(target,19*damage);from=to;
                }
            }else if(id==1){
                NightfallSpellVfx.Ring(p,4*Area,NightfallSpellVfx.Ice,.8f);
                NightfallSpellVfx.Burst(p+Vector3.up*.4f,4*Area,NightfallSpellVfx.Ice,24);
                DamageCircle(p,4*Area,16*damage,2*Duration);
            }else if(id==2){
                NightfallSpellVfx.Meteor(first.transform.position,2.5f*Area,42*damage,this);
            }else{
                Vector3 direction=first.transform.position-p;direction.y=0;direction.Normalize();
                NightfallSpellVfx.Slash(p,direction,5*Area);
                Snapshot();foreach(var e in targets){if(!e||e.IsDead)continue;Vector3 d=e.transform.position-p;d.y=0;if(d.magnitude<=5*Area&&Vector3.Dot(d.normalized,direction)>.15f)Hit(e,28*damage);}
            }
        }
        public void DamageCircle(Vector3 center,float radius,float damage,float slowSeconds)
        {
            if(session.State!=LessonSession.Phase.Playing)return;
            Snapshot();foreach(var e in targets){
                if(!e||e.IsDead||(e.transform.position-center).sqrMagnitude>radius*radius)continue;
                if(slowSeconds>0)e.GetComponent<EnemyMovement>().ApplySlow(.45f,slowSeconds);
                Hit(e,damage);
            }
        }
        public void FieldTick(Vector3 center,float radius)=>DamageCircle(center,radius,11*Power*session.DamageMultiplier,.7f);
        void Snapshot(){targets.Clear();foreach(var e in GameManager.Instance.Enemies)if(e&&!e.IsDead)targets.Add(e);}
        EnemyUnit Nearest(Vector3 p,float range,HashSet<EnemyUnit> ignore=null)
        {
            EnemyUnit found=null;float best=range*range;
            foreach(var e in GameManager.Instance.Enemies){if(!e||e.IsDead||(ignore!=null&&ignore.Contains(e)))continue;float d=(e.transform.position-p).sqrMagnitude;if(d<best){best=d;found=e;}}
            return found;
        }
        void Hit(EnemyUnit enemy,float damage){HitCount++;float actual=enemy.TakeDamage(damage);DamageDealt+=actual;if(actual>0&&session.player.Abilities)session.player.Abilities.Context.PublishDamageDealt(enemy,actual,enemy.IsDead);}
        static float SegmentDistance(Vector3 p,Vector3 a,Vector3 b){p.y=a.y=b.y=0;Vector3 ab=b-a;return Vector3.Distance(p,a+ab*Mathf.Clamp01(Vector3.Dot(p-a,ab)/ab.sqrMagnitude));}
    }
}
