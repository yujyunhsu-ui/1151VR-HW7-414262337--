# 1151VR-HW7 3D 接硬幣小遊戲

## 1. 相關連結
* **GitHub 專案連結：** https://github.com/yujyunhsu-ui/1151VR-HW7-414262337--=
* **YouTube 遊玩影片連結：** https://youtu.be/v6BzQT1ctKQ

---

## 2. 專案執行截圖
<img width="1917" height="990" alt="image" src="https://github.com/user-attachments/assets/af354b05-688d-47a1-97c0-ef0bc2688a39" />



---

## 3. 操作方式
* **左右移動角色：** 使用鍵盤 **`A` / `D` 鍵** 或 **左 / 右方向鍵 (`←` / `→`)** 控制角色左右移動，接取從畫面上方掉落的硬幣。
* **計分規則：**
  * **金幣 (`GoldCoin`)：** +1000 元
  * **銀幣 (`SilverCoin`)：** +100 元
  * **銅幣 (`CopperCoin`)：** +10 元
* **結束條件：** 右上角倒數計時 **60 秒**歸零後，遊戲自動停止並結算總金額。

---

## 4. 製作流程與功能說明

### (1) 建立 3D 專案、角色與場景背景
* 建立 Unity 3D 專案，並使用 `Capsule` 建立 3D 角色 `Player`（設定 Tag 為 `Player`，加入 `Rigidbody` 並勾選 `Is Kinematic`）。
* 撰寫 `PlayerController.cs` 控制角色左右移動，並使用 `Mathf.Clamp` 限制角色不超出畫面邊界。
* 新增 `Cube` 作為 3D 地板 (`Ground`)，並使用 `Quad` 搭配 URP `Unlit` 材質建立背景牆 (`Background`)。

### (2) 製作掉落物與 Prefab
* 使用 `Cylinder` 調整比例並上色，分別製作金幣（1000 元）、銀幣（100 元）與銅幣（10 元），勾選 Collider 的 `Is Trigger` 並轉成三個 **Prefab**。
* 撰寫共用腳本 `Coin.cs`，實作以下功能：
  * 物件由上往下持續掉落。
  * 掉落至畫面底部（`y < -5`）時自動執行 `Destroy` 銷毀。
  * 透過 `OnTriggerEnter` 偵測 `Player` 碰撞，通知導演加分並銷毀硬幣。

### (3) 建立產生器 (Factory)
* 建立空物件 `CoinFactory` 並掛載 `CoinFactory.cs`，綁定金幣、銀幣、銅幣三個 Prefab。
* 透過 Inspector 開放可調整參數：生成間隔 (`Interval`)、掉落速度 (`Speed`) 與各幣種生成機率 (`Gold Rate` / `Silver Rate`)。
* 每隔設定時間於畫面上方由左至右的隨機 X 座標生成硬幣，並套用掉落速度。

### (4) 建立 UI 與導演系統 (Director)
* 建立 Canvas UI，於左上角顯示所持金錢數 (`MoneyText`)，右上角顯示 60 秒倒數時間 (`TimerText`)。
* 建立 `GameDirector` 物件並掛載 `GameDirector.cs`，負責每秒更新倒數 UI、接收硬幣觸發事件累加分數，並於倒數歸零時將 `Time.timeScale` 設為 `0` 停止遊戲。
