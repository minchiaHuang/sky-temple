# Tiny Sky Temple - One Page GDD

## High Concept

一個安靜、夢幻、極簡的 isometric puzzle game。玩家操作一個小角色，在漂浮天空神殿中移動，透過旋轉橋樑連接道路，最後走到發光出口。

核心不是做完整 Monument Valley，而是做出一個小小的 **Monument Valley-like moment**：看見路徑、轉動建築、角色走過去、世界發光。

## Target Experience

玩家應該感覺：

- 安靜、療癒、夢幻
- 操作簡單，不緊張
- 畫面乾淨，有空間感
- 每次旋轉機關都有「啊，路通了」的感覺

參考風格：Monument Valley 的極簡建築 + Sky: Children of the Light 的柔和光感。

## Platform / Tech

- Platform: iOS-first prototype
- Engine: Unity
- Language: C#
- Camera: Orthographic isometric camera
- Art: simple 3D shapes, pastel materials, soft lighting
- Input: tap / click to move and interact

## Core Loop

```text
觀察場景
-> 點擊旋轉橋
-> 路徑連通
-> 點擊地板移動角色
-> 抵達出口
-> 進入下一關
```

## MVP Scope

週末版本只做：

- 1 個小角色
- 1 個完整可玩的短關卡
- 1 種移動：tap-to-move
- 1 種機關：rotating bridge
- 1 個出口 tile
- 1 個固定視覺主題：floating pastel sky temple
- 基本音效、發光出口、通關提示

如果時間充足，再複製這個關卡做第 2 關；不要把 3 關當成週末必達目標。

不做劇情、不做多人、不做存檔、不做商店、不做複雜不可能幾何。

## Mechanics

### Tap-to-Move

玩家點擊可走的 tile，角色平滑走到該位置。週末版不需要複雜 pathfinding，可以先限制成相鄰 tile 移動。

### Rotating Bridge

玩家點擊橋，橋旋轉 90 度。旋轉後橋會連接新的兩側平台，讓角色可以通過。

### Exit

角色走到發光出口時，播放簡短完成動畫，切換到下一關。

## Weekend Level Sketch

第一個週末只做一關。目標是讓玩家理解：點地板移動，點橋旋轉，路通了就走到出口。

```text
Camera view: fixed orthographic isometric

          [ Exit Glow ]
               |
          [ Platform C ]
               |
        == Rotating Bridge ==
               |
[ Start ] - [ Platform A ] - [ Platform B ]
```

初始狀態：

- Player starts on `Start`.
- Bridge is rotated the wrong way, so `Platform C` is unreachable.
- Player can move between `Start`, `Platform A`, and `Platform B`.
- Tapping the bridge rotates it 90 degrees.
- After rotation, the path connects to `Platform C`.
- Player walks to `Exit Glow` and completes the level.

Unity blockout objects:

| Object | Suggested primitive |
|---|---|
| Start / platforms | Cube |
| Rotating bridge | Long cube |
| Player | Small sphere or capsule |
| Exit Glow | Cylinder, ring, or glowing cube |
| Background | Sky color + optional cloud planes |

## Art Direction

- Pastel colors: soft blue, lavender, warm white, pale gold
- 建築：簡單方塊、階梯、橋、柱子
- 背景：天空漸層、雲、漂浮感
- 角色：小白色或金色 humanoid / orb
- 出口：柔和發光的門或光圈

## Success Criteria

週末結束時，prototype 要達到：

- 可以完整玩完 1 關
- 玩家不用文字說明也知道要點擊、移動、轉橋
- 可以錄一段 30-60 秒 demo
- 畫面看起來有「安靜、夢幻、極簡」的方向
- 沒有重大卡關 bug

## Out of Scope

- 真正的 Monument Valley impossible geometry
- 大量關卡
- 自製複雜角色模型
- 劇情動畫
- 手機正式上架
- AI 系統
- monetization
- multiplayer
