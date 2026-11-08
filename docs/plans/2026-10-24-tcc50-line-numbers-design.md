# TCC-50 — Numeração das linhas

> Revisão posterior: a decisão sobre quebras automáticas foi substituída pelo
> [desenho de linhas visuais](2026-10-24-tcc50-visual-lines-design.md), conforme
> solicitado pelo usuário. Cada linha exibida agora recebe um número.

Entrega autorizada em 24/10/2026 na branch `feedbacks`.
Issue: https://linear.app/jotas/issue/TCC-50

## Desenho

Manter o TMP_InputField e seu histórico por documento. Acrescentar uma coluna
visual à esquerda, começando em 1 em cada bloco, incluindo linhas vazias e a
linha vazia final. Quebras visuais de uma linha longa não criam novos números.
Os números não entram no texto, seleção, área de transferência ou validação.

A coluna acompanha a geometria efetivamente calculada pelo TextMesh Pro,
incluindo a baseline das linhas, a rolagem e as quebras de linha. Reservar
largura conforme a quantidade de dígitos e recortar a coluna na mesma altura
da viewport do editor. Reutilizar rótulos apenas para as linhas visíveis, sem
criar um GameObject para cada linha de um documento grande.

Alternativas consideradas: prefixar números no texto (alteraria código e
cursor) e uma lista fixa de números com altura presumida (desalinharia quando
uma linha quebrasse visualmente). A coluna independente evita esses problemas.

## Implementação e validação

1. Testes de integração com o campo real: vazio, linhas vazias, quebra final,
   linhas longas, rolagem, crescimento de dígitos, troca de documento e desfazer.
2. Observar as falhas antes da implementação.
3. Adicionar o componente visual no início da sessão de edição, sem alterar a
   cena serializada nem as regras do jogo.
4. Conferir alinhamento por baseline e clipping, com uma quantidade de rótulos
   proporcional à área visível, preservando os testes atuais do editor.
5. Conferir visualmente em execução e registrar os resultados na TCC-50.

Continuam fora desta entrega: indentação, cores de sintaxe, erros em vermelho,
modal de derrota e demais itens da issue. Preservar as alterações locais e o
save do usuário durante a validação.
