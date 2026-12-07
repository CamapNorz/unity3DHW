using System;
using System.Collections.Generic;
using UnityEngine;
namespace Nightfall.Lessons
{
    [DisallowMultipleComponent,RequireComponent(typeof(PlayerUnit))]
    public sealed class PlayerAbilities:MonoBehaviour
    {
        readonly Dictionary<Type,AbilityRuntime> runtimes=new Dictionary<Type,AbilityRuntime>();
        readonly List<SpecialAbilityData> acquired=new List<SpecialAbilityData>();
        public AbilityContext Context { get; private set; }
        public IReadOnlyList<SpecialAbilityData> Acquired=>acquired;
        public int ActiveCount=>runtimes.Count;
        void Awake(){Context=new AbilityContext(GetComponent<PlayerUnit>());Context.Player.Died+=Died;}
        public bool CanAcquire(SpecialAbilityData data)=>isActiveAndEnabled&&Context!=null&&!Context.Player.IsDead&&data&&data.IsValid&&!runtimes.ContainsKey(data.GetType());
        public bool TryAcquire(SpecialAbilityData data)
        {
            if(!CanAcquire(data))return false;var runtime=data.CreateRuntime();if(runtime==null)return false;
            runtime.Activate(Context);runtimes.Add(data.GetType(),runtime);acquired.Add(data);return true;
        }
        public float ModifyDamage(float damage)=>Context.ModifyIncomingDamage(damage);
        void Update(){var s=LessonSession.Instance;if(!Context.Player.IsDead&&Time.deltaTime>0&&(!s||s.State==LessonSession.Phase.Playing))Context.PublishTick(Time.deltaTime);}
        void Clear(){foreach(var r in runtimes.Values)r.Deactivate();runtimes.Clear();acquired.Clear();}
        void Died(PlayerUnit player)=>Clear();
        void OnDisable()=>Clear();
        void OnDestroy(){if(Context!=null&&Context.Player)Context.Player.Died-=Died;}
    }
}
