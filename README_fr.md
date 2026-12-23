# Phoenix Wright: Ace Attorney Trilogy - xMod

[English](README.md) | [Español](README_es.md) | [Italiano](README_it.md) | [Português (BR)](README_pt.md) | **Français** | [Deutsch](README_de.md) | [日本語](README_ja.md) | [한국어](README_ko.md) | [简体中文](README_zh_cn.md) | [繁體中文](README_zh_tw.md)

**PWTrilogy-xMod** est une extension communautaire et mise à jour de contenu conçue pour transformer *Phoenix Wright: Ace Attorney Trilogy* en **édition définitive** du jeu.

Il s'agit d'un mod complet qui enrichit l'expérience avec de nouvelles salles interactives, des améliorations de confort (QoL), des restaurations graphiques et de dialogues, une bande-son orchestrale dynamique, la prise en charge native sous Linux (Steam Deck), Windows et Android, ainsi qu'une coexistence multilingue sans altérer les langues officielles de CAPCOM.

---

## Fonctionnalités principales

### Nouvelles langues coexistantes
- **Espagnol européen** : Traduction, interface graphique et doublages adaptés par **Traducciones Kurain**.
- **Italien** : Localisation complète développée par **Dragon Punk Team**.

### Galerie des distinctions interactive (Accolades Gallery)
![alt text](image-1.png)
- Nouvelle salle interactive dans le menu **Galerie** avec des vitrines 3D et des cadres par catégorie (bronze, argent et or).
- **Synchronisation bidirectionnelle avec Steam** : Détecte et synchronise automatiquement les succès débloqués sur Steam, et permet d'envoyer vers votre compte les distinctions obtenues en jouant hors ligne.
- Notifications contextuelles en jeu lors du déblocage d'une distinction.

### Historique des dialogues et Suivi des preuves
![alt text](image.png)
- **Historique des dialogues** : Consultez les conversations précédentes, témoignages, choix et preuves présentées à tout moment.
- **Suivi des preuves** : Indique les preuves et profils **Nouveaux** ou **Déjà vus** lors des présentations en enquête dans les trois jeux (activable dans **Options** $\rightarrow$ **Paramètres du jeu**).

### Bande-son orchestrale en jeu
- Nouvelle option en jeu permettant d'alterner en direct entre la bande-son originale et les arrangements orchestraux sans redémarrer la piste en cours.

### Salle de musique et Action Studio étendus
![alt text](image-2.png)
- **Salle de musique étendue** : Ajoute *« Gyakuten Meets Orchestra »*, l'album dédié *« Phoenix Wright: Ace Attorney Trilogy »*, des pistes *Jazz* / *Piano* et 3 morceaux inutilisés restaurés dans les 11 langues.
- **Action Studio étendu** : Restaure des dizaines de poses et animations inédites ou manquantes avec leurs noms officiels, plus des animations bonus pour Maya Fey, Mia Fey (canalisée par Pearl), Will Powers, Richard Wellington et Miles Edgeworth.

### Confort de jeu et restaurations classiques
- **Portes Game Over localisées et Réessayer** : Portes métalliques en relief dans les 11 langues avec points de reprise avant votre dernier choix.
- **Masquer l'UI, Voix classiques de Phoenix et Flashs** : Masquez les boîtes de dialogue et l'interface à tout moment, choisissez la voix anglaise **Moderne** ou **Classique** de Phoenix dans **Options** $\rightarrow$ **Langue**, et réduisez les flashs blancs dans **Options** $\rightarrow$ **Paramètres du jeu**.
- **Verrous-Psyché, jauge de vie et succès** : Entrée accélérée dans les Verrous-Psyché de *Justice for All*, sauvegarde pendant les Verrous-Psyché, restauration complète de la vie entre les segments et gestion plus juste des succès en Sélection de chapitres et Mode Histoire.
- **Restaurations d'art, sprites, dialogues et voix** : Craquage GBA classique de Furio Tigre, illustrations HD non recadrées, décors nets du tribunal, dialogues et plans de situation restaurés, ainsi que les *« Un instant ! »* d'Edgeworth (1-5) et Mia (2-4).

### Support multiplateforme natif (PC et Android)
- **Linux natif (64 bits)** : Exécutable et bibliothèques natifs avec rendu Vulkan/OpenGL, idéal pour les PC sous Linux et le **Steam Deck**.
- **Windows (64 bits et 32 bits)** : Environnements d'exécution 64 bits pour les processeurs modernes. L'environnement 32 bits d'origine est conservé pour garantir une compatibilité totale.
- **Android** : Application native unifiée (`PWAAT.apk`) avec interface tactile adaptée, vérification automatique de la version officielle Google Play et génération automatique de l'OBB.

