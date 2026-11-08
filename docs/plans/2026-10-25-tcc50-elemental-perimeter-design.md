# TCC-50 — partículas em volta dos nomes

Refinamento solicitado e aprovado pelo usuário com imagem de referência:
as partículas devem aparecer nos quatro lados da palavra, não apenas acima.
Manter cores, animações suaves, estilos de fogo/raio/água e até 64 partículas.

Usar os limites superior, inferior e laterais de cada trecho visível do nome.
Distribuir as quatro partículas existentes entre topo, direita, base e
esquerda, com variação suave de posição e distância suficiente para não
cobrir as letras. Preservar recorte, rolagem, quebra visual e histórico.

Plano: teste que verifica emissão além dos quatro limites para cada elemento;
confirmar falha com a distribuição atual; corrigir o posicionamento; executar
testes do editor e conferir uma captura real. Atualizar a TCC-50.

## Validação

O teste novo reproduziu a ausência de partículas abaixo de Piromante antes
da correção. Depois, verificou os quatro limites de Piromante, Eletromante
e Hidromante em quatro momentos da animação, com quatro partículas por nome.
ReviewFixesTests: 43/43 aprovados; compilação sem erros ou avisos.

Conferido visualmente em 1280×720. Prévia real de 60 quadros em
`tmp/tcc50-perimeter-preview.gif`. Mantidos o limite de 64, recorte, pop,
edição, histórico e animações das letras. Progresso, cena e resolução
anteriores restaurados; igualdade dos bytes do save confirmada.
