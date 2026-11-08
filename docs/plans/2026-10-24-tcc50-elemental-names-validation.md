# TCC-50 — validação dos nomes elementais

## Resultado

- Piromante: vermelho, oscilação leve e pequenas chamas em pixels.
- Eletromante: amarelo dourado, pulsos rápidos e pequenos raios.
- Hidromante: azul, movimento de onda e gotas.
- Efeitos contínuos em identificadores completos. Strings, comentários,
  diferenças de caixa e palavras maiores não recebem o efeito.
- Um único Graphic uGUI desenha até 64 partículas, quatro por grupo visível,
  com recorte pelo viewport e sem interceptar cliques.
- Animação compartilha a geometria de referência do pop, sem acumular escala
  ou deslocamento. Texto, layout, cursor, seleção e histórico preservados.

## Testes

TDD: 11 testes de identificação falharam pela ausência do classificador. Os
quatro testes de comportamento também falharam antes da implementação pelas
cores e partículas ausentes. Após implementar, todos passaram.

Os testes verificam declaração, construtor e instanciação, exclusão de
strings/comentários/nomes parciais, cores distintas, movimento contínuo,
ausência de deriva após 35 reconstruções do texto, preservação do cursor,
limite de partículas, limpeza na troca de documento, emissão após rolagem,
pop ao completar o nome e remoção do efeito ao desfazer.

- EditMode: 510 testes, 508 aprovados. Permanecem as duas falhas anteriores:
  referência antiga à imagem do Mago e contagem de objetos 168 versus 172.
- PlayMode completo: 149 testes, 148 aprovados. Permanece a falha anterior de
  enquadramento do cenário, esperado 0,5 e obtido 0,464062542.
- Após aumentar um pouco as formas das partículas na revisão visual,
  ReviewFixesTests foi reexecutado: 42/42 aprovados.
- Compilação sem erros ou avisos; verificação de whitespace aprovada.

## Conferência visual

Conferido em 1920×1080 e 1280×720. Captura com seis ocorrências dos nomes:
24 partículas ativas, recorte do CanvasRenderer confirmado. Partículas
ficaram maiores e mais próximas das palavras após a primeira revisão.

Prévia de 56 quadros em `tmp/tcc50-elemental-names-preview.gif`, derivada de
capturas reais do jogo. Captura completa em `tmp/tcc50-elemental-1920.png`.

Progresso, cena e resolução anteriores restaurados. Igualdade dos bytes do
save confirmada. Configurações locais já modificadas não foram incluídas.

Os nomes são sensíveis a maiúsculas, como o código: o efeito usa Piromante,
Eletromante e Hidromante. Não foram alteradas as regras dos desafios.
