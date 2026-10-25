# TCC-50 — entrada dos modais

Primeira entrega do polimento aprovado: vitória e derrota entram com fade e
acomodação discreta de escala, em cerca de 0,22 s. Escalar apenas o cartão,
mantendo o fundo de bloqueio cobrindo a tela inteira. Usar o tempo independente
da pausa e não reiniciar a entrada ao atualizar um modal já aberto.

Salvar componente, CanvasGroup e referência do cartão na MainScene. Nenhum
objeto visual deve ser criado ao abrir o modal. Durante a entrada, bloquear
interação nos botões e continuar interceptando os cliques no fundo. Restaurar
escala e estado ao desativar, inclusive quando fechado no meio da animação.

Validar bloqueio de cliques, conclusão com timeScale zero, reabertura e atualização
de vitória. Conferir os fluxos existentes de vitória, derrota e tentar novamente.
Fonte, posição, conteúdo e disponibilidade individual dos botões são preservados.

## Validação

Dois testes PlayMode reproduziram a ausência da apresentação antes da mudança e
passaram depois. Verificam entrada com tempo pausado, bloqueio de cliques após o
primeiro quadro renderizado, liberação de interação, reabertura e atualização de
vitória sem reiniciar a animação.

Compilação sem erros/avisos. PlayMode: 159/160, apenas a falha anterior do fundo
da arena. EditMode: 514/515, apenas a referência antiga da arte do mago. Nenhum
objeto visual adicional é criado ao abrir os modais.
