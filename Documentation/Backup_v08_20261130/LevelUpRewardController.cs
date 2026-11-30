using UnityEngine;
namespace Nightfall.Lessons
{
    [DisallowMultipleComponent,DefaultExecutionOrder(-45)]
    public sealed class LevelUpRewardController:MonoBehaviour
    {
        LessonSession session;PlayerUnit player;GameManager manager;
        public PlayerUpgradeStats Stats { get; private set; }
        public int PendingRewards { get; private set; }
        public float PreviousTimeScale { get; private set; }=1;
        public bool PausedForReward { get; private set; }
        void Awake(){session=GetComponent<LessonSession>();}
        void Start(){player=session.player;manager=GameManager.Instance;Stats=player.GetComponent<PlayerUpgradeStats>();player.LevelChanged+=OnLevelChanged;manager.GameOverStarted+=Cancel;}
        void OnLevelChanged(int level){if(manager.IsGameOver||player.IsDead)return;PendingRewards++;TryShow();}
        public void TryShow()
        {
            if(PausedForReward||PendingRewards<=0||session.State!=LessonSession.Phase.Playing||manager.IsGameOver)return;
            PreviousTimeScale=Time.timeScale;PausedForReward=true;session.OpenRewardOverlay();
        }
        public bool CanChoose=>PausedForReward&&PendingRewards>0&&!manager.IsGameOver&&!player.IsDead&&session.State==LessonSession.Phase.Upgrade;
        public void Consume()
        {
            if(!CanChoose)return;
            PendingRewards--;
            if(PendingRewards>0){session.RefreshRewardOffer();return;}
            PausedForReward=false;session.CloseRewardOverlay(PreviousTimeScale);
        }
        public void Cancel(){PendingRewards=0;PausedForReward=false;}
        void OnDestroy()
        {
            if(player)player.LevelChanged-=OnLevelChanged;
            if(manager)manager.GameOverStarted-=Cancel;
            if(PausedForReward&&(!manager||!manager.IsGameOver)&&session&&session.State==LessonSession.Phase.Upgrade)session.CloseRewardOverlay(PreviousTimeScale);
        }
    }
}
