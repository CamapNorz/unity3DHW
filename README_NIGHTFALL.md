# NIGHTFALL 暗夜生還者

更新日期：2026-12-14。主專案：`hw1005`。目前遊玩版本：**v14**。

這是一個 Unity 6 的 3D 生存遊戲。玩家在持續生成的墓園地圖移動，自動攻擊敵人，擊殺後獲得經驗，從三個選項選擇升級，並用數字鍵施放固有技能。生存五分鐘後出現夜之領主，擊敗頭目獲勝，玩家死亡則結算。

## 開啟與執行

1. 在 Unity Hub 開啟本資料夾 `hw1005`，使用 **Unity 6000.6.2f1**。
2. 開啟 `Assets/Nightfall/Lessons/Generated/Nightfall_Title_v14.unity`，或選 Unity 選單 **Nightfall v14 → Open title scene**。
3. 按 Play，在開始畫面選難度，再點「開始狩獵」或按 Enter。
4. 若鍵盤沒有反應，先點 Game 視窗取得焦點。

主要套件：URP `17.6.0`、Input System `1.20.0`、UGUI `2.6.0`。實際依賴以 `Packages/manifest.json` 為準。既有 AI Navigation 套件保留，現行怪物繞路使用自訂 XZ 網格 A*。

這份文件介紹 `hw1005／NIGHTFALL`；同工作區的 `hw1012／Last Signal` 是另一個專案。

## 操作

v14 改為華麗的暗黑奇幻法術視覺，包含四張生圖素材、粒子、晶體與拖尾；設定與實作見 [v14 特效說明](Documentation/Vfx_v14.md)。原本技能傷害、冷卻、升級及難度規則保留。

v13 新增獨立標題場景、受擊閃白、3D TMP 傷害數字與獨立死亡殘影。暫停或結算時可點「返回標題」，在標題重新選擇難度；Build Profiles 的第 0 個場景已設為標題。教材逐頁對照見 [12/14 整合說明](Documentation/CourseCoverage_v13.md)。直接開啟遊戲場景仍有原本的開始畫面。

| 操作 | 按鍵／介面 |
|---|---|
| 移動 | WASD、方向鍵；已有左搖桿讀取，實體手把尚未驗證 |
| 自動攻擊 | 魔彈與已解鎖法術自動尋敵 |
| 固有技能 | 戰鬥中主鍵盤或數字鍵盤 1、2、3，也可點右下技能欄 |
| 血月升級 | Tab 開收側邊選項，Z／X／C 或滑鼠選擇；可稍後再選 |
| 其他難度升級 | 暫停選單點選，或主鍵盤 1、2、3 |
| 暫停／繼續 | Esc，或右上暫停按鈕 |
| 重新開始 | 暫停／結算畫面的按鈕，結算時也可按 R |

悠閒與狩獵的升級選單中，數字鍵只負責選擇，不會在選完的同一幀誤放技能。其升級與暫停會停止戰鬥、技能冷卻、特效壽命與生存時間。血月的戰地升級維持戰鬥，數字鍵仍施放技能。

## 遊戲規則

- **悠閒 · 最簡單**保留原本 v09 的玩法與數值。**狩獵**加入衝鋒、遠程咒彈與站樁咒印；**血月**加入預判、扇形交火與三連封路。開局鎖定難度，重新開始保留選擇；詳見 [難度設計](Documentation/Difficulty_v10.md)。
- 玩家從 Lv.1、0／5 EXP 開始。每次真正擊殺固定獲得 1 EXP，之後每級需求為上一級的 `ceil(需求 × 1.1)`。
- 每次升級提供三個不同選項。有多次待選獎勵時會依序選完。
- 魂珠回復 1 HP，寶箱回復 35 HP，不重複給擊殺經驗。
- 一般敵人與子彈採物件池。敵人預建 30 隻，最多 40 隻；回收時重設速度、冷卻與狀態。
- 地面用 49 個 16 公尺區塊循環配置，內圈半徑 2、外加預載 1。保留重疊世界格子，障礙配置依世界座標與種子穩定生成。
- 怪物被障礙擋住時會尋路；地圖換區、目標移動或停滯時重新規劃，搭配轉角避障與低摩擦接觸。
- 計時達 300 秒時生成夜之領主，初始最大生命 1000。頭目死亡勝利，玩家死亡失敗。重開會重設本局等級、時間、強化與冷卻。

