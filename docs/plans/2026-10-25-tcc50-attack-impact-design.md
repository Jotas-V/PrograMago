# Impacto dos ataques — TCC-50

Desenho aprovado: preservar o flash elemental existente e acrescentar um recuo curto e uma compressão leve ao alvo quando o projétil chega. Duração prevista de 180 ms, com pico rápido e retorno suave. Mago e inimigos recebem o mesmo tratamento, na direção do ataque. Sem câmera tremendo, números de dano ou alterações nas animações base.

O efeito é aplicado depois do posicionamento da arena e removido antes da atualização seguinte. Assim, combate, caminhada e alcance continuam trabalhando com a posição original. Preservar os pés no chão durante a compressão. Acertos consecutivos renovam o efeito sem acumular deslocamentos. A pausa conserva o progresso visual e limpar a batalha restaura a transformação imediatamente.

Plano: escrever testes de reação e recuperação nos dois lados, repetição/limpeza e pausa; observar as falhas; implementar a camada visual e conectar exclusivamente ao callback de acerto efetivo; executar os testes de combate e conferir uma prévia no Unity. Registrar os resultados na TCC-50.
