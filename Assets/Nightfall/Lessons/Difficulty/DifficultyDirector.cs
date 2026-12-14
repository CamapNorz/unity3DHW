using UnityEngine;

namespace Nightfall.Lessons
{
    public enum HuntDifficulty { Leisure, Hunt, BloodMoon }

    // Extra threats are opt-in. Existing scenes and Leisure retain the original rules.
    public sealed class DifficultyDirector : MonoBehaviour
    {
        public static readonly string[] Names={"悠閒 · 最簡單","狩獵","血月"};
        public static readonly string[] Descriptions={
            "原本玩法與數值，自動施法、自由成長。\n輕鬆體驗五分鐘狩獵。",
            "遠程咒術師、衝鋒者登場。\n停留原地會引來咒印；看見紅圈請離開。\n生效咒印內無法回血，離開即恢復。",
            "扇形咒彈與預判衝鋒交錯進攻。\n移動中也會出現連環咒印，請留意側向出口。\n生效咒印內無法回血，離開即恢復。"};
        static HuntDifficulty retained;
        public static HuntDifficulty Preferred=>retained;
        public static void SetPreferred(HuntDifficulty value){if(System.Enum.IsDefined(typeof(HuntDifficulty),value))retained=value;}
        public HuntDifficulty Selected { get; private set; }
        public int MarksCreated { get; private set; }
        public int BoltsCreated { get; private set; }
        LessonSession session;
        Vector3 anchor, previous, velocity;
        float stationary, nextMark;
        public Vector3 PlayerVelocity=>velocity;
        public bool Active=>Selected!=HuntDifficulty.Leisure&&session&&session.State==LessonSession.Phase.Playing;
        public bool HealingSuppressed=>Active&&EnemyThreat.SuppressesHealing(session.player.transform.position);
        void Awake(){session=GetComponent<LessonSession>();Selected=retained;}
        public bool Select(HuntDifficulty value)
        {
            if(!session||session.State!=LessonSession.Phase.Welcome||!System.Enum.IsDefined(typeof(HuntDifficulty),value))return false;
            Selected=value;retained=value;return true;
        }
        public void Begin(){anchor=previous=session.player.transform.position;stationary=0;nextMark=Time.time+8;}
        public void ConfigureSpawn(EnemyPoolMember member,int index,bool boss=false)
        {
            if(!member.TryGetComponent<TacticalEnemy>(out var enemy))return;
            enemy.Configure(Selected==HuntDifficulty.Leisure?0:boss?2:index%5==0?2:index%3==0?1:0,this,boss);
        }
        void Update()
        {
            if(!Active)return;
            Vector3 p=session.player.transform.position;
            velocity=Vector3.ClampMagnitude((p-previous)/Mathf.Max(Time.deltaTime,.001f),8);previous=p;
            if((p-anchor).sqrMagnitude>.8f*.8f){anchor=p;stationary=0;}else stationary+=Time.deltaTime;
            if(Time.time<nextMark)return;
            if(Selected==HuntDifficulty.Hunt&&stationary<4)return;
            Mark(p,1.8f);
            if(Selected==HuntDifficulty.BloodMoon){
                Vector3 heading=velocity.sqrMagnitude>.1f?velocity.normalized:Vector3.forward;
                Mark(p+heading*3.5f,1.6f);Mark(p-heading*3.5f,1.6f);
            }
            nextMark=Time.time+(Selected==HuntDifficulty.BloodMoon?6:7);stationary=0;
        }
        public void Mark(Vector3 point,float radius){if(!Active)return;MarksCreated++;EnemyThreat.Mark(this,point,radius);}
        public void Bolt(Vector3 origin,Vector3 direction){if(!Active)return;BoltsCreated++;EnemyThreat.Bolt(this,origin,direction);}
    }
}
