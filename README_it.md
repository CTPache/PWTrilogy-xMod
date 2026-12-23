# Phoenix Wright: Ace Attorney Trilogy - xMod

[English](README.md) | [Español](README_es.md) | **Italiano** | [Português (BR)](README_pt.md) | [Français](README_fr.md) | [Deutsch](README_de.md) | [日本語](README_ja.md) | [한국어](README_ko.md) | [简体中文](README_zh_cn.md) | [繁體中文](README_zh_tw.md)

**PWTrilogy-xMod** è un'espansione e un aggiornamento dei contenuti creato dalla community, progettato per trasformare *Phoenix Wright: Ace Attorney Trilogy* nell'**edizione definitiva** del gioco.

Si tratta di una mod completa che arricchisce l'esperienza con nuove sale interattive, miglioramenti alla qualità della vita (QoL), restauri classici di grafica e dialoghi, colonna sonora orchestrale dinamica, supporto nativo per Linux (Steam Deck), Windows e Android, e coesistenza multilingua senza alterare le lingue ufficiali di CAPCOM.

---

## Caratteristiche principali

### Nuove lingue coesistenti
- **Spagnolo europeo**: Traduzione, interfaccia grafica e voci doppiate adattate da **Traducciones Kurain**.
- **Italiano**: Localizzazione completa sviluppata dal **Dragon Punk Team**.

### Galleria dei riconoscimenti interattiva (Accolades Gallery)
![alt text](image-1.png)
- Nuova sala interattiva nel menu **Galleria** con teche 3D e cornici suddivise per categoria (bronzo, argento e oro).
- **Sincronizzazione bidirezionale con Steam**: Rileva e sincronizza automaticamente gli obiettivi sbloccati su Steam e permette di caricare sul proprio account i riconoscimenti ottenuti giocando offline.
- Notifiche popup *in-game* al momento dello sblocco dei riconoscimenti.

### Cronologia dei dialoghi e Tracciamento prove
![alt text](image.png)
- **Cronologia dei dialoghi**: Rileggi conversazioni, testimonianze, scelte e prove presentate in qualsiasi momento durante il gioco.
- **Tracciamento prove**: Segna prove e profili come **Nuovo** o **Già mostrato** durante le indagini nei tre giochi (attivabile/disattivabile in **Opzioni** $\rightarrow$ **Impostazioni di gioco**).

### Colonna sonora orchestrale in partita
- Nuova opzione nel gioco per alternare in tempo reale tra la colonna sonora originale e gli arrangiamenti orchestrali senza riavviare il brano.

### Sala della musica e Action Studio ampliati
![alt text](image-2.png)
- **Sala della musica ampliata**: Aggiunge *"Gyakuten Meets Orchestra"*, l'album dedicato *"Phoenix Wright: Ace Attorney Trilogy"*, brani *Jazz* / *Piano* e 3 tracce inedite ripristinate in tutte le 11 lingue.
- **Action Studio ampliato**: Ripristina decine di pose e animazioni inedite o mancanti con i nomi ufficiali, oltre ad animazioni bonus per Maya Fey, Mia Fey (evocata da Pearl), Will Powers, Richard Wellington e Miles Edgeworth.

### Qualità della vita e restauri classici
- **Porte Game Over localizzate e Riprova**: Porte metalliche localizzate in tutte le 11 lingue con checkpoint di riprova prima dell'ultima scelta.
- **Nascondi UI, Voci classiche di Phoenix e Lampi schermo**: Nascondi i dialoghi e l'interfaccia in qualsiasi momento, scegli la voce inglese **Moderna** o **Classica** di Phoenix in **Opzioni** $\rightarrow$ **Lingua** e riduci i flash bianchi in **Opzioni** $\rightarrow$ **Impostazioni di gioco**.
- **Lucchetti Psiche, salute e obiettivi**: Ingresso più rapido ai Lucchetti Psiche in *Justice for All*, salvataggio durante i Lucchetti Psiche, ricarica completa della salute tra i segmenti e gestione migliorata degli obiettivi in Selezione capitoli e Modalità Storia.
- **Restauri di arte, sprite, dialoghi e voci**: Crollo classico GBA per Furio Tigre, grafica HD non ritagliata, sfondi nitidi dell'aula, dialoghi mancanti e voci extra di Edgeworth (1-5) e Mia (2-4) ripristinate.

### Supporto multipiattaforma nativo (PC e Android)
- **Linux nativo (64-bit)**: Eseguibile e librerie native con rendering Vulkan/OpenGL, ideale per desktop Linux e **Steam Deck**.
- **Windows (64-bit e 32-bit)**: Runtime a 64 bit per i processori moderni. Il runtime originale a 32 bit viene mantenuto per garantire la massima compatibilità.
- **Android**: App nativa unificata (`PWAAT.apk`) con interfaccia touch adattata, verifica automatica dell'installazione ufficiale di Google Play e creazione automatica del file OBB.

