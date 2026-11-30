using UnityEngine;
namespace Nightfall.Lessons
{
    public class LessonPickup:MonoBehaviour
    {
        public bool IsChest;
        void Update()
        {
            var s=LessonSession.Instance;if(!s||s.State!=LessonSession.Phase.Playing)return;
            Vector3 delta=s.player.transform.position+Vector3.up*.25f-transform.position;
            if(!IsChest&&delta.magnitude<s.MagnetRadius)transform.position+=delta.normalized*Time.deltaTime*12;
            if(delta.magnitude<(IsChest?1.4f:.7f)){
                if(s.Director&&s.Director.HealingSuppressed)return;
                s.RestorePickup(IsChest);Destroy(gameObject);
            }
            else if(delta.sqrMagnitude>100*100)Destroy(gameObject);
        }
    }
}
