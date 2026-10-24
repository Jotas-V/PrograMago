# TCC-50 — Revisão de títulos e vitórias: validação

## Resultado

Auditadas as nove fases contra suas tarefas e critérios atuais. Os títulos das
lições permanecem adequados; as nove conquistas e revisões de vitória agora
explicam a ação realizada e o contexto de aprendizado. As revisões também
orientam a próxima etapa, sem antecipar mecânicas ainda não ensinadas.

- A primeira validação anuncia `Classe Mago declarada!`, sem inventar combate.
- A fase 4 preserva `Atributos ajustáveis!`. O total de tentativas continua
  disponível, corretamente identificado como pertencente ao arco 1.
- A fase 7 anuncia `Piromante é um Mago!` e explica a relação de herança, sem
  prometer a escolha de formas antes da hora.
- O editor de conteúdo do grimório mantém os campos de vitória do asset,
  evitando restaurar as frases antigas quando as lições forem reaplicadas.

## Testes

Regressões observadas falhando antes das correções: título substituído no fim
do primeiro arco (caminhos de três e quatro lições), primeira validação tratada
como batalha e sobrescrita dos textos pela autoria do grimório. Todas passaram
com as correções.

| Suíte completa | Aprovados | Falhas |
| --- | --- | --- |
| EditMode | 414 / 416 | 2 |
| PlayMode | 113 / 114 | 1 |

As três falhas foram reproduzidas temporariamente com os três arquivos de
produção anteriores a esta entrega, preservando e depois restaurando a
correção byte a byte:

- `MagoPrefab_UsesProjectPixelArtWithPointFiltering`: espera o sprite antigo,
  enquanto o prefab usa a folha de animação atual.
- `Scene_PreparingPresentationAgainReusesAuthoredObjects`: conta 169 objetos
  após preparar a cena, contra 165 esperados.
- `Arena_BackdropFillsFrameEvenUnderScaledParent`: espera 0,5 e obtém 0,464062542.

Esses resultados não foram ocultados nem corrigidos nesta entrega. A suíte
completa permanece com essas falhas anteriores.

## Conferência visual

Sessão de PlayMode com avanço de frames confirmado. Conferidos os 27 campos
dos nove cartões (título, conquista e revisão) em 1920×1080 e 1280×720:
nenhum texto com overflow e fonte mínima observada de 22 nas revisões.

Na fase 4, o apresentador real exibiu `Atributos ajustáveis!`, `Tentativas no
arco 1: 4.` e o botão `Próxima fase`, também sem truncamento em 1280×720.
A sessão visual teve o save, cena anterior e configurações de Game View
preservados para restauração. Captura local: `Assets/tmp/tcc50-victory-phase4-1280.png`.

Resultados detalhados locais: `tmp/tcc50-editmode-final.json`,
`tmp/tcc50-playmode-final.json`, `tmp/tcc50-baseline-editmode.json`,
`tmp/tcc50-baseline-playmode.json` e `tmp/tcc50-visual-{1920,1280}.json`.

## Limites e estado local

Sem mudanças nas regras, validação de código, dicas, indentação ou animações.
O restante da TCC-50 continua pendente.

Havia alterações locais em renderização, fonte e configurações. A execução de
testes encontrou uma MenuScene não salva; foram preservadas cópias do arquivo
original e do estado em memória em `tmp/tcc50-editor-backup/` antes de salvá-la
para desbloquear o Test Runner. A cena e as demais alterações locais ficam
fora dos commits desta entrega.
