# TCC-50 — experimento reversível do repouso

Desenho aprovado: melhorar primeiro ritmo e continuidade do mago parado usando
os sprites existentes. Preparar os clips no Editor, mantendo ataque, caminhada,
posicionamento e regras do combate.

Transformar a sequência de seis poses em ida e volta, retornando à pose inicial
antes de repetir. Intervalos menores entre poses intermediárias e pausas maiores
nos extremos. Com a velocidade atual de reprodução (0,30), o ciclo terá cerca
de dois segundos. Aplicar o mesmo desenho às quatro formas.

Validar continuidade da primeira/última pose, ausência de curvas de posição ou
escala e referências dos sprites. Preservar testes de caminhada e ataque. Isolar
a entrega em commit para permitir reversão após avaliação visual do usuário.

## Resultado do experimento

Clips salvos com 11 poses em ida/volta, pausas nos extremos e ciclo efetivo de
aproximadamente 1,94 s. Nenhuma curva de posição, escala ou rotação foi adicionada.
O preparador TCC-42 preserva o novo desenho ao regenerar os clips.

Validação: 9/9 testes de animação e 3/3 testes PlayMode de lançamento/pausa.
Suíte EditMode: 518/519; apenas a falha anterior da referência antiga da arte do
mago. Comparação isolada dos sprites em `tmp/tcc50-idle-comparison.gif`.
A avaliação estética fica pendente do usuário antes de outros polimentos.
