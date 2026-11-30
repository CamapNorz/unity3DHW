using UnityEngine;

namespace Nightfall.Lessons
{
    public sealed class TacticalEnemy : MonoBehaviour
    {
        public int Role { get; private set; } // 0 pursuit, 1 charger, 2 caster
        public bool WindingUp=>phase==1;
        DifficultyDirector director;
        LineRenderer warning;
        LineRenderer roleMarker;
        Vector3 locked;
        float nextAttack,phaseTime;
        int phase;
        bool boss;
        void OnEnable(){Role=0;phase=0;director=null;nextAttack=Time.time+2;}
        void OnDisable(){if(warning)Destroy(warning.gameObject);if(roleMarker)Destroy(roleMarker.gameObject);warning=null;roleMarker=null;phase=0;Role=0;director=null;}
        public void Configure(int role,DifficultyDirector source,bool isBoss=false){
            if(warning)Destroy(warning.gameObject);warning=null;
            if(roleMarker)Destroy(roleMarker.gameObject);roleMarker=null;
            Role=role;director=source;boss=isBoss;phase=0;nextAttack=Time.time+2+Mathf.Abs(GetHashCode()%13)*.11f;
            if(role>0){var root=new GameObject(role==1?"Charger role ring":"Caster role ring");roleMarker=EnemyThreat.Draw(root,role==1?new Color(1,.5f,.15f):new Color(.85f,.35f,1),25);}
        }
        void Update()
        {
            if(Role==0||!director||!director.Active)return;
            if(roleMarker)for(int i=0;i<=24;i++){float a=i*Mathf.PI/12;roleMarker.SetPosition(i,transform.position+new Vector3(Mathf.Cos(a)*.65f,.18f,Mathf.Sin(a)*.65f));}
            var player=LessonSession.Instance.player;
            Vector3 delta=player.transform.position-transform.position;delta.y=0;
            if(phase==0&&Time.time>=nextAttack&&delta.magnitude<(Role==1?13:19)&&(!ObstacleNavigation.Instance||ObstacleNavigation.Instance.Clear(transform.position,player.transform.position))){
                Vector3 target=player.transform.position;
                if(director.Selected==HuntDifficulty.BloodMoon)target+=director.PlayerVelocity*.45f;
                locked=target-transform.position;locked.y=0;locked.Normalize();phase=1;phaseTime=Time.time;
                var root=new GameObject(Role==1?"Orange charge warning":"Violet cast warning");warning=EnemyThreat.Draw(root,Role==1?new Color(1,.5f,.15f):new Color(.85f,.35f,1),2);
            }
            if(phase==1){
                warning.SetPosition(0,transform.position+Vector3.up*.18f);warning.SetPosition(1,transform.position+locked*(Role==1?8:16)+Vector3.up*.18f);
                if(Time.time-phaseTime>=1.1f){
                    Destroy(warning.gameObject);warning=null;phase=2;phaseTime=Time.time;
                    if(Role==2){director.Bolt(transform.position,locked);if(director.Selected==HuntDifficulty.BloodMoon)for(int i=-1;i<=1;i+=2)director.Bolt(transform.position,Quaternion.Euler(0,i*18,0)*locked);if(boss)director.Mark(player.transform.position,2);}
                }
            }
            if(phase==2&&Time.time-phaseTime> (Role==1?.7f:.5f)){phase=0;nextAttack=Time.time+(boss?2.5f:4);}
        }
        public bool TryDrive(out Vector3 velocity)
        {
            velocity=Vector3.zero;
            if(Role==0||!director||!director.Active)return false;
            if(phase==1)return true;
            if(Role==1&&phase==2){
                if(ObstacleNavigation.Instance&&!ObstacleNavigation.Instance.Clear(transform.position,transform.position+locked*.8f,.45f)){phase=0;nextAttack=Time.time+3;return true;}
                velocity=locked*11*GetComponent<EnemyMovement>().SpeedMultiplier;return true;
            }
            if(Role==2){
                Vector3 delta=LessonSession.Instance.player.transform.position-transform.position;delta.y=0;
                if(delta.magnitude>12|| (ObstacleNavigation.Instance&&!ObstacleNavigation.Instance.Clear(transform.position,LessonSession.Instance.player.transform.position)))return false;
                // Retreat from melee; preserve navigation whenever a strafe is blocked.
                Vector3 step=delta.magnitude<7?-delta.normalized:Vector3.Cross(delta.normalized,Vector3.up)*.6f;
                if(ObstacleNavigation.Instance&&!ObstacleNavigation.Instance.Clear(transform.position,transform.position+step,.45f))return false;
                velocity=step*GetComponent<EnemyMovement>().MoveSpeed;return true;
            }
            return false;
        }
    }
}
