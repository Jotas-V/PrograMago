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
