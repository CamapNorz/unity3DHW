using UnityEngine;
using UnityEngine.UI;
namespace Nightfall.Lessons
{
    [DisallowMultipleComponent]
    public sealed class SurvivalTimerUI:MonoBehaviour
    {
        [SerializeField] SurvivalTimer survivalTimer;
        [SerializeField] Text timerText;
        int previousSeconds=-1;
        public int RefreshCount { get; private set; }
        public void Configure(SurvivalTimer source,Text label){survivalTimer=source;timerText=label;}
        public static string Format(float seconds){int total=Mathf.Max(0,Mathf.FloorToInt(seconds));return $"{total/60:00}:{total%60:00}";}
        void Start(){if(!survivalTimer||!timerText){Debug.LogError("SurvivalTimerUI requires timer and Text",this);enabled=false;return;}RefreshUI();}
        void Update()=>RefreshUI();
        void RefreshUI(){if(!survivalTimer||!timerText)return;int seconds=Mathf.FloorToInt(survivalTimer.ElapsedSeconds);if(seconds==previousSeconds)return;timerText.text=Format(seconds);previousSeconds=seconds;RefreshCount++;}
    }
}
