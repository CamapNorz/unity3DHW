using UnityEngine;
using UnityEngine.InputSystem;

namespace Nightfall.Lessons
{
    [DefaultExecutionOrder(-40)]
    public sealed class BloodMoonUpgradeFlow:MonoBehaviour
    {
        LessonSession session;
        float focusUntil,nextFocus,restoreScale=1;
        bool focus;
        public bool Enabled=>enabled&&session&&session.Director&&session.Director.Selected==HuntDifficulty.BloodMoon;
        public bool IsOpen { get; private set; }
        public bool FocusActive=>focus;
        public bool CanToggle=>Enabled&&session.State==LessonSession.Phase.Playing&&session.PendingRewards>0;
        void Awake(){session=GetComponent<LessonSession>();}
        public void Toggle(){if(!CanToggle)return;if(IsOpen)session.Rewards.Defer();else session.Rewards.OpenBanked();}
        public void Open()
        {
            IsOpen=true;restoreScale=Time.timeScale;
            if(Time.unscaledTime>=nextFocus){focus=true;focusUntil=Time.unscaledTime+2;nextFocus=Time.unscaledTime+8;Time.timeScale=Mathf.Min(.35f,restoreScale);}
        }
        public void Close(float scale){IsOpen=false;focus=false;if(session.State==LessonSession.Phase.Playing)Time.timeScale=scale;}
        public void Cancel(){IsOpen=false;focus=false;}
        void Update()
        {
            if(!Enabled)return;
            if(focus&&session.State==LessonSession.Phase.Playing&&Time.unscaledTime>=focusUntil){focus=false;Time.timeScale=restoreScale;}
            if(session.State!=LessonSession.Phase.Playing)return;
            var k=Keyboard.current;if(k==null)return;
            if(k.tabKey.wasPressedThisFrame)Toggle();
            if(!IsOpen)return;
            if(k.zKey.wasPressedThisFrame)session.Choose(0);
            else if(k.xKey.wasPressedThisFrame)session.Choose(1);
            else if(k.cKey.wasPressedThisFrame)session.Choose(2);
        }
        void OnDisable(){if(IsOpen&&session&&session.Rewards)session.Rewards.Defer();}
    }
}
