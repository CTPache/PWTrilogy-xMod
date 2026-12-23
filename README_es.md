# Phoenix Wright: Ace Attorney Trilogy - xMod

[English](README.md) | **Español** | [Italiano](README_it.md) | [Português (BR)](README_pt.md) | [Français](README_fr.md) | [Deutsch](README_de.md) | [日本語](README_ja.md) | [한국어](README_ko.md) | [简体中文](README_zh_cn.md) | [繁體中文](README_zh_tw.md)

**PWTrilogy-xMod** es una expansión comunitaria y actualización de contenido diseñada para convertir *Phoenix Wright: Ace Attorney Trilogy* en la **edición definitiva** del juego.

Se trata de un mod integral que expande la experiencia con nuevas salas interactivas, mejoras en la calidad de vida (QoL), restauraciones clásicas de arte y diálogos, banda sonora orquestal dinámica, soporte nativo para Linux (Steam Deck), Windows y Android, y coexistencia multilingüe sin alterar los idiomas oficiales de CAPCOM.

---

## Características principales

### Nuevos idiomas coexistentes
- **Español de España**: Traducción, interfaz gráfica y voces adaptadas por **Traducciones Kurain**.
- **Italiano**: Localización completa desarrollada por el **Dragon Punk Team**.

### Galería de galardones interactiva
![alt text](image-1.png)
- Nueva sala interactiva en el menú de la **Galería** con vitrinas tridimensionales y marcos por categoría (bronce, plata y oro).
- **Sincronización bidireccional con Steam**: Detecta y sincroniza automáticamente los logros desbloqueados en Steam, y permite subir a tu cuenta los galardones conseguidos mientras jugabas offline.
- Notificaciones emergentes *in-game* al desbloquear galardones.

### Historial de conversación y Rastreador de pruebas
![alt text](image.png)
- **Historial de conversación**: Revisa diálogos anteriores, testimonios, elecciones y pruebas presentadas en cualquier momento durante la partida.
- **Rastreador de pruebas**: Marca pruebas y perfiles como **Nuevos** o **Vistos** al presentarlos durante las investigaciones en los tres juegos (activable/desactivable en **Opciones** $\rightarrow$ **Ajustes de juego**).

### Banda Sonora Orquestal en partida
- Nueva opción en partida para alternar en vivo entre la música original y los arreglos orquestales durante la historia sin reiniciar la pista actual.

### Sala de Música y Action Studio Ampliados
![alt text](image-2.png)
- **Sala de Música ampliada**: Añade el álbum *"Gyakuten Meets Orchestra"*, el álbum dedicado *"Phoenix Wright: Ace Attorney Trilogy"*, temas completos de *Jazz* / *Piano* y 3 pistas inéditas restauradas en los 11 idiomas.
- **Action Studio ampliado**: Restaura decenas de poses y animaciones inéditas o faltantes con sus nombres oficiales, además de animaciones bonus de Maya Fey, Mia Fey (canalizada por Pearl), Will Powers, Richard Wellington y Miles Edgeworth.

### Calidad de Vida y Restauraciones Clásicas
- **Puertas de Game Over localizadas y Reintentar**: Puertas metálicas en relieve adaptadas a los 11 idiomas (incluyendo *Culpado* / *Culpada* en portugués) con reintento automático justo antes de tu última decisión.
- **Ocultar interfaz, Voces Clásicas de Phoenix y Destellos**: Oculta cuadros de diálogo e interfaz en cualquier momento, alterna la voz inglesa de Phoenix entre **Modernas** y **Clásicas** desde **Opciones** $\rightarrow$ **Idioma**, y reduce los destellos blancos en **Opciones** $\rightarrow$ **Ajustes de juego**.
- **Psicocandados, vida y logros**: Entrada más ágil a los Psicocandados en *Justice for All*, guardado de partida durante Psicocandados, recarga de vida al 100 % entre segmentos y logros más justos en Selección de capítulos y Modo Historia.
- **Restauraciones de arte, sprites, diálogos y voces**: Desenlace clásico de GBA de Furio Tigre, arte HD sin recortes, fondos nítidos originales del juzgado, diálogos y planos de situación restaurados y voces *«¡Un momento!»* de Edgeworth (1-5) y Mia (2-4).

