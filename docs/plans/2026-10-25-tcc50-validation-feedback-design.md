# TCC-50 — confirmação de código validado

Etapa aprovada: brilho curto verde na borda do editor e mensagem compacta
“Código validado!” na área de feedback existente. O efeito não desloca o código
nem captura cliques. Usa estrutura salva na cena e tempo independente da pausa.

Disparar somente na submissão válida pelo apresentador, não na prévia durante a
digitação ou restauração do progresso. Limpar ao editar, trocar de fase, receber
erro ou reiniciar. Ao terminar, apagar somente a confirmação que o efeito ainda
possui, preservando mensagens posteriores. Sem som ou partículas.

Evento explícito do apresentador conecta a validação ao efeito. Manter fluxo de
vitória/batalha e disponibilidade de controles. Verificar sucesso, erro posterior,
cancelamento por edição e ausência de efeitos na restauração do código.

## Validação

Teste do evento reproduziu a ausência do sinal e passou após a implementação.
Três testes PlayMode reproduziram a ausência do efeito salvo e passaram depois:
submissão válida/geometria, erro posterior preservado e cancelamento por edição.

Compilação sem erros/avisos. EditMode: 515/516, somente a referência antiga da
arte do mago. PlayMode completo: 160/163, com a falha anterior da arena e duas
expectativas antigas de feedback vazio. Essas duas expectativas foram atualizadas
para a confirmação aprovada; reexecução dos fluxos `Battle`: 15/15. Nenhum código
de produção mudou após a suíte completa.
