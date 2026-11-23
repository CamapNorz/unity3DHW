# NIGHTFALL v04：全部教材功能對照

核對範圍：6 份 PPTX，合計 240 頁。教材原檔未修改。

實作場景：`Assets/Nightfall/Lessons/Generated/Nightfall_v04.unity`。程式：`Assets/Nightfall/Lessons/Scripts`。

## 對照規則

採用後續教材的最終架構：初期 Destroy 敵人的示範，依 10/12 課程改為物件池回收；初期重排全部地板，依障礙物教材改為保留世界格子的 Dictionary。它們是前後版本，不同時啟用互相衝突的舊方法。

Unity ID／Hub 登入、安裝 IDE、Rider Trust、建立資料夾與按鈕位置是製作環境／操作說明，不是遊戲內功能；不會在遊戲中新增登入或編輯器介面。既有 Unity 6／URP、場景、C# 檔案和已匯入資源沿用。示範 Cube 和 characterMedium 以現有 Medea／怪物骨架模型替代。

教材 EXP 規則優先於舊版魂珠經驗值：每擊殺固定1 EXP，魂珠補1HP、寶箱補35HP，不額外發EXP。三選一七種升級、透視鏡頭、五分鐘頭目流程保留。

## 功能與實作位置

| 教材 | 頁碼 | 功能／驗收 | v04 對應 |
| --- | --- | --- | --- |
| 20260914.pptx | 16-21 | WASD、XZ 位移、斜向正規化、CharacterController、重力、接地與地面 Collider | PlayerMovement / CharacterController / Ground Prefab |
| 20260921.pptx | 14-18 | Input System 輸入與移動 | PlayerMovement |
| 20260921.pptx | 19-24 | 直接子武器槽的圓周等距排列、半徑、高度、起始角度與朝外旋轉 | WeaponSlotController |
| 20260921.pptx | 25-32 | 每槽子彈模板、FirePoint、冷卻、射程、Enemy Tag、最近目標、Rigidbody.linearVelocity | WeaponSlot / Projectile |
| 20260921.pptx | 33-36 | 3D Collider、Enemy Tag 與自動射擊命中鏈 | Enemy Prefab / WeaponSlot / Projectile |
| 20260921.pptx | 37-52,77-83 | Singleton、Player 引用、HashSet 敵人註冊表、重複註冊防護、停用後取消註冊 | GameManager / EnemyMovement |
| 20260921.pptx | 53-64 | Status 純數值、Unit 作為外部入口、傷害／治療／滿血重設、Died 只通知一次 | PlayerStatus / EnemyStatus / PlayerUnit / EnemyUnit |
| 20260921.pptx | 65-68 | 碰撞／Trigger 接觸攻擊、冷卻、雙向傷害 | EnemyAttackModule / Projectile |
| 20260921.pptx | 69-76 | 共用死亡模組與事件解耦；後續課程的池化取代一般敵人 Destroy | DeadModule |
| 20261005.pptx | 1-18,20 | 骨架模型、Player 的實際 controller.velocity、Enemy 的 linearVelocity、水平速度門檻、平滑轉向 | PlayerMovementAnimation / EnemyMovementAnimation |
| 20261005.pptx | 7-9,11-13,16 | 循環 Idle／Run、只有兩個 Animator State、零 Parameter／Transition、C# CrossFadeInFixedTime | 四個 v04 Animator Controller |
| 20261005.pptx | 19 | URP 材質／貼圖綁定；採現有角色與寶箱資源，非照搬教材示範模型 | v04 角色材質 / 原有 Chest Prefab _BaseMap |
| 20261005.pptx | 21-29 | 固定角度追蹤、Awake 記錄初始 Offset、LateUpdate 平滑追蹤、Inspector Target／Follow Speed | CameraFollow / 透視 Main Camera |
| 20261005.pptx | 30-39 | Ground Prefab、Collider、固定地板池、正負座標格子、跨格更新、無地板數量成長 | InfiniteGroundController |
| 20261012.pptx | 1-16 | 玩家周圍方形邊緣生成、有效地板 Bounds、邊距、間隔／批量／同時上限、超界回收 | EnemySpawner |
| 20261012.pptx | 6,9-12,16 | Enemy Queue 預建30／最多40、Activate／Recycle、滿血、速度清零、重複啟停註冊 | EnemyPool / EnemyPoolMember |
| 20261012.pptx | 17-26 | 共用 ProjectilePool、按模板分子池、Prepare／Spawn／Recycle、武器槽底下停用模板 | ProjectilePool / 兩個 WeaponSlot |
| 20261012.pptx | 27-35 | 子彈命中／超時回池、所屬池追蹤、避免重複回收、敵人死亡旗標／攻擊冷卻／動畫快取重設 | Projectile / DeadModule / EnemyAttackModule / EnemyMovementAnimation |
| 20261012.pptx | 36-39 | 生成與回收整合、Inspector 調參與容量統計 | 完整 v04 場景 / LessonVerification |
| MultiPrefab_Obstacle_Lesson.pptx | 1-15 | Inspector 多候選清單、至少3種不同 Prefab、同節點只顯示1種、等機率、空值與重複候選忽略 | GroundObstacleNode / Memorial, BrokenColumn, AshTree |
| MultiPrefab_Obstacle_Lesson.pptx | 14-16 | TileSize／EdgePadding 限制位置、RandomYaw、固定 RandomSeed、世界格子往返一致、每種類快取 | GroundObstacleNode |
| MultiPrefab_Obstacle_Lesson.pptx | 17-22 | 內圈2與預載1分離、Dictionary 保留重疊格子、只回收離開外圈、先配置後顯示、Gizmos | InfiniteGroundController / 49 tiles / 80m combat bounds |
| MultiPrefab_Obstacle_Lesson.pptx | 23-28 | 種類、邊距、種子可在 Inspector 修改；任意長度候選清單可加入第四種；回頭穩定、快取有界 | LessonVerification / Ground Prefab ObstacleNode |
| Unity3D_HP_EXP.pptx | 1-9 | 每真正擊殺 +1 EXP；離場回收 +0；首次5、後續 ceil(前次×1.1)、超額保留 | GameManager / PlayerExperience |
| Unity3D_HP_EXP.pptx | 10-15 | PlayerExperience 掛 Player、Unit 提供等級與EXP、GM 監聽 Died，無重複死亡發獎 | PlayerExperience / PlayerUnit / GameManager |
| Unity3D_HP_EXP.pptx | 16-20 | Screen Space Overlay Canvas、唯讀0～1 HP／EXP Slider、Legacy HP／EXP／Level Text、UI只讀數值 | PlayerHUD / PlayerCanvas |
| Unity3D_HP_EXP.pptx | 21-25 | 敵人 Prefab 的 World Space Canvas、獨立 HP Slider、朝向 Camera、回池再出現滿血 | EnemyHealthUI / Enemy Prefab |
| Unity3D_HP_EXP.pptx | 26-30 | 第5隻 Lv.2 0/6、第11隻 Lv.3 0/7、碰撞扣血、回收不給EXP | LessonVerification |

