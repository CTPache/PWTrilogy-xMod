# 逆转裁判123：成步堂精选集 - xMod

[English](README.md) | [Español](README_es.md) | [Italiano](README_it.md) | [Português (BR)](README_pt.md) | [Français](README_fr.md) | [Deutsch](README_de.md) | [日本語](README_ja.md) | [한국어](README_ko.md) | **简体中文** | [繁體中文](README_zh_tw.md)

**PWTrilogy-xMod** 是一款由社区驱动的内容扩展与更新模组，旨在将《逆转裁判123：成步堂精选集》（*Phoenix Wright: Ace Attorney Trilogy*）打造为真正的**终极版**。

作为一款全方位的增强模组，它在保留 CAPCOM 官方所有原版语言的同时，新增了互动画廊展厅、多项体验优化（QoL）、经典美术与对话还原、动态管弦乐原声、针对 Linux（Steam Deck）、Windows 与 Android 的原生支持以及多语言共存机制。

---

## 主要特性

### 全新共存语言支持
- **西班牙语（欧洲）**：由 **Traducciones Kurain** 适配的文本翻译、图形界面及配音。
- **意大利语**：由 **Dragon Punk Team** 开发的完整本地化版本。

### 互动勋章陈列室（Accolades Gallery）
![alt text](image-1.png)
- **画廊**菜单新增互动展厅，提供 3D 陈列柜以及按等级划分的相框（铜、银、金等）。
- **Steam 双向同步**：自动检测并同步 Steam 上已解锁的成就，同时支持将离线游玩期间获得的勋章上传至您的 Steam 账号。
- 解锁勋章时在游戏内弹出提示通知。

### 对话历史记录与已出示标记（Evidence Tracker）
![alt text](image.png)
- **对话历史记录**：游玩过程中可随时回顾此前的对话、证言、选项与出示过的证物。
- **已出示标记**：在三部作品的侦探部分出示证物和人物资料时自动标记 **新反应！** 或 **已出示**（可在 **选项** $\rightarrow$ **游戏设置** 中随时开关）。

### 游戏内管弦乐原声开关
- 在游戏中新增独立选项，可在剧情流程中无缝切换原版配乐与管弦乐重编版配乐，无需重头播放当前曲目。

### 扩展音乐室与动作工作室
![alt text](image-2.png)
- **扩展音乐室**：收录专辑《*逆转裁判 meets 管弦乐*》、《*成步堂精选集*》专属专辑、爵士/钢琴补全曲目以及 3 首还原的未使用曲目（覆盖全部 11 种语言）。
- **动作工作室扩展**：以官方名称还原数十个未使用或缺失的角色动作，并新增真宵、千寻（春美）、荷星、诸平野与御剑的奖励动画。

### 体验优化与经典还原
- **多语言 Game Over 铁门与重试**：全部 11 种语言的浮雕金属铁门以及回到上一次选择前的重试存档点。
- **隐藏界面、成步堂经典英语语音与闪屏开关**：随时隐藏对话框与 UI 方便截图，在 **选项** $\rightarrow$ **语言** 中切换成步堂 **现代/经典** 英语语音，并可在 **游戏设置** 中减弱强白光闪烁。
- **心灵枷锁、生命值与成就优化**：加快《逆转裁判2》心灵枷锁进入演出、支持心灵枷锁期间存档、章节衔接自动回满生命值，以及更合理的章节选择/故事模式成就机制。
- **美术、立绘、对话与语音还原**：还原芝九藏虎之助的 GBA 经典崩溃演出（联动闪屏选项）、高清无裁切立绘与清晰法庭背景、补全缺失对话，以及 1-5 御剑与 2-4 千寻的“等等！”语音。

### 原生多平台支持（PC 与 Android）
- **原生 Linux（64 位）**：提供基于 Vulkan/OpenGL 渲染的原生可执行文件与运行库，非常适合 Linux 桌面及 **Steam Deck**。
- **Windows（64 位与 32 位）**：为现代处理器提供 64 位运行时支持，同时保留原版 32 位运行时以确保完全兼容。
- **Android**：提供触控优化的统一原生应用（`PWAAT.apk`），自动验证 Google Play 正版安装并自动生成补丁 OBB。

### 自包含通用补丁安装器与自动更新（PWTrilogyPatcher）
- 基于 Avalonia UI 的图形界面，完整支持游戏内 **10 种语言**（Español, Italiano, English, Português-BR, Français, Deutsch, 日本語, 한국어, 简体中文, 繁體中文）。
- **内置加密载荷**：每次发布仅分发加密构建（内置使用原版 `PWAAT.exe` SHA-256 密钥进行 AES-256 加密的 `patch_payload.bin` 的 `AATrilogyPatcher-linux` / `AATrilogyPatcher.exe`，以及 Android 端 `Patch-Android.bin`），并可在 Steam 关闭时自动写入 Linux 启动选项（`-- %command%`）。
- **可配置自动更新（PC 与 Android）**：
  - 首次启动（或从旧存档迁移时）会询问是否启用自动更新检查。
  - 可随时在 **主标题** $\rightarrow$ **选项** $\rightarrow$ **游戏设置** 中切换开关；保存更改并返回主菜单时会立即重新检查更新。
  - 更新地址绝不硬编码，运行期优先读取 `update_url.txt`，否则使用编译期环境变量 `PWAAT_UPDATE_URL`。