### Patcher universale autonomo e Aggiornamenti Automatici (PWTrilogyPatcher)
- Interfaccia grafica in Avalonia UI tradotta nelle **10 lingue** del gioco (Español, Italiano, English, Português-BR, Français, Deutsch, 日本語, 한국어, 简体中文, 繁體中文).
- **Payload cifrato integrato**: Ogni release pubblica esclusivamente i binari cifrati (`AATrilogyPatcher-linux` / `AATrilogyPatcher.exe` con `patch_payload.bin` cifrato tramite AES-256 usando lo SHA-256 di `PWAAT.exe`, e `Patch-Android.bin` su Android), configurando inoltre automaticamente le opzioni di avvio Steam Linux (`-- %command%`).
- **Aggiornamenti automatici configurabili (PC e Android)**:
  - Al primo avvio (o alla migrazione da un salvataggio precedente), il gioco chiede se desideri attivare il controllo automatico degli aggiornamenti.
  - Puoi attivare o disattivare gli **Aggiornamenti automatici** in qualsiasi momento dal menu **Titolo principale** $\rightarrow$ **Opzioni** $\rightarrow$ **Impostazioni di gioco** (salvando la modifica, il controllo riparte al ritorno al titolo).
  - L'URL non è mai hardcoded: viene letto da `update_url.txt` o dalla variabile d'ambiente `PWAAT_UPDATE_URL` in fase di compilazione.

---

## Istruzioni per l'installazione

1. Vai alla scheda **[Ultime versioni (Releases)](https://github.com/CTPache/PWTrilogy-xMod/releases/latest)**.
2. Scarica il programma adatto alla tua piattaforma:
   - **Windows**: Scarica `AATrilogyPatcher.exe`.
   - **Linux / Steam Deck**: Scarica `AATrilogyPatcher-linux`.
   - **Android**: Assicurati di avere installato il gioco ufficiale da Google Play (`jp.co.capcom.gyakusai123`), installa `PWAAT.apk` e avvialo (genererà automaticamente il file OBB da `Patch-Android.bin`).
3. Su PC, avvia il patcher:
   - Su Linux o Steam Deck, assicurati di concedergli i permessi di esecuzione prima di avviarlo:
     ```bash
     chmod +x AATrilogyPatcher-linux
     ./AATrilogyPatcher-linux
     ```
4. Il patcher rileverà automaticamente il percorso di installazione di Steam. Se non dovesse rilevarlo o se usi un percorso personalizzato, inserisci manualmente la cartella.
5. Seleziona la versione di destinazione appropriata (Windows 32-bit, Windows 64-bit o Linux 64-bit) e premi **"Applica Patch"**.
6. Al termine, avvia il gioco. Se si avvia in un'altra lingua, impostala secondo le tue preferenze dal menu **Opzioni** $\rightarrow$ **Lingua**.
   - Su Linux, se Steam era chiuso il patcher imposterà automaticamente le opzioni di avvio; altrimenti copia questa riga nelle proprietà di Steam:
   ```
   sh -c 'exec ./PWAAT.x86_64' -- %command%
   ```

---

## Note di aggiornamento in gioco

Al primo avvio del gioco dopo l'applicazione della xMod, verrà mostrato automaticamente un riquadro con le note di aggiornamento nella lingua attiva, riassumendo tutte le novità introdotte.

---

## Domande frequenti e risoluzione dei problemi

<details>
<summary><b>Il patcher non riesce a scrivere i file o segnala un errore di permessi?</b></summary>
Assicurati di aver estratto l'eseguibile in una cartella con permessi di scrittura dell'utente (come il Desktop o la cartella Home) e che il gioco sia completamente chiuso prima di avviare l'applicazione della patch.
</details>

<details>
<summary><b>I miei salvataggi vengono conservati?</b></summary>
Sì. La xMod preserva ed espande gli slot di salvataggio (110 slot per ospitare tutte le 11 lingue), mantenendo la piena compatibilità con i tuoi salvataggi precedenti e aggiungendo la persistenza dei riconoscimenti.
</details>

<details>
<summary><b>Come si installa su Steam Deck?</b></summary>
Passa alla <i>Modalità Desktop</i> su Steam Deck, scarica <code>AATrilogyPatcher-linux</code>, assegnagli i permessi di esecuzione e avvialo per applicare la patch alla tua installazione Steam. Tornando alla <i>Modalità Gioco (Gaming Mode)</i>, tutte le novità saranno attive.
</details>

---

## Crediti e ringraziamenti

### Sviluppo di PWTrilogy-xMod
- **Sviluppo della mod, Romhacking e Ingegneria:** [CTPache](https://github.com/CTPache)
- **Sviluppo del Patcher (Avalonia / Mara):** [Worst Aqua Player](https://github.com/WorstAquaPlayer), [CTPache](https://github.com/CTPache), [legendaryX77](https://github.com/legendaryX77)
- **Design dell'interfaccia e adattamento testi:** [JauCR](https://github.com/JauCR), [CTPache](https://github.com/CTPache)
- **Restauro Sprite e Grafica:** [Tox](https://www.youtube.com/@tox2564)

### Traduzioni
- Spagnolo: [Traducciones Kurain](https://github.com/Traducciones-Kurain/PWTrilogy-ESP/blob/master/README.md)
- Italiano: [Dragon Punk Team](https://dragonpunkteam.altervista.org/phoenix-wright-ace-attorney-trilogy/)

### Ringraziamenti speciali
- A [Pingo](https://github.com/Gabriel28020) per la mod originale della Cronologia dei dialoghi.
- A [wheekz](https://github.com/Wheekz) per [AceAttorneyTrilogy-EvidenceTracker](https://github.com/Wheekz/AceAttorneyTrilogy-EvidenceTracker) (MIT), integrato nativamente per il tracciamento delle prove nelle indagini.
- A [Darkmet98](https://github.com/Darkmet98) per la libreria e gli strumenti di patching Mara.
- A **Shu Takumi** per aver dato vita alla saga di *Ace Attorney*.
