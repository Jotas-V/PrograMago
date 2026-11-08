# TCC-50: faíscas de digitação e amostras de som

> Experimento removido após avaliação do usuário: manter somente o pop de 140 ms e a fonte Pixel Code. O registro abaixo documenta o experimento; as faíscas não fazem mais parte da implementação. A escolha de som segue pendente.

Três partículas pequenas em dourado e roxo acompanham o pop por letra digitada. Vida de 180 ms, trajetória curta e partículas quadradas pixeladas com fade. Um único MaskableGraphic recortado pela viewport, sem raycast e sem objetos por partícula. Emissão limitada a uma rajada a cada 35 ms e até 48 partículas; atualizações cessam quando a camada fica vazia. A geração do TMP apenas enfileira dados, e a camada atualiza no ciclo normal do Canvas.

A emissão usa a posição original do glifo, preservando as cores, o layout e o cursor. As partículas acompanham a transformação do texto durante a rolagem. Espaços/Enter, colagem, desfazer, carregamento de documento e substituição silenciosa não produzem novas faíscas; mudanças de documento limpam a camada.

## Testes

Três testes falharam antes da implementação pela ausência da camada. Os três passaram depois: emissão nativa com geometria pequena e não interativa, expiração; limpeza em undo/load/paste/espaços; digitação rápida limitada e reutilização de uma única camada. A primeira implementação foi corrigida para exigir CanvasRenderer no componente gráfico, conforme identificado pelos testes. Compilação sem erros ou avisos.

Resultados locais: tmp/tcc50-typing-sparks-red.json, tmp/tcc50-typing-sparks-first.json, tmp/tcc50-typing-sparks-focused.json e tmp/tcc50-typing-sparks-playmode.json.

## Pesquisa de som

Fonte: Kenney, Interface Sounds — https://kenney.nl/assets/interface-sounds, licença CC0. Pack original obtido diretamente do autor, preservado em tmp/tcc50-typing-sounds/kenney_interface-sounds.zip com a licença extraída.

Quatro amostras em tmp/tcc50-typing-sounds: click_001-demo.wav, tick_001-demo.wav, drop_001-demo.wav e pluck_001-demo.wav. As prévias decodificam os OGG originais para PCM mono, com pico normalizado em 0,35. Cada prévia contém dois toques isolados e dez toques espaçados em 160 ms, para avaliar o som repetido. Originais medem respectivamente 100, 23, 109 e 102 ms. A pesquisa não adiciona áudio ao jogo; a escolha e integração aguardam avaliação do usuário.

## Regressão e conferência visual

PlayMode completo: 144/145; EditMode: 477/479. Permanecem somente as três falhas preexistentes de enquadramento da arena, arte do mago e contagem de objetos da apresentação. Nenhuma falha nova. Evidência EditMode em tmp/tcc50-typing-sparks-editmode.json.

Conferido no jogo em 1280x720, com avanço de frames confirmado. GIF tmp/tcc50-typing-sparks.gif contém 60 capturas reais da digitação nativa, recortadas na área do editor; duração aproximada de quatro segundos. Os quadrados dourados/roxos acompanham o pop e permanecem discretos. Save restaurado e comparado byte a byte; configuração e resoluções temporárias da Game View restauradas. Alterações locais anteriores ficaram fora do commit.

### Decisão após avaliação

O usuário rejeitou as faíscas e solicitou manter somente o pop. A integração de partículas e seus testes exclusivos foram removidos; Pixel Code e pop de 140 ms permanecem como na versão anterior ao experimento. Recompilação sem erros/avisos e 38/38 testes da fixture ReviewFixesTests passaram (tmp/tcc50-pop-only-focused.json). A pesquisa de som continua pendente de escolha, com solicitação de mais opções.