### Soporte Multiplataforma Nativo (PC y Android)
- **Linux Nativo (64-bit)**: Ejecutable y librerías nativas con renderizado Vulkan/OpenGL, ideal para escritorios Linux y **Steam Deck**.
- **Windows (64-bit y 32-bit)**: Runtimes de 64 bits para procesadores actuales. Se conserva el runtime original de 32 bits por compatibilidad.
- **Android**: Aplicación nativa unificada (`PWAAT.apk`) con interfaz táctil adaptada, validación automática de la instalación oficial de Google Play y generación automática del OBB.

### Parcheador Universal Autocontenido y Auto-Actualizaciones (PWTrilogyPatcher)
- Interfaz gráfica en Avalonia UI traducida a los **10 idiomas** del juego (Español, Italiano, English, Português-BR, Français, Deutsch, 日本語, 한국어, 简体中文, 繁體中文).
- **Payload cifrado integrado**: Cada release publica únicamente los binarios cifrados (`AATrilogyPatcher-linux` / `AATrilogyPatcher.exe` con `patch_payload.bin` cifrado mediante AES-256 y la clave SHA-256 de `PWAAT.exe`, y `Patch-Android.bin` en Android) — nunca un `Patch-Steam.zip` sin cifrar — configurando además automáticamente los parámetros de lanzamiento en Steam Linux con `-- %command%`.
- **Sistema de Auto-Actualizaciones Configurable (PC y Android)**:
  - En el primer arranque (o al migrar desde un save anterior), el juego pregunta si deseas activar la comprobación automática de actualizaciones.
  - Puedes activar o desactivar **Act. automáticas** en cualquier momento desde **Opciones** $\rightarrow$ **Ajustes de juego** en el **Menú principal** (al guardar el cambio y volver al título, se vuelve a comprobar automáticamente si hay una nueva versión).
  - La URL de origen nunca va hardcoded: se resuelve en tiempo de ejecución desde `update_url.txt` (junto al juego en PC o en el directorio externo de la app en Android) o mediante la variable de entorno en tiempo de compilación `PWAAT_UPDATE_URL`.
  - En PC, al aceptar una actualización, el juego descarga el nuevo `AATrilogyPatcher-*` de la release y lo ejecuta con `-u` para descifrar el nuevo `patch_payload.bin` usando tu `PWAAT.exe` / `PWAAT.exe_ori` original y actualizar el juego.
  - En Android, la app unificada `PWAAT.apk` utiliza la instalación original para generar su OBB (`Patch-Android.bin`) y soporta auto-actualización de APK/OBB.

---

## Instrucciones de Instalación