## 固有技能

三種技能從開局即可使用，不需要抽到升級才解鎖。右下技能欄顯示是否就緒、剩餘冷卻及回充條。

| 鍵 | 技能 | 基礎效果 | 冷卻 |
|---|---|---|---|
| 1 | 血月震爆 | 半徑 6 公尺，65 範圍傷害，血色震波 | 9 秒 |
| 2 | 雷獄貫槍 | 朝最近敵人發射 15 公尺穿透雷光，95 傷害；無敵人時朝面向施放 | 7 秒 |
| 3 | 日蝕領域 | 在施放處留下半徑 5 公尺、持續 5 秒的法陣，每 0.5 秒造成 11 傷害並減速 55% | 18 秒 |

## 升級選項

| 升級 | 效果 |
|---|---|
| 猩紅魔彈 | 魔彈與新法術、固有技能傷害倍率提高 30% |
| 迅捷施法 | 原有魔彈間隔縮短 15% |
| 分裂咒術 | 每次多 1 枚魔彈，最多 5 枚 |
| 疾風步伐 | 移速提高 12% |
| 靈魂磁石 | 吸取半徑增加 1.5 公尺 |
| 血色護陣 | 解鎖／強化旋轉刀刃，每 0.5 秒傷害附近敵人 |
| 生命復甦 | 最大生命增加 20，並回復 40 HP |
| 連鎖雷擊 | 自動雷擊並連鎖到不同敵人 |
| 冰霜脈衝 | 定期釋放冰環，造成傷害並暫時減速 |
| 隕星墜落 | 預告敵人腳下落點，0.75 秒後造成範圍傷害 |
| 月刃收割 | 朝最近敵人揮出可命中多人的扇形斬 |
| 固有秘法 | 每級固有技能威力 +20%，冷卻減少基礎值 7% |
| 廣域咒印 | 每級新法術與固有技能範圍 +12% |
| 永夜銘文 | 每級日蝕領域與冰霜減速持續時間 +20% |

新增七種升級最高 Lv.5，滿級後移出候選池。四種新自動攻擊的進階數值見 [v06 法術說明](Documentation/README_Nightfall_v06.md)。血色護陣仍依既有教材規則計算。

## 20261207 特殊能力與加權獎勵

兩個 ZIP 中各有 17 頁簡報，已連同程式碼、獨立 `SpecialAbilityData.cs` 整合。播放清單四段錄影已開啟並抽查 Git、簡報與 DOTween 安裝畫面；沒有字幕的部分未宣稱取得完整逐字稿或逐句觀看。

「成長與能力」池保留九個既有 SO 獎勵，加入**月蝕環繞**和**回聲護幕**，全部先篩選有效性、排除零權重、去重，再加權不放回抽三項，不保留特殊能力名額。一般獎勵 Weight 為 10，能力獎勵為 1；0 可停用該項，全部設 1 即等權重。實際出現率隨有效候選池改變。

月蝕環繞讓每四發普通魔彈中的一發改為繞身飛行，半徑 3 公尺、最多 2.8 秒。回聲護幕每六秒減少一次來襲傷害 35%，實際擊殺可縮短冷卻；不增加回血。能力一局同型只取得一次。

架構提供玩家 Tick、IncomingDamage、ProjectileSpawned、DamageDealt 四種通用擴充點；投射物使用可替換移動策略，回收清除策略與擁有者。新能力不用修改管理器。獨立 CS 的較新版本已支援 Data 直接作為 UpgradeReward；預設資產採包裝型獎勵以配合權重教材。

DOTween 官方免費套件已匯入並完成設定，升級卡片以非縮放時間播放短進場動畫，維持血月不強制跳選單的操作。詳見 [12/7 逐項對照、SO 安裝與設定](Documentation/CourseCoverage_v12.md)。

## v11 血月升級不中斷

血月升級只累積待選次數，不強制打開畫面。玩家按 Tab 或點提示才展開右側三選一，使用 Z／X／C 選擇，WASD 與 1／2／3 技能繼續有效。初次展開提供最多兩秒 0.35 倍速閱讀時間，八秒內不能重複觸發。收起再開保留原選項與次數，不重抽；可以先閃過危險再升級。

