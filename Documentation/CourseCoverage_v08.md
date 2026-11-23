# NIGHTFALL v08：20261123 教材對照

來源：`Unity6_3D_20261123.pptx`（實際 40 頁）與同名 ZIP 的七個附件。頁碼以下依實際頁序，投影片印刷頁碼不連續，最後印為 49。原檔保留於上課教材；工作區分析副本在 `tools/CourseAudit1123`，沒有覆蓋既有系統或直接匯入同名全域類別。

## 功能對照

| 實際頁碼 | 教材內容 | v08 對應 |
|---|---|---|
| 1–3 | 沿用 EXP、玩家、武器、物件池與遊戲流程 | `PlayerExperience` 不改寫；只在 `PlayerUnit` 加通知，沿用現有本局與死亡流程 |
| 4、16–21、37 | Inspector 可調生命 +20、傷害 +2、移速 +0.5 | 玩家根物件 `PlayerUpgradeStats`，三項 Delta、傷害加成與重複選擇 |
| 5–6 | 戰鬥中的升級浮層，結果頁分離 | 原生 `SurvivorInterface` 的 Level up 面板與 Results 面板各自控制；戰鬥 HUD 保留 |
| 7、11 | `PlayerUnit.LevelChanged`，連升多級逐級通知 | `PlayerUnit.AddExperience` 先記錄原等級，再依每個新等級發出事件 |
| 8、23–35 | 待選佇列，一次選一項、全部選完才恢復 | `LevelUpRewardController.PendingRewards`，所有獎勵共用同一份佇列 |
| 9、30–34 | 記錄並恢復先前 TimeScale | 控制器保存 `PreviousTimeScale`；測試以 0.4 倍速度驗證，未寫死 1 |
| 10 | 屬性與 UI 流程分工 | `PlayerUpgradeStats` 計算屬性，`LevelUpRewardController` 管理通知、待選與暫停；Session 協調原法術升級 |
| 12 | MoveSpeed 與非負設定接口 | 原 `PlayerMovement` 補唯讀 MoveSpeed，沿用既有 SetMoveSpeed／重力／CharacterController |
| 13–15 | 子彈傷害接口、發射時取模板加成、池化不累加 | `Projectile.Damage/SetDamage`，`WeaponSlot.Fire` 每次成功取出子彈後重新設定；模板與在飛行子彈不追溯修改 |
| 22、27–29、38–39 | 三個原生按鈕與事件，不重複綁定 | 沿用原生三個 Upgrade Button，各有單一選擇入口；控制器在啟用中的本局物件，銷毀時解除訂閱 |
| 35–36 | Game Over 優先，清待選且不解除結果暫停 | `GameManager.GameOverStarted`、`LessonSession.Finish`、控制器 Cancel；死亡與勝利都清空佇列 |
| 40 | 完整升級通知、三選一、暫停恢復與結果整合 | v08 場景及 `Course1123Verification`，加上原戰鬥、技能與 11/09 成長／計時回歸 |

## 與 NIGHTFALL 既有功能整合

本遊戲已有 14 種法術／被動升級，因此升級時提供「法術強化」與「基礎屬性」兩個分類。每個分類顯示三個選項，每次選擇只扣一份升級獎勵。分類切換不改變待選數，也不重抽法術；下一份獎勵才產生新的法術候選。

基礎屬性固定為教材三項，可重複選取。原有法術強化中的生命復甦、百分比移速與魔彈威力仍維持原效果。兩類移速會在實際 `PlayerMovement.MoveSpeed` 上組合，不會互相覆蓋。

投射物最終傷害為 `(模板基礎傷害 + DamageBonus) × 原有 DamageMultiplier`。基本傷害加成只套用未來新發射的魔彈；原有倍率仍影響原法術系統。基礎屬性不會額外發給第二份法術獎勵。

教材的 GamePhaseController 對應本專案既有 `LessonSession` 流程，沒有再建立互相競爭的階段控制器。`Phase.Upgrade` 是既有的戰鬥內暫停子狀態，不是 Result；沒有 Game Over、存檔或敵人重建副作用。

升級事件會同步暫停。敵人死亡事件鏈的後半段仍能登記同一個致死一擊，避免剛好升級的那次擊殺少算。頭目致死一擊會優先進入勝利並清除剛產生的待選獎勵。

## 驗證與保留範圍

結果放在 `NightfallVerification/V08`。`Course1123-*.txt` 驗證新教材規則；其他報告分別驗證既有戰鬥、技能、成長與計時。UI 截圖採實際 Unity 狀態，使用受控 EXP 與死亡以檢查畫面，不代表自然升級或完整生存遊玩。

v08 使用獨立場景 `Assets/Nightfall/Lessons/Generated/Nightfall_v08.unity`。舊場景與原素材保留，修改前來源備份於 `Documentation/Backup_v07_20261123`。教材 PPTX／ZIP 不放進 GitHub；專案說明與功能對照隨專案提交。
