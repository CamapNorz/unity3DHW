using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

namespace Nightfall.Lessons
{
    [DefaultExecutionOrder(60)]
    public partial class SurvivorInterface:MonoBehaviour
    {
        public static SurvivorInterface Instance { get; private set; }
        public Canvas Canvas { get; private set; }
        public RectTransform Overlay { get; private set; }
        public Button[] UpgradeButtons { get; private set; }
        public Slider HealthBar { get; private set; }
        public Slider ExperienceBar { get; private set; }
        public Button StartButton { get; private set; }
        public Button ResumeButton { get; private set; }
        public Button RestartButton { get; private set; }
        readonly Color ink=new Color(.035f,.035f,.055f,.98f),surface=new Color(.07f,.065f,.09f,.98f),gold=new Color(.76f,.61f,.34f),paper=new Color(.95f,.9f,.79f),muted=new Color(.72f,.66f,.59f),blood=new Color(.79f,.17f,.25f),blue=new Color(.32f,.53f,.96f);
        public static readonly string[] Names={"猩紅魔彈","迅捷施法","分裂咒術","疾風步伐","靈魂磁石","血色護陣","生命復甦","連鎖雷擊","冰霜脈衝","隕星墜落","月刃收割","固有秘法","廣域咒印","永夜銘文"};
        public static readonly string[] Descriptions={"魔彈與新法術傷害提高 30%","魔彈的施放間隔縮短 15%","每次施法多發射 1 枚魔彈","移動速度提高 12%","魂珠吸取範圍增加 1.5 公尺","召喚旋轉刀刃，持續傷害近身敵人","最大生命增加 20，並回復 40 生命","自動雷擊，在附近敵人間跳躍","定期釋放冰環，傷害並減速近身敵人","在敵人腳下預告落點，隨後降下隕星","向最近敵人揮出穿透多人的月牙斬","固有技能威力增加 20%，基礎冷卻減少 7%","新法術與固有技能的範圍增加 12%","日蝕領域與冰霜減速的持續時間增加 20%"};
        LessonSession session;
        Font body,display;
        Text timer,kills,goal,upgradeSubtitle,statsText,resultTime,resultKills,resultLevel,resultBuild,notice;
        Text[] rowNames,rowDescriptions,rowNumbers,rowRanks;
        SurvivorIcon[] rowIcons,ownedIcons;
        GameObject hud,welcome,upgrade,pause,result;
        CanvasGroup overlayGroup;
        LessonSession.Phase? previous;
        float transitionTime,noticeUntil;
        string lastNotice;
        int shownLevel=-1;
        int shownRevision=-1;
        Text weaponSlotCount;
        UpgradeRewardCard[] rewardCards;
        Button basicTab,spellTab;
        public Button[] SkillButtons { get; private set; }
        public Button[] DifficultyButtons { get; private set; }
        Text difficultyDescription,difficultyHud;
        Text[] skillStatus;
        RectTransform[] skillProgress;
        void Awake()
        {
            Instance=this;session=GetComponent<LessonSession>();
            body=Font.CreateDynamicFontFromOSFont(new[]{"Microsoft JhengHei","Microsoft YaHei","Noto Sans CJK TC","Arial"},24);
            display=Font.CreateDynamicFontFromOSFont(new[]{"Georgia","Times New Roman"},72);
            Build();
        }
        void OnDestroy(){if(Instance==this)Instance=null;if(Canvas)Destroy(Canvas.gameObject);if(body)Destroy(body);if(display)Destroy(display);}
        void Update()
        {
            if(!session)return;
            UpdateBloodMoonRewards();
            if(session.Director&&DifficultyButtons!=null){
                for(int i=0;i<3;i++){DifficultyButtons[i].interactable=session.State==LessonSession.Phase.Welcome;var label=DifficultyButtons[i].GetComponentInChildren<Text>();label.text=(i==(int)session.Director.Selected?"[ ":"")+DifficultyDirector.Names[i]+(i==(int)session.Director.Selected?" ]":"");label.color=i==(int)session.Director.Selected?gold:muted;}
                difficultyDescription.text=DifficultyDirector.Descriptions[(int)session.Director.Selected];
                difficultyHud.text=DifficultyDirector.Names[(int)session.Director.Selected]+(session.Director.HealingSuppressed?" · 咒印中無法回血":"");
                difficultyHud.color=session.Director.HealingSuppressed?blood:gold;
            }
            if(!session.SurvivalClock)timer.text=$"{(int)session.Elapsed/60:00}:{(int)session.Elapsed%60:00}";
            kills.text=session.Kills.ToString("N0");
            goal.text=session.Boss&&!session.Boss.IsDead?"最終狩獵 · 擊敗夜之領主":"存活至 05:00 · 迎接黎明";
            if(session.Notice!=lastNotice){lastNotice=session.Notice;noticeUntil=Time.unscaledTime+3;notice.text=lastNotice!=null&&lastNotice.Contains("RELIC")?"找到遺物 · 回復 35 生命":"夜之領主已現身";}
            notice.gameObject.SetActive(Time.unscaledTime<noticeUntil&&session.State==LessonSession.Phase.Playing);
            for(int i=0;i<ownedIcons.Length;i++)ownedIcons[i].transform.parent.gameObject.SetActive(session.UpgradeRanks[i]>0);
            if(SkillButtons!=null)for(int i=0;i<3;i++){
                float remaining=session.Arsenal.Cooldowns[i];bool ready=remaining<=.001f;
                SkillButtons[i].interactable=ready&&session.State==LessonSession.Phase.Playing;
                skillStatus[i].text=ready?$"就緒 · 冷卻 {session.Arsenal.Cooldown(i):0.#} 秒":$"冷卻 {remaining:0.0} 秒";
                skillProgress[i].anchorMax=new Vector2(1-remaining/session.Arsenal.Cooldown(i),1);
            }
            if(weaponSlotCount){var slots=session.Rewards.Stats.WeaponSlots;weaponSlotCount.text=$"武器 {slots.SlotCount} / {slots.MaxSlots}";}
            if(previous!=session.State){previous=session.State;ShowState();transitionTime=0;}
            if(session.State==LessonSession.Phase.Upgrade&&(shownLevel!=session.Level||shownRevision!=session.ChoiceRevision))RefreshChoices();
            if(overlayGroup.gameObject.activeSelf){transitionTime+=Time.unscaledDeltaTime;overlayGroup.alpha=1-Mathf.Exp(-24*transitionTime);}
        }
        void Build()
        {
            var canvasObject=new GameObject("NIGHTFALL Interface",typeof(RectTransform),typeof(Canvas),typeof(CanvasScaler),typeof(GraphicRaycaster));
            Canvas=canvasObject.GetComponent<Canvas>();Canvas.renderMode=RenderMode.ScreenSpaceOverlay;Canvas.sortingOrder=40;
            var scaler=canvasObject.GetComponent<CanvasScaler>();scaler.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize;scaler.referenceResolution=new Vector2(1280,720);scaler.matchWidthOrHeight=.5f;
            if(!FindAnyObjectByType<EventSystem>()){
                var events=new GameObject("UI Input",typeof(EventSystem),typeof(InputSystemUIInputModule));events.GetComponent<InputSystemUIInputModule>().AssignDefaultActions();
            }
            hud=new GameObject("Battle HUD",typeof(RectTransform),typeof(CanvasGroup));Stretch((RectTransform)hud.transform,Canvas.transform,0,0,0,0);
            var xp=R("Experience",hud.transform,0,0,100,14);xp.anchorMin=new Vector2(0,1);xp.anchorMax=Vector2.one;xp.offsetMin=new Vector2(12,-23);xp.offsetMax=new Vector2(-12,-9);
            ExperienceBar=Bar("EXP_Slider",xp,blue);
            var level=Label("Level_Text",hud.transform,20,27,100,23,"Lv.1",16,gold);var xpValue=Label("EXP_Text",hud.transform,0,27,180,23,"EXP 0 / 5",13,muted);Anchor(xpValue.rectTransform,new Vector2(1,1),new Vector2(-20,-27),new Vector2(1,1));xpValue.alignment=TextAnchor.MiddleRight;
            timer=Label("Timer",hud.transform,0,32,160,44,"00:00",32,paper,true);Anchor(timer.rectTransform,new Vector2(.5f,1),new Vector2(0,-32),new Vector2(.5f,1));timer.alignment=TextAnchor.MiddleCenter;
            if(session.SurvivalClock)timer.gameObject.AddComponent<SurvivalTimerUI>().Configure(session.SurvivalClock,timer);
            goal=Label("Objective",hud.transform,0,79,360,25,"",14,muted);Anchor(goal.rectTransform,new Vector2(.5f,1),new Vector2(0,-79),new Vector2(.5f,1));goal.alignment=TextAnchor.MiddleCenter;
            var killRoot=Frame("Kills",hud.transform,0,0,122,40,surface);Anchor(killRoot,new Vector2(1,1),new Vector2(-72,-60),new Vector2(1,1));Icon(killRoot,9,10,9,22,muted);kills=Label("Kills value",killRoot,42,5,68,30,"0",20,paper,true);kills.alignment=TextAnchor.MiddleRight;
            var pauseButton=Button("Pause",hud.transform,0,0,38,40,"",()=>session.Pause());Anchor((RectTransform)pauseButton.transform,new Vector2(1,1),new Vector2(-20,-60),new Vector2(1,1));Icon(pauseButton.transform,7,8,8,24,paper);
            for(int i=0;i<2;i++){var slot=Frame("Spell "+i,hud.transform,20+i*48,59,40,40,surface);Icon(slot,i==0?0:2,7,7,26,i==0?blood:gold);}
            if(session.Rewards&&session.Rewards.UsesRewardAssets)weaponSlotCount=Label("Weapon slot count",hud.transform,120,67,136,26,"",14,muted);
            ownedIcons=new SurvivorIcon[session.Arsenal?14:7];
            for(int i=0;i<ownedIcons.Length;i++){var slot=Frame("Owned upgrade "+i,hud.transform,20+(i%7)*32,110+(i/7)*32,28,28,surface);ownedIcons[i]=Icon(slot,UpgradeSymbol(i),5,5,18,gold);}
            var hp=Frame("Health",hud.transform,0,0,280,82,surface);Anchor(hp,new Vector2(0,0),new Vector2(20,20),Vector2.zero);Icon(hp,6,14,21,28,blood);
            var hpValue=Label("HP_Text",hp,54,14,206,24,"HP 100 / 100",16,paper,true);
            var hpTrack=R("Health track",hp,54,48,206,10);HealthBar=Bar("PlayerHP_Slider",hpTrack,blood);
            var native=hud.AddComponent<PlayerHUD>();Assign(native,"player",session.player);Assign(native,"healthSlider",HealthBar);Assign(native,"healthText",hpValue);Assign(native,"experienceSlider",ExperienceBar);Assign(native,"experienceText",xpValue);Assign(native,"levelText",level);
            notice=Label("Notification",hud.transform,0,0,540,34,"",18,gold,true);Anchor(notice.rectTransform,new Vector2(.5f,0),new Vector2(0,32),new Vector2(.5f,0));notice.alignment=TextAnchor.MiddleCenter;
            if(session.Arsenal){BuildSkillBar();notice.rectTransform.anchoredPosition=new Vector2(0,120);}
            Overlay=R("Modal layer",Canvas.transform,0,0,1280,720);Stretch(Overlay,Canvas.transform,0,0,0,0);var dim=Overlay.gameObject.AddComponent<Image>();dim.color=new Color(.015f,.012f,.025f,.77f);overlayGroup=Overlay.gameObject.AddComponent<CanvasGroup>();
            BuildWelcome();BuildUpgrade();BuildRewardCards();BuildPause();BuildResult();BuildBloodMoonRewards();
        }
        void BuildWelcome()
        {
            var panel=Modal("Welcome",1040,520);welcome=panel.gameObject;
            var word=Label("NIGHTFALL",panel,48,52,550,94,"NIGHTFALL",68,paper);word.font=display;word.fontStyle=FontStyle.Normal;
            Label("Name",panel,52,149,450,38,"暗夜生還者",26,gold,true);
            Label("Invitation",panel,52,225,490,35,"移動、成長，活到黎明。",23,paper);
            Label("How to play",panel,52,279,500,104,"自動施法，閃避不斷湧來的敵潮。\n擊殺獲得經驗，選擇你的強化。\n最後，挑戰夜之領主。",17,muted);
            if(session.Director){
                panel.Find("Invitation").gameObject.SetActive(false);panel.Find("How to play").gameObject.SetActive(false);
                Label("Difficulty heading",panel,52,216,500,26,"選擇難度",16,gold);
                DifficultyButtons=new Button[3];
                for(int i=0;i<3;i++){int index=i;DifficultyButtons[i]=Button("Difficulty "+i,panel,52+i*174,258,166,46,DifficultyDirector.Names[i],()=>session.Director.Select((HuntDifficulty)index));DifficultyButtons[i].GetComponentInChildren<Text>().fontSize=17;}
                difficultyDescription=Label("Difficulty description",panel,52,325,510,70,"",16,muted);
                difficultyHud=Label("Difficulty HUD",hud.transform,20,185,230,24,"",14,gold);
            }
            StartButton=Button("Start hunt",panel,52,415,330,58,"開始狩獵    Enter",()=>session.StartRun(),true);
            var rule=R("Divider",panel,626,52,1,416);rule.gameObject.AddComponent<Image>().color=new Color(gold.r,gold.g,gold.b,.35f);
            Label("Goal",panel,674,72,300,42,"最後五分鐘",28,paper,true);
            Label("Mission",panel,674,132,292,100,"存活 05:00\n擊敗夜之領主",24,gold);
            Label("Controls",panel,674,278,300,165,session.Arsenal?"WASD / 方向鍵　移動\n戰鬥中 1 / 2 / 3　固有技能\n升級時 1 / 2 / 3　選擇強化\n法術自動攻擊 · Esc 暫停\n技能欄可查看冷卻與點選施放":"WASD / 方向鍵　移動\n法術自動攻擊\n1 / 2 / 3　選擇強化\nEsc　暫停與繼續",15,muted);
        }
        static int UpgradeSymbol(int id)=>id<7?id:id+3;
        void BuildSkillBar()
        {
            var root=R("Innate skills",hud.transform,0,0,478,82);Anchor(root,new Vector2(1,0),new Vector2(-20,20),new Vector2(1,0));
            SkillButtons=new Button[3];skillStatus=new Text[3];skillProgress=new RectTransform[3];
            for(int i=0;i<3;i++){
                int id=i;var button=Button("Skill "+(i+1),root,i*162,0,154,82,"",()=>session.Arsenal.TryCast(id));SkillButtons[i]=button;
                var colors=button.colors;colors.disabledColor=new Color(.6f,.55f,.65f,1);button.colors=colors;
                Label("Key",button.transform,10,5,20,22,(i+1).ToString(),16,gold,true);
                Icon(button.transform,17+i,10,30,28,i==0?blood:i==1?blue:gold);
                Label("Skill name",button.transform,39,10,108,26,NightfallArsenal.SkillNames[i],16,paper,true);
                skillStatus[i]=Label("Cooldown",button.transform,39,42,108,20,"就緒",11,muted);
                var track=R("Recharge track",button.transform,8,71,138,3);track.gameObject.AddComponent<Image>().color=new Color(.15f,.12f,.2f);
                var fill=R("Recharge",track,0,0,138,3);Stretch(fill,track,0,0,0,0);fill.gameObject.AddComponent<Image>().color=i==0?blood:i==1?blue:gold;skillProgress[i]=fill;
            }
        }
        void BuildUpgrade()
        {
            var panel=Modal("Level up",1000,560);upgrade=panel.gameObject;
            Label("Title",panel,38,28,620,50,"力量覺醒",36,gold,true);
            if(session.Rewards){basicTab=Button("Basic rewards",panel,666,35,142,38,session.Rewards.UsesRewardAssets?"成長獎勵":"基礎屬性",()=>session.SelectRewardCategory(true));spellTab=Button("Spell rewards",panel,820,35,142,38,"法術強化",()=>session.SelectRewardCategory(false));}
            upgradeSubtitle=Label("Subtitle",panel,38,84,880,28,"",16,paper);
            var stats=Frame("Current build",panel,38,133,236,370,surface);Label("Build title",stats,20,16,198,30,"本次配置",20,paper,true);
            statsText=Label("Stats",stats,20,70,196,282,"",16,muted);statsText.lineSpacing=1.2f;
            UpgradeButtons=new Button[3];rowNames=new Text[3];rowDescriptions=new Text[3];rowNumbers=new Text[3];rowRanks=new Text[3];rowIcons=new SurvivorIcon[3];
            for(int i=0;i<3;i++){
                int choice=i;var button=Button("Upgrade "+(i+1),panel,304,133+i*126,658,112,"",()=>session.Choose(choice));UpgradeButtons[i]=button;
                var tile=R("Icon background",button.transform,16,24,58,58);tile.gameObject.AddComponent<Image>().color=new Color(gold.r,gold.g,gold.b,.13f);rowIcons[i]=Icon(tile,0,11,11,36,gold);
                rowNames[i]=Label("Name",button.transform,94,12,390,32,"",23,paper,true);
                rowRanks[i]=Label("Rank",button.transform,492,16,146,24,"",14,gold);rowRanks[i].alignment=TextAnchor.MiddleRight;
                rowDescriptions[i]=Label("Description",button.transform,94,47,540,25,"",16,paper);
                rowNumbers[i]=Label("Comparison",button.transform,94,77,504,22,"",14,muted);
                var key=Label("Key",button.transform,610,77,28,24,(i+1).ToString(),16,gold,true);key.alignment=TextAnchor.MiddleCenter;
            }
            Label("Hint",panel,305,521,660,22,"點選一項，或按 1 / 2 / 3",13,muted);
        }
        void BuildRewardCards()
        {
            if(!session.Rewards||!session.Rewards.UsesRewardAssets)return;
            rewardCards=new UpgradeRewardCard[3];
            for(int i=0;i<3;i++){
                var image=R("Img_Icon",rowIcons[i].transform.parent,11,11,36,36).gameObject.AddComponent<Image>();image.raycastTarget=false;image.preserveAspect=true;image.enabled=false;
                rowNames[i].name="Text_Effort";var card=UpgradeButtons[i].gameObject.AddComponent<UpgradeRewardCard>();card.Configure(image,rowNames[i],rowIcons[i]);rewardCards[i]=card;
            }
        }
        void BuildPause()
        {
            var panel=Modal("Pause menu",600,410);pause=panel.gameObject;
            var heading=Label("Title",panel,36,36,528,50,"狩獵暫停",34,gold,true);heading.alignment=TextAnchor.MiddleCenter;
            var text=Label("Description",panel,36,106,528,34,"時間停止，準備好再繼續。",17,paper);text.alignment=TextAnchor.MiddleCenter;
            ResumeButton=Button("Resume",panel,135,184,330,58,"繼續狩獵    Esc",()=>session.Resume(),true);
            Button("Restart from pause",panel,135,260,330,50,"重新開始",()=>session.Restart());
            var hint=Label("Hint",panel,36,344,528,24,"目前的狩獵進度只會在重新開始後重設。",13,muted);hint.alignment=TextAnchor.MiddleCenter;
        }
        void BuildResult()
        {
            var panel=Modal("Results",760,510);result=panel.gameObject;
            var title=Label("Result title",panel,40,36,680,58,"",38,gold,true);title.alignment=TextAnchor.MiddleCenter;
            var subtitle=Label("Result subtitle",panel,40,108,680,34,"",17,paper);subtitle.alignment=TextAnchor.MiddleCenter;
            resultTime=ResultValue(panel,50,"存活時間");resultKills=ResultValue(panel,283,"擊殺數");resultLevel=ResultValue(panel,516,"最終等級");
            resultBuild=Label("Build",panel,60,300,640,58,"",16,muted);resultBuild.alignment=TextAnchor.MiddleCenter;
            RestartButton=Button("Restart",panel,215,401,330,58,"重新開始    R",()=>session.Restart(),true);
        }
        Text ResultValue(Transform parent,float x,string label){var name=Label("Label",parent,x,190,194,28,label,15,muted);name.alignment=TextAnchor.MiddleCenter;var value=Label("Value",parent,x,225,194,60,"",36,paper,true);value.alignment=TextAnchor.MiddleCenter;return value;}
        void ShowState()
        {
            var state=session.State;bool modal=state!=LessonSession.Phase.Playing;
            hud.GetComponent<CanvasGroup>().alpha=state==LessonSession.Phase.Welcome?0:1;
            if(EventSystem.current)EventSystem.current.sendNavigationEvents=modal;
            Overlay.gameObject.SetActive(modal);welcome.SetActive(state==LessonSession.Phase.Welcome);upgrade.SetActive(state==LessonSession.Phase.Upgrade);pause.SetActive(state==LessonSession.Phase.Paused);result.SetActive(state==LessonSession.Phase.Defeat||state==LessonSession.Phase.Victory);
            Button selected=null;
            if(state==LessonSession.Phase.Welcome)selected=StartButton;
            else if(state==LessonSession.Phase.Upgrade){RefreshChoices();selected=UpgradeButtons[0];}
            else if(state==LessonSession.Phase.Paused)selected=ResumeButton;
            else if(state==LessonSession.Phase.Victory||state==LessonSession.Phase.Defeat){
                bool win=state==LessonSession.Phase.Victory;
                result.transform.Find("Result title").GetComponent<Text>().text=win?"黎明已至":"暗夜吞噬了你";
                result.transform.Find("Result subtitle").GetComponent<Text>().text=win?"夜之領主已倒下。你活過了這一夜。":"這次狩獵落幕了。下一次，走得更遠。";
                resultTime.text=$"{(int)session.Elapsed/60:00}:{(int)session.Elapsed%60:00}";resultKills.text=session.Kills.ToString("N0");resultLevel.text=session.Level.ToString();
                resultBuild.text=$"獲得 {session.Upgrades} 次強化　·　魔彈威力 {session.DamageMultiplier*100:0}%　·　每次 {session.ProjectileCount} 枚";selected=RestartButton;
            }
            if(EventSystem.current)EventSystem.current.SetSelectedGameObject(selected?selected.gameObject:null);
        }
        public void RefreshChoices()
        {
            shownLevel=session.Level;shownRevision=session.ChoiceRevision;upgradeSubtitle.text=session.Rewards?$"Lv.{session.Level}　剩餘 {session.PendingRewards} 次選擇 · 每次只領一項獎勵":$"Lv.{session.Level}　選擇一項強化，繼續狩獵。";
            if(basicTab){basicTab.interactable=!session.BasicRewardsSelected;spellTab.interactable=session.BasicRewardsSelected;}
            statsText.text=$"魔彈威力　{session.DamageMultiplier*100:0}%\n\n施法間隔　{session.weapons[0].AttackInterval:0.00} 秒\n\n移動速度　{session.MoveSpeed:0.0}\n\n最大生命　{session.player.MaxHealth:0}\n\n吸取範圍　{session.MagnetRadius:0.0} 公尺";
            for(int i=0;i<3;i++){
                bool assets=session.Rewards&&session.Rewards.UsesRewardAssets&&session.BasicRewardsSelected;
                UpgradeButtons[i].gameObject.SetActive(!assets||i<session.Rewards.AssetChoices.Count);
                if(assets){
                    if(i>=session.Rewards.AssetChoices.Count){rewardCards[i].Bind(null);continue;}
                    var reward=session.Rewards.AssetChoices[i];rewardCards[i].Bind(reward);rowDescriptions[i].gameObject.SetActive(false);
                    rowNames[i].rectTransform.sizeDelta=new Vector2(540,68);rowNames[i].fontSize=18;rowNames[i].fontStyle=FontStyle.Normal;
                    rowRanks[i].text="";rowNumbers[i].text="";continue;
                }
                if(rewardCards!=null){rewardCards[i].IconImage.enabled=false;rowIcons[i].enabled=true;rowDescriptions[i].gameObject.SetActive(true);rowNames[i].rectTransform.sizeDelta=new Vector2(390,32);rowNames[i].fontSize=23;rowNames[i].fontStyle=FontStyle.Bold;}
                if(session.Rewards&&session.BasicRewardsSelected){
                    var stats=session.Rewards.Stats;var movement=session.player.GetComponent<PlayerMovement>();
                    rowNames[i].text=new[]{"生命強化","投射物強化","步伐強化"}[i];
                    rowDescriptions[i].text=new[]{$"最大與目前生命各增加 {stats.HealthDelta:0.#}",$"之後發射的每枚魔彈傷害增加 {stats.DamageDelta:0.#}",$"移動速度增加 {stats.MoveSpeedDelta:0.#}"}[i];
                    rowNumbers[i].text=i==0?$"最大生命　{session.player.MaxHealth:0} → {session.player.MaxHealth+stats.HealthDelta:0}":i==1?$"額外傷害　+{stats.DamageBonus:0.#} → +{stats.DamageBonus+stats.DamageDelta:0.#}":$"移動速度　{movement.MoveSpeed:0.#} → {movement.MoveSpeed+stats.MoveSpeedDelta:0.#}";
                    rowRanks[i].text=$"已選 {stats.Ranks[i]} 次";rowIcons[i].symbol=new[]{6,0,3}[i];rowIcons[i].color=i==2?gold:blood;rowIcons[i].SetVerticesDirty();continue;
                }
                int id=session.Choices[i],rank=session.UpgradeRanks[id];rowNames[i].text=Names[id];rowDescriptions[i].text=Descriptions[id];rowRanks[i].text=rank==0?(id==5||(id>=7&&id<=10)?"解鎖法術":"初次強化"):$"Lv.{rank} → {rank+1}";rowNumbers[i].text=Compare(id);rowIcons[i].symbol=UpgradeSymbol(id);rowIcons[i].color=id==0||id==6?blood:gold;rowIcons[i].SetVerticesDirty();
            }
        }
        string Compare(int id)
        {
            int rank=session.UpgradeRanks[id];
            if(id>=7&&id<=10)return rank==0?new[]{"連鎖 4 個目標 · 每次 19 傷害","半徑 4 公尺 · 減速 55% · 持續 2 秒","半徑 2.5 公尺 · 基礎傷害 42","扇形距離 5 公尺 · 基礎傷害 28"}[id-7]:$"法術威力　{100+rank*35-35}% → {100+rank*35}% · 間隔縮短";
            if(id==11)return $"固有威力　{100+rank*20}% → {120+rank*20}% · 最高 Lv.5";
            if(id==12)return $"範圍倍率　{100+rank*12}% → {112+rank*12}% · 最高 Lv.5";
            if(id==13)return $"持續倍率　{100+rank*20}% → {120+rank*20}% · 最高 Lv.5";
            switch(id){case 0:return $"傷害倍率　{session.DamageMultiplier*100:0}% → {session.DamageMultiplier*130:0}%";case 1:return $"施法間隔　{session.weapons[0].AttackInterval:0.00} → {Mathf.Max(.08f,session.weapons[0].AttackInterval*.85f):0.00} 秒";case 2:return $"每次發射　{session.ProjectileCount} → {Mathf.Min(5,session.ProjectileCount+1)} 枚";case 3:return $"移動速度　{session.MoveSpeed:0.0} → {session.MoveSpeed*1.12f:0.0}";case 4:return $"吸取半徑　{session.MagnetRadius:0.0} → {session.MagnetRadius+1.5f:0.0} 公尺";case 5:return session.WardLevel==0?"解鎖近身護陣 · 每 0.5 秒造成傷害":$"每次傷害　{session.WardLevel*10} → {(session.WardLevel+1)*10}";default:return $"最大生命　{session.player.MaxHealth:0} → {session.player.MaxHealth+20:0}";}
        }
        RectTransform Modal(string name,float width,float height){var r=Frame(name,Overlay,0,0,width,height,ink);Anchor(r,new Vector2(.5f,.5f),Vector2.zero,new Vector2(.5f,.5f));return r;}
        RectTransform R(string name,Transform parent,float x,float y,float width,float height){var go=new GameObject(name,typeof(RectTransform));var r=(RectTransform)go.transform;r.SetParent(parent,false);r.anchorMin=r.anchorMax=r.pivot=new Vector2(0,1);r.anchoredPosition=new Vector2(x,-y);r.sizeDelta=new Vector2(width,height);return r;}
        void Stretch(RectTransform r,Transform parent,float left,float top,float right,float bottom){r.SetParent(parent,false);r.anchorMin=Vector2.zero;r.anchorMax=Vector2.one;r.offsetMin=new Vector2(left,bottom);r.offsetMax=new Vector2(-right,-top);}
        void Anchor(RectTransform r,Vector2 anchor,Vector2 position,Vector2 pivot){r.anchorMin=r.anchorMax=anchor;r.pivot=pivot;r.anchoredPosition=position;}
        RectTransform Frame(string name,Transform parent,float x,float y,float width,float height,Color color){
            var r=R(name,parent,x,y,width,height);var border=r.gameObject.AddComponent<Image>();border.color=new Color(gold.r,gold.g,gold.b,.55f);border.raycastTarget=false;
            var fill=R("Surface",r,0,0,width,height);Stretch(fill,r,1,1,1,1);var background=fill.gameObject.AddComponent<Image>();background.color=color;background.raycastTarget=false;return r;
        }
        Text Label(string name,Transform parent,float x,float y,float width,float height,string value,int size,Color color,bool bold=false){var r=R(name,parent,x,y,width,height);var text=r.gameObject.AddComponent<Text>();text.font=body;text.fontSize=size;text.color=color;text.fontStyle=bold?FontStyle.Bold:FontStyle.Normal;text.text=value;text.raycastTarget=false;text.verticalOverflow=VerticalWrapMode.Truncate;return text;}
        Button Button(string name,Transform parent,float x,float y,float width,float height,string label,Action action,bool primary=false){var r=Frame(name,parent,x,y,width,height,primary?gold:surface);r.GetComponent<Image>().raycastTarget=true;var button=r.gameObject.AddComponent<Button>();button.targetGraphic=r.GetChild(0).GetComponent<Image>();var colors=button.colors;colors.normalColor=Color.white;colors.highlightedColor=primary?new Color(1.15f,1.12f,1.05f):new Color(1.65f,1.5f,1.8f);colors.selectedColor=colors.highlightedColor;colors.pressedColor=new Color(.7f,.65f,.65f);colors.fadeDuration=.08f;button.colors=colors;button.onClick.AddListener(()=>action());var text=Label("Button label",r,0,0,width,height,label,20,primary?ink:paper,true);text.alignment=TextAnchor.MiddleCenter;return button;}
        Slider Bar(string name,Transform parent,Color color){var r=R(name,parent,0,0,100,10);Stretch(r,parent,0,0,0,0);r.gameObject.AddComponent<Image>().color=new Color(.12f,.1f,.17f);var slider=r.gameObject.AddComponent<Slider>();var fill=R("Fill",r,0,0,100,10);Stretch(fill,r,0,0,0,0);fill.gameObject.AddComponent<Image>().color=color;slider.fillRect=fill;slider.minValue=0;slider.maxValue=1;slider.value=0;slider.interactable=false;slider.transition=Selectable.Transition.None;return slider;}
        SurvivorIcon Icon(Transform parent,int symbol,float x,float y,float size,Color color){var r=R("Icon",parent,x,y,size,size);var icon=r.gameObject.AddComponent<SurvivorIcon>();icon.symbol=symbol;icon.color=color;icon.raycastTarget=false;return icon;}
        static void Assign(object target,string field,object value){target.GetType().GetField(field,System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic).SetValue(target,value);}
    }
}
