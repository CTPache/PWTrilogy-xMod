# 逆轉裁判123：成步堂精選集 - xMod

[English](README.md) | [Español](README_es.md) | [Italiano](README_it.md) | [Português (BR)](README_pt.md) | [Français](README_fr.md) | [Deutsch](README_de.md) | [日本語](README_ja.md) | [한국어](README_ko.md) | [简体中文](README_zh_cn.md) | **繁體中文**

**PWTrilogy-xMod** 是一款由社群驅動的擴充與內容更新模組，旨在將《逆轉裁判123：成步堂精選集》（*Phoenix Wright: Ace Attorney Trilogy*）打造成真正的**終極版**。

作為一款全方位的強化模組，它在保留 CAPCOM 官方所有原版語言的同時，新增了互動藝廊展廳、多項體驗優化（QoL）、經典美術與對話還原、動態管弦樂原聲、針對 Linux（Steam Deck）、Windows 與 Android 的原生支援以及多語言共存機制。

---

## 主要特色

### 全新共存語言支援
- **西班牙語（歐洲）**：由 **Traducciones Kurain** 適配的文本翻譯、圖形介面及配音。
- **義大利語**：由 **Dragon Punk Team** 開發的完整在地化版本。

### 互動勳章陳列室（Accolades Gallery）
![alt text](image-1.png)
- **藝廊**選單新增互動展廳，提供 3D 陳列櫃以及依等級劃分的相框（銅、銀、金等）。
- **Steam 雙向同步**：自動偵測並同步 Steam 上已解鎖的成就，同時支援將離線遊玩期間獲得的勳章上傳至您的 Steam 帳號。
- 解鎖勳章時於遊戲內彈出提示通知。

### 對話歷史紀錄與已出示標記（Evidence Tracker）
![alt text](image.png)
- **對話歷史紀錄**：遊玩過程中可隨時回顧先前的對話、證言、選項與出示過的證物。
- **已出示標記**：在三部作品的偵探部分出示證物和人物資料時自動標記 **新反應！** 或 **已出示**（可在 **選項** $\rightarrow$ **遊戲設定** 中隨時開關）。

### 遊戲內管弦樂原聲切換
- 在遊戲中新增獨立選項，可在劇情推進期間無縫切換原版配樂與管弦樂重編版配樂，無須重頭播放目前曲目。

### 擴充音樂室與動作工作室
![alt text](image-2.png)
- **擴充音樂室**：收錄專輯《*逆轉裁判 meets 管弦樂*》、《*成步堂精選集*》專屬專輯、爵士/鋼琴補全曲目以及 3 首還原的未使用曲目（涵蓋全部 11 種語言）。
- **動作工作室擴充**：以官方名稱還原數十個未使用或缺失的角色動作，並新增真宵、千尋（春美）、荷星、諸平野與御劍的獎勵動畫。

### 體驗優化與經典還原
- **多語言 Game Over 鐵門與重試**：全部 11 種語言的浮雕金屬鐵門以及回到上一次選擇前的重試存檔點。
- **隱藏介面、成步堂經典英語語音與閃屏開關**：隨時隱藏對話框與 UI 方便截圖，在 **選項** $\rightarrow$ **語言** 中切換成步堂 **現代/經典** 英語語音，並可在 **遊戲設定** 中減弱強白光閃爍。
- **心靈枷鎖、生命值與成就優化**：加快《逆轉裁判2》心靈枷鎖進入演出、支援心靈枷鎖期間存檔、章節銜接自動補滿生命值，以及更合理的章節選擇/故事模式成就機制。
- **美術、立繪、對話與語音還原**：還原芝九藏虎之助的 GBA 經典崩潰演出（連動閃屏選項）、高畫質無裁切立繪與清晰法庭背景、補全缺失對話，以及 1-5 御劍與 2-4 千尋的「等等！」語音。

### 原生多平台支援（PC 與 Android）
- **原生 Linux（64 位元）**：提供基於 Vulkan/OpenGL 渲染的原生執行檔與執行時期函式庫，非常適合 Linux 桌面與 **Steam Deck**。
- **Windows（64 位元與 32 位元）**：為現代處理器提供 64 位元執行環境，同時保留原版 32 位元執行環境以確保完整相容性。
- **Android**：提供觸控最佳化的統一原生應用程式（`PWAAT.apk`），自動驗證 Google Play 正版安裝並自動產生補丁 OBB。

### 自包含通用補丁安裝程式與自動更新（PWTrilogyPatcher）
- 基於 Avalonia UI 的圖形介面，完整支援遊戲內 **10 種語言**（Español, Italiano, English, Português-BR, Français, Deutsch, 日本語, 한국어, 简体中文, 繁體中文）。
- **內建加密載荷**：每次釋出僅發布加密建置（內嵌以原版 `PWAAT.exe` SHA-256 金鑰進行 AES-256 加密之 `patch_payload.bin` 的 `AATrilogyPatcher-linux` / `AATrilogyPatcher.exe`，以及 Android 端 `Patch-Android.bin`），並可在 Steam 關閉時自動寫入 Linux 啟動參數（`-- %command%`）。
- **可設定自動更新（PC 與 Android）**：
  - 首次啟動（或從舊存檔移轉時）會詢問是否啟用自動更新檢查。
  - 可隨時在 **主標題** $\rightarrow$ **選項** $\rightarrow$ **遊戲設定** 中切換開關；儲存變更並返回主選單時會立即重新檢查更新。
  - 更新網址絕不寫死在程式碼中，執行期優先讀取 `update_url.txt`，否則使用編譯期環境變數 `PWAAT_UPDATE_URL`。

