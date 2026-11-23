# NIGHTFALL v05

場景：`Assets/Nightfall/Lessons/Generated/Nightfall_v05.unity`

Unity 選單：**Nightfall v05 → Open updated scene**。按 Play 後點「開始狩獵」或 Enter。

## 怪物繞路

- 保留 Rigidbody 移動、實體碰撞、接觸攻擊、Animator、物件池及課程的 Unit／Status 分工。
- 直線可通行時直接追擊；被場景障礙擋住時，使用共用 XZ 網格 A* 搜尋繞路。
- 路徑依怪物碰撞半徑保留間距，禁止斜向切角，再用可見性檢查平滑路徑。
- 主角移動、障礙物換區或追擊停滯時重新尋路；不同敵人的計算時間交錯。
- 共用障礙物與格子快取。無限地圖換區後會更新；短距離掃掠也會檢查剛載入的障礙物。
- 局部避障和輕量分離減少轉角排隊。無法通行的封閉區域會在搜尋上限內回傳失敗，沒有穿牆或傳送怪物的補救。
- 群體擠到牆邊時仍會檢查探測起點的接觸，避免 SphereCast 忽略初始重疊而持續撞牆；低摩擦接觸與可見路點前移讓後隊能沿牆通過。

新增模組：`Navigation/ObstacleNavigation.cs`，`EnemyMovement.cs` 接入此服務。沒有此服務的舊場景保留原本直接追蹤方式。

## 介面

參考《吸血鬼倖存者》的資訊層級與升級選單，沿用 NIGHTFALL 的遊戲、美術和紫紅色系。參考頁：<https://store.steampowered.com/app/1794680/Vampire_Survivors/>。

- 頂部細長經驗條、中央計時與目標、角落擊殺數與法術欄。
- 左下生命面板；保留教材的原生 HP／EXP Slider 與 Legacy Text。
- 暖金框線、深梅黑底、象牙白文字、紅色 HP 與藍色 EXP，避開綠色。
- 三個升級選項各有原創向量圖示、說明、持有等級與數值前後比較。
- 繁體中文開始／升級／暫停／勝敗畫面，原生 Button、Input System EventSystem、鍵盤焦點和手把 UI 導覽。
- 滑鼠點選或 1／2／3 選升級；WASD／方向鍵／左搖桿移動，Esc 暫停，結算時 R 重開。
- 字體引用系統的 Microsoft JhengHei／替代 CJK 字體與 Georgia，沒有複製 Windows 字型檔。

原 v04 場景與介面來源保留。新場景停用舊 IMGUI 與舊 Canvas，改用 `Interface/SurvivorInterface.cs`。沒有加入遊戲不存在的金幣、商店或其他假數值。

## 驗證

新增路徑及介面驗證：`NightfallVerification/V05/Checks-*.txt`。

原有課程與戰鬥回歸驗證：`NightfallVerification/V05/PlayMode-*.txt`。

檢查長牆、U 形路線、狹窄通道、移動目標、障礙快取更新、封閉區域、24 隻怪物通行、原生 UI 按鈕、中文、文字尺寸及勝敗畫面。繞路測試對測試用敵人設為零接觸傷害，避免主角死亡暫停通行實驗；正常接觸傷害另外由全新場景的課程回歸測試驗證。

視覺檢查圖片位於 `UI-*/`。這組圖片透過遊戲的實際 UI 狀態流程產生，包含受控的結算預覽，不代表完成整場五分鐘遊玩。

原始素材、舊場景和舊測試紀錄皆保留。修改前的 EnemyMovement／LessonSession 程式留在 `Documentation/Backup_20261102`。

### 本次結果（2026-11-02）

- 尋路與原生 UI：`Checks-20261102-115908.txt`，29 PASS／0 FAIL／COMPLETE。24 隻怪物全數在 18 秒預算內通過測試長牆。
- 原有戰鬥與課程回歸：`PlayMode-20261102-120058.txt`，87 PASS／0 FAIL／COMPLETE；包含一般接觸傷害、物件池、動畫、升級、勝敗與重開。
- 六種介面狀態的實際 Unity 截圖：`UI-20261102-115958`，1555 × 930，已檢查文字、圖示與版面。
- Unity Game 視窗實際滑鼠操作：開始、升級選擇、暫停及重新開始。
- Boss 觸發使用縮短計時驗證；這次未進行完整五分鐘生存遊玩，也未以實體手把測試。
- 結果索引：`NightfallVerification/V05/Validation-summary.json`。前幾輪失敗及修正紀錄一併保留。
