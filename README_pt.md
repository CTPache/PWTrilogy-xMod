# Phoenix Wright: Ace Attorney Trilogy - xMod

[English](README.md) | [Español](README_es.md) | [Italiano](README_it.md) | **Português (BR)** | [Français](README_fr.md) | [Deutsch](README_de.md) | [日本語](README_ja.md) | [한국어](README_ko.md) | [简体中文](README_zh_cn.md) | [繁體中文](README_zh_tw.md)

**PWTrilogy-xMod** é uma expansão comunitária e atualização de conteúdo desenvolvida para transformar *Phoenix Wright: Ace Attorney Trilogy* na **edição definitiva** do jogo.

Trata-se de um mod completo que aprimora a experiência com novas salas interativas, melhorias de qualidade de vida (QoL), restaurações clássicas de arte e diálogos, trilha sonora orquestral dinâmica, suporte nativo para Linux (Steam Deck), Windows e Android, além de coexistência multilíngue sem alterar os idiomas oficiais da CAPCOM.

---

## Principais recursos

### Novos idiomas coexistentes
- **Espanhol europeu**: Tradução, interface gráfica e vozes dubladas adaptadas pela **Traducciones Kurain**.
- **Italiano**: Localização completa desenvolvida pela **Dragon Punk Team**.

### Galeria de Conquistas Interativa (Accolades Gallery)
![alt text](image-1.png)
- Nova sala interativa no menu **Galeria** com vitrines 3D e molduras por categoria (bronze, prata e ouro).
- **Sincronização bidirecional com o Steam**: Detecta e sincroniza automaticamente as conquistas desbloqueadas no Steam, e permite enviar para sua conta as conquistas obtidas jogando offline.
- Notificações pop-up *in-game* ao desbloquear conquistas.

### Histórico de Diálogos e Rastreador de Provas
![alt text](image.png)
- **Histórico de Diálogos**: Revise conversas anteriores, depoimentos, escolhas e provas apresentadas a qualquer momento.
- **Rastreador de Provas**: Marca provas e perfis como **Novo** ou **Já mostrado** durante as investigações nos três jogos (ativável/desativável em **Opções** $\rightarrow$ **Configurações do Jogo**).

### Trilha Sonora Orquestral durante o jogo
- Nova opção no jogo para alternar ao vivo entre a trilha sonora original e os arranjos orquestrais sem reiniciar a faixa atual.

### Sala de Música e Action Studio Expandidos
![alt text](image-2.png)
- **Sala de Música expandida**: Adiciona *"Gyakuten Meets Orchestra"*, o álbum dedicado *"Phoenix Wright: Ace Attorney Trilogy"*, faixas de *Jazz* / *Piano* e 3 músicas inéditas restauradas nos 11 idiomas.
- **Action Studio expandido**: Restaura dezenas de poses e animações inéditas ou ausentes com seus nomes oficiais, além de animações bônus para Maya Fey, Mia Fey (canalizada por Pearl), Will Powers, Richard Wellington e Miles Edgeworth.

### Qualidade de Vida e Restaurações Clássicas
- **Portas de Game Over localizadas e Tentar Novamente**: Portas metálicas em relevo nos 11 idiomas (incluindo *Culpado* / *Culpada* em português) com checkpoints para tentar novamente antes da última escolha.
- **Ocultar UI, Vozes Clássicas de Phoenix e Flashes de Tela**: Oculte caixas de texto e interface quando quiser, alterne a voz em inglês de Phoenix entre **Modernas** e **Clássicas** em **Opções** $\rightarrow$ **Idioma** e reduza flashes brancos em **Opções** $\rightarrow$ **Configurações do Jogo**.
- **Psico-Cadeados, vida e conquistas**: Entrada mais rápida nos Psico-Cadeados em *Justice for All*, salvamento durante Psico-Cadeados, recarga de 100% da barra de vida entre segmentos e conquistas mais justas na Seleção de Capítulos e Modo História.
- **Restaurações de arte, sprites, diálogos e vozes**: Colapso clássico de GBA de Furio Tigre, artes em HD sem cortes, fundos nítidos do tribunal, diálogos perdidos restaurados e falas *"Hold it!"* de Edgeworth (1-5) e Mia (2-4).

### Suporte Multiplataforma Nativo (PC e Android)
- **Linux Nativo (64-bit)**: Executável e bibliotecas nativas com renderização Vulkan/OpenGL, ideal para desktops Linux e **Steam Deck**.
- **Windows (64-bit e 32-bit)**: Runtimes de 64 bits para processadores modernos. O runtime original de 32 bits é mantido para total compatibilidade.
- **Android**: Aplicativo nativo unificado (`PWAAT.apk`) com interface de toque adaptada, validação automática da instalação oficial da Google Play e geração automática do OBB.