其他難度維持原本暫停升級。血月側邊面板不是無敵狀態，敵人出招與咒印都持續。詳見 [v11 升級節奏](Documentation/UpgradeFlow_v11.md)。

## v10 難度與走位

開始畫面提供悠閒、狩獵、血月三個選項，戰鬥中鎖定。悠閒保留 v09 原本的生成、數值、回血、升級與技能。

狩獵加入有預告的衝鋒者、保持距離的咒術師，以及針對停留玩家的地面咒印。血月加入預判、扇形咒彈與前後封路；頭目也有額外出招。敵人基礎 HP、接觸傷害與普通移速不因難度套用倍率。

咒印有 1.4 秒預告，生效後圈內暫時不能回血，魂珠和寶箱保留到離開後吸收。HUD 顯示封鎖狀態；側移、利用障礙物擋彈、離開地圈都是有效解法。規則、時間與架構詳見 [難度設計](Documentation/Difficulty_v10.md)。

## 20261130 新增教材整合

本次核對 43 頁可擴充獎勵簡報，以及程式碼與 Part2 兩份 ZIP；完整對照見 [v09 教材對照](Documentation/CourseCoverage_v09.md)。

- 「成長獎勵」分類從九個 ScriptableObject 資產篩選有效項目，隨機不放回抽最多三項。原法術分類仍保留，兩類共用每級的一份獎勵。
- 預設資產：最大與目前生命 +20、回血 30、投射物傷害 +2、移速 +0.5、攻擊間隔 -10%、射程 +1、彈速 +20%、壽命 +20%、武器槽位 +1。
- 滿血不抽回血，攻速達倍率下限不再抽攻速，槽位達 8 或 Prefab 無效不抽槽位。空值及同資產重複引用會去除；不同資產仍可使用相同屬性。
- 只有一／兩項就顯示實際卡片數；零項時略過剩餘獎勵並恢復原時間。選項失效會重抽，不會白扣一次選擇；回呼防重入與 Game Over 優先保留。
- 卡片有 `Img_Icon`、`Text_Effort` 與 Button，支援資產 Sprite；未指定圖片時使用原生向量圖示。
- 新武器槽會重新等角度排列，最多 8 個，並繼承目前傷害、攻速、射程、彈速與壽命加成。畫面會顯示目前武器槽數。
- 新子彈的傷害與壽命每次由模板重算，速度用有效彈速；已在飛行的子彈與模板不追溯改寫。

本版新增 48 項、戰鬥 87 項、技能 48 項、成長／計時 34 項，共 **217 PASS、0 FAIL**，均為 COMPLETE，沒有執行錯誤。已檢查三選一／單選／雙選卡片、八槽畫面與結算優先。

![成長獎勵卡片](NightfallVerification/V09/UI-20261130-104559/01-Asset-rewards.png)

截圖使用受控 EXP 與獎勵池，供實際介面驗證。

資產位於 `Assets/Nightfall/Lessons/Generated/Rewards_v09`，在本局物件 `LevelUpRewardController.Rewards` 編輯候選清單。要加同屬性的不同強度獎勵，只需建立另一個 Stat Upgrade 資產；複合效果可繼承 `UpgradeReward`，不改抽選控制器。預設九種以外另附 `CombinedExample.asset` 作教學示範，未列入預設池。

## 20261123 新增教材整合

本次核對 40 頁升級獎勵教材與 ZIP 附件，完整對照見 [v08 教材對照](Documentation/CourseCoverage_v08.md)。

- 玩家升級由 `PlayerUnit.LevelChanged` 通知，不修改原 EXP 計算。一口氣升三級就排三份獎勵。
- `LevelUpRewardController` 管理佇列與暫停。全部選完恢復原本 TimeScale，死亡／勝利清空待選並保持結算暫停。
- 升級畫面右上可切換「基礎屬性／法術強化」。兩類共用每級的一份獎勵，分類切換不會重抽法術或多領獎勵。
- 基礎屬性三選一：生命上限與目前生命各 +20、之後發射的魔彈傷害 +2、移速 +0.5。可重複選，三項 Delta 在玩家根物件 `PlayerUpgradeStats` 的 Inspector 調整。
- `WeaponSlot` 每次發射依模板傷害加上 `DamageBonus`，再套用原有倍率。已發射子彈不追溯變更；池化再次取出會重新設值，不會累加污染模板。
- 原有 14 種法術／被動、三個固有技能、11/09 敵人成長與計時保留。

