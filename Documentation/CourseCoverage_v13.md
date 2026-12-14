# 12/14 教材整合：NIGHTFALL v13

更新：2026-12-14。這次指定資料夾內新增的是 `20261214 L1.7z` 與 `20261214 L2.7z`；先前 12/7 版本保留。本文件依兩份簡報的實際頁序核對，各 17 頁。

## 執行與流程

開啟 `Assets/Nightfall/Lessons/Generated/Nightfall_Title_v13.unity` 按 Play。標題選擇難度後進入 `Nightfall_v13.unity`，暫停及結算可返回標題。Build Profiles 已把獨立標題排在第一個，保留歷代場景。

`LessonSession` 繼續統一管理戰鬥時間與狀態；新增 `GameFlowController` 負責場景導覽，不建立第二套 Esc 或時間控制迴圈。一般升級選單不能被 Pause／Resume 解除；血月沿用玩家先前要求的戰鬥側欄升級。

## L1 / Lesson03：受擊與死亡回饋

| 頁 | 教材內容 | 實作與核對位置 |
|---|---|---|
| 1 | 閃白、數字、死亡視覺 | Course1214 三個獨立回饋元件 |
| 2 | 保留投射物、狀態、經驗與能力 | 原有攻擊／能力程式沿用，僅擴充傷害事件 |
| 3 | Damaged 必須早於 Died | EnemyUnit.TakeDamage；死亡前通知、池回收後殘影獨立存活 |
| 4 | 不對死亡敵人本體縮放 | DeathVisual 為獨立實例 |
| 5 | EnemyUnit 與三個類別 | EnemyUnit、EnemyHitFeedback、DamageNumber、DeathVisual |
| 6 | 真實傷害與過量傷害 | 只發送正數 actualDamage；致死顯示剩餘生命 |
| 7 | 每實例閃白、連續受擊與重設 | MaterialPropertyBlock、不修改共用材質；停用還原並 Kill tween |
| 8 | TMP 數字上升、淡出、面向鏡頭 | DamageNumber，0.65 秒上升 1 公尺 |
| 9 | 純視覺死亡 Prefab | 無 AI、Collider、Rigidbody、EnemyUnit、PoolMember |
| 10 | DOTween 與 TMP Essentials | 沿用官方 DOTween；匯入已安裝 UGUI 隨附 TMP Essentials |
| 11 | 置中 3D TMP Prefab | DamageNumber_v13.prefab，LiberationSans SDF |
| 12 | 模型死亡殘影 | 三款 DeathVisual_v13，0.3 秒縮小；複製當前骨架姿勢與頭目尺寸 |
| 13 | 敵人根節點配置 | Enemy_v13.prefab 的 EnemyHitFeedback，URP _BaseColor |
| 14 | Inspector 參數 | flashDuration、numberOffset、rise、duration 與 Prefab 參照 |
| 15 | 普通、連擊、致死、池重用 | Course1214Verification；前版能力驗證另跑 |
| 16 | 可調參數 | 序列化欄位與 Min 範圍 |
| 17 | 保留物件池 | 敵人立即回收；視覺另設 72 個數字／32 個殘影上限 |

## L2 / Lesson05：完整遊戲流程

| 頁 | 教材內容 | 實作與核對位置 |
|---|---|---|
| 1 | 標題、暫停、結算與重玩 | TitleMenu、GameFlowController、SurvivorInterface |
| 2 | 保留 GameOver、死亡、獎勵佇列 | 原 LessonSession 與 GameManager 管理，不繞過既有事件 |
| 3 | Title / Playing / Paused / Result | 獨立標題場景與原狀態機；升級仍有專屬狀態 |
| 4 | 時間與升級優先順序 | 同一 LessonSession；重載先恢復時間 |
| 5 | 兩個流程元件與 KillCount | TitleMenu、GameFlowController、GameManager.KillCount |
| 6 | 真實擊殺與 EXP | 同一有效死亡路徑遞增計數，原每怪 1 EXP 保留 |
| 7 | 標題載入與場景檢查 | CanStreamedLevelBeLoaded、StartFromTitle 一次性旗標 |
| 8 | Esc 暫停、UGUI 不依賴 timescale | 原 Input System 與原生 UGUI |
| 9 | 排除暫停的時間、死亡優先 | 原 SurvivalTimer／LessonSession 結算 |
| 10 | 唯一場景名與標題優先 | Nightfall_Title_v13、Nightfall_v13；BuildSettings 第 0、1 項 |
| 11 | 標題 Overlay Canvas 與開始按鈕 | TitleMenu.Awake 動態建立、onClick 接線 |
| 12 | 暫停繼續與重玩 | 既有按鈕沿用，增加返回標題 |
| 13 | 結算 Text 與兩個按鈕 | 既有 Legacy Text 統計，重玩及返回標題並排 |
| 14 | 管理器不放在面板內 | 掛在常駐啟用的 curriculum systems 根物件 |
| 15 | 凍結戰鬥且不能解除升級 | 受控 Play Mode 驗證、既有狀態守衛 |
| 16 | 重玩清空／返回標題 | 重新載入場景，SceneJourney 跨場景檢查 |
| 17 | 保留前課能力與抽獎權重 | 沿用 Rewards_v12、PlayerAbilities、加權共用升級池 |

## 資源與驗證

來源壓縮檔 SHA256：

- L1：`94FD1BAA17F5F715121F3FB14D91A991916B1FF51295D371DFD9EEAADDE975AD`
- L2：`40672F3A55992547A7289CDCF22FE23C4D99BD99BFB1B92A12B3F5DD5C485331`

原始教材與解壓資料保存在工作區 `artifacts/course1214-source-review`，不加入遊戲儲存庫。變更前原始碼與說明副本位於 `Documentation/Backup_v12_20261214`。TMP Essentials 保留其字型授權。

本輪證據見 `NightfallVerification/V13/Validation-summary.json`。初次匯入 TMP 是非同步操作，第一次建置在字型尚未匯入時中止，原錯誤紀錄保留；完成官方內附資源匯入後重新建置與驗證。這些是受控 Play Mode 與場景往返檢查，未宣稱完成自然五分鐘遊玩或獨立執行檔驗證。
