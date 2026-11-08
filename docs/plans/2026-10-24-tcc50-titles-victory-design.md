# TCC-50 — Títulos e mensagens de vitória

Primeira entrega aprovada pelo usuário em 24/10/2026, na branch `feedbacks`.
Issue: https://linear.app/jotas/issue/TCC-50

## Escopo aprovado

Auditar os títulos das nove fases e suas mensagens de vitória, corrigir textos
antigos e explicar melhor o que o jogador conquistou. Os demais itens da issue
ficam para entregas posteriores.

## Auditoria e desenho

O conteúdo vem de `LearningPath.asset`, compartilhado pela gameplay, mapa e
grimório. Manter essa fonte única. Os nove títulos das lições correspondem aos
critérios atuais e podem ser preservados.

O apresentador substitui a vitória da fase 4 por `Fase 1 concluída!` ao terminar
o primeiro arco. Preservar o título configurado da fase; manter a contagem de
tentativas, identificando corretamente que ela cobre o arco 1. Preservar os
indicadores de progressão e a compatibilidade com os saves existentes.

| Fase | Tema | Revisão necessária |
| --- | --- | --- |
| 1 | Declaração de classe | Não anunciar batalha nem objeto criado; explicar o modelo vazio. |
| 2 | Atributos privados | Nomear os cinco atributos e o papel do encapsulamento. |
| 3 | Construtor e instância | Distinguir construtor, argumentos, objeto e limite de pontos. |
| 4 | Setters | Celebrar a declaração dos métodos; explicar que chamadas em Ajustes são opcionais. |
| 5 | Inimigo e getter | Relacionar o Boneco derrotado à classe Inimigo e à consulta do elemento. |
| 6 | Método de magia | Distinguir declaração e chamada; a simulação aplica o ataque. |
| 7 | Herança | Celebrar Piromante como subclasse, sem prometer troca de forma nesta fase. |
| 8 | Sobrescrita | Explicar @Override, super e o mesmo alvo na vitória sobre o Golem. |
| 9 | Polimorfismo | Relacionar a vitória nos quatro alvos à referência Mago e à escolha por elemento. |

Conquistas devem descrever a ação concreta, substituindo a repetição genérica
de `Você aplicou o conceito`. Revisões curtas conectam o conceito à gameplay,
sem exigir nova mecânica ou alterar dicas, regras ou validação do código.

## Plano de implementação

1. Adicionar regressão para o título da fase no fim do primeiro arco, incluindo
   a reabertura da revisão; verificar contagem de tentativas e sinalizadores.
2. Adicionar verificações do conteúdo real para atividades sem combate e para
   a herança que ainda não troca formas. Atualizar a expectativa de integração
   da primeira vitória para refletir a ausência de combate.
3. Executar os testes e observar as falhas antes de corrigir produção.
4. Corrigir o apresentador e atualizar apenas os campos de vitória do asset por
   SerializedObject no Editor Unity, sem editar o YAML manualmente.
5. Executar EditMode e PlayMode e conferir o cartão real de vitória e sua
   legibilidade. Preservar o save do usuário e as alterações locais existentes.
6. Registrar resultados na TCC-50, mantendo a issue aberta para o restante.