---

## 安裝指南

1. 前往 **[最新釋出頁面（Releases）](https://github.com/CTPache/PWTrilogy-xMod/releases/latest)**。
2. 下載對應您平台的安裝程式：
   - **Windows**：下載 `AATrilogyPatcher.exe`。
   - **Linux / Steam Deck**：下載 `AATrilogyPatcher-linux`。
   - **Android**：請先自 Google Play 安裝官方原版（`jp.co.capcom.gyakusai123`），再安裝並開啟 `PWAAT.apk`，程式將自動驗證原版安裝、下載 `Patch-Android.bin` 並產生已套用補丁的 OBB。
3. 在 PC 上執行補丁安裝程式：
   - 在 Linux 或 Steam Deck 上執行前，請先確認已賦予執行權限：
     ```bash
     chmod +x AATrilogyPatcher-linux
     ./AATrilogyPatcher-linux
     ```
4. 安裝程式會自動偵測 Steam 遊戲安裝路徑。若未能偵測或您使用自訂路徑，請手動輸入目錄位置。
5. 選擇對應的目標版本（Windows 32-bit、Windows 64-bit 或 Linux 64-bit），然後點擊 **「安裝補丁」**。
6. 完成後即可啟動遊戲。若遊戲以其他語言啟動，請前往 **選項** $\rightarrow$ **語言** 選單切換為您偏好的語言。
   - 在 Linux 系統中，若執行安裝程式時 Steam 已關閉會自動設定啟動參數；否則請將下列參數新增至 Steam 啟動選項：
   ```
   sh -c 'exec ./PWAAT.x86_64' -- %command%
   ```

---

## 遊戲內更新說明

安裝 xMod 後首次啟動遊戲時，系統會自動以您目前的語言顯示更新說明對話框，摘要列出所有新增功能與項目。

---

## 常見問題與疑難排解

<details>
<summary><b>補丁程式寫入檔案失敗或回報權限錯誤？</b></summary>
請確認您已將執行檔置於具備使用者寫入權限的資料夾中（例如桌面或個人主目錄），並在開始套用補丁前完全關閉遊戲。
</details>

<details>
<summary><b>我原有的遊戲存檔會保留嗎？</b></summary>
會的。xMod 會保留並將存檔欄位擴充至 110 個（以容納全部 11 種語言），在維持與先前存檔完全相容的同時，加入勳章進度的永續儲存功能。
</details>

<details>
<summary><b>如何在 Steam Deck 上安裝？</b></summary>
將 Steam Deck 切換至<i>桌面模式（Desktop Mode）</i>，下載 <code>AATrilogyPatcher-linux</code> 並賦予執行權限，執行後對您的 Steam 安裝目錄套用補丁即可。切回<i>遊戲模式（Gaming Mode）</i>後，所有強化功能即會生效。
</details>

---

## 製作人員與致謝

### PWTrilogy-xMod 開發團隊
- **模組開發、Romhacking 與工程架構：** [CTPache](https://github.com/CTPache)
- **補丁安裝程式開發（Avalonia / Mara）：** [Worst Aqua Player](https://github.com/WorstAquaPlayer), [CTPache](https://github.com/CTPache), [legendaryX77](https://github.com/legendaryX77)
- **UI 設計與文本調整：** [JauCR](https://github.com/JauCR), [CTPache](https://github.com/CTPache)
- **立繪還原與美術修復：** [Tox](https://www.youtube.com/@tox2564)

### 在地化翻譯
- 西班牙語：[Traducciones Kurain](https://github.com/Traducciones-Kurain/PWTrilogy-ESP/blob/master/README.md)
- 義大利語：[Dragon Punk Team](https://dragonpunkteam.altervista.org/phoenix-wright-ace-attorney-trilogy/)

### 特別鳴謝
- 感謝 [Pingo](https://github.com/Gabriel28020) 開發的原版對話歷史紀錄模組（History Mod）。
- 感謝 [wheekz](https://github.com/Wheekz) 開發的 [AceAttorneyTrilogy-EvidenceTracker](https://github.com/Wheekz/AceAttorneyTrilogy-EvidenceTracker)（MIT），已原生整合用於偵探部分的證物出示紀錄。
- 感謝 [Darkmet98](https://github.com/Darkmet98) 提供的 Mara 補丁函式庫與相關工具。
- 感謝 **巧舟（Shu Takumi）** 創作出《*逆轉裁判*》系列。
