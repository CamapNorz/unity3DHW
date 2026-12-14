# NIGHTFALL 暗夜生還者

Unity 6 的 3D 生存遊戲課程專案，目前版本 **v14（2026-12-14）**。

在無限墓園中移動、自動施法、擊殺升級，並用數字鍵施放固有技能。生存五分鐘後挑戰夜之領主。

## 執行

1. Clone 本儲存庫後，將根目錄加入 Unity Hub。
2. 使用 **Unity 6000.6.2f1** 開啟，等待套件與素材匯入。
3. 開啟 `Assets/Nightfall/Lessons/Generated/Nightfall_Title_v14.unity`，或選單 **Nightfall v14 → Open title scene**。
4. 按 Play，選擇難度，再點「開始狩獵」。

WASD／方向鍵移動，戰鬥中 **1／2／3** 施放固有技能。血月用 **Tab** 開收側邊升級，**Z／X／C** 選擇；其他難度仍在暫停升級時用 **1／2／3** 選擇。Esc 收起戰地面板或暫停。

## 功能

- v14 法術視覺：生圖血月波、紫金法陣、雷槍與月刃，搭配冰晶、隕石碎塊、環繞刀光、魔彈拖尾及 Bloom；玩法與技能數值保留。
- 獨立標題場景，可選難度；暫停與結算可返回標題，重玩會重設本局資料。
- 怪物受擊閃白、面向鏡頭的 TMP 傷害數字，以及獨立模型死亡縮小殘影；保留原本敵人物件池。
- 血月升級先累積，不強制跳選單；手動展開側邊選項時保留走位與技能，提供有冷卻的兩秒緩速。收起再開保留原選項。
- 三種難度：悠閒保留原本玩法；狩獵加入衝鋒、遠程敵人與反站樁咒印；血月加入扇形交火與連環封路。生效咒印內暫時不能回血，離開即恢復；沒有整體怪物數值倍率。
- 49 個池化地面區塊、穩定障礙生成、怪物 A* 繞路。
- 自動魔彈、14 種法術／被動升級、血月震爆／雷獄貫槍／日蝕領域三個固有技能。
- 「成長與能力」從九個既有 SO 獎勵與兩個特殊能力獎勵中，加權不放回抽最多三項，與原法術分類共用每級一份獎勵；支援圖示卡片與自訂資產。
- 可擴充特殊能力：月蝕環繞改變每四發中的一發魔彈軌跡，回聲護幕提供有冷卻的單次減傷。新能力透過獨立 Data／Runtime 擴充，投射物回收時清理策略。
- Reward 的 Weight 可在 Inspector 調整，0 表示不出現；一般獎勵預設 10、特殊能力 1。DOTween 用於短暫卡片進場動畫。
- 武器最多擴充至八個槽位，新槽繼承本局傷害、攻速、射程、彈速與壽命加成。
- 事件式升級佇列；連升多級逐次選完，恢復選擇前的時間速度。Game Over 優先清除升級浮層。
- 敵人依等級輪流增加生命、接觸傷害、移速；獨立生存計時器與原生生命／經驗 UI。

![成長獎勵卡片](NightfallVerification/V09/UI-20261130-104559/01-Asset-rewards.png)

圖片是受控 EXP 觸發的實際 Unity UI 驗證。

## 文件與驗證

- [完整專案說明、操作與架構](README_NIGHTFALL.md)
- [v14 特效內容、素材來源與調整方式](Documentation/Vfx_v14.md)
- [v14 遊戲內特效展示影片](NightfallVerification/V14/Nightfall_v14_Showcase.mp4)
- [v14 本輪驗證索引](NightfallVerification/V14/Validation-summary.json)
- [12/14 兩份教材逐頁對照與設定](Documentation/CourseCoverage_v13.md)
- [v13 本輪驗證索引](NightfallVerification/V13/Validation-summary.json)
- [12/7 教材、影片抽查、能力安裝與權重說明](Documentation/CourseCoverage_v12.md)
- [v12 本輪驗證索引](NightfallVerification/V12/Validation-summary.json)
- [v10 難度規則與閃避方式](Documentation/Difficulty_v10.md)
- [v11 血月升級操作與節奏](Documentation/UpgradeFlow_v11.md)
- [v11 本輪驗證索引](NightfallVerification/V11/Validation-summary.json)
- [v10 本輪驗證索引](NightfallVerification/V10/Validation-summary.json)
- [11/30 教材逐項對照](Documentation/CourseCoverage_v09.md)
- [v09 歷史驗證索引](NightfallVerification/V09/Validation-summary.json)

v12 本輪 **322 PASS、0 FAIL**：12/7 新增 44 項、原功能回歸 278 項。包含加權抽樣、能力取得與傷害事件、策略回收復用、DOTween 暫停動畫，以及原血月按鍵／時間處理。不是完整五分鐘平衡或獨立打包驗收。

![v12 特殊能力獎勵卡片](NightfallVerification/V12/Ability-card-20261207-121906.png)

上圖為受控單項獎勵池的實際 Unity 卡片，不代表自然抽選必出能力。影片做了畫面抽查，未宣稱逐句看完。

v11 歷史結果為 **278 PASS、0 FAIL**：新血月流程 28 項，原功能與難度回歸 250 項。包含 Input System 移動、Tab、Z／X／C、數字鍵同時操作及緩速／暫停／死亡處理。

![v11 血月戰地升級，不遮住主角](NightfallVerification/V11/BloodMoon-field-choices-20261130-114948.png)

v10 本輪 **260 PASS、0 FAIL**：原回歸 217 項、難度機制 33 項、短時間站樁實測 6 項、滑鼠／畫面觀察 4 項。90 秒時間邊界使用注入起始時間測試，頭目流程採縮短計時；未宣稱完成整場五分鐘生存、全部成形組合的平衡、實體手把或獨立打包驗收。

![v10 開始畫面與難度選擇](NightfallVerification/V10/Preview-20261130-112933.png)

儲存庫保留舊場景、來源備份及驗證紀錄。Unity 的 Library、Temp、Logs、UserSettings、編輯器命令檔與外部課程 PPTX／ZIP 不納入版本控制。
