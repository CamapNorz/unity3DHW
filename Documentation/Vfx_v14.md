# NIGHTFALL v14：法術視覺更新

這次依「更誇張、更華麗」的方向重做特效，採用 **內建 image_gen 生圖 + Unity 自訂 Shader、粒子、立體幾何與拖尾**。沒有使用本地 3D AI，也不需要額外模型下載或付費外掛。

## 開啟

開啟 `Assets/Nightfall/Lessons/Generated/Nightfall_Title_v14.unity` 按 Play，或選單 **Nightfall v14 → Open title scene**。Build Profiles 的前兩個場景已更新為 v14 標題與遊戲場景。v13 與更早場景保留，可直接比較。

## 更新內容

| 技能／項目 | v14 視覺 |
|---|---|
| 血月震爆 | 生圖猩紅衝擊波、反向旋轉的第二層、立體能量冠、多層擴散光環及粒子 |
| 雷獄貫槍 | 生圖亮芯電流束、沿途旋轉法印、分叉細電弧與末端閃光 |
| 日蝕領域 | 生圖紫金旋轉法陣、上升晶體、傾斜軌道、懸浮暗色日輪與金色日冕 |
| 連鎖雷擊 | 多層細亮芯、持續變動的分叉電弧、目標端能量光點 |
| 冰霜脈衝 | 十二根立體冰晶隨衝擊波升起，雙層冷色環逐漸消散 |
| 隕星墜落 | 地面預告印記、旋轉隕石、發光尾焰，落地後的碎塊與衝擊波 |
| 月刃收割 | 生圖巨大月牙弧光、第二層延遲殘影與火花 |
| 自動魔彈 | 立體晶體彈頭與漸細的猩紅拖尾；回收時清除拖尾，避免跨地圖拉線 |
| 血色護陣 | 隱藏舊方塊刀刃，改為持續環繞的月牙刀光 |
| 環境光效 | 有上限的單一共享短暫點光源、HDR 材質與強度 0.45 的 Bloom |

主色為猩紅、紫金、冰藍與火橙，不使用綠色。擴散效果的大小不更改技能命中範圍；爆發之後淡出，持續法陣中央留空。

## 生成資產與可調整設定

完整原始 PNG 存在 `Assets/Nightfall/Lessons/Vfx14/Art/`：

- `BloodShockwave_v01.png`
- `EclipseSigil_v01.png`
- `CrescentSlash_v01.png`
- `LightningLance_v01.png`

這四張使用真正的 RGBA 透明背景，原圖保留；Unity 匯入上限 1024、開啟 mipmap 與高品質壓縮。完整提示詞與使用工具記錄在 [Vfx14-generation-prompts.json](Vfx14-generation-prompts.json)。晶體、隕石與圓環為 Unity 產生的共用低面數 Mesh，軟粒子是基本徑向衰減材質。

選取 `NightfallVfxProfile.asset` 可調整亮度、同時存在的特效數與單次粒子量；目前亮度 1.45、最多 40 個視覺物件、單次最多 56 個粒子，每個 ParticleSystem 另有 96 個的硬上限。特效不產生影子，共用材質與 Mesh，已完成的物件保留在池中供下次使用。

## 程式與玩法保留

`NightfallSpellVfx` 保留原本的公開方法與傷害時序；只有 v14 場景加入 `NightfallVfxDirector` 才會切換新版視覺。持續傷害及隕石延遲由原控制器處理，和可能被回收的純視覺物件分開。視覺重用以 Lease 識別，防止上一招結束時誤收已重用的新效果。

傷害、技能冷卻、敵人判定、隕石 0.75 秒延遲、一般暫停升級與血月戰鬥側欄維持原有行為。新增特效不使用 `UnityEngine.Random`，避免改變遊戲內的抽選序列。修改前來源副本在 `Documentation/Backup_v13_Vfx14`。

## 驗證與展示

本輪記錄在 `NightfallVerification/V14/Validation-summary.json`。檢查包括特效池壓力、暫停凍結、場景資產、投射物回收、隕石延遲、日蝕持續傷害，以及既有武器、特殊能力與血月升級行為。

Gallery 與展示影片使用實際 Unity 畫面，為固定位置高血量敵人的受控展示，非自然升級流程。影片沒有錄音。原始影格在工作區 `artifacts/nightfall-v14-frames-*`，保留不刪除；展示影片另存於本輪驗證資料夾。

第一輪展示發現 MaterialPropertyBlock 不能在 MonoBehaviour 欄位初始化時建立，已改於 Awake 建立；第一次自動檢查也找到 Bloom 子資產未持久化，已修正並重跑。早期輸出保留作為迭代記錄，最後驗證索引只計入完成修正後的最新報告。

這些檢查不代表所有裝置的效能測試，也未驗證獨立執行檔或自然五分鐘完整通關。實際視覺是否合意仍以遊玩回饋為準。