本版驗證：11/23 新增 **23 項**、原戰鬥／教材 **87 項**、技能 **48 項**、11/09 成長／計時 **34 項**，共 **192 PASS、0 FAIL**，均為 COMPLETE，沒有執行錯誤。法術、基礎屬性、待選次數與結算優先畫面已檢查。

![基礎屬性升級畫面](NightfallVerification/V08/UI-20261123-115706/02-Basic-rewards.png)

上圖是受控 EXP 觸發的實際 Unity 介面驗證截圖。

## 20261109 新增教材整合

兩份新增 PPTX 共 46 頁及其 C# 附件已核對。教材副本、逐頁文字及來源 SHA-256 放在工作區 `tools/CourseAudit1109/`，原始教材未修改。以下頁碼採實際投影片順序；敵人成長簡報最後一頁印為 28，實際是第 21 頁。

### 敵人隨玩家等級循環成長

`EnemyGrowthModule` 掛在 **v07 專用敵人 Prefab** 的根物件，讀取 `PlayerUnit.Level`，使用基礎數值重新計算，與出池次數無關。

每次升級只輪到一種屬性：**Lv.2 血量、Lv.3 接觸傷害、Lv.4 移速，然後重複**。Inspector 的三項增量為 5 HP、1 傷害、0.2 移速，均可獨立設為 0。

本遊戲保留自身基礎值 **HP 30、接觸傷害 9、速度 2.55**。教材中的 30／10／3 是示範數值，成長規則相同。

| 玩家等級 | 一般敵人最大生命 | 接觸傷害 | 移速 |
|---|---|---|---|
| 1 | 30 | 9 | 2.55 |
| 2 | 35 | 9 | 2.55 |
| 3 | 35 | 10 | 2.55 |
| 4 | 35 | 10 | 2.75 |
| 5 | 40 | 10 | 2.75 |
| 6 | 40 | 11 | 2.75 |
| 7 | 40 | 11 | 2.95 |
| 10 | 45 | 12 | 3.15 |

公式：`n = max(0, Level - 1)`，`cycles = n / 3`，`remainder = n % 3`。生命強化次數為 `cycles + (remainder >= 1 ? 1 : 0)`，傷害為 `cycles + (remainder >= 2 ? 1 : 0)`，速度為 `cycles`。

在場怪物升級時只調整最大生命，不回復目前血量。從池中再次出場時，先套用等級，再由原有 `EnemyPoolMember.Activate()` 回滿新上限。物件池與死亡流程保留。

v07 的怪物外觀種類仍會變化，但最大生命統一交給成長模組，避免舊外觀腳本覆蓋等級公式。頭目以 1000 HP 出場，後續升級保留頭目生命偏移並照規則成長；回收後清除此偏移。

### 獨立生存時間與 UI

- `SurvivalTimer` 保存秒數、累積 `Time.deltaTime`、監聽 `PlayerUnit.Died`、提供 `ElapsedSeconds`、`IsRunning` 與 `TimerStopped`。
- `SurvivalTimerUI` 只讀取秒數並輸出 `MM:SS`，整數秒相同時不重寫 Legacy UI Text。
- 每局只有一個計時器，位於場景根物件。畫面沿用上方中央時間欄，不另外疊一個時鐘。
- 歡迎畫面維持 00:00，開始狩獵後累計。暫停與升級不累計，死亡／勝利停止並保留數值。
- `LessonSession.Elapsed` 直接讀取這個計時器，供難度、頭目觸發、HUD 與結算共同使用，避免兩份時間漂移。沒有計時器的舊場景仍用原有累計。
- 停止事件只觸發一次；銷毀計時器時解除死亡事件訂閱。

