# NIGHTFALL v09：2026/11/30 可擴充獎勵系統

來源為 `Unity6_3D_ExpandableRewards_Lesson.pptx`（實際 43 頁）、`Unity6_3D_ExpandableRewards_Code.zip` 與 `Unity6_3D_Part2.zip`。頁碼以下依實際投影片順序，印刷頁碼最後為 45。原始教材未修改；工作區分析副本與抽取文字在 `tools/CourseAudit1130`，原 PPTX／ZIP 不放進 GitHub。

## 本版整合

原本固定三種基礎屬性改為「成長獎勵」分類，從 Inspector 指定的 ScriptableObject 資產抽出最多三種有效獎勵；原有法術分類仍可選，兩個分類共用每級一份獎勵。切換分類不重抽候選，也不多領獎勵。

| 預設資產 | 效果 |
|---|---|
| MaxHealth | 生命上限與目前生命各 +20 |
| Heal | 回復 30 HP；滿血不列入候選 |
| Damage | 未來發射的投射物額外傷害 +2 |
| MoveSpeed | 移動速度 +0.5 |
| AttackSpeed | 攻擊間隔乘 0.9 |
| AttackRange | 尋敵射程 +1 公尺 |
| ProjectileSpeed | 投射物速度乘 1.2 |
| ProjectileLifetime | 投射物存活時間乘 1.2 |
| WeaponSlot | 新增一個武器槽，包含開場槽位最多 8 個 |

資產位於 `Assets/Nightfall/Lessons/Generated/Rewards_v09`。百分比填 **10、20**，而不是 0.1、0.2。累積值由場景 `PlayerUpgradeStats` 保存，不回寫 ScriptableObject。

## 教材功能對照

| 實際頁碼 | 要求 | 實作 |
|---|---|---|
| 1–7 | 九種獎勵、有效性、可重複取得、同次不重複資產、1／2／0 選項 | `LevelUpRewardController.DrawChoices`；空值／重複引用排除，零候選安全結束佇列並恢復時間 |
| 8–10 | 多型基底與定義／本局資料分離 | `UpgradeReward`，抽象 Description／TryApply 與可覆寫 CanApply；獎勵標題、可選 Sprite |
| 11–14 | 八種數值獎勵、Delta 與條件 | `StatUpgradeReward`、`UpgradeStat`、`PlayerUpgradeStats` 的數值接口 |
| 15、25–27、36 | 武器槽獎勵、Prefab 有效性、最多 8 個與重新排列 | `WeaponSlotUpgradeReward`、`WeaponSlotController.TryAddSlot`、`WeaponSlot_v09.prefab` |
| 16–18 | 傷害／射程增量、攻速／彈速／壽命倍率 | `PlayerUpgradeStats`，攻速倍率下限 0.01 |
| 19–23 | 實際射擊間隔、搜尋範圍、發射速度及模板加成 | `WeaponSlot` 的有效數值與既有 Fire 流程 |
| 24 | SetLifetime 同步重設倒數；保留碰撞／回收 | `Projectile.Lifetime`／`SetLifetime`；每次發射重新讀模板值 |
| 28–34 | 佇列、篩選、抽取、失敗重抽、防重入、Game Over 優先 | 擴充原 `LevelUpRewardController` 與 `LessonSession` 協調，成功才記錄／消耗 |
| 35–38 | 建立資產、三個按鈕與 Inspector 接線 | v09 場景的九個獎勵引用、三張原生卡片；沿用單一選擇入口，未重複綁定 |
| 39 | 相同 Stat 的不同 Delta 資產可加入 | 測試以額外 Damage +5 資產驗證無需改控制器；可由 Create Asset 選單自行建立 |
| 40–41 | 複合獎勵子類別 | `ExampleCombinedReward` 與示範資產，傷害 +1／移速 +0.2，不加入預設九種 |
| 42 | 新戰鬥機制的擴充流程 | 保留擴充接口；教材明示穿透射擊尚未實作，未將此示意當成本次完成項目 |
| 43 | 保留既有模組、池化重設、新槽繼承及真實驗證 | 敵人／子彈池、原法術／技能及成長計時保留；Play Mode 紀錄另存 V09 |
| Part2 附件 | Icon、UpgradeRewardCard、Img_Icon／Text_Effort、卡片清除 | `UpgradeReward.Icon`、`UpgradeRewardCard`、既有三個升級按鈕上的卡片組件 |

## 卡片與圖示

每張卡片有 Button、`Img_Icon` 與 `Text_Effort`。`Bind` 會設定資產 Sprite、標題與效果文字；缺少 Sprite 時隱藏 Image，沿用 NIGHTFALL 的原生向量圖示。空卡片清除圖片與文字並停用互動；有效選項不足三種就隱藏多餘卡片。

原生 UI 在暫停期間仍能點選，數字鍵仍對應顯示的第 1／2／3 張卡。法術與成長分類的卡片可以來回切換，顯示內容不殘留。

## 加成與池化

- 傷害為 `(模板傷害 + DamageBonus) × 原有法術傷害倍率`。
- 攻擊間隔為 `max(0.01, 原有間隔 × AttackIntervalMultiplier)`；原有迅捷施法與新獎勵倍率分開累計。
- 射程為 `基礎射程 + RangeBonus`。
- 彈速與壽命從每個槽位／模板的基礎值乘上本局倍率，在新發射時設定。
- 已發射子彈不追溯更改。重用同一顆子彈時重新讀模板，避免加成堆到上次結果上。
- 新槽位擁有自己的 FirePoint 與停用的 Projectile 模板，使用原有共用 ProjectilePool；場上所有槽位共享玩家本局加成。
- 槽位達 8、Prefab 未設定／停用／缺少有效投射物時，槽位獎勵不進候選池。生成後沿既有半徑等角度排列。

## 擴充方式

1. 在 Project 選擇 **Create → Survivor → Rewards → Stat Upgrade**，填入 Title、Stat、Delta。
2. 把資產加入 v09 本局系統物件上 `LevelUpRewardController` 的 Rewards 清單。不同資產可以使用同一種 Stat。
3. 複合效果可繼承 `UpgradeReward` 並實作 CanApply／TryApply；可參考 `ExampleCombinedReward`，不需要改抽選控制器。
4. 若新增戰鬥機制，先在負責命中／射擊的既有系統提供能力，再由獎勵子類別呼叫。ScriptableObject 不保存本局累積狀態。

## 版本與驗證

場景：`Assets/Nightfall/Lessons/Generated/Nightfall_v09.unity`。新敵人、武器與獎勵 Prefab／資產均另存，v08 與更早場景保留。修改前備份位於 `Documentation/Backup_v08_20261130`。

結果放在 `NightfallVerification/V09`：新增教材檢查、既有戰鬥回歸、技能回歸、成長／計時回歸與 UI 截圖。時間邊界與頭目採受控流程驗證，不代表整場五分鐘遊玩或實體手把／獨立打包驗收。
