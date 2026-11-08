# TCC-50: validação das linhas visuais e cores

A numeração agora corresponde às linhas renderizadas pelo TMP, inclusive quebras automáticas. O conteúdo original não recebe quebras adicionais. A largura da coluna considera o total visual e estabiliza quando mais dígitos provocam novas quebras. A coluna foi deslocada 8 unidades à esquerda (de x=10 para x=2 no campo atual), preservando a posição do código.

Paleta final: palavras-chave/anotações #7424AD, tipos #006882, strings #246D2B, números #9A4005. Comentários neutros e texto comum mantêm suas cores. A transparência dos vértices permanece preservada.

## Verificação

Antes da correção, seis testes falharam pelas causas esperadas: continuação de linhas sem numeração, coluna em x=10 e RGB anterior. Depois, todos os 27 testes da fixture ReviewFixesTests passaram, incluindo o exemplo literal enviado pelo usuário, mistura de Enter e quebra automática, texto sem Enter com mais de 99 linhas visuais, rolagem até a última linha, tamanho dos números, alinhamento por baseline, vazio/linhas vazias/CRLF, histórico, redimensionamento e cores.

| Suíte completa | Aprovados | Falhas |
| --- | --- | --- |
| PlayMode | 130 / 131 | 1 |
| EditMode | 477 / 479 | 2 |

Somente as três falhas preexistentes documentadas na etapa anterior: Arena_BackdropFillsFrameEvenUnderScaledParent, MagoPrefab_UsesProjectPixelArtWithPointFiltering e Scene_PreparingPresentationAgainReusesAuthoredObjects. Nenhuma nova falha.

Resultados locais: tmp/tcc50-visual-lines-red.json, tmp/tcc50-visual-lines-green.json, tmp/tcc50-visual-lines-playmode.json e tmp/tcc50-visual-lines-editmode.json. O endpoint de status manteve temporariamente estado running após a conclusão; os resultados completos foram lidos do arquivo de resultados do mesmo runner em Temp/pipeline_test_status.json.

Conferência no jogo em 1920x1080 e 1280x720 com avanço de frames confirmado: texto colado sem Enter renderizado em cinco linhas, numeradas 1 a 5. Capturas: tmp/tcc50-visual-lines-1920.png e tmp/tcc50-visual-lines-1280.png. O comando de inserir o trecho retornou timeout durante a entrada no PlayMode, mas executou; a inspeção seguinte confirmou texto e resultado. Save restaurado e comparado byte a byte; configurações temporárias da Game View removidas. Alterações locais anteriores ficaram fora do commit.
