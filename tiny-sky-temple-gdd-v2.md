# Tiny Sky Temple — GDD v2（塔型重構版）

> v1 是「漂浮平台 + 旋轉橋」，實作後發現不像 Monument Valley。
> v2 改為「塔型建築 + 旋轉樓層 + 沿路徑自動走」，目標是做出一個小小的
> Monument Valley-like moment：一體成形的建築、轉動機關、小人優雅地走上去、世界發光。

---

## High Concept

一座漂浮在天空的極簡神殿塔。玩家操作一個小小的人型角色，從塔底往上爬。
中間有一層可以旋轉的樓層，轉到正確角度時樓梯才會接上，玩家就能一路走到頂端發光的出口。

核心不是做完整 Monument Valley，而是做出**一個關卡、一個優雅的「轉一下、路通了、走上去」的瞬間**。

參考風格：Monument Valley 的極簡幾何建築 + M.C. Escher 的空間錯覺感 + Sky 的柔和光感。

---

## Target Experience

玩家應該感覺：

- 安靜、療癒、夢幻
- 畫面是「一棟建築」，不是散落的方塊
- 低噪音：乾淨、留白、柔光
- 操作極少，但每次操作都很優雅（點一下 → 建築轉動 → 小人走上去）
- 看見「路通了」的那一刻有小小的滿足感

---

## Platform / Tech

- **Target Platform: iOS-first（iPhone）** — 這是設計前提，所有比例與輸入以 iPhone 為準
- **Screen Orientation: Portrait（直式）** — 畫面高，契合塔往上爬
- Engine: Unity
- Render Pipeline: URP
- Language: C#
- Camera: Orthographic isometric，固定角度，框住整座塔
- Input: **Touch tap（New Input System）** — 點建築旋轉、點目的地移動
- Art: 簡單幾何體 + 粉彩材質 + 柔和平光

> 注意：v1 的 Unity 自動 plan 曾把平台誤設為 PC / 滑鼠 / 橫式，v2 已修正回 iOS-first / 觸控 / 直式。

---

## Core Loop

```text
觀察整座塔
-> 看出哪裡斷了（中段樓梯沒接上）
-> 點旋轉中段，轉 90 度
-> 樓梯對齊，路接通
-> 點出口，小人沿路徑自動走上去
-> 抵達發光出口，通關
```

---

## MVP Scope（週末目標）

第一關只做**最小可驗證的 2 層塔**：

- 1 個小角色（先用膠囊/簡單形狀，之後再換 Ida 風小人）
- 1 座 2 層塔：底層（起點）→ 可旋轉中段 → 頂層（出口）
- 1 種移動：tap 目的地，沿 waypoint 路徑自動走（含爬樓梯）
- 1 種機關：rotating section（旋轉中間樓層接樓梯）
- 1 個發光出口 + 通關回饋（呼吸光、粒子、UI 文字）
- 1 個固定視覺主題：floating pastel sky temple（直式構圖）

先把這一關的「轉一下、路通了、走上去」手感做對。手感對了行有餘力再加樓層或第二關。

不做：劇情、多人、存檔、商店、真正的不可能幾何、複雜角色模型、上架。

---

## Mechanics

### Tap-to-Move（Waypoint 路徑自動走）

- 每個可站立的點是一個 **waypoint**，點與點之間有「連線（edge）」。
- 玩家 tap 一個可抵達的目的地 → 系統在「目前接通的圖」上找路（BFS）→ 找得到就讓小人沿著路徑點平滑走過去，含爬樓梯（Y 高度變化）。
- 找不到路就不動（之後可加「走不通」的小提示）。

### Rotating Section（旋轉中間樓層）

- 玩家 tap 旋轉中段 → 平滑轉 90 度。
- 中段帶一道樓梯，樓梯上的 waypoint 是它的子物件，會跟著一起轉。
- 轉到**正確角度**時，開啟一條**動態邊**（`W_rotTop — W_exit`），路才接通；其他角度這條邊關閉。
- 初始角度是錯的，所以一開始上到中段頂端會斷路，必須旋轉。

