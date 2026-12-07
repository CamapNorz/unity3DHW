# 12/7 教材整合：NIGHTFALL v12

來源為指定上課教材資料夾的 `2261207.zip`、`Lesson02_Weights.zip`、獨立的 `SpecialAbilityData.cs`，以及 [20261207 播放清單](https://www.youtube.com/playlist?list=PLC11h6oXMBUk)。兩份簡報各 17 頁，程式已逐檔對照現有專案；教材原檔保留在原處，未將外部教材整包公開到 GitHub。

| 教材與頁次 | 本專案整合 |
|---|---|
| Lesson01 p1–4：能力分工與共用獎勵入口 | Data 建立 Runtime；PlayerAbilities 只管理取得與生命週期，沒有特定能力分支。特殊能力與九種既有 SO 獎勵共用「成長與能力」池，不保留特殊能力名額。原法術分類保留。 |
| p5：四種通用擴充點 | AbilityContext 提供 Tick、IncomingDamage、ProjectileSpawned、DamageDealt；傷害修正依訂閱順序執行，傷害事件回報實際數值與擊殺。 |
| p6：可替換投射物移動 | IProjectileMovement 的 Begin／Step／End、預設 LinearProjectileMovement、獨立 OrbitProjectileMovement。Projectile 不含環繞能力分支，回收清除策略與 owner。 |
| p7–10：七份新增／四份既有接線 | 沿用教材契約，合入現有 namespace、數值、分裂魔彈、障礙碰撞與物件池；保留既有 .meta。修改前備份位於 Backup_v11_20261207。 |
| p11–12：掛載與既有設定 | v12 玩家掛上 PlayerAbilities，PlayerUpgradeStats 可取得同一元件。沿用既有 WeaponSlot、Projectile 模板與 Rigidbody 設定。 |
| p13–15：回歸及環繞範例 | 無能力時仍使用原傷害與直線射擊；新增月蝕環繞、回聲護幕作為獨立 Data／Runtime 範例。 |
| p16–17：建立 SO 並加入原池 | Generated/Rewards_v12 含能力 Data 與 SpecialAbilityReward 包裝資產，原九種獎勵複製到新版本後仍保留。 |
| Lesson02 p1–6：相對權重 | UpgradeReward 新增預設為 1 的非負 Weight。v12 一般獎勵設 10，兩個特殊能力獎勵設 1；舊版資產不改寫。 |
| p7–9：篩選後加權不放回 | 先檢查 CanApply、Weight > 0、相同 SO 去重，再依 UnityEngine.Random 逐次抽取並移除。無額外固定名額。 |
| p10–13：元件與 Inspector | 原控制器和卡片接線保留；RewardWeightedPicker 不是元件。權重在獎勵資產上調整。 |
| p14–17：0、單項、全 0、分布 | 新驗證檢查零權重排除、單張有效卡、全零恢復時間速度、去重與 6:3:1 的可重現抽樣趨勢；不將少量出現次數宣稱為精確機率。 |
| 獨立 SpecialAbilityData.cs | 採用較新版本：能力 Data 直接繼承 UpgradeReward，CanApply／TryApply 封裝取得條件。也保留包裝型 SpecialAbilityReward，支援兩種入口；同型能力不能重複取得。 |
| 錄影 1、3：Git／專案流程抽查 | 已有 Git 版本管理、遠端與歷史；本次另存 v12 場景，完成後提交並 push。沒有照抄示範專案或更改既有分支策略。 |
| 錄影 2：Lesson01 匯入／接線抽查 | 對照簡報與原始碼完整整合，保留現有遊戲 API 及物件池。 |
| 錄影 4：DOTween 安裝示範抽查 | 從 Demigiant 官方來源匯入免費 DOTween，執行 Utility Panel 設定，用於升級卡片的短暫進場動畫；不新增戰鬥暫停。 |

影片可正常開啟；此次以播放清單資訊及錄影畫面抽查補充教材核對。第一段未提供字幕，未將無字幕影片宣稱為逐句聽完或取得完整逐字稿。

## 新增能力

- **月蝕環繞**：每四發普通魔彈有一發改為紫色環繞軌跡，半徑 3 公尺，最長 2.8 秒。保留傷害、命中與障礙碰撞規則。
- **回聲護幕**：每六秒降低一次來襲傷害 35%；玩家造成的實際擊殺縮短冷卻 0.25 秒。不是常駐無敵，也不增加回血。

兩者均須透過升級取得，一局同型能力只取得一次。日後新增能力只需新增 Data／Runtime，掛入既有獎勵池，不改管理器。

## 權重與操作

Weight 是相對值，不是固定百分比。第一抽機率為該項權重除以「當時有效候選項」總權重；抽到的項目移除後，後續機率會改變。三選一的出現率不等於第一抽機率。Weight 設 0 即停用，全部設 1 即等權重。

預設以 SpecialAbilityReward 包裝資產調整特殊能力的出現率；其 ability 指向 Data。獨立 CS 支援直接把 Data 當作 Reward 加入池，此時使用 Data 繼承的 Weight。避免同時加入同一能力的兩種入口，以免影響取得前的抽樣比重；取得後兩者都會被同型排除。

血月仍使用 Tab 開收、Z／X／C 選擇，1／2／3 放技能；不因新能力改回強制升級浮層。悠閒與狩獵保留暫停選擇。卡片動畫使用非縮放時間，在暫停選單也會結束，停用卡片時清理 tween。

## 依賴與驗證

DOTween 1.3.045 來自 [官方下載](https://dotween.demigiant.com/download.php)，原套件內容與 readme 保留於 `Assets/Plugins/Demigiant/DOTween`；授權見 [官方 License](https://dotween.demigiant.com/license.php)。不使用 Pro 元件，不修改供應商來源。

Play Mode 結果與截圖位於 `NightfallVerification/V12`。受控測試包括縮短流程、手動注入經驗及傷害；不等同完成自然五分鐘平衡實玩、獨立打包或實體手把驗收。

本輪 **322 PASS、0 FAIL**：12/7 新功能 44 項，11/30 獎勵 48 項、技能 48 項、成長／計時 34 項、戰鬥 87 項、血月操作 28 項、原難度規則 33 項。11/30 的測試使用九個普通獎勵子集，原難度檢查停用血月累積升級；新能力與新血月組合分別由各自報告驗證。原始報告及抽樣次數見 Validation-summary.json。