## 驗證與範圍

Play Mode 證據存於 `NightfallVerification/CourseAudit_v04/PlayMode-*.txt`，依時間建立獨立紀錄。最新完成且沒有 FAIL 的紀錄才代表本版驗收。

測試包含真實 Input System 移動、實際骨骼動畫、Rigidbody 子彈碰撞／接觸傷害、擊殺EXP、原生Slider更新、回收重設、障礙物碰撞、區塊往返、物件池容量、七種升級、頭目、死亡及重開。Boss 倒數採縮短時間測流程，並非完整五分鐘平衡實玩。

教材明確未處理的障礙物尋路、權重／稀有度、同一節點同時多種障礙物，沒有列為缺漏。一般敵人沿用教材直接追蹤，可能被實體障礙物阻擋。沒有新增未要求的外部帳號、套件安裝或檔案刪除。

## 全部投影片索引（防止漏檔／漏頁）

### 20260914.pptx — 21 頁

SHA-256：`d06cedfaf85e755d4b9427f1ade0d17aec8256a592e2a670b1a1343a9dc0802d`

- p.1 [環境／操作基礎] UNITY 6 / 3D 遊戲專案 / 基礎實作
- p.2 [環境／操作基礎] 本節課程目標 / 以實際操作完成第一個 3D 場景，並建立最基本的角色移動控制。 / 完成流程
- p.3 [環境／操作基礎] 1. 建立 Unity ID / 第一次使用 Unity 時，先由官方網站進入帳號登入或建立帳號頁面。 / 操作畫面
- p.4 [環境／操作基礎] 2. 由 Unity Hub 建立新專案 / 登入 Unity Hub 後，由「專案」頁面建立本節課程使用的專案。 / Unity Hub
- p.5 [環境／操作基礎] 3. 選擇 Universal 3D 並建立專案 / 本節統一使用 Universal 3D 模板，完成專案名稱與儲存位置設定後建立專案。 / New Project
- p.6 [環境／操作基礎] 4. 認識 Unity Editor 主要介面 / 先辨識本節實作會使用的四個主要區域，後續操作會反覆使用這些視窗。 / Editor
- p.7 [環境／操作基礎] 5. 匯入課程提供的自訂 Package / 使用 .unitypackage 匯入課程所需檔案，匯入前先確認內容，再執行 Import。 / Assets
- p.8 [環境／操作基礎] 6. 儲存場景 / 開始建立物件前先保存場景，後續操作使用同一份 Scene 檔案。 / 實作步驟
- p.9 [環境／操作基礎] 7. 建立地面 Ground / 建立 Plane 作為角色移動的地面，並將物件重新命名為 Ground。 / Hierarchy
- p.10 [環境／操作基礎] 8. 建立 Player Cube / 建立 Cube 作為本節課程的 Player，並將物件重新命名為 Player。 / Hierarchy
- p.11 [環境／操作基礎] 10. 建立 Scripts 資料夾 / 將程式檔案集中放在 Scripts 資料夾，方便課堂操作與檔案管理。 / Project
- p.12 [環境／操作基礎] 10. 建立 PlayerMovement.cs / 在 Scripts 資料夾內建立 MonoBehaviour Script，並命名為 PlayerMovement。 / Project
- p.13 [環境／操作基礎] 11. 設定 Unity 預設程式編輯器 / 指定 Unity 開啟 C# 腳本時使用的 IDE。 / Preferences
- p.14 [環境／操作基礎] 12. 第一次使用 Rider 開啟專案 / 第一次由 Unity 開啟 Rider 時，可能出現專案信任確認視窗。 / Rider
- p.15 [環境／操作基礎] 13. 開啟 PlayerMovement.cs / 在 IDE 中確認 PlayerMovement.cs 已開啟，後續修改與說明皆以此檔案為主。 / C#
- p.16 [移動／接地驗收] 14. PlayerMovement.cs 基本作用 / 本節先掌握鍵盤輸入、水平移動、角色位移與重力四項功能。 / PlayerMovement.cs
- p.17 [移動／接地驗收] 15. 加入 Character Controller / Player 需具備 Character Controller，腳本才可使用其移動與碰撞功能。 / Inspector
- p.18 [移動／接地驗收] 16. 將 PlayerMovement 掛載至 Player / 把 PlayerMovement 加入 Player，使 Cube 具備鍵盤移動功能。 / Inspector
- p.19 [移動／接地驗收] 17. 進入 Play Mode 測試 WASD / 完成設定後執行場景，確認 Cube 可以在 Ground 上移動。 / 測試
- p.20 [移動／接地驗收] 18. 常見問題檢查 / 若 Player 無法移動，可依下列順序確認設定。 / 常見問題
- p.21 [移動／接地驗收] 19. 本節完成項目 / 完成下列項目後，即完成本次 3D 專案基礎實作。 / 驗收清單

### 20260921.pptx — 83 頁

SHA-256：`f815845e3ac479a59a42423a50d5f16ae4fefd0c5dd3a1aa95dc097f0a722ca4`

