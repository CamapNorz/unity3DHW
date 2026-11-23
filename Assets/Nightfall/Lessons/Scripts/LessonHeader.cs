using UnityEngine;
using UnityEngine.UI;
namespace Nightfall.Lessons
{
    public class LessonHeader:MonoBehaviour
    {
        public Text timerText,killsText;
        void Update(){var s=LessonSession.Instance;if(!s)return;timerText.text=$"{(int)s.Elapsed/60:00}:{(int)s.Elapsed%60:00} / 05:00";killsText.text=$"KILLS {s.Kills}";}
    }
}
