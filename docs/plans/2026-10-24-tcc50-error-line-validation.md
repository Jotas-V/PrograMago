# TCC-50: validação da linha com erro

O diagnóstico estruturado abre o bloco correto, destaca a linha visual correspondente com fundo vermelho translúcido e colore seu número em vermelho escuro. Paleta da sintaxe, texto original, cursor e histórico são preservados. A linha aparece na área visível ao apresentar o erro; depois o destaque acompanha a rolagem e as quebras automáticas.

O destaque é limpo ao editar, substituir o texto sem evento, desfazer, carregar documento (mesmo com texto idêntico), limpar o feedback ou validar com sucesso. Erros genéricos sem posição mantêm somente a mensagem. Esta entrega não modifica o texto dos diagnósticos nem os validadores.

## Testes

Os seis cenários novos foram executados antes da implementação e falharam pela falta da faixa, abertura do bloco e rolagem. A fixture ReviewFixesTests passou com 33/33 testes após a implementação, incluindo os seis novos cenários: submissão inválida/sucesso, texto com wrap e redimensionamento, erro em outro bloco, limpeza em diferentes fluxos, vazio/EOF/CRLF e erro fora da viewport.

O exemplo de submissão usa § como caractere inválido: @ é reconhecido pelo tokenizer como início de anotação e reportava o erro depois dele. A referência PrograMago.Language foi adicionada à assembly dos testes para construir diagnósticos reais.

A expectativa de CodeBlocks_BattleErrorPointsToHiddenBlockAndLocalLine foi atualizada: agora o editor abre o bloco do erro. O teste também confirma que os conteúdos dos dois blocos permanecem preservados.

EditMode completo: 477/479, com as mesmas falhas preexistentes MagoPrefab_UsesProjectPixelArtWithPointFiltering e Scene_PreparingPresentationAgainReusesAuthoredObjects. Compilação sem erros ou avisos.

## Conferência visual

Conferido em execução com avanço de frames confirmado, em 1920x1080 e 1280x720: LEX001 na linha 4 coincide com a faixa e o número vermelho. Capturas locais: tmp/tcc50-error-line-1920.png e tmp/tcc50-error-line-1280.png. A faixa mantém material válido e não intercepta cliques. Save restaurado e comparado byte a byte; resoluções temporárias removidas e configuração da Game View restaurada. Alterações locais anteriores de cena, fonte e renderização ficaram fora do commit.

Resultados locais: tmp/tcc50-error-line-red.json, tmp/tcc50-error-line-first.json, tmp/tcc50-error-line-focused.json, tmp/tcc50-error-line-editmode.json e tmp/tcc50-error-line-playmode-final.json.

PlayMode completo final: 136/137. Permanece somente a falha preexistente Arena_BackdropFillsFrameEvenUnderScaledParent. Todos os testes novos e a expectativa atualizada de abertura do bloco passaram; nenhuma nova falha.
