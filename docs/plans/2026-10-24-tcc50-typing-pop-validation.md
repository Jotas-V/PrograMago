# TCC-50: validação de Pixel Code e pop

Pixel Code aplicada apenas ao código e à coluna de números em runtime. Fonte original obtida do repositório oficial qwerasd205/PixelCode, revisão eefe4180f376b5bd9a9d3c39f1fca6956fdbb702; TTF sem modificações, copyright e licença OFL incluídos em Assets/PrograMago/Art/Fonts. Atlas TMP estático de 318 caracteres em duas texturas 1024, incluindo ASCII e caracteres portugueses, com fallback existente para símbolos adicionais. Não altera fonte global nem cena serializada.

Pop por caractere digitado, com duração de 140 ms: escala 0,78 → 1,06 → 1. Apenas os vértices mudam; avanço e posições de layout permanecem estáveis. Mantém as cores da sintaxe, sem transparência adicional ou atraso na inserção. Inserções remapeiam índices de animações existentes, seleções removem as animações atingidas. Máximo de 64 letras simultâneas; sem atualizações de mesh quando o efeito está ocioso. Colagem, Enter/indentação, desfazer e carga de documento não criam animações.

Partículas ficam pendentes até a avaliação deste pop simples, conforme solicitado.

## Testes

Os quatro testes iniciais falharam antes da implementação: fonte Liberation Sans e letras sem mudança de escala. Os cinco cenários finais passaram dentro da suíte completa: fonte/acentos/monoespaçamento, letra nativa e estabilização, inserção e substituição de seleção, ausência de pop em paste/undo/load e troca silenciosa de texto durante a animação. Também passaram os testes anteriores de numeração, indentação, cores e linha vermelha. O teste de seleção aguarda a sincronização das posições internas do TMP, como o fluxo nativo.

| Suíte completa | Aprovados | Falhas |
| --- | --- | --- |
| PlayMode | 141 / 142 | 1 |
| EditMode | 477 / 479 | 2 |

Somente as falhas preexistentes: Arena_BackdropFillsFrameEvenUnderScaledParent, MagoPrefab_UsesProjectPixelArtWithPointFiltering e Scene_PreparingPresentationAgainReusesAuthoredObjects. Compilação sem erros/avisos. O primeiro início do runner foi interrompido por SaveModifiedSceneTask durante uma transição de PlayMode; cancelado, cena conferida sem alterações pendentes e testes reiniciados com sucesso.

Resultados locais: tmp/tcc50-typing-pop-red.json, tmp/tcc50-typing-pop-first.json, tmp/tcc50-typing-pop-second.json, tmp/tcc50-typing-pop-playmode.json e tmp/tcc50-typing-pop-editmode.json.

## Conferência visual

Conferido em execução, com avanço de frames confirmado, em 1920x1080 e 1280x720. Capturas locais: tmp/tcc50-pixel-code-1920.png e tmp/tcc50-pixel-code-1280.png. Prévia animada tmp/tcc50-pixel-code-pop.gif: 79 capturas de frames reais, com inserção nativa de private int dano; no campo. O GIF recorta a área do editor para facilitar a avaliação.

Save restaurado e comparado byte a byte; resoluções temporárias e configurações da Game View restauradas. Alterações locais anteriores de cena, fonte global, renderização e configurações não integram o commit.
