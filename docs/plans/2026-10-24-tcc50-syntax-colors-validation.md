# TCC-50 — Cores de sintaxe: validação

## Resultado

O editor destaca palavras-chave e anotações em roxo, tipos em azul-petróleo,
textos/caracteres em verde, números em laranja escuro e comentários em cinza
quente. Identificadores comuns e pontuação mantêm a cor original.

Palavras são reconhecidas por inteiro e com distinção de maiúsculas. Strings
e comentários não são confundidos com palavras-chave; a análise aceita texto
incompleto para continuar funcionando durante a digitação. Tipos declarados
no documento também são destacados nas suas referências.

A regra não modifica o código nem a validação da linguagem. A integração usa
somente RGB dos vértices do texto, preservando transparência, geometria e rich
text desativado. Classificações são guardadas até o texto renderizado mudar.
Não há mudança na cena serializada nem duplicação da camada de texto.

## Testes

Antes da implementação, os 42 testes da regra falharam pela ausência do
classificador e os três testes de renderização confirmaram que todas as
categorias usavam a mesma cor. Os 45 testes novos passaram na versão final.

Cobertura: palavras completas, maiúsculas, tipos, declarações próprias,
strings/caracteres, escapes, comentários, anotações, decimais, texto
incompleto, caracteres inválidos, posições UTF-16, digitação, desfazer, troca
de documento, atualização sem evento, rolagem, conteúdo original e estilo
independente da coluna de numeração.

O teste de digitação sintetizada completa a atualização de label que o fluxo
nativo OnUpdateSelected executa depois de ProcessEvent/KeyPressed.

| Suíte completa | Aprovados | Falhas |
| --- | --- | --- |
| EditMode | 477 / 479 | 2 |
| PlayMode | 127 / 128 | 1 |

Continuam somente as três falhas anteriores já documentadas:
MagoPrefab_UsesProjectPixelArtWithPointFiltering,
Scene_PreparingPresentationAgainReusesAuthoredObjects e
Arena_BackdropFillsFrameEvenUnderScaledParent. Nenhuma falha nova de edição,
numeração, indentação, histórico ou progressão.

Resultados locais: `tmp/tcc50-colors-rule-red.json`,
`tmp/tcc50-colors-render-red.json`, `tmp/tcc50-colors-rule-first.json`,
`tmp/tcc50-colors-render-final.json`, `tmp/tcc50-colors-editmode-final.json` e
`tmp/tcc50-colors-playmode-final.json`.

## Conferência visual e estado preservado

Paleta conferida em execução em 1920×1080 e 1280×720, sobre o pergaminho do
jogo, com avanço de frames confirmado. Capturas locais:
`tmp/tcc50-syntax-colors-1920.png` e `tmp/tcc50-syntax-colors-1280.png`.

O save foi restaurado e comparado byte a byte após a sessão visual. A cena
anterior e as configurações da Game View foram restauradas. Alterações locais
anteriores de cena, renderização, fonte e configurações ficaram fora do commit.

Os demais itens da TCC-50 permanecem pendentes, incluindo mensagens de erro,
marcação da linha com erro, tutorial e modal de derrota.
