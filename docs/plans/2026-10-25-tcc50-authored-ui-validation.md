# TCC-50 — validação da apresentação salva

- Fonte Pixel Code salva em MainScene, MapScene, GrimoireScene e MenuScene.
  Removida a substituição global de fonte ao iniciar.
- Navegação do mapa, ajuda e tutorial completos salvos na MainScene. Eventos
  conectados ao iniciar, sem recriar esses controles.
- Tema, modal de derrota, atmosfera e geometria das abas preparados no Editor.
  Runtime reutiliza os elementos; não reaplica o tema nem posiciona as abas.
- Coluna direita usa VerticalLayoutGroup e LayoutElement, visíveis/editáveis no
  Inspector. Conteúdo das fases continua dinâmico.
- Prévia do boneco usa arte real com altura proporcional ao mago.
- Corrigida regressão do fundo marrom: preparar o grimório após o tema genérico
  mantém sua área clicável transparente, sem bordas.
- Novo teste de apresentação salva falhou antes da migração e passou depois.
  Novo teste de fundo transparente falhou antes da correção e passou depois.
- Preparação repetida reutiliza os objetos existentes; regressão anterior de
  duplicação foi eliminada.
- Compilação sem erros ou avisos. Suíte EditMode: 514/515; permanece a referência
  antiga da arte do mago em um teste. Suíte PlayMode: 157/158; permanece a falha
  anterior de enquadramento do fundo da arena. Integração ReviewFixes: 51/51.

A captura via comando screenshot do Unity mostra a câmera sem o Canvas overlay;
por isso não serve como prova visual da interface completa. A validação da UI
usa os objetos/fontes salvos, as medidas de layout e os testes de interação.

As modificações locais anteriores de configurações e MenuScene foram
preservadas. No menu, apenas fonte e material foram selecionados para commit.
