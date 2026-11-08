# TCC-50: linhas visuais e refinamento da paleta

Revisão solicitada em 24/10/2026: numerar cada linha exibida, incluindo quebra automática sem Enter. Este requisito substitui a decisão anterior de numerar somente linhas lógicas. O texto colado continua intacto.

Usar TMP_TextInfo.lineInfo como fonte das linhas e baselines. Recalcular a largura da coluna pelo total de linhas visuais; estabilizar o layout se uma mudança de quantidade de dígitos alterar as quebras. Reutilizar apenas rótulos visíveis. Deslocar a coluna até 8 unidades à esquerda, respeitando a borda do campo, sem mover o código.

Paleta discretamente mais saturada: palavras-chave #7424AD, tipos #006882, strings #246D2B, números #9A4005; comentários permanecem neutros #625D50. Preservar transparência, texto puro, edição, undo e rolagem.

Validação: reproduzir o texto de Mago enviado, mistura de Enter e quebra automática, largura da coluna para documentos longos, alinhamento, redimensionamento e cores. Executar testes de regressão e revisão visual no jogo.