| 教材及頁碼 | 要求 | 實作位置 |
|---|---|---|
| 成長教材 1–9、21 | 單一職責、依等級循環、基礎值加 Delta | `Course1109/EnemyGrowthModule.cs` |
| 成長教材 10–11 | ContactDamage／MoveSpeed 與非負設定接口 | `Scripts/EnemyAttackModule.cs`、`EnemyMovement.cs` |
| 成長教材 12–17 | Awake 記錄基礎、OnEnable 套用、Update 比對、OnDisable 清理 | `EnemyGrowthModule` |
| 成長教材 18–20 | 在場不補血、出池滿血、掛在實際 Prefab | `Generated/Enemy_v07.prefab`、既有 `EnemyPoolMember` |
| 計時教材 1–10 | 開局計時、遊戲時間、暫停、死亡事件與分工 | `SurvivalTimer`、`SurvivalTimerUI` |
| 計時教材 11–16 | 唯讀時間、停止事件、防重入、解除訂閱 | `Course1109/SurvivalTimer.cs` |
| 計時教材 17–22 | MM:SS、0／30／90／205 秒、秒數改變才更新 | `Course1109/SurvivalTimerUI.cs` |
| 計時教材 23–25 | 單一根計時器、Player 引用、頂部中央 Legacy Text | v07 場景、`Interface/SurvivorInterface.cs` |

先前六份教材的完整對照與逐頁索引見 [v04 教材對照](Documentation/CourseCoverage_v04.md)。該文件記錄當時版本，其中「直接追蹤可能卡障礙」已在 v05 加入尋路改善，升級池在 v06 擴充至 14 種，時間與成長在 v07 依新教材更新。

## 目錄與程式架構

```text
hw1005/
├── Assets/Nightfall/Lessons/
│   ├── Scripts/       教材核心、玩家／敵人、物件池、戰鬥與本局流程
│   ├── Navigation/    共用障礙快取、A* 與避障驗證
│   ├── Interface/     原生 Canvas、升級／暫停／結算、向量圖示
│   ├── Combat/        四種新自動攻擊、三個固有技能與特效
│   ├── Course1109/    等級成長、獨立計時與新增教材驗證
│   ├── Course1123/    事件式升級佇列與本局數值
│   ├── Course1130/    ScriptableObject 獎勵、卡片與擴充驗證
│   ├── Course1207/    特殊能力、移動策略、權重、DOTween 卡片動畫與驗證
│   ├── Editor/        場景建立、開啟及驗證命令橋接
│   ├── Difficulty/    難度規則、戰術敵人、預告威脅與驗證
│   ├── UpgradeFlow/   血月累積升級、側邊介面與按鍵驗證
│   └── Generated/     v04～v12 場景、Prefab、材質與控制器
├── Documentation/     歷版說明、教材對照與修改前備份
├── NightfallVerification/  各版本 Play Mode 紀錄與截圖
├── Packages/           Unity 套件依賴
├── ProjectSettings/    Unity 專案設定
└── README_NIGHTFALL.md 本文件
```

| 模組 | 職責 |
|---|---|
| `GameManager` | 玩家引用、敵人註冊集合、池引用及遊戲結束狀態 |
| `PlayerStatus`／`EnemyStatus` | 生命數值與計算 |
| `PlayerUnit`／`EnemyUnit` | 對外受傷、治療、死亡事件；每次死亡只通知一次 |
| `PlayerMovement`／`EnemyMovement` | CharacterController 玩家移動、Rigidbody 怪物移動與減速 |
| `PlayerMovementAnimation`／`EnemyMovementAnimation` | 根據實際速度切換 Idle／Run 與轉向 |
| `EnemyAttackModule`／`DeadModule` | 接觸攻擊冷卻、死亡事件與回收 |
| `WeaponSlotController`／`WeaponSlot`／`Projectile` | 武器槽排列、自動尋敵、發射與碰撞 |
| `EnemyPool`／`ProjectilePool` | 有界的敵人／子彈重用 |
| `InfiniteGroundController`／`GroundObstacleNode` | 世界格子地面重用、預載與穩定障礙配置 |
| `ObstacleNavigation` | 共用佔據快取、A*、可見性路徑平滑 |
| `LessonSession` | 歡迎、戰鬥、升級、暫停、勝敗與本局獎勵流程 |
| `NightfallArsenal`／`NightfallSpellVfx` | 新攻擊、技能冷卻、範圍傷害、減速及有限生命週期特效 |
| `SurvivorInterface`／`PlayerHUD` | 原生 UI 組裝、技能欄、生命／經驗 Slider |
| `EnemyGrowthModule` | 從基礎值與玩家等級重算怪物能力 |
| `SurvivalTimer`／`SurvivalTimerUI` | 生存時間資料與文字顯示分離 |
| `PlayerUpgradeStats`／`LevelUpRewardController` | 基礎屬性增量、升級事件佇列與精確暫停恢復 |

