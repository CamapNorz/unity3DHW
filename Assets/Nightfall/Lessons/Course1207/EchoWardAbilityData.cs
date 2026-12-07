using UnityEngine;
namespace Nightfall.Lessons
{
    [CreateAssetMenu(menuName="Survivor/Abilities/Echo ward")]
    public sealed class EchoWardAbilityData:SpecialAbilityData
    {
        [SerializeField,Range(.05f,.8f)] float reduction=.35f;
        [SerializeField,Min(1)] float cooldown=6;
        public override string Description=>$"每 {cooldown:0.#} 秒抵減一次來襲傷害 {reduction*100:0}%；實際擊殺使冷卻縮短 0.25 秒";
        public override int Glyph=>6;
        public override bool IsValid=>reduction>0&&reduction<1&&cooldown>=1;
        public override AbilityRuntime CreateRuntime()=>new Runtime(reduction,cooldown);
        sealed class Runtime:AbilityRuntime
        {
            readonly float reduction,cooldown;float remaining;AbilityContext context;
            public Runtime(float reduction,float cooldown){this.reduction=reduction;this.cooldown=cooldown;}
            public override void Activate(AbilityContext c){context=c;c.Tick+=Tick;c.IncomingDamage+=Damage;c.DamageDealt+=Dealt;}
            void Tick(float delta)=>remaining=Mathf.Max(0,remaining-delta);
            float Damage(float damage){if(damage<=0||remaining>0)return damage;remaining=cooldown;NightfallSpellVfx.Ring(context.Player.transform.position,1.4f,NightfallSpellVfx.Violet,.3f);return damage*(1-reduction);}
            void Dealt(EnemyUnit enemy,float actual,bool killed){if(killed&&actual>0)remaining=Mathf.Max(0,remaining-.25f);}
            public override void Deactivate(){if(context==null)return;context.Tick-=Tick;context.IncomingDamage-=Damage;context.DamageDealt-=Dealt;context=null;}
        }
    }
}
