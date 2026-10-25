# Impacto dos ataques — TCC-50

Desenho aprovado: preservar o flash elemental existente e acrescentar um recuo curto e uma compressão leve ao alvo quando o projétil chega. Duração prevista de 180 ms, com pico rápido e retorno suave. Mago e inimigos recebem o mesmo tratamento, na direção do ataque. Sem câmera tremendo, números de dano ou alterações nas animações base.

O efeito é aplicado depois do posicionamento da arena e removido antes da atualização seguinte. Assim, combate, caminhada e alcance continuam trabalhando com a posição original. Preservar os pés no chão durante a compressão. Acertos consecutivos renovam o efeito sem acumular deslocamentos. A pausa conserva o progresso visual e limpar a batalha restaura a transformação imediatamente.

Plano: escrever testes de reação e recuperação nos dois lados, repetição/limpeza e pausa; observar as falhas; implementar a camada visual e conectar exclusivamente ao callback de acerto efetivo; executar os testes de combate e conferir uma prévia no Unity. Registrar os resultados na TCC-50.

## Entrega e validação

Reação de 180 ms com compressão máxima de 9% na altura e expansão de 6% na largura. O recuo acompanha a direção do ataque, limitado a 8% da altura do sprite e a 12% de uma casa. Os pés permanecem na mesma altura. Reutiliza o flash existente e o callback de chegada; ataques ineficazes não acionam a reação. Limpar a batalha ou desabilitar o controlador restaura imediatamente a pose.

Os três testes iniciais falharam pela ausência da reação e passaram após a implementação. Um quarto teste verificou a chegada real de projéteis eficazes e ineficazes. Compilação sem erros ou avisos. Suíte completa PlayMode: 167/168, incluindo os quatro testes novos; única falha preexistente em `Arena_BackdropFillsFrameEvenUnderScaledParent` (0,464062542 em vez de 0,5). Capturas no Unity mostraram os dois alvos comprimindo e retornando à posição. O save original foi restaurado após a prévia. Resultados locais em `tmp/tcc50-attack-impact-playmode.json` e `tmp/tcc50-attack-impact-red.xml`.
