========================================================
 MUSEU VR – SEGURANÇA DIGITAL
 Projeto Final: Meu Primeiro Ambiente VR
 Web 3.0 | Residência em TIC 29 — Unidade 1, Capítulo 3
========================================================

AUTOR
-----
Francisco Janiel Gomes Rodrigues
Turma: Web 3.0 - Residência em TIC 29

DESCRIÇÃO
---------
Ambiente virtual em VR construído no Unity 6 LTS com XR Interaction
Toolkit, voltado para educação em Segurança Digital. O museu possui
5 estações temáticas representadas por cubos coloridos interativos:

  1. SENHAS         (Cubo Azul)     - Boas práticas de senhas seguras
  2. PHISHING       (Cubo Vermelho) - Como identificar e-mails maliciosos
  3. 2FA            (Cubo Verde)    - Autenticação em dois fatores
  4. LGPD           (Cubo Amarelo)  - Lei Geral de Proteção de Dados
  5. ENG. SOCIAL    (Cubo Roxo)     - Manipulação psicológica em ataques

REQUISITOS TÉCNICOS
-------------------
- Unity 6 LTS (versão 6000.0 ou superior)
- Pacotes: XR Interaction Toolkit 3.4+, Input System
- Universal Render Pipeline (URP)
- Plataforma: Windows / Mac / Linux (modo Editor)

COMO ABRIR O PROJETO
--------------------
1. Abra o Unity Hub
2. Clique em "Open" e selecione a pasta deste projeto
3. Aguarde a importação dos pacotes (3-5 min na primeira vez)
4. No Project window, abra: Assets/Scenes/SampleScene.unity
5. Aperte Play (botao ▶) para testar no Editor

CONTROLES (modo Editor PC)
--------------------------
- WASD          : movimentar-se pelo museu
- Mouse         : olhar ao redor
- Espaço/Shift  : subir / descer
- ESC           : liberar o cursor do mouse

ESTRUTURA DE PASTAS
-------------------
/Assets
  /Scripts        - Scripts C# (GameManager, EstacaoInterativa, etc.)
    /Materials    - Materiais coloridos das estacoes
  /Scenes         - Cena principal
/ProjectSettings  - Configuracoes de Build e XR
/Packages         - Dependencias (manifest.json)

SCRIPTS PRINCIPAIS
------------------
- GameManager.cs          : controla estado global, padrao Singleton
- EstacaoInterativa.cs    : logica de interacao XR das estacoes
- RotacaoSuave.cs         : faz os cubos flutuarem e girarem
- CameraPCMovimento.cs    : movimentacao WASD para testes no PC

LIMITAÇÃO TÉCNICA
-----------------
Projeto desenvolvido e testado em PC sem oculos VR fisico, utilizando
o script CameraPCMovimento.cs para navegacao por mouse e teclado,
conforme permitido na especificacao da tarefa.

MELHORIAS FUTURAS PLANEJADAS
----------------------------
- Texturas PBR realistas (madeira clara, parede creme)
- Modelos 3D de plantas, bancos e quadros decorativos
- Iluminacao cinematografica com Point Lights coloridas
- Skybox HDRI com ceu de fim de tarde (Golden Hour)
- Build executavel (.exe) para distribuicao
- Suporte futuro a Meta Quest via Meta XR SDK