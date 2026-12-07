using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

namespace Nightfall.Lessons
{
    [DefaultExecutionOrder(-50)]
    public class LessonSession : MonoBehaviour
    {
        public enum Phase { Welcome, Playing, Paused, Upgrade, Defeat, Victory }
        public static LessonSession Instance { get; private set; }
        public PlayerUnit player;
        public EnemySpawner spawner;
        public WeaponSlot[] weapons;
        public GameObject chestModel;
        public Material soulMaterial, wardMaterial;
        public float duration=300;
        public Phase State { get; private set; }
        float legacyElapsed;
        public SurvivalTimer SurvivalClock { get; private set; }
        public float Elapsed=>SurvivalClock?SurvivalClock.ElapsedSeconds:legacyElapsed;
        public int Kills { get; private set; }
        public int Level => player ? player.Level : 1;
        public float DamageMultiplier { get; private set; }=1;
        public int ProjectileCount { get; private set; }=1;
        public float MagnetRadius { get; private set; }=3;
        public float MoveSpeed { get; private set; }=6;
        public int WardLevel { get; private set; }
        public int Upgrades { get; private set; }
        public int[] UpgradeRanks { get; private set; }=new int[14];
        public NightfallArsenal Arsenal { get; private set; }
        public LevelUpRewardController Rewards { get; private set; }
        public bool BasicRewardsSelected { get; private set; }
        public int ChoiceRevision { get; private set; }
        public int PendingRewards=>Rewards?Rewards.PendingRewards:pending;
        public int LastChoiceFrame { get; private set; }=-1;
        public int[] Choices=new int[3];
        public int Shots => weapons.Sum(w=>w ? w.ShotsFired : 0);
        public EnemyUnit Boss { get; private set; }
        public string Notice { get; private set; }
        public bool VerificationRun { get; set; }
        int rewardedLevel=1, pending;
        bool bossSpawned;
        float wardTimer,chestTimer=30;
        Transform ward;
        public DifficultyDirector Director { get; private set; }
        public BloodMoonUpgradeFlow UpgradeFlow { get; private set; }
        public bool LiveUpgrades=>UpgradeFlow&&UpgradeFlow.Enabled;
        public bool RewardSelectionOpen=>State==Phase.Upgrade||(LiveUpgrades&&UpgradeFlow.IsOpen&&State==Phase.Playing);
        void Awake(){Instance=this;UpgradeFlow=GetComponent<BloodMoonUpgradeFlow>();Director=GetComponent<DifficultyDirector>();Arsenal=GetComponent<NightfallArsenal>();Rewards=GetComponent<LevelUpRewardController>();SurvivalClock=FindAnyObjectByType<SurvivalTimer>();Time.timeScale=1;Application.targetFrameRate=60;}
        void Start(){player.Died+=OnPlayerDied;Time.timeScale=0;}
        void OnDestroy(){if(player)player.Died-=OnPlayerDied;if(Instance==this){Instance=null;Time.timeScale=1;}}
        void Update()
        {
            var k=Keyboard.current;
            if(k!=null){
                if(k.enterKey.wasPressedThisFrame&&State==Phase.Welcome)StartRun();
                if(k.escapeKey.wasPressedThisFrame){if(LiveUpgrades&&UpgradeFlow.IsOpen)Rewards.Defer();else if(State==Phase.Playing)Pause();else if(State==Phase.Paused)Resume();}
                if(k.rKey.wasPressedThisFrame&&(State==Phase.Defeat||State==Phase.Victory))Restart();
                if(State==Phase.Upgrade){if(k.digit1Key.wasPressedThisFrame)Choose(0);else if(k.digit2Key.wasPressedThisFrame)Choose(1);else if(k.digit3Key.wasPressedThisFrame)Choose(2);}
            }
            if(State!=Phase.Playing)return;
            if(!SurvivalClock)legacyElapsed+=Time.deltaTime;
            spawner.SetDifficulty(Mathf.FloorToInt(Elapsed/40));
            ApplyLevelRewards();
            if(State!=Phase.Playing)return;
            chestTimer-=Time.deltaTime;
            if(chestTimer<=0){DropPickup(player.transform.position+new Vector3(5,0,5),true);chestTimer=35;}
            if(WardLevel>0)TickWard();
            if(Elapsed>=duration&&!bossSpawned)SpawnBoss();
        }
        public void StartRun(){if(State!=Phase.Welcome)return;State=Phase.Playing;if(Director)Director.Begin();if(SurvivalClock)SurvivalClock.BeginRun();Time.timeScale=1;}
        public void Pause(){if(State!=Phase.Playing)return;if(LiveUpgrades&&UpgradeFlow.IsOpen)Rewards.Defer();State=Phase.Paused;Time.timeScale=0;}
        public void Resume(){if(State!=Phase.Paused)return;State=Phase.Playing;Time.timeScale=1;}
        public void Restart(){Time.timeScale=1;SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);}
        void OnPlayerDied(PlayerUnit unit){Finish(false);}
        public void Finish(bool won){if(UpgradeFlow)UpgradeFlow.Cancel();State=won?Phase.Victory:Phase.Defeat;pending=0;if(GameManager.Instance)GameManager.Instance.BeginGameOver();if(Rewards)Rewards.Cancel();if(SurvivalClock)SurvivalClock.StopTimer();Time.timeScale=0;}
        public void RegisterKill(Vector3 position,bool boss)
        {
            if((State!=Phase.Playing&&State!=Phase.Upgrade)||player.IsDead)return;
            Kills++;
            if(!VerificationRun)DropPickup(position,false);
            if(boss)Finish(true);
        }
        public void ApplyLevelRewards()
        {
            if(Rewards){Rewards.TryShow();return;}
            while(rewardedLevel<Level){rewardedLevel++;pending++;}
            if(pending>0&&State==Phase.Playing)Offer();
        }
        void Offer()
        {
            State=Phase.Upgrade;Time.timeScale=0;
            RefreshRewardOffer();
        }
        public void OpenRewardOverlay(bool refresh=true){if(LiveUpgrades){UpgradeFlow.Open();if(refresh){BasicRewardsSelected=false;RefreshRewardOffer();}return;}BasicRewardsSelected=false;Offer();}
        public void CloseRewardOverlay(float scale){if(UpgradeFlow&&UpgradeFlow.IsOpen){UpgradeFlow.Close(scale);return;}if(State!=Phase.Upgrade)return;State=Phase.Playing;Time.timeScale=scale;}
        public void SelectRewardCategory(bool basic){if(!Rewards||!RewardSelectionOpen)return;BasicRewardsSelected=basic;ChoiceRevision++;}
        public void NotifyRewardChoicesChanged()=>ChoiceRevision++;
        public void RecordAssetReward(){MoveSpeed=player.GetComponent<PlayerMovement>().MoveSpeed;Upgrades++;LastChoiceFrame=Time.frameCount;}
        public void RefreshRewardOffer()
        {
            ChoiceRevision++;
            var candidates=Enumerable.Range(0,Arsenal?14:7).Where(i=>(i!=2||ProjectileCount<5)&&(i<7||UpgradeRanks[i]<5)).ToList();
            for(int i=0;i<3;i++){int n=Random.Range(0,candidates.Count);Choices[i]=candidates[n];candidates.RemoveAt(n);}
            if(Rewards&&Rewards.UsesRewardAssets)Rewards.DrawChoices();
        }
        public void Choose(int index)
        {
            if(!RewardSelectionOpen||index<0||index>2)return;
            if(Rewards&&!Rewards.CanChoose)return;
            if(Rewards&&BasicRewardsSelected){
                if(Rewards.UsesRewardAssets){Rewards.ChooseAsset(index);return;}
                if(!Rewards.Stats.Apply((PlayerUpgradeType)index))return;
                MoveSpeed=player.GetComponent<PlayerMovement>().MoveSpeed;Upgrades++;LastChoiceFrame=Time.frameCount;Rewards.Consume();return;
            }
            if(Choices[index]<0||Choices[index]>=UpgradeRanks.Length||(Choices[index]>=7&&(!Arsenal||UpgradeRanks[Choices[index]]>=5)))return;
            UpgradeRanks[Choices[index]]++;
            LastChoiceFrame=Time.frameCount;
            switch(Choices[index]){
                case 0:DamageMultiplier*=1.3f;break;
                case 1:foreach(var w in weapons)w.SetAttackInterval(w.BaseAttackInterval*.85f);break;
                case 2:ProjectileCount=Mathf.Min(5,ProjectileCount+1);break;
                case 3:MoveSpeed=player.GetComponent<PlayerMovement>().MoveSpeed*1.12f;player.GetComponent<PlayerMovement>().SetMoveSpeed(MoveSpeed);break;
                case 4:MagnetRadius+=1.5f;break;
                case 5:WardLevel++;break;
                case 6:player.SetMaxHealth(player.MaxHealth+20);player.Heal(40);break;
            }
            Upgrades++;if(Rewards){Rewards.Consume();return;}pending--;if(pending>0)Offer();else{State=Phase.Playing;Time.timeScale=1;}
        }
        public EnemyUnit SpawnBoss()
        {
            var pool=GameManager.Instance.GetEnemyPool();
            var member=pool.Spawn(player.transform.position+Vector3.forward*14);
            if(!member)return null;
            bossSpawned=true;spawner.enabled=false;
            var feedback=member.GetComponent<LessonEnemyFeedback>();feedback.IsBoss=true;
            Boss=member.GetComponent<EnemyUnit>();
            if(member.TryGetComponent<EnemyGrowthModule>(out var growth))growth.PromoteBoss(1000);
            Boss.SetMaxHealth(1000,true);
            member.transform.Find("VisualRoot").localScale=Vector3.one*1.65f;
            if(Director)Director.ConfigureSpawn(member,0,true);
            Notice="THE NIGHT LORD HAS ARRIVED";
            return Boss;
        }
        public LessonPickup DropPickup(Vector3 position,bool chest)
        {
            var root=new GameObject(chest?"Relic chest":"Soul fragment");root.transform.position=position+Vector3.up*.12f;
            if(chest)Instantiate(chestModel,root.transform);
            else{var orb=SurvivorGame.Shape(PrimitiveType.Sphere,"Soul",soulMaterial,root.transform);orb.transform.localScale=new Vector3(.22f,.35f,.22f);}
            var pickup=root.AddComponent<LessonPickup>();pickup.IsChest=chest;return pickup;
        }
        void TickWard()
        {
            if(!ward){ward=new GameObject("Blood ward").transform;for(int i=0;i<3;i++){var blade=SurvivorGame.Shape(PrimitiveType.Cube,"Ward blade",wardMaterial,ward);blade.transform.localPosition=Quaternion.Euler(0,i*120,0)*Vector3.forward*2.6f;blade.transform.localScale=new Vector3(.15f,.15f,.9f);}}
            ward.position=player.transform.position+Vector3.up;ward.Rotate(0,Time.deltaTime*150,0);
            wardTimer-=Time.deltaTime;if(wardTimer>0)return;wardTimer=.5f;
            foreach(var e in GameManager.Instance.Enemies.ToArray())if(e&&!e.IsDead&&Vector3.Distance(e.transform.position,player.transform.position)<3.1f){float actual=e.TakeDamage(10*WardLevel);if(actual>0&&player.Abilities)player.Abilities.Context.PublishDamageDealt(e,actual,e.IsDead);}
        }
        public void RestorePickup(bool chest){player.Heal(chest?35:1);if(chest)Notice="RELIC FOUND / +35 HP";}
    }
}
