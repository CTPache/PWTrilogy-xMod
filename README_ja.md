# 逆転裁判123 成歩堂セレクション - xMod

[English](README.md) | [Español](README_es.md) | [Italiano](README_it.md) | [Português (BR)](README_pt.md) | [Français](README_fr.md) | [Deutsch](README_de.md) | **日本語** | [한국어](README_ko.md) | [简体中文](README_zh_cn.md) | [繁體中文](README_zh_tw.md)

**PWTrilogy-xMod** は、『逆転裁判123 成歩堂セレクション（Phoenix Wright: Ace Attorney Trilogy）』を**決定版**へと進化させるために制作された、コミュニティ主導の拡張およびコンテンツアップデート MOD です。

カプコン公式の収録言語を変更することなく、新しいインタラクティブルーム、QoL（快適性）向上機能、クラシック表現や会話の復元、ゲーム内オーケストラサウンドトラック、Linux（Steam Deck）・Windows・Android 向けのネイティブ対応、そして多言語の共存を実現する包括的な MOD となっています。

---

## 主な特徴

### 新たに共存可能な追加言語
- **スペイン語（欧州）**：**Traducciones Kurain** による翻訳、グラフィック UI、および吹き替えボイスの実装。
- **イタリア語**：**Dragon Punk Team** によって開発された完全ローカライズ。

### インタラクティブ勲章ギャラリー（Accolades Gallery）
![alt text](image-1.png)
- **ギャラリー**メニューに追加された新しいインタラクティブルーム。3D のショーケースとグレード別フレーム（ブロンズ、シルバー、ゴールドなど）を備えています。
- **Steam 双方向同期**：Steam で解除した実績を自動で検出・同期するほか、オフラインプレイ中に獲得した勲章を後から Steam アカウントへアップロードすることも可能です。
- 勲章解除時にゲーム内でポップアップ通知を表示します。

### 会話ログ＆提示済みマーク（Evidence Tracker）
![alt text](image.png)
- **会話ログ**：ゲームプレイ中、いつでも過去の会話や証言、選択肢、提示した証拠品を振り返ることができます。
- **提示済みマーク**：全 3 作の探偵パートで証拠品や人物ファイルを提示する際、**新しい反応！**／**提示済み**を表示します（**オプション** $\rightarrow$ **ゲーム設定** でいつでも切替可能）。

### ゲーム内オーケストラサウンドトラック
- 本編のプレイ中に、再生中の曲を途切れさせることなくオリジナル音源とオーケストラアレンジ楽曲をいつでも切り替えられます。

### 拡張された音楽室＆アクションスタジオ
![alt text](image-2.png)
- **拡張された音楽室**：アルバム『*逆転裁判 meets オーケストラ*』に加え、『*成歩堂セレクション*』アルバム、ジャズ・ピアノ楽曲、さらに全 11 言語対応の未使用楽曲 3 曲を収録しました。
- **アクションスタジオ拡張**：数十種類の未使用・未収録モーションを公式名称で復元し、真宵、千尋（春美）、荷星、諸平野、御剣のボーナスアニメーションも追加しました。

### QoL 向上＆クラシック要素の復元
- **多言語対応ゲームオーバー扉＆リトライ**：全 11 言語に対応した立体ロゴ付きのゲームオーバー扉と、直前の選択からやり直せるリトライ機能を搭載。
- **UI 非表示・英語成歩堂クラシックボイス・画面フラッシュ設定**：いつでも UI を非表示にでき、**オプション** $\rightarrow$ **言語** から成歩堂の英語ボイスを **モダン／クラシック** で切り替え可能。**オプション** $\rightarrow$ **ゲーム設定** で強いフラッシュ演出も抑えられます。
- **サイコ・ロック、ゲージ回復、実績改善**：『逆転裁判2』でのサイコ・ロック演出短縮、サイコ・ロック中のセーブ対応、パート間の体力全回復、チャプター選択やストーリーモード時の実績制限緩和を実装。
- **グラフィック・会話・ボイスの復元**：芝九蔵虎之助の GBA 版ブレイクダウン（フラッシュ設定連動）、高解像度グラフィック・法廷背景の復元、欠落会話や 1-5 御剣／2-4 千尋の「待った！」ボイスも復元しました。

### マルチプラットフォームネイティブ対応（PC・Android）
- **ネイティブ Linux（64-bit）**：Vulkan/OpenGL 描画に対応したネイティブ実行ファイルとライブラリにより、Linux デスクトップ環境や **Steam Deck** で快適に動作します。
- **Windows（64-bit / 32-bit）**：最新 CPU 向けの 64 ビットランタイムに対応しつつ、互換性確保のためオリジナルの 32 ビットランタイムも保持しています。
- **Android**：タッチ操作に最適化した統合ネイティブアプリ（`PWAAT.apk`）により、Google Play 公式版の自動認証と OBB の自動生成に対応します。

