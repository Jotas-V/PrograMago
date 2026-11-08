# Barras de vida — TCC-50

Desenho aprovado: barras compactas em pixel art acima da cabeça, verdes para o mago e vermelhas para inimigos, contorno escuro e valor atual/máximo em Pixel Code. Uma faixa amarela mostra a vida perdida e desaparece suavemente. Acompanhamento estável sem oscilar com os frames do repouso.

Preparar os componentes e referências na MainScene pelo Editor. Reutilizar uma barra por personagem possível (mago e até quinze inimigos), escondendo posições sem personagem ou sem atributos conhecidos. Projeção pela câmera da arena para o Canvas existente, com posição da cabeça baseada em altura estável e pés do personagem.

Manter a vida apresentada separada da resolução antecipada do motor de combate: reduzir no callback de impacto efetivo pelo dano do evento. Reinício sincroniza com a vida restaurada; penalidade de código inválido atualiza diretamente o mago. Pausa congela a faixa amarela. Trocas de fase e atores removidos escondem as barras antigas.

Plano: testes de autoria e integração primeiro, observando falhas; componente de barra e ligação à apresentação; preparar e salvar a cena pelo Unity; executar testes de chegada, pausa, repetição, recuperação e reset; conferir aparência na arena e registrar validação na issue.

## Entrega e validação

Componentes `ActorHealthBar` e integração no controlador com 16 barras preparadas e salvas na MainScene. O prefab do mago recebeu `CombatHeadAnchor` acima do chapéu, evitando que a margem transparente da folha de sprites empurre a barra sobre o cartão de atributos. Valor exato em Pixel Code; preenchimento imediato no impacto e faixa amarela com espera de 120 ms e escoamento gradual. Recuperações restauram preenchimento e faixa imediatamente.

Três testes de integração foram observados falhando antes da implementação e passando depois. Os testes adicionais de recuperação após penalidade e sobreposição com o cartão também reproduziram os problemas antes das correções. Autoria verificada como idempotente, salva e sem interceptar cliques.

Compilação sem erros ou avisos. EditMode: 517/518; única falha preexistente `MagoPrefab_UsesProjectPixelArtWithPointFiltering`, pela referência antiga do sprite. PlayMode antes da clarificação final do atributo: 170/171; única falha preexistente `Arena_BackdropFillsFrameEvenUnderScaledParent`. Os testes de vida, impacto, pausa, derrota e nova tentativa passaram. Resultados em `tmp/tcc50-health-bars-editmode.json` e `tmp/tcc50-health-bars-playmode.json`.

Captura final no Unity conferida em `tmp/tcc50-health-bars-final.png`: barras acima das cabeças, vida reduzida e faixa amarela legíveis, sem sobreposição com os cartões. O progresso original foi restaurado após cada prévia. Não houve mudanças na lógica de dano ou nas animações base.

Clarificação do usuário: vida inicial e máxima devem acompanhar o atributo `vida` da instância. Verificados valores 3, 5 e 11; após mudar o atributo de 10 para 12 na batalha final, manter o dano já recebido e mostrar 8/12. O teste detectou o máximo antigo da tentativa e passou após a correção. Verificação posterior: 4/4 testes `HealthBars_` e 8/8 `FinalEncounterBalance_`, registrados em `tmp/tcc50-health-bars-instance-green.json` e `tmp/tcc50-health-bars-final-balance-green.json`.

Conferência visual adicional com o estado real salvo, sem substituir os atributos: `Mago(5,5,5,5,5)` mostrou exatamente 5/5 na barra. Captura em `tmp/tcc50-health-bars-live.png`. As capturas anteriores com 10 de vida eram fixtures de prévia para demonstrar o dano.
