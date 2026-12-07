using UnityEngine;
using System.Collections.Generic;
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
        [SerializeField] bool expandableRewards;
        [SerializeField] List<UpgradeReward> rewards=new List<UpgradeReward>();
        readonly List<UpgradeReward> assetChoices=new List<UpgradeReward>(),candidates=new List<UpgradeReward>();
        bool choosing,offerPrepared;
        public bool UsesRewardAssets=>expandableRewards;
        public IReadOnlyList<UpgradeReward> AssetChoices=>assetChoices;
        public void DrawChoices()
        {
            assetChoices.Clear();candidates.Clear();
            foreach(var reward in rewards)if(reward&&reward.Weight>0&&reward.CanApply(Stats)&&!candidates.Contains(reward))candidates.Add(reward);
            if(candidates.Count==0){Cancel();session.CloseRewardOverlay(PreviousTimeScale);return;}
            for(int i=0;i<3&&candidates.Count>0;i++){int n=RewardWeightedPicker.PickIndex(candidates);if(n<0)break;assetChoices.Add(candidates[n]);candidates.RemoveAt(n);}
        }
        public void ChooseAsset(int index)
        {
            if(!CanChoose||choosing||index<0||index>=assetChoices.Count)return;
            choosing=true;
            try{
                var reward=assetChoices[index];
                if(!reward||!reward.TryApply(Stats)){DrawChoices();session.NotifyRewardChoicesChanged();return;}
                if(!CanChoose)return;
                session.RecordAssetReward();Consume();
            }finally{choosing=false;}
        }
        void Awake(){session=GetComponent<LessonSession>();}
        void Start(){player=session.player;manager=GameManager.Instance;Stats=player.GetComponent<PlayerUpgradeStats>();player.LevelChanged+=OnLevelChanged;manager.GameOverStarted+=Cancel;}
        void OnLevelChanged(int level){if(manager.IsGameOver||player.IsDead)return;PendingRewards++;TryShow();}
        public void TryShow()
        {
            if(session.LiveUpgrades)return;
            if(PausedForReward||PendingRewards<=0||session.State!=LessonSession.Phase.Playing||manager.IsGameOver)return;
            PreviousTimeScale=Time.timeScale;PausedForReward=true;session.OpenRewardOverlay();
        }
        public void OpenBanked(){
            if(!session.LiveUpgrades||PausedForReward||PendingRewards<=0||session.State!=LessonSession.Phase.Playing||manager.IsGameOver)return;
            PreviousTimeScale=Time.timeScale;PausedForReward=true;bool refresh=!offerPrepared;offerPrepared=true;session.OpenRewardOverlay(refresh);
        }
        public void Defer(){if(!session.UpgradeFlow||!session.UpgradeFlow.IsOpen||!PausedForReward)return;PausedForReward=false;session.CloseRewardOverlay(PreviousTimeScale);}
        public bool CanChoose=>PausedForReward&&PendingRewards>0&&!manager.IsGameOver&&!player.IsDead&&session.RewardSelectionOpen;
        public void Consume()
        {
            if(!CanChoose)return;
            PendingRewards--;
            if(PendingRewards>0){session.RefreshRewardOffer();return;}
            PausedForReward=false;offerPrepared=false;session.CloseRewardOverlay(PreviousTimeScale);
        }
        public void Cancel(){PendingRewards=0;PausedForReward=false;offerPrepared=false;assetChoices.Clear();}
        void OnDestroy()
        {
            if(player)player.LevelChanged-=OnLevelChanged;
            if(manager)manager.GameOverStarted-=Cancel;
            if(PausedForReward&&(!manager||!manager.IsGameOver)&&session&&session.RewardSelectionOpen)session.CloseRewardOverlay(PreviousTimeScale);
        }
    }
}