### Instalador Universal Autocontido e Atualizações Automáticas (PWTrilogyPatcher)
- Interface gráfica em Avalonia UI traduzida para os **10 idiomas** do jogo (Español, Italiano, English, Português-BR, Français, Deutsch, 日本語, 한국어, 简体中文, 繁體中文).
- **Payload criptografado integrado**: Cada release distribui apenas os binários criptografados (`AATrilogyPatcher-linux` / `AATrilogyPatcher.exe` com `patch_payload.bin` criptografado via AES-256 pela chave SHA-256 de `PWAAT.exe`, e `Patch-Android.bin` no Android), configurando automaticamente as opções de inicialização no Steam Linux (`-- %command%`).
- **Atualizações automáticas configuráveis (PC e Android)**:
  - Na primeira inicialização (ou ao migrar um save existente), o jogo pergunta se você deseja ativar a verificação automática de atualizações.
  - É possível ativar ou desativar nas configurações do **Menu Principal** $\rightarrow$ **Opções** $\rightarrow$ **Configurações do Jogo**; ao salvar a alteração, uma nova verificação é executada ao retornar ao título.
  - A URL nunca fica fixa no código: é resolvida via `update_url.txt` em tempo de execução ou `PWAAT_UPDATE_URL` na compilação.

---

## Instruções de Instalação

1. Acesse a aba **[Últimos Lançamentos (Releases)](https://github.com/CTPache/PWTrilogy-xMod/releases/latest)**.
2. Baixe o instalador correspondente à sua plataforma:
   - **Windows**: Baixe `AATrilogyPatcher.exe`.
   - **Linux / Steam Deck**: Baixe `AATrilogyPatcher-linux`.
   - **Android**: Instale o app oficial da Google Play (`jp.co.capcom.gyakusai123`), instale `PWAAT.apk` e abra-o para baixar `Patch-Android.bin` e gerar o OBB automaticamente.
3. No PC, execute o instalador de patch:
   - No Linux ou Steam Deck, certifique-se de conceder permissão de execução antes de executá-lo:
     ```bash
     chmod +x AATrilogyPatcher-linux
     ./AATrilogyPatcher-linux
     ```
4. O instalador detectará automaticamente o caminho de instalação do Steam. Caso não encontre ou você utilize um diretório personalizado, informe o caminho manualmente.
5. Selecione a versão de destino adequada (Windows 32-bit, Windows 64-bit ou Linux 64-bit) e clique em **"Instalar Patch"**.
6. Ao concluir, abra o jogo. Se ele iniciar em outro idioma, altere para o seu idioma preferido no menu **Opções** $\rightarrow$ **Idioma**.
   - No Linux, o instalador configura automaticamente as opções do Steam se ele estiver fechado; caso contrário, copie esta linha:
   ```
   sh -c 'exec ./PWAAT.x86_64' -- %command%
   ```

---

## Notas da Atualização no Jogo

Ao iniciar o jogo pela primeira vez após aplicar o xMod, uma janela será exibida automaticamente com as notas da atualização no seu idioma ativo, resumindo todas as novidades adicionadas.

---

## Perguntas Frequentes e Solução de Problemas

<details>
<summary><b>O instalador falha ao gravar arquivos ou informa erro de permissão?</b></summary>
Certifique-se de ter extraído o executável em uma pasta com permissões de escrita do usuário (como a Área de Trabalho ou sua pasta pessoal) e que o jogo esteja completamente fechado antes de iniciar o processo.
</details>

<details>
<summary><b>Meus jogos salvos são preservados?</b></summary>
Sim. O xMod preserva e expande os slots de salvamento (110 slots para acomodar todos os 11 idiomas), mantendo compatibilidade total com seus saves anteriores e adicionando persistência às conquistas da galeria.
</details>

<details>
<summary><b>Como instalar no Steam Deck?</b></summary>
Entre no <i>Modo Área de Trabalho (Desktop Mode)</i> no seu Steam Deck, baixe o arquivo <code>AATrilogyPatcher-linux</code>, conceda permissão de execução e execute-o para aplicar o patch na sua instalação do Steam. Ao voltar para o <i>Modo Jogo (Gaming Mode)</i>, todas as melhorias estarão ativas.
</details>

---

## Créditos e Agradecimentos

### Desenvolvimento do PWTrilogy-xMod
- **Desenvolvimento do Mod, Romhacking e Engenharia:** [CTPache](https://github.com/CTPache)
- **Desenvolvimento do Patcher (Avalonia / Mara):** [Worst Aqua Player](https://github.com/WorstAquaPlayer), [CTPache](https://github.com/CTPache), [legendaryX77](https://github.com/legendaryX77)
- **Design de Interface e Ajustes de Texto:** [JauCR](https://github.com/JauCR), [CTPache](https://github.com/CTPache)
- **Restauração de Sprites e Arte:** [Tox](https://www.youtube.com/@tox2564)

### Traduções
- Espanhol: [Traducciones Kurain](https://github.com/Traducciones-Kurain/PWTrilogy-ESP/blob/master/README.md)
- Italiano: [Dragon Punk Team](https://dragonpunkteam.altervista.org/phoenix-wright-ace-attorney-trilogy/)

### Agradecimentos Especiais
- A [Pingo](https://github.com/Gabriel28020) pelo mod original de Histórico de Diálogos.
- A [wheekz](https://github.com/Wheekz) pelo [AceAttorneyTrilogy-EvidenceTracker](https://github.com/Wheekz/AceAttorneyTrilogy-EvidenceTracker) (MIT), integrado nativamente para o rastreamento de provas em investigações.
- A [Darkmet98](https://github.com/Darkmet98) pela biblioteca e ferramentas de patching Mara.
- A **Shu Takumi** por dar vida à série *Ace Attorney*.
