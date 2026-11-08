# Editar a apresentação no Unity

A fonte, os cartões, as abas, os botões de navegação e o tutorial estão salvos
nas cenas. O Play conecta os eventos e aplica o estado da partida; não reaplica
o tema visual nem reconstrói esses controles.

- `MainScene`: interface principal e grimório fechado em `Canvas/TutorialPanel`.
  A coluna usa `VerticalLayoutGroup`: ajuste espaçamento e margens nele, a fonte
  nos textos e o espaço do livro/erro nos respectivos `LayoutElement`.
- `GameIntroduction`: Canvas independente, salvo na MainScene. Para visualizar
  e editar a fala fora do Play, habilite temporariamente seu componente Canvas.
  Deixe-o desabilitado ao salvar para não cobrir a interface antes do tutorial.
- `MapScene`: cartões e textos das fases já estão dimensionados e salvos.
- `GrimoireScene` e `MenuScene`: textos já usam Pixel Code nos próprios objetos.
- `ArenaEditorPreview`: prévia EditorOnly do mago e do boneco, com arte real.
  Ela não representa o progresso do jogador e é escondida ao dar Play.
- `VictoryOverlay` e `CombatDefeatOverlay`: entrada configurada pelo componente
  `ModalEntrance`, com referência ao cartão já salvo. Ajuste duração, escala
  inicial e acomodação no Inspector; a escala afeta apenas o cartão. O fundo
  continua cobrindo a tela e os botões recebem interação após a entrada.
- `CodeEditorPanel/CodeValidationFeedback`: brilho de validação com cor e duração
  ajustáveis no Inspector. O objeto já fica salvo na cena, sem capturar cliques.
  A confirmação usa a área de feedback existente e é cancelada por edição,
  erro ou troca de fase. Digitação e restauração do progresso não o disparam.

Textos da fase, código, mensagens de erro, realce do tutorial, combate e
animações continuam dinâmicos. A numeração do código acompanha o conteúdo.

O comando **PrograMago → Preparar apresentação salva** é uma operação explícita
de autoria/manutenção: atualiza as cenas com os padrões do projeto e salva os
arquivos. Não é executado ao iniciar o jogo. Edições visuais comuns podem ser
feitas diretamente no Inspector, sem executar esse comando novamente.
