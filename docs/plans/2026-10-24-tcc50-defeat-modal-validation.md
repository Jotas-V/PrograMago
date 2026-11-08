# TCC-50: modal de morte e recuperação após derrota

Modal central no Canvas com scrim de tela inteira que bloqueia cliques no fundo, cartão de pergaminho de até 600x360 unidades, título legível, descrição do motivo e indicação de preservação do código. Apenas Tentar novamente e Mapa [M]. O botão Editar código, seu campo serializado, listener e método de saída foram removidos. Cena preparada e salva pelo Unity Editor; backup anterior em tmp/tcc50-defeat-main-before.unity.

HandleBattle, StartCombat e SetInteractionEnabled verificam derrota/vida zero para impedir reativação ou início de outro combate. Na derrota em combate, Retry reinicia engine com vida cheia, inimigos/posições reiniciados, limpa apresentações/projéteis e mantém o editor bloqueado durante a batalha. Na morte por penalidades de código na batalha final, restaura a vida e devolve o editor para corrigir o programa. Os dois caminhos preservam o texto e salvam progresso; áudio de digitação continua adiado.

## Testes

Reprodução inicial: 9 testes relacionados à derrota, 5 passaram e 4 falharam pelos problemas esperados (modal limitado à arena, possibilidade de reativar a interação, botão legado ainda presente). Após implementação, 9/9 passaram.

Suítes completas com o código final: PlayMode 143/144 e EditMode 478/480. Permanecem as três falhas preexistentes: Arena_BackdropFillsFrameEvenUnderScaledParent, MagoPrefab_UsesProjectPixelArtWithPointFiltering e Scene_PreparingPresentationAgainReusesAuthoredObjects. Nesta última o número de objetos mudou com a nova UI, mas a divergência preexistente continua sendo quatro objetos (168 versus 172).

Depois da regressão, foi acrescentado e executado um teste específico da morte em combate na batalha final: 1/1 aprovado, confirmando vida 10/10, attemptLife restaurada, inimigos vivos, posição/tick reiniciados e todos os blocos preservados. O teste anterior de morte por penalidades também passou, assim como navegação pelo mapa após derrota. Nenhuma alteração de produção foi necessária após a suíte completa.

Novo teste EditMode confirma que a apresentação está persistida na MainScene antes do Play. Compilação sem erros/avisos. Uma tentativa inicial do runner foi interrompida pela transição SaveModifiedSceneTask/PlayMode antes dos testes; cancelada e reiniciada com o Editor parado e cena sem alterações pendentes.

Resultados locais: tmp/tcc50-defeat-red.json, tmp/tcc50-defeat-first.json, tmp/tcc50-defeat-playmode.json, tmp/tcc50-defeat-editmode.json e tmp/tcc50-defeat-final-combat-retry.json.

## Conferência visual e estado preservado

Derrota real em execução, com engine em Defeat e vida 0, conferida em 1920x1080 e 1280x720: tmp/tcc50-defeat-modal-1920.png e tmp/tcc50-defeat-modal-1280.png. Título, descrição e rótulos sem overflow, sem sobreposições e com os dois botões. Também conferida a mensagem para morte por código em 1280x720: tmp/tcc50-defeat-code-errors-1280.png.

Save do usuário preservado antes da execução visual, removido temporariamente para iniciar o cenário de teste e restaurado com comparação byte a byte após sair do Play. Configurações da Game View e resoluções temporárias restauradas. Alterações locais anteriores de MenuScene, fonte global, renderização e configurações ficaram fora do commit.