### Exit

- 小人走到發光出口 waypoint 時，播放通關回饋：出口呼吸光 → 粒子爆發 → 「Level Complete」UI 文字。

---

## Waypoint Graph（第一關）

```text
W_exit        ← 頂層平台，發光出口
   ⇡  (動態邊：只有旋轉到正確角度才接通)
W_rotTop      ← 旋轉中段樓梯頂端（中段子物件，跟著轉）
   |  (固定邊)
W_rotEntry    ← 旋轉中段樓梯底端（中段子物件，跟著轉）
   |  (固定邊：底層到中段的短梯)
W_start       ← 底層平台，小人起點
```

- 固定邊：`W_start—W_rotEntry`、`W_rotEntry—W_rotTop`
- 動態邊：`W_rotTop—W_exit`（由 RotatingSection 在正確角度時開啟）

---

## Weekend Level Sketch（直式構圖）

```text
固定 orthographic isometric 相機，直式畫面框住整座塔

                 [ 頂層平台 · 出口光圈 ]   ← W_exit
                          ╱
            ┌──────────────┐
            │  旋轉中段      │  ← 帶一道樓梯，可旋轉
            │   (W_rotTop)   │
            │   (W_rotEntry) │
            └──────────────┘
                  │ 固定短梯
            [ 底層平台 · 起點 ]          ← W_start

整座塔一體成形，只有謎題那道缺口是斷的。
```

初始狀態：

- 小人站在 `W_start`。
- 旋轉中段的樓梯朝向錯誤，`W_rotTop` 沒接到 `W_exit`。
- 玩家可從 `W_start` 走到中段頂端，但接著就斷路。
- Tap 旋轉中段 → 轉 90 度 → 樓梯頂端視覺上對齊頂層平台邊緣，動態邊開啟。
- 玩家 tap 出口 → 小人沿路徑走上去 → 通關。

---

## Scripts（v2 重構）

| 腳本 | 取代 v1 | 職責 |
|---|---|---|
| `Waypoint.cs` | （新增） | 標記一個可站立點，記錄它連到哪些鄰居 |
| `RotatingSection.cs` | `RotatingBridge.cs` | tap 旋轉 90 度；到正確角度開啟動態邊 |
| `PathfindingMover.cs` | `PlayerMover.cs` | tap 目的地 → BFS 找路 → 沿路徑點走（含 Y） |
| `WaypointClickable.cs` | `ClickableTile.cs` | tap 平台/點 → 告訴 mover 走到這個 waypoint |
| `ExitTrigger.cs` | 保留 | 抵達出口觸發通關回饋（呼吸光、粒子、UI 沿用 v1 成果） |

輸入改用 New Input System 的觸控；`InputSystemUIInputModule` 已就位。

---

## Art Direction

- **一體建築**：底座 + 中段 + 頂層連成一棟塔，畫面緊湊不空曠，不要散開的漂浮方塊
- **粉彩**：暖白石材為主、薰衣草紫點綴旋轉中段、淡金發光出口
- **低噪音**：柔和平光、淡陰影；移除 v1 那 3 根搶眼柱子（要留就丟遠景背景）
- **漂浮感**：塔底留空、背景天空漸層 + 遠處幾朵雲（離路徑遠）
- **比例**：小人刻意做小，襯托塔的高聳
- **角色**：先小膠囊（teal 或白），之後換 Ida 風小人

---

## Success Criteria

週末結束時，prototype 要達到：

- iPhone 直式畫面可完整玩完 1 關
- 玩家不用文字說明就知道：點建築旋轉、點目的地移動
- 看得出來是「一棟塔」，有 Monument Valley 的極簡幾何感
- 「轉一下、路通了、小人走上去」的瞬間是順的、優雅的
- 可錄一段 30–60 秒 demo
- 沒有重大卡關 bug

---

## Out of Scope

- 真正的 Monument Valley impossible geometry（之後可加）
- 大量關卡
- 自製複雜角色模型
- 劇情動畫
- 手機正式上架
- AI 系統 / monetization / multiplayer
