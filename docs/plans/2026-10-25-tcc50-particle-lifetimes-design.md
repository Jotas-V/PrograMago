# TCC-50 — partículas com nascimento, movimento e desaparecimento

Refinamento solicitado: os efeitos devem surgir em locais variados perto da
palavra e desaparecer, com novos nascimentos em outros pontos, em vez de
permanecer em quatro posições definidas. Manter os estilos dos três elementos.

Cada uma das quatro partículas tem ciclo independente: local inicial renovado,
movimento curto, entrada e saída de opacidade e novo nascimento. Variar local,
distância e duração por ciclo sem usar o gerador aleatório global do jogo.
Percorrer os quatro lados ao longo do tempo; não exigir uma partícula fixa por
lado a cada quadro. Preservar o limite de 64, recorte e edição.

Plano: reproduzir a ausência de renovação de posição em teste; adaptar a
verificação de contorno para observar vários ciclos; implementar os ciclos e
verificar os testes do editor e uma gravação real antes de registrar a entrega.

## Validação

O teste novo reproduziu a posição fixa: deslocamento horizontal de apenas
2 pixels contra mais de 88 necessários para renovar o local. Após a correção,
verifica mudança de posição e variação de opacidade entre ciclos. A cobertura
do contorno agora observa os quatro lados ao longo de vários nascimentos.

ReviewFixesTests: 44/44 aprovados. Compilação sem erros ou avisos. Sem uso de
UnityEngine.Random; o efeito visual não altera o gerador global da gameplay.

Prévia real de cinco segundos e 91 quadros em
`tmp/tcc50-lifetimes-preview.gif`, conferida em 1280×720. O Unity deixou de
processar os comandos enquanto estava em segundo plano; trazer sua janela
ao primeiro plano retomou a comunicação e permitiu concluir a gravação.
Save, cena e resolução restaurados; igualdade dos bytes do save confirmada.
Configurações locais anteriores preservadas.