- p.1 [移動基礎] UNITY 6 / 3D 遊戲專案 / 基礎實作
- p.2 [移動基礎] 1. 本節課程目標 / 由 Unity 專案建立一路完成到 WeaponSlot 自動索敵與發射。 / 完成流程
- p.3 [移動基礎] 2. 建立 Unity ID / 第一次使用 Unity 時，先完成帳號與 Unity Hub 登入。 / 操作
- p.4 [移動基礎] 3. 由 Unity Hub 建立新專案 / 登入 Unity Hub 後，由 Projects 頁面建立本節課程專案。 / Unity Hub
- p.5 [移動基礎] 4. 選擇 Universal 3D 並建立專案 / 本教材使用 Universal 3D 建立練習專案。 / New Project
- p.6 [移動基礎] 5. 認識 Unity Editor 主要介面 / 後續操作會反覆使用 Scene、Hierarchy、Inspector、Project 與 Console。 / Editor
- p.7 [移動基礎] 6. 匯入課程提供的自訂 Package / 若教師有提供 .unitypackage，先完成匯入再開始建立物件。 / Assets
- p.8 [移動基礎] 7. 儲存場景 / 開始建立 Player 前先建立 Scenes 資料夾並保存 Main.unity。 / 實作步驟
- p.9 [移動基礎] 8. 建立 3D Player / 以 3D Cube 作為最小可操作的 Player 測試物件。 / Hierarchy
- p.10 [移動基礎] 9. 加入 CharacterController / PlayerMovement 會透過 CharacterController.Move 控制位移，並自行處理重力。 / Inspector
- p.11 [移動基礎] 10. 建立 Scripts 資料夾 / 將本節所有程式檔案集中管理。 / Project
- p.12 [移動基礎] 11. 建立 PlayerMovement.cs / 先完成最基本的 WASD 玩家移動。 / Project
- p.13 [移動基礎] 12. 設定 Unity 預設程式編輯器 / 指定 Unity 開啟 .cs 檔案時使用的 IDE。 / Preferences
- p.14 [移動基礎] 13. PlayerMovement.cs 基本作用 / 3D 版本以 XZ 平面移動，Y 軸保留給重力。 / PlayerMovement.cs
- p.15 [移動基礎] 14. PlayerMovement.cs 完整程式碼 1 / 2 / 初始化 CharacterController、移動速度與重力。 / using UnityEngine;
- p.16 [移動基礎] 15. PlayerMovement.cs 完整程式碼 2 / 2 / 讀取 WASD，轉成 XZ 位移並套用重力。 / }
- p.17 [移動基礎] 16. 將 PlayerMovement 掛載至 Player / 完成 CharacterController 與移動腳本設定。 / Inspector
- p.18 [移動基礎] 17. 進入 Play Mode 測試 WASD / 先確認玩家移動正常，再開始加入武器系統。 / 測試
- p.19 [武器與投射物] 18. 建立 WeaponSlotController / 負責管理 Player 底下所有 WeaponSlot 的位置。 / Hierarchy
- p.20 [武器與投射物] 19. WeaponSlotController 的排列規則 / 所有直接子物件中的 WeaponSlot 會平均分配在 XZ 平面的圓周上。 / Layout
- p.21 [武器與投射物] 20. WeaponSlotController.cs 完整程式碼 1 / 3 / 欄位、生命週期與重新整理時機。 / using System.Collections.Generic;
- p.22 [武器與投射物] 21. WeaponSlotController.cs 完整程式碼 2 / 3 / 收集直接子物件 Slot，並計算 XZ 圓周位置。 / {
- p.23 [武器與投射物] 22. WeaponSlotController.cs 完整程式碼 3 / 3 / 套用 Slot 朝外旋轉，使用 Quaternion.LookRotation。 / public void ApplyLayout()
- p.24 [武器與投射物] 23. 建立 WeaponSlot 子物件 / 每一個 Slot 都會獨立搜尋敵人與發射 Projectile。 / Hierarchy
- p.25 [武器與投射物] 24. 建立 Projectile Template / WeaponSlot 會複製自己底下的 Projectile GameObject 作為發射物。 / Hierarchy
- p.26 [武器與投射物] 25. Projectile.cs 的責任 / Projectile 管理自己的命中、傷害與生命週期；飛行初速度由 WeaponSlot 設定。 / Projectile
- p.27 [武器與投射物] 26. Projectile.cs 完整程式碼 1 / 2 / 初始化 Rigidbody、生命週期與碰撞入口。 / using UnityEngine;
- p.28 [武器與投射物] 27. Projectile.cs 完整程式碼 2 / 2 / 命中 EnemyUnit、送出傷害並終止投射物。 / Terminate();
- p.29 [武器與投射物] 28. WeaponSlot.cs 的責任 / 搜尋射程內最近的 Enemy，建立 Projectile 並設定初速度。 / WeaponSlot
- p.30 [武器與投射物] 29. WeaponSlot.cs 完整程式碼 1 / 3 / 欄位、攻擊冷卻與 Update 流程。 / using UnityEngine;
- p.31 [武器與投射物] 30. WeaponSlot.cs 完整程式碼 2 / 3 / 使用 Physics.OverlapSphere 搜尋最近 Enemy。 / Transform target = FindNearestTarget();
- p.32 [武器與投射物] 31. WeaponSlot.cs 完整程式碼 3 / 3 / 生成 Projectile、設定方向、速度並驗證模板。 / }
- p.33 [武器與投射物] 32. 建立 Enemy 並設定 Tag / WeaponSlot 的索敵是否成功，最重要的是 Enemy Tag 與 3D Collider。 / Enemy
- p.34 [武器與投射物] 33. 完整 Hierarchy 與測試流程 / 完成後應能從移動一路測試到自動索敵與 Projectile 命中。 / Final
- p.35 [武器與投射物] 34. 常見問題檢查 / 遇到問題時由最基礎的編譯、3D Physics、Tag 與 Inspector 參考逐項排除。 / Troubleshooting
- p.36 [武器與投射物] 35. 本節完成項目 / 完成下列項目後，即完成本次 3D 基礎自動射擊實作。 / 驗收清單
- p.37 [Unit／Status／Module 架構] UNITY 6 / 第二節課程 / 單位與戰鬥系統
- p.38 [Unit／Status／Module 架構] 第二節 1. 從第一節的成果開始 / 第一節已經建立「玩家移動 → 自動索敵 → 投射物」的單向戰鬥鏈。 / 回顧
- p.39 [Unit／Status／Module 架構] 第二節 2. 從需求一路推演，而不是直接堆功能 / 每新增一個需求，都會暴露上一層架構缺少的責任。 / 推演
- p.40 [Unit／Status／Module 架構] 第二節 10. 問題如何對應到新元件 / 不是先決定類別名稱，而是由問題反推最小責任。 / 設計決策
- p.41 [Unit／Status／Module 架構] 第二節 11. 最終架構圖 / 所有跨單位操作都經過 Unit；Status 不直接暴露給外部系統。 / Architecture
- p.42 [Unit／Status／Module 架構] 第二節 12. 架構規則：四層責任正式收斂 / 把前面的需求推演、重構理由與依賴整理正式收斂成可持續擴充的規則。 / 規則
- p.43 [Unit／Status／Module 架構] 第二節 13. EnemyMovement：追擊 Player / EnemyMovement 不再自己搜尋 Tag，而是向 GameManager 取得 PlayerUnit。 / Final
- p.44 [Unit／Status／Module 架構] 第二節 14. EnemyMovement.cs 完整程式碼 1 / 5 / Rigidbody 追擊、PlayerUnit 引用與 EnemyUnit 登錄。 / using UnityEngine;
- p.45 [Unit／Status／Module 架構] 第二節 14. EnemyMovement.cs 完整程式碼 2 / 5 / 程式碼續頁。 / ResolvePlayer();
- p.46 [Unit／Status／Module 架構] 第二節 14. EnemyMovement.cs 完整程式碼 3 / 5 / 程式碼續頁。 / if (GameManager.Instance == null)
- p.47 [Unit／Status／Module 架構] 第二節 14. EnemyMovement.cs 完整程式碼 4 / 5 / 程式碼續頁。 / {
- p.48 [Unit／Status／Module 架構] 第二節 14. EnemyMovement.cs 完整程式碼 5 / 5 / 程式碼續頁。 / private void StopHorizontalMovement()
- p.49 [Unit／Status／Module 架構] 第二節 15. GameManager：集中管理單位引用 / GameManager 持有 PlayerUnit，並保存目前已登錄的 EnemyUnit。 / Final
- p.50 [Unit／Status／Module 架構] 第二節 16. GameManager.cs 完整程式碼 1 / 3 / Singleton、PlayerUnit 引用與 EnemyUnit 登錄。 / using System.Collections.Generic;
- p.51 [Unit／Status／Module 架構] 第二節 16. GameManager.cs 完整程式碼 2 / 3 / 程式碼續頁。 / return;
- p.52 [Unit／Status／Module 架構] 第二節 16. GameManager.cs 完整程式碼 3 / 3 / 程式碼續頁。 / }
- p.53 [Unit／Status／Module 架構] 第二節 17. Status：只做數值計算 / PlayerStatus 與 EnemyStatus 不再 Destroy 物件，也不控制移動或其他 Component。 / Final
- p.54 [Unit／Status／Module 架構] 第二節 18. PlayerStatus.cs 完整程式碼 1 / 2 / 玩家生命值與數值計算。 / using UnityEngine;
- p.55 [Unit／Status／Module 架構] 第二節 18. PlayerStatus.cs 完整程式碼 2 / 2 / 程式碼續頁。 / return previousHealth - currentHealth;
- p.56 [Unit／Status／Module 架構] 第二節 19. EnemyStatus.cs 完整程式碼 1 / 2 / 敵人生命值與數值計算。 / using UnityEngine;
- p.57 [Unit／Status／Module 架構] 第二節 19. EnemyStatus.cs 完整程式碼 2 / 2 / 程式碼續頁。 / return previousHealth - currentHealth;
- p.58 [Unit／Status／Module 架構] 第二節 20. PlayerUnit / EnemyUnit：單位唯一窗口 / 外部系統不再直接碰 Status，而是把 Unit 當成 Facade。 / 流程
- p.59 [Unit／Status／Module 架構] 第二節 21. PlayerUnit.cs 完整程式碼 1 / 3 / 玩家單位 Facade、傷害入口與死亡事件。 / using System;
- p.60 [Unit／Status／Module 架構] 第二節 21. PlayerUnit.cs 完整程式碼 2 / 3 / 程式碼續頁。 / {
- p.61 [Unit／Status／Module 架構] 第二節 21. PlayerUnit.cs 完整程式碼 3 / 3 / 程式碼續頁。 / return;
- p.62 [Unit／Status／Module 架構] 第二節 22. EnemyUnit.cs 完整程式碼 1 / 3 / 敵人單位 Facade、傷害入口與死亡事件。 / using System;
- p.63 [Unit／Status／Module 架構] 第二節 22. EnemyUnit.cs 完整程式碼 2 / 3 / 程式碼續頁。 / {
- p.64 [Unit／Status／Module 架構] 第二節 22. EnemyUnit.cs 完整程式碼 3 / 3 / 程式碼續頁。 / return;
- p.65 [Unit／Status／Module 架構] 第二節 23. EnemyAttackModule：接觸玩家造成傷害 / EnemyAttackModule 判定碰撞，傷害仍然交給 PlayerUnit 處理。 / Final
- p.66 [Unit／Status／Module 架構] 第二節 24. EnemyAttackModule.cs 完整程式碼 1 / 2 / 碰撞判定、攻擊冷卻與 PlayerUnit.TakeDamage()。 / using UnityEngine;
- p.67 [Unit／Status／Module 架構] 第二節 24. EnemyAttackModule.cs 完整程式碼 2 / 2 / 程式碼續頁。 / TryAttack(other);
- p.68 [Unit／Status／Module 架構] 第二節 25. Projectile 與 EnemyUnit 的傷害鏈 / 第一節建立的 Projectile 現在正式接到 EnemyUnit。 / Final
- p.69 [Unit／Status／Module 架構] 第二節 26. DeadModule：統一死亡行為 / Player 與 Enemy 共用同一個死亡模組；它只做「收到死亡事件後刪除物件」。 / Final
- p.70 [Unit／Status／Module 架構] 第二節 27. DeadModule.cs 完整程式碼 1 / 3 / 監聽 Unit.Died，觸發後刪除所屬 GameObject。 / using UnityEngine;
- p.71 [Unit／Status／Module 架構] 第二節 27. DeadModule.cs 完整程式碼 2 / 3 / 程式碼續頁。 / enemyUnit.Died += HandleEnemyDeath;
- p.72 [Unit／Status／Module 架構] 第二節 27. DeadModule.cs 完整程式碼 3 / 3 / 程式碼續頁。 / {
- p.73 [Unit／Status／Module 架構] 第二節 28. 最終 Hierarchy / 完成後 Player 與 Enemy 的職責分層應該清楚可辨識。 / Final
- p.74 [Unit／Status／Module 架構] 第二節 29. 雙向傷害與死亡流程 / 兩個方向都只透過 Unit 送出傷害，死亡事件再交給 DeadModule。 / 流程
- p.75 [Unit／Status／Module 架構] 第二節 30. 常見問題：Player 不會受傷 / 優先確認攻擊模組是否真的存在，再往 Physics 設定檢查。 / Troubleshooting
- p.76 [Unit／Status／Module 架構] 第二節 31. 本節完成項目 / 完成後，第一節的射擊測試場景就具備最小完整戰鬥迴圈。 / 驗收清單
- p.77 [Unit／Status／Module 架構] 第二節 3. 功能已經能跑，為什麼還要重構？ / 第一版先驗證需求；當新需求開始互相影響，就進入整理責任的時機。 / 重構動機
- p.78 [Unit／Status／Module 架構] 第二節 4. 梳理架構前：每段代碼都合理，但依賴開始四散 / 問題不在「能不能跑」，而在某個規則改變時，需要一起修改多少地方。 / Before
- p.79 [Unit／Status／Module 架構] 第二節 5. 為什麼要拆這麼細？因為它們會因不同理由改變 / 拆分標準不是「功能名稱不同」，而是「未來改動的原因不同」。 / SRP
- p.80 [Unit／Status／Module 架構] 第二節 6. 梳理架構前 vs. 梳理架構後 / 功能沒有變多，但依賴方向從「彼此知道」變成「經過固定入口」。 / Before / After
- p.81 [Unit／Status／Module 架構] 第二節 7. 為什麼 GameManager 可以集中 Player 與 Enemy 引用？ / 因為這些資料屬於「場景級共同上下文」，不是某一隻 Enemy 或某一把武器的私有資料。 / GameManager
- p.82 [Unit／Status／Module 架構] 第二節 8. Singleton 單例模式是什麼？ / 讓場景中的 GameManager 有一個唯一、可被全域取得的入口：GameManager.Instance。 / Singleton
- p.83 [Unit／Status／Module 架構] 第二節 9. 代碼重點：讀懂這五個關係，就讀懂這次重構 / 完整代碼很多，但架構真正依賴的是幾個很小的入口。 / Code

### 20261005.pptx — 39 頁

SHA-256：`4987da78fcf8c2dc9116ccb9004b57fe7bb9021c794aa8c918ba4f06d851efcd`

- p.1 [Animator 動畫] UNITY 6 / 第三節課程 / 3D 人物動畫接入
- p.2 [Animator 動畫] 第三節 1. 本節實際完成內容 / 本節聚焦目前已完成的 3D 人物移動動畫，內容以 Idle / Run 的接入與控制流程為主。 / 完成內容
- p.3 [Animator 動畫] 第三節 2. 移動與動畫分開 / 原有移動程式維持既有責任；動畫腳本僅根據移動結果更新角色的視覺表現。 / 責任分離
- p.4 [Animator 動畫] 第三節 3. Player 目前的 Hierarchy / Player 的角色模型放在 VisualRoot 底下，Animator 位於模型子物件中。 / 實際場景
- p.5 [Animator 動畫] 第三節 4. Enemy 目前的 Hierarchy / Enemy 的視覺模型同樣放在 VisualRoot 下。 / 實際場景
- p.6 [Animator 動畫] 第三節 5. 移除 Player / Enemy 的原型外觀 / 完成 VisualRoot 與角色模型配置後，移除原型階段用來顯示方塊的 Mesh Filter 與 Mesh Renderer。 / VisualRoot 清理
- p.7 [Animator 動畫] 第三節 6. 編輯 Animator 使用的 Animation Clip / 角色模型完成配置後，先整理 Idle 與 Run 的動畫片段，再將兩個 Clip 放入 Animator Controller。 / Animation Clip
- p.8 [Animator 動畫] 第三節 7. Mesh.controller 目前只有 Idle 與 Run / Animator Controller 僅保留 Idle 與 Run 兩個 State，不設定 Parameter，也不建立 Idle ↔ Run Transition。 / 實際 Animator
- p.9 [Animator 動畫] 第三節 8. 使用 C# 直接控制 Animator State / 本節不使用 Speed、IsMoving 等 Parameter，也不設定 Transition 條件。 / 控制方式
- p.10 [Animator 動畫] 第三節 9. Player 的動畫資料來源 / PlayerMovement 先完成角色位移，PlayerMovementAnimation 再讀取 CharacterController.velocity 作為動畫判斷依據。 / Player
- p.11 [Animator 動畫] 第三節 10. PlayerMovementAnimation：先取得需要的元件 / Awake() 只做初始化：取得 CharacterController、Animator、轉向 Transform，以及 Idle / Run State Hash。 / Player Code
- p.12 [Animator 動畫] 第三節 11. PlayerMovementAnimation：判斷移動、轉向、切動畫 / LateUpdate() 讀取角色的實際水平速度，再決定播放 Idle 或 Run。 / Player Code
- p.13 [Animator 動畫] 第三節 12. Player 的轉向與動畫切換 / 角色朝水平移動方向平滑轉身，動畫則直接 CrossFade 到目標 State。 / Player Code
- p.14 [Animator 動畫] 第三節 13. Player 的完整流程 / 將程式流程整理後，可以分成四個主要步驟。 / Player Flow
- p.15 [Animator 動畫] 第三節 14. Enemy 的動畫資料來源 / EnemyMovement 先透過 Rigidbody 追蹤玩家，EnemyMovementAnimation 再讀取 linearVelocity 作為動畫判斷依據。 / Enemy
- p.16 [Animator 動畫] 第三節 15. EnemyMovementAnimation：核心程式 / Enemy 版本沿用與 Player 相同的動畫流程，主要差異是速度來源改為 Rigidbody.linearVelocity。 / Enemy Code
- p.17 [Animator 動畫] 第三節 16. Enemy 的完整流程 / Enemy 的動畫流程同樣可整理為四個主要步驟。 / Enemy Flow
- p.18 [Animator 動畫] 第三節 17. Player 與 Enemy 的共通動畫流程 / 兩者的動畫控制流程一致，主要差異在於取得速度的方式。 / 比較
- p.19 [Animator 動畫] 第三節 18. Enemy 模型目前使用的材質 / 動畫負責骨架姿勢；材質與貼圖負責模型最後的外觀。 / Enemy Material
- p.20 [Animator 動畫] 第三節 19. 本節完成項目 / 本節驗收範圍為目前已完成的 Idle / Run 移動動畫。 / 驗收清單
- p.21 [固定角度追蹤] UNITY 6 / 第四節課程 / Top-down 玩家追蹤鏡頭
- p.22 [固定角度追蹤] 第四節 1. 本節目標 / 建立固定俯視角度的追蹤鏡頭，讓 Player 移動時 Main Camera 持續跟隨。 / 完成內容
- p.23 [固定角度追蹤] 第四節 2. Top-down 鏡頭的控制方式 / Top-down 遊戲中，鏡頭保持固定俯視角度，只需要跟隨 Player 的位置。 / Camera Flow
- p.24 [固定角度追蹤] 第四節 3. CameraFollow 使用的資料 / CameraFollow 只需要追蹤目標與追蹤速度；鏡頭偏移直接由場景中的起始位置取得。 / CameraFollow
- p.25 [固定角度追蹤] 第四節 4. CameraFollow.cs：設定 Target 與 Offset / Awake() 確認 Target，並記錄 Main Camera 與 Player 的起始相對位置。 / Camera Code 1 / 2
- p.26 [固定角度追蹤] 第四節 5. CameraFollow.cs：在 LateUpdate() 跟隨 / Player 完成本幀移動後，再依照起始 Offset 更新 Main Camera 的位置。 / Camera Code 2 / 2
- p.27 [固定角度追蹤] 第四節 6. 將 CameraFollow 掛到 Main Camera / 先在 Scene 中調整鏡頭的俯視角度與距離，再將 CameraFollow 掛到 Main Camera。 / 設定步驟
- p.28 [固定角度追蹤] 第四節 7. 玩家移動後的鏡頭流程 / Player 完成本幀移動後，CameraFollow 再依照最新位置更新 Main Camera。 / Follow Flow
- p.29 [固定角度追蹤] 第四節 8. 測試與常見問題 / 進入 Play Mode 後，確認 Main Camera 能持續跟隨 Player，並保持固定的 Top-down 俯視角度。 / 驗收清單
- p.30 [無限地板] UNITY 6 / 第五節課程 / 無限地板生成
- p.31 [無限地板] 第五節 1. 本節目標 / 讓 Player 可以持續往任意方向移動，同時保持地板在鏡頭範圍內延伸。 / 完成內容
- p.32 [無限地板] 第五節 2. 將原本 Ground 製作成 Prefab / 先保留目前可正常行走的 Ground，再將它轉成可重複使用的 Prefab。 / 設定步驟
- p.33 [無限地板] 第五節 3. 無限地板的基本做法 / 地板不是無限制生成，而是將固定數量的 Ground 持續移到 Player 周圍。 / 運作方式
- p.34 [無限地板] 第五節 4. InfiniteGroundController 使用的資料 / InfiniteGroundController 需要知道地板 Prefab、單格尺寸，以及要追蹤的 Player。 / InfiniteGroundController
- p.35 [無限地板] 第五節 5. InfiniteGroundController.cs：欄位與更新時機 / 先保存 Ground、Tile Size、View Radius 與 Player，再於玩家跨格時更新地板。 / Ground Code 1 / 3
- p.36 [無限地板] 第五節 6. InfiniteGroundController.cs：建立固定數量 Ground / View Radius 決定需要幾格地板；例如 1 代表建立 3 × 3，共 9 個 Ground。 / Ground Code 2 / 3
- p.37 [無限地板] 第五節 7. InfiniteGroundController.cs：重新排列 Ground / Player 進入新的地板格後，將既有 Ground 重新排列到新的中心格周圍。 / Ground Code 3 / 3
- p.38 [無限地板] 第五節 8. 玩家移動後的 Ground 流程 / Player 可以持續往任意方向移動；每次跨入新的地板格時，Ground 會重新排列。 / Ground Flow
- p.39 [無限地板] 第五節 9. 設定與測試 / 進入 Play Mode 後，持續往不同方向移動 Player，確認鏡頭範圍內始終有 Ground。 / 驗收清單

### 20261012.pptx — 39 頁

SHA-256：`fc87ff67e6574343cb56b7bcb9feb1aca180c8889d6d49fd7fc85743369d47f4`

- p.1 [生成／敵人與子彈物件池] UNITY 6   |   3D TOP-DOWN   |   第六節課程 / 敵人池與投射物池 / 生成、發射與回收
- p.2 [生成／敵人與子彈物件池] UNITY 6   |   3D TOP-DOWN   |   第六節 / 本節學習目標 / 建立持續生成、共用投射物池與物件回收的完整流程。
- p.3 [生成／敵人與子彈物件池] UNITY 6   |   3D TOP-DOWN   |   第六節 / 目前場景的組成 / 先辨識角色、武器、地板及戰鬥功能的關係。
- p.4 [生成／敵人與子彈物件池] UNITY 6   |   3D TOP-DOWN   |   第六節 / 戰鬥流程如何串接？ / WeaponSlot 經由 GameManager 取得 ProjectilePool，命中交由 EnemyUnit 處理。
- p.5 [生成／敵人與子彈物件池] 第六節   |   敵人生成 / 敵人物件池與持續生成 / 從玩家周圍的方形邊緣反覆生成 Enemy，認識物件池的借出與回收。
- p.6 [生成／敵人與子彈物件池] UNITY 6   |   3D TOP-DOWN   |   第六節 / 認識 Object Pool / 物件池會保留暫時不用的物件，等下一次重複使用。
- p.7 [生成／敵人與子彈物件池] UNITY 6   |   3D TOP-DOWN   |   第六節 / 玩家周圍的生成位置 / EnemySpawner 使用玩家位置與 Spawn Radius 計算生成區域。
- p.8 [生成／敵人與子彈物件池] UNITY 6   |   3D TOP-DOWN   |   第六節 / 讀取目前地板範圍 / InfiniteGroundController.TryGetActiveGroundBounds() 回傳目前有效地板範圍。
- p.9 [生成／敵人與子彈物件池] UNITY 6   |   3D TOP-DOWN   |   第六節 / 檢查 Enemy Prefab / 敵人物件池使用原本的 Enemy Prefab。
- p.10 [生成／敵人與子彈物件池] UNITY 6   |   3D TOP-DOWN   |   第六節 / EnemyPoolMember：重複使用同一隻 Enemy / 敵人借出時恢復生命、清除速度，再啟用物件。
- p.11 [生成／敵人與子彈物件池] UNITY 6   |   3D TOP-DOWN   |   第六節 / EnemyPool：預先建立 Enemy / 在開場先建立固定數量並放入 Queue。
- p.12 [生成／敵人與子彈物件池] UNITY 6   |   3D TOP-DOWN   |   第六節 / EnemyPool：Spawn 與 Recycle / 同一個 Enemy 在 Queue 與 Scene 之間反覆切換。
- p.13 [生成／敵人與子彈物件池] UNITY 6   |   3D TOP-DOWN   |   第六節 / EnemySpawner：定時間隔與每次數量 / 每到生成間隔，依照場上剩餘名額，連續借出指定數量的敵人。
- p.14 [生成／敵人與子彈物件池] UNITY 6   |   3D TOP-DOWN   |   第六節 / Inspector：場景物件與引用 / GameManager 統一提供 EnemyPool、ProjectilePool 與 Player。
- p.15 [生成／敵人與子彈物件池] UNITY 6   |   3D TOP-DOWN   |   第六節 / Inspector：敵人持續生成參數 / 每次生成數量與場上總數上限要分開設定。
- p.16 [生成／敵人與子彈物件池] UNITY 6   |   3D TOP-DOWN   |   第六節 / EnemyMovement：啟用後重新登錄 / Enemy 每次借出都會重新加入 GameManager 的敵人清單。
- p.17 [生成／敵人與子彈物件池] 第六節   |   投射物池 / 共用 Projectile 物件池 / WeaponSlot 保留原本發射功能，ProjectilePool 由 GameManager 統一提供。
- p.18 [生成／敵人與子彈物件池] UNITY 6   |   3D TOP-DOWN   |   第六節 / WeaponSlot 如何發射？ / 透過既有的 WeaponSlot 控制索敵、射擊間隔和速度。
- p.19 [生成／敵人與子彈物件池] UNITY 6   |   3D TOP-DOWN   |   第六節 / 設定 Projectile Template / 每個 WeaponSlot 沿用自己的 Projectile Template。
- p.20 [生成／敵人與子彈物件池] UNITY 6   |   3D TOP-DOWN   |   第六節 / ProjectilePool 與多個 WeaponSlot / 一個 ProjectilePool 可以同時服務多個不同的 Projectile Template。
- p.21 [生成／敵人與子彈物件池] UNITY 6   |   3D TOP-DOWN   |   第六節 / ProjectilePool：依模板分類 / Dictionary 為每種 Projectile Template 保存自己的 Queue 與 HashSet。
- p.22 [生成／敵人與子彈物件池] UNITY 6   |   3D TOP-DOWN   |   第六節 / ProjectilePool.Spawn：按模板借出 / 以下節錄 Spawn() 依照指定模板取得可用投射物的流程。
- p.23 [生成／敵人與子彈物件池] UNITY 6   |   3D TOP-DOWN   |   第六節 / WeaponSlot：從 GameManager 取得 Pool / WeaponSlot 在 Start() 取得 GameManager 提供的共用池。
- p.24 [生成／敵人與子彈物件池] UNITY 6   |   3D TOP-DOWN   |   第六節 / WeaponSlot.Fire：取得並發射子彈 / 以下節錄 Fire() 計算方向、借出 Projectile 與設定飛行速度的流程。
- p.25 [生成／敵人與子彈物件池] UNITY 6   |   3D TOP-DOWN   |   第六節 / Inspector：共用 ProjectilePool 設定 / ProjectilePool 保留一份，由 GameManager 統一提供。
- p.26 [生成／敵人與子彈物件池] UNITY 6   |   3D TOP-DOWN   |   第六節 / 測試投射物借出 / 多個 WeaponSlot 使用同一個 ProjectilePool 也能正常射擊。
- p.27 [生成／敵人與子彈物件池] 第六節   |   回收與重設 / 命中、死亡與池化回收 / 檢查 Projectile 的生命週期及敵人重新生成時的狀態。
- p.28 [生成／敵人與子彈物件池] UNITY 6   |   3D TOP-DOWN   |   第六節 / Projectile 的生命週期 / 投射物啟用、飛行、命中及回收都由 Projectile 管理。
- p.29 [生成／敵人與子彈物件池] UNITY 6   |   3D TOP-DOWN   |   第六節 / Projectile：綁定所屬池 / 每顆投射物會保存建立它的 ProjectilePool。
- p.30 [生成／敵人與子彈物件池] UNITY 6   |   3D TOP-DOWN   |   第六節 / Projectile.Terminate()：結束投射物 / 停止 Rigidbody，將投射物送回 Pool。
- p.31 [生成／敵人與子彈物件池] UNITY 6   |   3D TOP-DOWN   |   第六節 / ProjectilePool.Recycle：停止並停用 / 結束使用的 Projectile 回到所屬模板子池。
- p.32 [生成／敵人與子彈物件池] UNITY 6   |   3D TOP-DOWN   |   第六節 / Projectile 如何造成傷害？ / Projectile.TryHit() 呼叫 EnemyUnit.TakeDamage()。
- p.33 [生成／敵人與子彈物件池] UNITY 6   |   3D TOP-DOWN   |   第六節 / DeadModule：敵人死亡回收 / DeadModule 根據是否屬於 EnemyPool，決定回收或刪除。
- p.34 [生成／敵人與子彈物件池] UNITY 6   |   3D TOP-DOWN   |   第六節 / DeadModule：重設死亡狀態 / 同一個 Enemy 再次啟用後，仍要能正常觸發死亡。
- p.35 [生成／敵人與子彈物件池] UNITY 6   |   3D TOP-DOWN   |   第六節 / 重複使用時重設計時與動畫 / 同一個 Enemy 再次借出時，接觸攻擊與 Animator 必須正常運作。
- p.36 [生成／敵人與子彈物件池] UNITY 6   |   3D TOP-DOWN   |   第六節 / 完整的生成與回收流程 / 觀察兩種物件池如何與原本的戰鬥腳本合作。
- p.37 [生成／敵人與子彈物件池] UNITY 6   |   3D TOP-DOWN   |   第六節 / 整體測試：從生成到回收 / Play 模式下依序確認移動、尋敵、傷害與回收。
- p.38 [生成／敵人與子彈物件池] UNITY 6   |   3D TOP-DOWN   |   第六節 / 常見問題與檢查方式 / 先讀 Console 的第一條錯誤，確認 Inspector 設定與腳本狀態。
- p.39 [生成／敵人與子彈物件池] UNITY 6   |   3D TOP-DOWN   |   第六節 / 完成成果 / 玩家可以自由移動、武器自動射擊，敵人持續生成並重複使用。

### MultiPrefab_Obstacle_Lesson.pptx — 28 頁

SHA-256：`a85b361e1d8f02cb00000e795825c20b6f9db756a09a2e5c0cebb395b06d7993`

- p.1 [多 Prefab 障礙物與預載] Unity 3D｜Top-down Survivor / 無限地形中的 / 障礙物預載系統
- p.2 [多 Prefab 障礙物與預載] 課程目標 / 完成後，你應該能做到什麼？ / 沿用無限地形系統，讓每個 ObstacleNode 從多個 Prefab 中抽選一種障礙物。
- p.3 [多 Prefab 障礙物與預載] 情境 / 玩家一直移動，障礙物不能突然出現 / 障礙物不是每幀都生成，而是在「新格子進入預載範圍」時準備。
- p.4 [多 Prefab 障礙物與預載] 既有程式 / 原本的地板排列有什麼問題？ / 原本 RefreshGround 每次跨格，會依序重新安排所有地板 Transform。
- p.5 [多 Prefab 障礙物與預載] 修改方向 / 使用世界格子座標管理地板 / 同一個世界格子，應該保持同一個地板物件，直到真正離開預載範圍。
- p.6 [多 Prefab 障礙物與預載] 兩層範圍 / 內圈與預載圈要分開 / 內圈保留實際需要的地板；外圈提前準備新的世界格子。
- p.7 [多 Prefab 障礙物與預載] 時序 / 先生成，後進入鏡頭 / 玩家跨過格子切換線以前，前方外圈就已經有障礙物。
- p.8 [多 Prefab 障礙物與預載] 格子示範 / 玩家向右跨一格時會發生什麼？ / 用世界座標追蹤地板，可以只處理左右兩側的變動。
- p.9 [多 Prefab 障礙物與預載] 實作流程 / 這一節使用兩個腳本 / 保留原有 EnemySpawner 與 TryGetActiveGroundBounds，不改動武器系統。
- p.10 [多 Prefab 障礙物與預載] 步驟 1 / 先建立多種障礙物 Prefab / 使用不同形狀，才能一眼確認系統確實在抽選不同的 Prefab。
- p.11 [多 Prefab 障礙物與預載] 步驟 2 / 在 Ground Prefab 加入 ObstacleNode / ObstacleNode 只負責選種類與決定位置；候選 Prefab 不必掛在 Hierarchy。
- p.12 [多 Prefab 障礙物與預載] 步驟 3 / 把多個 Prefab 放入候選清單 / Obstacle Prefabs 是 Inspector 中的清單，可設定任意多種 Prefab。
- p.13 [多 Prefab 障礙物與預載] 抽選規則 / 每次只隨機選擇一種 Prefab / 先從有效 Prefab 清單抽選，再計算該世界格子的位置。
- p.14 [多 Prefab 障礙物與預載] 生成範圍 / 抽選後，決定地板內的隨機位置 / 位置依地板 Tile Size 與 Edge Padding 計算，並不是整張地圖任意取點。
- p.15 [多 Prefab 障礙物與預載] 物件重用 / 依 Prefab 類型建立與快取障礙物 / 同一地板節點可能用過 Rock、Tree、Crate，但同一時間只顯示一個。
- p.16 [多 Prefab 障礙物與預載] 固定隨機 / 同一世界格子選到同一種障礙物 / 以世界格子座標作為隨機種子，讓來回移動時的配置保持一致。
- p.17 [多 Prefab 障礙物與預載] 步驟 4 / 設定 InfiniteGroundController / 保留原來的 Ground Prefab、Ground Y 與玩家 Target。
- p.18 [多 Prefab 障礙物與預載] 控制器核心 / 使用 Dictionary 保留世界格子 / 不要再讓所有地板跟著陣列索引重新排列。
- p.19 [多 Prefab 障礙物與預載] 回收規則 / 只回收離開預載外圈的格子 / 不要使用鏡頭邊界，直接把看不到的物件一律刪除。
- p.20 [多 Prefab 障礙物與預載] 生成規則 / 新地板啟用之前，先放好障礙物 / 先配置地板位置，再通知節點準備障礙物，最後顯示。
- p.21 [多 Prefab 障礙物與預載] 與原系統整合 / EnemySpawner 不需要修改 / 保留既有的 TryGetActiveGroundBounds(out Bounds) 方法。
- p.22 [多 Prefab 障礙物與預載] Scene 視窗 / 選取控制器，觀察 Gizmos / 程式會在 Scene 視窗畫出兩個線框，方便核對是否有足夠預載距離。
- p.23 [多 Prefab 障礙物與預載] 開始測試 / 測試 A：確認多種障礙物正常出現 / 先固定三種 Prefab，確認不同格子能抽到不同外觀。
- p.24 [多 Prefab 障礙物與預載] 移動測試 / 測試 B：向右走，然後折返 / 重點是「原來看得到的障礙物是否留在原地」。
- p.25 [多 Prefab 障礙物與預載] 常見錯誤 / 為什麼沒有抽到預期的障礙物？ / 先檢查候選清單，再檢查生成範圍與預載範圍。
- p.26 [多 Prefab 障礙物與預載] 課堂驗收 / 完成後請逐項確認 / 教師可依照以下項目確認每位學生的實作結果。
- p.27 [多 Prefab 障礙物與預載] 課後練習 / 只修改 Inspector，觀察結果 / 學生可以自己嘗試更換候選 Prefab，不需先修改程式碼。
- p.28 [多 Prefab 障礙物與預載] 本節總結 / 多 Prefab 障礙物預載的完整流程 / 一個節點管理多種候選 Prefab，結合世界格子與預載圈穩定運作。

### Unity3D_HP_EXP.pptx — 30 頁

SHA-256：`7095b0d3bd306f21ccbdeb3f2d4e98f42abf480514e9983fac8d8d3140e641ae`

- p.1 [HP／EXP／原生 UI] UNITY 3D ｜ TOP-DOWN SURVIVOR / HP 與 EXP / UI 系統
- p.2 [HP／EXP／原生 UI] 學習目標 / 完成這節課後，你可以做到 / 先完成畫面顯示，再讓 UI 接上遊戲的真實數值。
- p.3 [HP／EXP／原生 UI] 成果預覽 / 遊戲畫面上會看到什麼？ / 玩家 HUD 固定在畫面，敵人血條跟著角色移動。
- p.4 [HP／EXP／原生 UI] 課程流程 / 今天依序完成 4 個步驟 / 每完成一個階段就先進入 Play Mode 測試。
- p.5 [HP／EXP／原生 UI] 腳本分工 / 原有功能不需要重做 / 數值由 Status 計算，Unit 對外提供資訊，UI 只負責顯示。
- p.6 [HP／EXP／原生 UI] EXP 規則 / 只有擊殺敵人才會得到經驗值 / 每一隻敵人死亡時，玩家獲得 1 EXP。
- p.7 [HP／EXP／原生 UI] 等級規則 / EXP 門檻每級提高 10% / 使用向上取整數，避免出現小數 EXP。
- p.8 [HP／EXP／原生 UI] 成長表 / 先看前 8 次升級需要多少 EXP / 注意「本級需求」不是從開局累積的總 EXP。
- p.9 [HP／EXP／原生 UI] 練習 / 想一想：殺死 6 隻敵人後會怎樣？ / 玩家一開始 Lv.1，EXP 為 0/5。
- p.10 [HP／EXP／原生 UI] 01 / 先完成經驗值與擊殺計算 / 這個階段先不做畫面，只確認數值會正確成長。
- p.11 [HP／EXP／原生 UI] 步驟 1 / 新增 PlayerExperience.cs / 掛在 Player 上，負責保存等級與 EXP。
- p.12 [HP／EXP／原生 UI] 步驟 1 / AddExperience() 做了什麼？ / 每次收到 EXP，都要判斷是否跨過升級門檻。
- p.13 [HP／EXP／原生 UI] 步驟 2 / 更新 PlayerUnit.cs / 其他腳本透過 PlayerUnit 讀取玩家資訊。
- p.14 [HP／EXP／原生 UI] 步驟 3 / GameManager 監聽敵人死亡事件 / 原本的 EnemyMovement 已經負責註冊敵人，不用重做。
- p.15 [HP／EXP／原生 UI] 事件流程 / 從子彈命中到 EXP 增加 / 用原本的 Unit 與死亡事件，不改 WeaponSlot 的工作。
- p.16 [HP／EXP／原生 UI] 02 / 建立玩家 HUD / 在 Canvas 中建立 HP、EXP Slider 與舊版 Text 文字。
- p.17 [HP／EXP／原生 UI] 步驟 4 / 建立 Screen Space Canvas / 建立 Canvas，使用 Screen Space - Overlay；文字選 UI > Legacy > Text。
- p.18 [HP／EXP／原生 UI] 步驟 4 / 設定玩家 HP Slider / Slider 只負責顯示，不是玩家可以拖動的控制項。
- p.19 [HP／EXP／原生 UI] 步驟 4 / 設定 EXP Slider 與舊版 Text / EXP Slider 使用相同的 0～1 進度值。
- p.20 [HP／EXP／原生 UI] 步驟 4 / 將 UI 指定到 PlayerHUD / PlayerHUD 讀取 PlayerUnit，更新 Slider 與 Unity UI Text。
- p.21 [HP／EXP／原生 UI] 03 / 讓每一隻敵人都有血條 / 在敵人 Prefab 建立 World Space Canvas。
- p.22 [HP／EXP／原生 UI] 步驟 5 / 開啟 EnemyPool 使用的敵人 Prefab / 血條放在 Prefab 裡，敵人生成時會一起出現。
- p.23 [HP／EXP／原生 UI] 步驟 5 / 敵人血條的建議初始設定 / 這些是示範值，可依照敵人模型大小調整。
- p.24 [HP／EXP／原生 UI] 步驟 5 / EnemyHealthUI 讀取誰的血量？ / 不讓 UI 自己扣血；只讀取 EnemyUnit.HealthNormalized。
- p.25 [HP／EXP／原生 UI] PREFAB 與物件池 / 回收後再次生成，血條會怎樣？ / 沿用目前的 EnemyPool / EnemyPoolMember。
- p.26 [HP／EXP／原生 UI] 04 / 進入 Play Mode 驗收 / 先檢查 HP，再測 EXP 與升級，最後測物件池。
- p.27 [HP／EXP／原生 UI] 功能驗收 / 依序完成以下 8 項檢查 / 每一項通過再繼續下一項。
- p.28 [HP／EXP／原生 UI] 問題排查 / 出現問題時，先檢查這些地方 / 不要立刻重寫程式，先看 Inspector 和 Console。
- p.29 [HP／EXP／原生 UI] 課堂練習 / 獨立完成：確認第 11 隻擊殺後的狀態 / 先自己測試，再與預期結果比較。
- p.30 [HP／EXP／原生 UI] 本節總結 / HP 與 EXP UI 完成後的架構 / 遊戲規則、數值與 UI 各自管理，不互相取代。