### Patcheur universel autonome et Mises à jour automatiques (PWTrilogyPatcher)
- Interface graphique Avalonia UI traduite dans les **10 langues** du jeu (Español, Italiano, English, Português-BR, Français, Deutsch, 日本語, 한국어, 简体中文, 繁體中文).
- **Charge utile chiffrée intégrée** : Chaque release publie uniquement les binaires chiffrés (`AATrilogyPatcher-linux` / `AATrilogyPatcher.exe` intégrant `patch_payload.bin` chiffré en AES-256 via SHA-256 de `PWAAT.exe`, et `Patch-Android.bin` sur Android) et configure automatiquement les options de lancement Steam Linux (`-- %command%`).
- **Mises à jour automatiques configurables (PC et Android)** :
  - Au premier démarrage (ou lors de la migration d'une sauvegarde), le jeu demande si vous souhaitez activer la vérification automatique.
  - Option modifiable dans **Menu Principal** $\rightarrow$ **Options** $\rightarrow$ **Paramètres du jeu** (la sauvegarde déclenche une nouvelle vérification au retour à l'écran titre).
  - L'URL n'est jamais codée en dur : elle est résolue via `update_url.txt` ou `PWAAT_UPDATE_URL` à la compilation.

---

## Instructions d'installation

1. Rendez-vous sur la page **[Dernières versions (Releases)](https://github.com/CTPache/PWTrilogy-xMod/releases/latest)**.
2. Téléchargez l'installateur correspondant à votre plateforme :
   - **Windows** : Téléchargez `AATrilogyPatcher.exe`.
   - **Linux / Steam Deck** : Téléchargez `AATrilogyPatcher-linux`.
   - **Android** : Installez d'abord l'application officielle Google Play (`jp.co.capcom.gyakusai123`), installez `PWAAT.apk` puis lancez-le pour télécharger `Patch-Android.bin` et générer l'OBB patché automatiquement.
3. Sur PC, lancez le patcheur :
   - Sous Linux ou Steam Deck, assurez-vous de lui accorder les droits d'exécution avant de le lancer :
     ```bash
     chmod +x AATrilogyPatcher-linux
     ./AATrilogyPatcher-linux
     ```
4. Le patcheur détectera automatiquement le chemin d'installation Steam. S'il ne le trouve pas ou si vous utilisez un dossier personnalisé, saisissez le chemin manuellement.
5. Sélectionnez la version cible appropriée (Windows 32 bits, Windows 64 bits ou Linux 64 bits) puis cliquez sur **« Patcher »**.
6. Une fois terminé, lancez le jeu. S'il démarre dans une autre langue, changez-la selon votre préférence dans le menu **Options** $\rightarrow$ **Langue**.
   - Sous Linux, le patcheur configure automatiquement Steam s'il est fermé ; sinon, copiez cette ligne dans les options de lancement Steam :
   ```
   sh -c 'exec ./PWAAT.x86_64' -- %command%
   ```

---

## Notes de mise à jour en jeu

Lors du premier lancement du jeu après l'application du xMod, une boîte de dialogue affichera automatiquement les notes de mise à jour dans votre langue active, résumant toutes les nouveautés ajoutées.

---

## Foire aux questions et dépannage

<details>
<summary><b>Le patcheur échoue à écrire des fichiers ou signale une erreur de permissions ?</b></summary>
Assurez-vous d'avoir placé l'exécutable dans un dossier disposant de droits d'écriture (comme votre Bureau ou votre dossier personnel) et que le jeu est complètement fermé avant de démarrer l'opération.
</details>

<details>
<summary><b>Mes sauvegardes sont-elles conservées ?</b></summary>
Oui. Le xMod préserve et étend les emplacements de sauvegarde (110 emplacements pour accueillir les 11 langues), en maintenant une compatibilité totale avec vos anciennes sauvegardes tout en ajoutant la persistance des distinctions.
</details>

<details>
<summary><b>Comment installer le mod sur Steam Deck ?</b></summary>
Passez en <i>Mode Bureau (Desktop Mode)</i> sur votre Steam Deck, téléchargez <code>AATrilogyPatcher-linux</code>, accordez-lui les permissions d'exécution et lancez-le pour patcher votre installation Steam. De retour en <i>Mode Jeu (Gaming Mode)</i>, toutes les améliorations seront actives.
</details>

---

## Crédits et remerciements

### Développement de PWTrilogy-xMod
- **Développement du mod, Romhacking & Ingénierie :** [CTPache](https://github.com/CTPache)
- **Développement du patcheur (Avalonia / Mara) :** [Worst Aqua Player](https://github.com/WorstAquaPlayer), [CTPache](https://github.com/CTPache), [legendaryX77](https://github.com/legendaryX77)
- **Design d'interface et ajustements de textes :** [JauCR](https://github.com/JauCR), [CTPache](https://github.com/CTPache)
- **Restauration de sprites et graphismes :** [Tox](https://www.youtube.com/@tox2564)

### Traductions
- Espagnol : [Traducciones Kurain](https://github.com/Traducciones-Kurain/PWTrilogy-ESP/blob/master/README.md)
- Italien : [Dragon Punk Team](https://dragonpunkteam.altervista.org/phoenix-wright-ace-attorney-trilogy/)

### Remerciements particuliers
- À [Pingo](https://github.com/Gabriel28020) pour le mod original d'Historique des dialogues.
- À [wheekz](https://github.com/Wheekz) pour [AceAttorneyTrilogy-EvidenceTracker](https://github.com/Wheekz/AceAttorneyTrilogy-EvidenceTracker) (MIT), intégré nativement pour le suivi des preuves en enquête.
- À [Darkmet98](https://github.com/Darkmet98) pour la bibliothèque et les outils de patching Mara.
- À **Shu Takumi** pour avoir donné vie à la saga *Ace Attorney*.