### オールインワン汎用パッチャー＆自動アップデート（PWTrilogyPatcher）
- ゲーム対応の **10 言語**（Español, Italiano, English, Português-BR, Français, Deutsch, 日本語, 한국어, 简体中文, 繁體中文）に翻訳された Avalonia UI ベースの GUI を搭載。
- **暗号化ペイロード統合**：リリースでは暗号化済みバイナリ（`PWAAT.exe` の SHA-256 鍵で AES-256 暗号化した `patch_payload.bin` を内蔵する `AATrilogyPatcher-linux` / `AATrilogyPatcher.exe`、および Android 版 `Patch-Android.bin`）のみを公開し、Steam Linux の起動オプション（`-- %command%`）も自動設定します。
- **設定可能な自動アップデート（PC・Android）**：
  - 初回起動時（既存セーブからの移行時を含む）に自動アップデート確認の有効化を選択できます。
  - **タイトルメニュー** $\rightarrow$ **オプション** $\rightarrow$ **ゲーム設定** からいつでも切り替えでき、保存してタイトルへ戻ると即座に再確認を実行します。
  - 更新 URL はハードコードせず、実行時の `update_url.txt` またはビルド時の `PWAAT_UPDATE_URL` 環境変数から解決します。

---

## インストール手順

1. **[最新リリース（Releases）](https://github.com/CTPache/PWTrilogy-xMod/releases/latest)** ページへアクセスします。
2. お使いのプラットフォームに対応したインストーラーをダウンロードします：
   - **Windows**：`AATrilogyPatcher.exe` をダウンロード。
   - **Linux / Steam Deck**：`AATrilogyPatcher-linux` をダウンロード。
   - **Android**：Google Play 公式アプリ（`jp.co.capcom.gyakusai123`）をインストール済みの状態で `PWAAT.apk` を導入して起動すると、`Patch-Android.bin` を取得して OBB を自動生成します。
3. PC ではパッチャーを起動します：
   - Linux や Steam Deck では、実行前に実行権限を付与してください：
     ```bash
     chmod +x AATrilogyPatcher-linux
     ./AATrilogyPatcher-linux
     ```
4. パッチャーが Steam のインストールパスを自動検出します。自動検出されない場合やカスタムフォルダにインストールしている場合は、ディレクトリを手動で入力してください。
5. 適切なターゲットバージョン（Windows 32-bit、Windows 64-bit、または Linux 64-bit）を選択し、**「パッチ適用」** をクリックします。
6. 完了後、ゲームを起動します。別の言語で起動した場合は、**オプション** $\rightarrow$ **言語** メニューから希望の言語へ切り替えてください。
   - Linux 環境では Steam 終了中であれば起動オプションが自動設定されます。起動中の場合は以下の行を Steam の起動オプションへ設定してください：
   ```
   sh -c 'exec ./PWAAT.x86_64' -- %command%
   ```

---

## ゲーム内アップデートノート

xMod 適用後の初回起動時に、追加されたすべての新機能をまとめたアップデートノートダイアログが、現在の言語設定で自動的に表示されます。

---

## よくある質問とトラブルシューティング

<details>
<summary><b>パッチャーがファイルの書き込みに失敗する、または権限エラーが出ます</b></summary>
実行ファイルをデスクトップやホームディレクトリなど書き込み権限のあるフォルダへ展開していること、およびパッチ処理を開始する前にゲームが完全に終了していることを確認してください。
</details>

<details>
<summary><b>既存のセーブデータは保持されますか？</b></summary>
はい。xMod は全 11 言語に対応するためセーブスロットを 110 スロットへ拡張しつつ既存データを保護しており、これまでのセーブデータとの完全な互換性を保ったまま勲章の永続化機能を追加します。
</details>

<details>
<summary><b>Steam Deck にはどのようにインストールしますか？</b></summary>
Steam Deck を<i>デスクトップモード</i>に切り替え、<code>AATrilogyPatcher-linux</code> をダウンロードして実行権限を付与し、Steam のインストール先に対してパッチを適用してください。<i>ゲームモード</i>に戻ると、すべての拡張機能が有効になります。
</details>

---

## クレジットと謝辞

### PWTrilogy-xMod 開発
- **MOD 開発・Romhacking・エンジニアリング：** [CTPache](https://github.com/CTPache)
- **パッチャー開発（Avalonia / Mara）：** [Worst Aqua Player](https://github.com/WorstAquaPlayer), [CTPache](https://github.com/CTPache), [legendaryX77](https://github.com/legendaryX77)
- **UI デザイン・テキスト調整：** [JauCR](https://github.com/JauCR), [CTPache](https://github.com/CTPache)
- **スプライト復元・アート修正：** [Tox](https://www.youtube.com/@tox2564)

### 翻訳
- スペイン語：[Traducciones Kurain](https://github.com/Traducciones-Kurain/PWTrilogy-ESP/blob/master/README.md)
- イタリア語：[Dragon Punk Team](https://dragonpunkteam.altervista.org/phoenix-wright-ace-attorney-trilogy/)

### スペシャルサンクス
- 会話ログ機能の元となった History Mod の作者 [Pingo](https://github.com/Gabriel28020) 氏に感謝いたします。
- 探偵パートの提示済みマーク機能の元となった [AceAttorneyTrilogy-EvidenceTracker](https://github.com/Wheekz/AceAttorneyTrilogy-EvidenceTracker)（MIT）の作者 [wheekz](https://github.com/Wheekz) 氏に感謝いたします。
- パッチ用ライブラリ「Mara」および関連ツールを提供してくださった [Darkmet98](https://github.com/Darkmet98) 氏に感謝いたします。
- *『逆転裁判』* シリーズを生み出してくださった **巧舟（Shu Takumi）** 氏に深く感謝いたします。