主要命名空間為 `Nightfall.Lessons`。舊版 `Assets/Nightfall/Scripts` 等來源保留，當前遊戲以 `Lessons` 系統為主。不要把教材 ZIP 內的全域同名類別直接覆蓋進來，否則可能遺失尋路、減速或形成重複類別。

## Inspector 調整位置

| 項目 | 位置 |
|---|---|
| 每輪生命／傷害／速度增量 | `Generated/Enemy_v07.prefab` 根物件的 `EnemyGrowthModule` |
| 敵人初始生命／傷害／速度 | 同 Prefab 的 `EnemyStatus`、`EnemyAttackModule`、`EnemyMovement` |
| 敵人容量與使用的 Prefab | 場景 `EnemyPool` |
| 生成間隔、批量與範圍 | 場景 `EnemySpawner` |
| 地板尺寸、內圈與預載 | 場景 `InfiniteGroundController` |
| 生存目標秒數 | 本局系統物件的 `LessonSession.duration`，預設 300 |
| 計時玩家與本局參照 | 場景根物件 `SurvivalTimer` |

固有技能數值目前在 `Combat/NightfallArsenal.cs`，新法術與升級說明在 `Interface/SurvivorInterface.cs`，修改時應同步確認顯示與實際計算。

## 驗證、版本與限制

當前證據資料夾為 `NightfallVerification/V12/`，最終報告入口為 `Validation-summary.json`。本輪重新執行既有戰鬥、技能、成長、11/30 獎勵、血月操作與難度檢查，另有 12/7 特殊能力、加權抽樣、物件池和 DOTween 動畫驗證。11/30 的九種獎勵測試使用原九項子集，原難度測試停用新升級流程；兩者均屬明確隔離的回歸檢查。不是整場五分鐘或所有成形組合的平衡保證。

2026-11-09 v07 Play Mode 結果：新增教材 **34 PASS**、原有戰鬥／教材 **87 PASS**、技能／升級 **48 PASS**，共 **169 PASS、0 FAIL**，三份報告均為 COMPLETE，沒有執行錯誤。遊戲視窗已檢查上方計時、升級與技能 UI；文件內部連結已檢查。

- `Course1109-*.txt`：新增成長、物件池、計時與事件行為。
- `PlayMode-*.txt`：原有移動、動畫、碰撞、擊殺經驗、UI、回收、升級、頭目、死亡與重開。
- `Arsenal-*.txt`：四種攻擊、三個技能、冷卻、數字鍵隔離、減速與特效清理。
- 計時跨 90 秒邊界採測試注入起始秒數，再讓正常幀累計通過邊界；不是等待真實 90 秒。
- 頭目觸發採縮短時間測試，不代表完整五分鐘平衡實玩。實體手把、打包執行檔及長時間效能未作本輪驗收。
- 目前沒有存檔、排行榜或商店。教材本次也未要求新增這些功能。

v12 使用獨立場景與 Rewards_v12，沿用 `Enemy_v10.prefab`、`WeaponSlot_v09.prefab`；舊 Rewards_v09 資產沒有改寫。12/7 修改前的程式與文件備份在 `Documentation/Backup_v11_20261207/`。歷版場景、素材及備份保留。DOTween 匯入用的三個 UpgradeManager 檔案由官方 Setup 自動清理，完整原始 ZIP 保留在工作區 `artifacts/course1207-source-review/`；其他供應商檔案逐位元核對未變更。介面與遊戲特效避開綠色。

## GitHub

[CamapNorz/unity3DHW](https://github.com/CamapNorz/unity3DHW) 存放本專案的 Assets、Packages、ProjectSettings、文件與驗證紀錄。Library、Temp、Logs、UserSettings、編輯器命令檔與外部教材原檔不納入版本控制。首次開啟時由 Unity 重新產生快取。