1. Dirígete a la pestaña de **[Últimas Versiones (Releases)](https://github.com/CTPache/PWTrilogy-xMod/releases/latest)**.
2. Descarga el instalador correspondiente a tu plataforma:
   - **Windows**: Descarga `AATrilogyPatcher.exe`.
   - **Linux / Steam Deck**: Descarga `AATrilogyPatcher-linux`.
   - **Android**: Asegúrate de tener instalada la app oficial de Google Play (`jp.co.capcom.gyakusai123`), instala `PWAAT.apk` y ábrela (en el primer arranque validará tu instalación, descargará `Patch-Android.bin` y generará el OBB parcheado automáticamente).
3. En PC, ejecuta el parcheador:
   - En Linux o Steam Deck, asegúrate de otorgarle permisos de ejecución antes de abrirlo:
     ```bash
     chmod +x AATrilogyPatcher-linux
     ./AATrilogyPatcher-linux
     ```
4. El parcheador detectará automáticamente la ruta de instalación de Steam. Si no la detecta o utilizas una instalación personalizada, introduce la ruta manualmente.
5. Selecciona la versión de destino adecuada (Windows 32-bit, Windows 64-bit o Linux 64-bit) y presiona **«Parchear»**.
6. Una vez completado, abre el juego. Si arranca en otro idioma, cámbialo a tu preferencia en el menú **Opciones** $\rightarrow$ **Idioma**.
   - En Linux, si Steam está cerrado el parcheador configurará automáticamente los parámetros de lanzamiento; si no, copia desde el propio parcheador esta línea en Propiedades de Steam:
   ```
   sh -c 'exec ./PWAAT.x86_64' -- %command%
   ```

---

## Notas de la Actualización In-Game y CLI de Actualización

Al iniciar el juego por primera vez tras aplicar el xMod, se desplegará automáticamente un cuadro de diálogo con las notas de la actualización en tu idioma activo, resumiendo todas las novedades incorporadas.

### Compilación desde código fuente y modo headless

```bash
PWAAT_UPDATE_URL="https://github.com/CTPache/PWTrilogy-xMod" bash build_patcher_linux.sh -v
PWAAT_UPDATE_URL="https://github.com/CTPache/PWTrilogy-xMod" bash build_patcher_windows.sh -v
```

- Usa `-v` / `--verbose` (`SHOW_BUILD_LOG=1`) para mostrar la salida completa de compilación (`dotnet publish`) por stdout.
- Modo de actualización desatendida empleado por el auto-actualizador del juego:
  ```bash
  ./AATrilogyPatcher-linux -u --game-dir "<ruta>" [--update-url "<url>"] [--wait-pid <pid>] [--relaunch "<exe>"]
  ```

---

## Preguntas Frecuentes y Solución de Problemas

<details>
<summary><b>¿El parcheador falla al escribir archivos o reporta error de permisos?</b></summary>
Asegúrate de haber extraído el ejecutable en una carpeta con permisos de escritura de usuario (como tu Escritorio o carpeta personal) y de que el juego esté completamente cerrado antes de iniciar el parcheo.
</details>

<details>
<summary><b>¿Mis partidas guardadas se conservan?</b></summary>
Sí. El xMod preserva y expande las ranuras de datos de guardado (110 ranuras para acomodar los 11 idiomas), manteniendo plena compatibilidad con tus partidas anteriores e incorporando la persistencia de galardones.
</details>

<details>
<summary><b>¿Cómo se instala en Steam Deck?</b></summary>
Entra en el <i>Modo Escritorio</i> de tu Steam Deck, descarga <code>AATrilogyPatcher-linux</code>, dale permisos de ejecución y ejecútalo para aplicar el mod sobre tu instalación de Steam. Al volver al <i>Modo Juego</i>, las novedades estarán activas.
</details>

---

## Créditos y Reconocimientos

### Desarrollo de PWTrilogy-xMod
- **Desarrollo del mod, Romhacking e Ingeniería:** [CTPache](https://github.com/CTPache)
- **Desarrollo del Parcheador (Avalonia / Mara):** [Worst Aqua Player](https://github.com/WorstAquaPlayer), [CTPache](https://github.com/CTPache), [legendaryX77](https://github.com/legendaryX77)
- **Diseño de Interfaz y Ajustes de Textos:** [JauCR](https://github.com/JauCR), [CTPache](https://github.com/CTPache)
- **Restauración de Sprites y Arte:** [Tox](https://www.youtube.com/@tox2564)

### Traducciones 
- Al Español [Traducciones Kurain](https://github.com/Traducciones-Kurain/PWTrilogy-ESP/blob/master/README.md)
- Al Italiano [Dragon Punk Team](https://dragonpunkteam.altervista.org/phoenix-wright-ace-attorney-trilogy/)

### Agradecimientos Especiales
- A [Pingo](https://github.com/Gabriel28020) por el mod original de Historial de conversación.
- A [wheekz](https://github.com/Wheekz) por [AceAttorneyTrilogy-EvidenceTracker](https://github.com/Wheekz/AceAttorneyTrilogy-EvidenceTracker) (MIT), integrado de forma nativa para el rastreo de pruebas en investigaciones.
- A [Darkmet98](https://github.com/Darkmet98) por la librería y herramientas de parcheo Mara.
- A **Shu Takumi** por dar vida a la saga *Ace Attorney*.
