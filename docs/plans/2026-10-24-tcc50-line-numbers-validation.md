# TCC-50 — Numeração das linhas: validação

## Entrega

Coluna de numeração no editor existente, iniciando em 1 para cada documento.
Inclui linhas vazias e a quebra final; linhas longas que quebram visualmente
mantêm um único número. O código continua sendo texto puro, sem números
inseridos no conteúdo ou no histórico de edição.

`CodeLineNumbers` usa as baselines calculadas pelo TextMesh Pro, acompanha a
rolagem e reserva largura conforme a quantidade de dígitos. Os números ficam
recortados na altura da viewport e não interceptam cliques. Rótulos são
reutilizados apenas para as linhas visíveis, inclusive no teste de mil linhas.

A conferência visual encontrou alguns rótulos sem material quando criados
durante a reconstrução gráfica do texto. A atualização foi movida para
`LateUpdate`, depois da edição nativa e antes da reconstrução do Canvas.

## Testes

As quatro regressões iniciais falharam pela ausência da coluna antes da
implementação. Os seis testes finais passaram:

- Documento vazio, linhas vazias e quebra final, preservando o conteúdo.
- Uma numeração por linha lógica quando o texto quebra visualmente.
- Alinhamento por baseline, rolagem até a linha 1000, largura suficiente e
  quantidade limitada de rótulos reutilizados.
- Troca de documento, desfazer e substituição sem evento, incluindo CRLF.
- Materiais dos números quando o documento cresce durante a renderização.
- Pixels dos números após trocar 1920×1080 por 1280×720, redimensionar a
  viewport e rolar. O teste restaura a configuração da Game View.

| Suíte completa na versão final | Aprovados | Falhas |
| --- | --- | --- |
| PlayMode | 119 / 120 | 1 |
| EditMode | 414 / 416 | 2 |

Continuam as mesmas três falhas anteriores documentadas na entrega de títulos:
`Arena_BackdropFillsFrameEvenUnderScaledParent`,
`MagoPrefab_UsesProjectPixelArtWithPointFiltering` e
`Scene_PreparingPresentationAgainReusesAuthoredObjects`.
Nenhuma falha nova na numeração, cursor, seleção, rolagem ou desfazer.

Resultados locais: `tmp/tcc50-lines-red.json`,
`tmp/tcc50-lines-six-final.json`, `tmp/tcc50-lines-playmode-final.json` e
`tmp/tcc50-lines-editmode-final.json`.

## Conferência visual e preservação de estado

Revisão em PlayMode com avanço de frames confirmado, em 1920×1080 e 1280×720,
incluindo uma linha longa, linhas vazias, rolagem e troca real de bloco.
Captura final em `tmp/tcc50-line-numbers-final-1280.png`.

O save e a Game View foram preservados durante as sessões temporárias de
revisão e restaurados ao final. A cena serializada não precisa de alteração:
o componente é integrado pelo início de `CodeEditorSession`.

As alterações locais de cena, renderização, fonte e configurações continuam
fora dos commits desta entrega. Os demais itens da TCC-50 seguem pendentes.
