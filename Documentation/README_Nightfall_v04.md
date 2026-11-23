# NIGHTFALL v04 — 教材整合版

請使用 `Assets/Nightfall/Lessons/Generated/Nightfall_v04.unity`。

Unity 選單：**Nightfall Lessons → Open Nightfall v04**，按 Play 後點 Game 畫面，再按 Enter 或開始按鈕。

- WASD／方向鍵／手把左搖桿：移動。
- 武器自動選擇射程內最近敵人；兩個環狀武器槽使用不同子彈模板。
- 擊殺直接 +1 EXP；第一次升級需要5，後續 ceil(前次需求×1.1)。第5隻為 Lv.2、0/6；第11隻為 Lv.3、0/7。
- 升級後按 1、2、3 或點選卡片。保留七種原有升級。
- 魂珠補1HP，寶箱補35HP；不會重複發 EXP。
- Esc：暫停／繼續；死亡或勝利後 R：重新開始。
- 撐過五分鐘後出現 Night Lord，擊敗後獲勝。

## 教材對應

`CourseCoverage_v04.md` 包含6份教材、240頁的清單與頁碼索引，並按28組功能對照實作。

本版另用 `Nightfall.Lessons` namespace 實作教材的模組，不覆蓋原有 v03 的遊戲程式、模型或場景。部分基礎模組重用同工作區 hw1012 的現有實作，再接回 NIGHTFALL 的素材與規則。沒有修改 hw1012。

新增／補齊：CharacterController 重力與碰撞、Status／Unit／Module 分層、Rigidbody 戰鬥、EnemyPool、按模板區分的 ProjectilePool、敵人持續生成與離場回收、多 Prefab 障礙物與預載圈、Animator 的 Idle／Run 與 C# CrossFade、原生 HP／EXP Slider 與 Legacy Text、敵人 World Space 血條。

地面內圈半徑2、預載1圈，16公尺一格，總共49格重用；戰鬥範圍80×80公尺，不包含預載圈。敵人預建30、最多40；投射物每種預建24、上限80。Inspector 可調整生成數、頻率、射程、冷卻、障礙物候選清單、邊距、種子及其他教材參數。

主角、Warrok、Vampire、Mutant 與寶箱使用原先提供的資源。敵人模型隨波次變化，動畫 Controller 只有 Idle／Run，沒有 Parameter 或 Transition；角色實際速度決定姿勢與朝向。鏡頭保留透視，追蹤時不更改起始角度。

## 驗證

獨立測試紀錄：`NightfallVerification/CourseAudit_v04/PlayMode-*.txt`，每次執行保留不同時間戳；以最新完成且無 FAIL 的版本為準。實機測試透過 Input System 送入鍵盤狀態、跑 3D Physics、讀取實際骨骼與 Slider，並檢查重生、升級、勝敗和重開。

頭目時間測試採縮短倒數，沒有將它當成完整五分鐘實玩。測試遇到 Runtime Error 會另存對應 `Errors-*.txt`。舊測試的 FAIL 會保留，方便追查修正過程。

教材未包含障礙物尋路；敵人採直接追蹤，可能受到實體障礙物阻擋。教材的帳號／Hub／IDE 操作是製作環境說明，沒有放進遊戲 UI。早期教材的 Destroy／全地板重排示範，依後續教材改用池化與世界格子保留機制。

舊版 v01／v02／v03 及原始 assets 均保留，沒有刪除檔案。
