# TCC-50 — tutorial, fonte e acomodação do layout

Entregas: tutorial inicial com sete passos, avanço por clique, opção de pular e
reabrir; Pixel Code como fonte padrão; abas com margem interna; títulos do mapa
com cartões maiores; coluna direita com área reservada para erros, separada da
tarefa e do grimório. A animação do livro respeita sua nova posição de repouso.

Validação no Unity:

- Três testes de layout passaram: abas, títulos do mapa e separação da coluna
  direita em todas as nove fases.
- Quatro testes PlayMode do tutorial passaram, incluindo novo jogo pelo mapa,
  avanço por clique, consulta ao grimório sem consumir dicas e cancelamento.
- Três testes EditMode do diálogo passaram.
- Suíte EditMode: 511/513; falhas anteriores na referência da arte do mago e na
  contagem de objetos da preparação da cena.
- Suíte PlayMode: 157/158; falha anterior no enquadramento do fundo da arena.
- Auditoria da cena principal: 67 textos com Pixel Code, sem fontes divergentes.
- Captura da tela principal com erro real: aba Estratégia legível, tarefa acima
  do livro e mensagem de erro abaixo do rótulo do grimório, sem sobreposição.

As três falhas existentes não foram ampliadas para o escopo desta entrega.
