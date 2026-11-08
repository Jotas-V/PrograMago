# TCC-50: faíscas de digitação e pesquisa de sons

Usuário autorizou experimentar faíscas junto do pop, e solicitou exemplos de som para escolher. Entrega visual: três partículas pixeladas em dourado/roxo, pequenas, vida de 180 ms e deslocamento curto ao redor da letra. Colagem, espaço, Enter, desfazer e carga de documento não emitem partículas. A escolha do áudio permanece pendente; amostras locais de fontes com licença explícita serão apresentadas, sem integrar um som definitivo.

Reutilizar a identificação da digitação nativa de CodeTypingPop. Um único MaskableGraphic na viewport desenha quads, preserva recorte e não intercepta cliques. A geração do TMP apenas enfileira emissões; criar/atualizar a malha na etapa normal do Canvas. Limitar a quantidade de partículas e a taxa de emissão para digitação rápida, sem GameObjects por tecla. As partículas acompanham a transformação do texto ao rolar e limpam com o pop em alterações de documento/undo.

Plano: testes de emissão nativa, expiração, ausência de interação/layout, limpeza e limite de partículas; observar falhas; implementar a camada; gravar prévia com digitação real e comparar com pop simples; fornecer sons e registrar o que ficou pendente na TCC-50.
