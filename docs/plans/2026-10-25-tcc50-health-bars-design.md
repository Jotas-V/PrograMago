# Barras de vida — TCC-50

Desenho aprovado: barras compactas em pixel art acima da cabeça, verdes para o mago e vermelhas para inimigos, contorno escuro e valor atual/máximo em Pixel Code. Uma faixa amarela mostra a vida perdida e desaparece suavemente. Acompanhamento estável sem oscilar com os frames do repouso.

Preparar os componentes e referências na MainScene pelo Editor. Reutilizar uma barra por personagem possível (mago e até quinze inimigos), escondendo posições sem personagem ou sem atributos conhecidos. Projeção pela câmera da arena para o Canvas existente, com posição da cabeça baseada em altura estável e pés do personagem.

Manter a vida apresentada separada da resolução antecipada do motor de combate: reduzir no callback de impacto efetivo pelo dano do evento. Reinício sincroniza com a vida restaurada; penalidade de código inválido atualiza diretamente o mago. Pausa congela a faixa amarela. Trocas de fase e atores removidos escondem as barras antigas.

Plano: testes de autoria e integração primeiro, observando falhas; componente de barra e ligação à apresentação; preparar e salvar a cena pelo Unity; executar testes de chegada, pausa, repetição, recuperação e reset; conferir aparência na arena e registrar validação na issue.
