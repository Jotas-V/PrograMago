# TCC-50: modal de morte e recuperação

Implementar o item de derrota já descrito na issue e autorizado pelo usuário. Áudio permanece adiado. Modal central de pergaminho sobre scrim que cobre o Canvas, com título, descrição do motivo e informação de que o código será preservado. Apenas Tentar novamente e Mapa. Remover EditAfterDefeat e seu botão/referências da cena.

Reutilizar CombatDefeatOverlay como raiz de tela inteira, com cartão central de largura até 600 e altura 360 em unidades do Canvas. Reutilizar título e Retry; acrescentar descrição e organizar Map sem sobreposição. Fundo bloqueia cliques; estado de morte também bloqueia HandleBattle, StartCombat e reativação de interação por código.

Preservar comportamento da nova tentativa: derrota de combate reinicia engine com vida completa, inimigos/posições reiniciados e limpa projéteis; morte por erros finais restaura a vida e volta ao editor para corrigir o código. Ambos preservam blocos, ajustes e histórico, fecham o modal e salvam progresso. Mapa continua disponível.

Plano: reproduzir morte real e morte por penalidade, testar bloqueios e recuperação/preservação; observar falhas antes da implementação; ajustar código e preparar/salvar cena pelo Unity Editor, sem editar YAML manualmente; testar regressões e revisar visualmente 1920x1080 e 1280x720, restaurando save e configuração da Game View.
