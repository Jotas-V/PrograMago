# TCC-50 — erros curtos e dicas progressivas

Design aprovado: manter a área atual de feedback e apresentar nome do bloco,
linha visível, problema concreto e orientação breve. Os códigos técnicos continuam
nos diagnósticos internos. No exemplo `;aaa`, citar `aaa` e o ponto e vírgula,
sem atribuir o problema ao construtor. Casos não reconhecidos devem apresentar o
trecho encontrado junto da orientação existente, sem inventar uma causa.

Uma camada de apresentação transforma os diagnósticos em mensagens curtas,
limitando trechos de código muito longos. O texto deve ser literal, sem interpretar
tags do código. A linha exibida acompanha a linha vermelha, inclusive com quebra
visual e redimensionamento. Corrigir a posição de ponto e vírgula ausente para
destacar a declaração incompleta. As regras de aceitação permanecem iguais.

As nove fases continuam com quatro dicas: conceito, local da alteração,
orientação prática e exemplo parcial. O quarto passo mostra apenas uma parte
útil, sem entregar a solução completa da fase.

Implementação: criar testes dos casos reais e de mensagens genéricas; executar e
confirmar falhas; implementar o formatador e sua integração; revisar as dicas pelo
SerializedObject do Unity; verificar testes de linguagem e interface, testar
visualmente o caso da imagem e registrar os resultados na TCC-50.

Não inclui som, animação do mago ou tutorial inicial.
