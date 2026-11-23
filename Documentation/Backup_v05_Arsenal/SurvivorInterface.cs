using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

namespace Nightfall.Lessons
{
    [DefaultExecutionOrder(60)]
    public class SurvivorInterface:MonoBehaviour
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
        public static readonly string[] Names={"猩紅魔彈","迅捷施法","分裂咒術","疾風步伐","靈魂磁石","血色護陣","生命復甦"};
        public static readonly string[] Descriptions={"魔彈傷害提高 30%","所有法術的施放間隔縮短 15%","每次施法多發射 1 枚魔彈","移動速度提高 12%","魂珠吸取範圍增加 1.5 公尺","召喚旋轉刀刃，持續傷害近身敵人","最大生命增加 20，並回復 40 生命"};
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
            timer.text=$"{(int)session.Elapsed/60:00}:{(int)session.Elapsed%60:00}";
            kills.text=session.Kills.ToString("N0");
            goal.text=session.Boss&&!session.Boss.IsDead?"最終狩獵 · 擊敗夜之領主":"存活至 05:00 · 迎接黎明";
            if(session.Notice!=lastNotice){lastNotice=session.Notice;noticeUntil=Time.unscaledTime+3;notice.text=lastNotice!=null&&lastNotice.Contains("RELIC")?"找到遺物 · 回復 35 生命":"夜之領主已現身";}
            notice.gameObject.SetActive(Time.unscaledTime<noticeUntil&&session.State==LessonSession.Phase.Playing);
            for(int i=0;i<ownedIcons.Length;i++)ownedIcons[i].transform.parent.gameObject.SetActive(session.UpgradeRanks[i]>0);
            if(previous!=session.State){previous=session.State;ShowState();transitionTime=0;}
            if(session.State==LessonSession.Phase.Upgrade&&shownLevel!=session.Level)RefreshChoices();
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
            goal=Label("Objective",hud.transform,0,79,360,25,"",14,muted);Anchor(goal.rectTransform,new Vector2(.5f,1),new Vector2(0,-79),new Vector2(.5f,1));goal.alignment=TextAnchor.MiddleCenter;
            var killRoot=Frame("Kills",hud.transform,0,0,122,40,surface);Anchor(killRoot,new Vector2(1,1),new Vector2(-72,-60),new Vector2(1,1));Icon(killRoot,9,10,9,22,muted);kills=Label("Kills value",killRoot,42,5,68,30,"0",20,paper,true);kills.alignment=TextAnchor.MiddleRight;
            var pauseButton=Button("Pause",hud.transform,0,0,38,40,"",()=>session.Pause());Anchor((RectTransform)pauseButton.transform,new Vector2(1,1),new Vector2(-20,-60),new Vector2(1,1));Icon(pauseButton.transform,7,8,8,24,paper);
            for(int i=0;i<2;i++){var slot=Frame("Spell "+i,hud.transform,20+i*48,59,40,40,surface);Icon(slot,i==0?0:2,7,7,26,i==0?blood:gold);}
            ownedIcons=new SurvivorIcon[7];
            for(int i=0;i<7;i++){var slot=Frame("Owned upgrade "+i,hud.transform,20+i*32,110,28,28,surface);ownedIcons[i]=Icon(slot,i,5,5,18,gold);}
            var hp=Frame("Health",hud.transform,0,0,280,82,surface);Anchor(hp,new Vector2(0,0),new Vector2(20,20),Vector2.zero);Icon(hp,6,14,21,28,blood);
            var hpValue=Label("HP_Text",hp,54,14,206,24,"HP 100 / 100",16,paper,true);
            var hpTrack=R("Health track",hp,54,48,206,10);HealthBar=Bar("PlayerHP_Slider",hpTrack,blood);
            var native=hud.AddComponent<PlayerHUD>();Assign(native,"player",session.player);Assign(native,"healthSlider",HealthBar);Assign(native,"healthText",hpValue);Assign(native,"experienceSlider",ExperienceBar);Assign(native,"experienceText",xpValue);Assign(native,"levelText",level);
            notice=Label("Notification",hud.transform,0,0,540,34,"",18,gold,true);Anchor(notice.rectTransform,new Vector2(.5f,0),new Vector2(0,32),new Vector2(.5f,0));notice.alignment=TextAnchor.MiddleCenter;
            Overlay=R("Modal layer",Canvas.transform,0,0,1280,720);Stretch(Overlay,Canvas.transform,0,0,0,0);var dim=Overlay.gameObject.AddComponent<Image>();dim.color=new Color(.015f,.012f,.025f,.77f);overlayGroup=Overlay.gameObject.AddComponent<CanvasGroup>();
            BuildWelcome();BuildUpgrade();BuildPause();BuildResult();
        }
        void BuildWelcome()
        {
            var panel=Modal("Welcome",1040,520);welcome=panel.gameObject;
            var word=Label("NIGHTFALL",panel,48,52,550,94,"NIGHTFALL",68,paper);word.font=display;word.fontStyle=FontStyle.Normal;
            Label("Name",panel,52,149,450,38,"暗夜生還者",26,gold,true);
            Label("Invitation",panel,52,225,490,35,"移動、成長，活到黎明。",23,paper);
            Label("How to play",panel,52,279,500,104,"自動施法，閃避不斷湧來的敵潮。\n擊殺獲得經驗，選擇你的強化。\n最後，挑戰夜之領主。",17,muted);
            StartButton=Button("Start hunt",panel,52,415,330,58,"開始狩獵    Enter",()=>session.StartRun(),true);
            var rule=R("Divider",panel,626,52,1,416);rule.gameObject.AddComponent<Image>().color=new Color(gold.r,gold.g,gold.b,.35f);
            Label("Goal",panel,674,72,300,42,"最後五分鐘",28,paper,true);
            Label("Mission",panel,674,132,292,100,"存活 05:00\n擊敗夜之領主",24,gold);
            Label("Controls",panel,674,283,280,135,"WASD / 方向鍵　移動\n法術自動攻擊\n1 / 2 / 3　選擇強化\nEsc　暫停與繼續",16,muted);
        }
        void BuildUpgrade()
        {
            var panel=Modal("Level up",1000,560);upgrade=panel.gameObject;
            Label("Title",panel,38,28,620,50,"力量覺醒",36,gold,true);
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
            shownLevel=session.Level;upgradeSubtitle.text=$"Lv.{session.Level}　選擇一項強化，繼續狩獵。";
            statsText.text=$"魔彈威力　{session.DamageMultiplier*100:0}%\n\n施法間隔　{session.weapons[0].AttackInterval:0.00} 秒\n\n移動速度　{session.MoveSpeed:0.0}\n\n最大生命　{session.player.MaxHealth:0}\n\n吸取範圍　{session.MagnetRadius:0.0} 公尺";
            for(int i=0;i<3;i++){
                int id=session.Choices[i],rank=session.UpgradeRanks[id];rowNames[i].text=Names[id];rowDescriptions[i].text=Descriptions[id];rowRanks[i].text=rank==0?(id==5?"解鎖護陣":"初次強化"):$"Lv.{rank} → {rank+1}";rowNumbers[i].text=Compare(id);rowIcons[i].symbol=id;rowIcons[i].color=id==0||id==6?blood:gold;rowIcons[i].SetVerticesDirty();
            }
        }
        string Compare(int id)
        {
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