---

## 安装指南

1. 前往 **[最新发布页面（Releases）](https://github.com/CTPache/PWTrilogy-xMod/releases/latest)**。
2. 下载对应您平台的安装程序：
   - **Windows**：下载 `AATrilogyPatcher.exe`。
   - **Linux / Steam Deck**：下载 `AATrilogyPatcher-linux`。
   - **Android**：先从 Google Play 安装官方原版（`jp.co.capcom.gyakusai123`），再安装并打开 `PWAAT.apk`，程序会自动校验原版安装、下载 `Patch-Android.bin` 并生成已打补丁的 OBB。
3. 在 PC 上运行补丁安装器：
   - 在 Linux 或 Steam Deck 上运行前，请确保赋予其可执行权限：
     ```bash
     chmod +x AATrilogyPatcher-linux
     ./AATrilogyPatcher-linux
     ```
4. 安装程序会自动检测 Steam 游戏安装路径。如果未能识别或您使用了自定义安装路径，请手动输入目录路径。
5. 选择对应的目标版本（Windows 32-bit、Windows 64-bit 或 Linux 64-bit），然后点击 **“安装补丁”**。
6. 安装完成后即可启动游戏。若游戏以其他语言启动，可在 **选项** $\rightarrow$ **语言** 菜单中切换为您偏好的语言。
   - 在 Linux 系统中，若运行安装器时 Steam 已关闭则会自动写入启动选项；否则请将以下参数添加到 Steam 启动选项中：
   ```
   sh -c 'exec ./PWAAT.x86_64' -- %command%
   ```

---

## 游戏内更新说明

安装 xMod 后首次启动游戏时，系统会自动以您当前选择的语言弹出更新说明窗口，汇总所有新增内容与特性。

---

## 常见问题与故障排查

<details>
<summary><b>补丁程序写入文件失败或提示权限错误怎么办？</b></summary>
请确保已将可执行文件放在具有用户写入权限的文件夹中（例如桌面或主目录），并在开始安装补丁前完全关闭游戏。
</details>

<details>
<summary><b>我之前的游戏存档会保留吗？</b></summary>
会的。xMod 在保留原有存档的同时将存档槽位扩展至 110 个（以适配全部 11 种语言），与您原有的存档保持完全兼容，并增加了勋章进度持久化功能。
</details>

<details>
<summary><b>如何在 Steam Deck 上安装？</b></summary>
将 Steam Deck 切换至<i>桌面模式（Desktop Mode）</i>，下载 <code>AATrilogyPatcher-linux</code> 并赋予执行权限，运行后对您的 Steam 游戏目录安装补丁即可。切回<i>游戏模式（Gaming Mode）</i>后，所有增强内容便会生效。
</details>

---

## 制作人员与致谢

### PWTrilogy-xMod 开发团队
- **模组开发、Romhacking 与工程架构：** [CTPache](https://github.com/CTPache)
- **补丁安装器开发（Avalonia / Mara）：** [Worst Aqua Player](https://github.com/WorstAquaPlayer), [CTPache](https://github.com/CTPache), [legendaryX77](https://github.com/legendaryX77)
- **UI 设计与文本调整：** [JauCR](https://github.com/JauCR), [CTPache](https://github.com/CTPache)
- **立绘还原与美术修复：** [Tox](https://www.youtube.com/@tox2564)

### 本地化翻译
- 西班牙语：[Traducciones Kurain](https://github.com/Traducciones-Kurain/PWTrilogy-ESP/blob/master/README.md)
- 意大利语：[Dragon Punk Team](https://dragonpunkteam.altervista.org/phoenix-wright-ace-attorney-trilogy/)

### 特别鸣谢
- 感谢 [Pingo](https://github.com/Gabriel28020) 开发的原版对话历史记录模组（History Mod）。
- 感谢 [wheekz](https://github.com/Wheekz) 开发的 [AceAttorneyTrilogy-EvidenceTracker](https://github.com/Wheekz/AceAttorneyTrilogy-EvidenceTracker)（MIT），已原生集成用于侦探部分的证物出示记录。
- 感谢 [Darkmet98](https://github.com/Darkmet98) 提供的 Mara 补丁库及相关工具。
- 感谢 **巧舟（Shu Takumi）** 创作出《*逆转裁判*》系列。
