# TCC-50 — validação de dicas e erros curtos

## Entrega

- Área atual de feedback preservada. Erros mostram bloco, linha visível,
  problema e orientação. Código técnico permanece no diagnóstico interno.
- `;aaa` passa a identificar o texto inesperado depois de `;`, sem culpar o
  construtor. Há tratamento para nome da classe, caracteres não aceitos,
  aspas, números, escapes e ponto e vírgula ausente. Outros diagnósticos
  preservam sua orientação e acrescentam o trecho encontrado quando útil.
- Primeira fase identifica a parte ausente da declaração. Conteúdo extra
  aponta para o primeiro token excedente. As regras de aceitação não mudaram.
- Ponto e vírgula ausente em atributo destaca a declaração incompleta,
  em vez da declaração da linha seguinte.
- Mensagem acompanha a numeração visual e a faixa vermelha após quebra de
  linha e redimensionamento. Código exibido no feedback não interpreta tags.
- As 36 dicas das nove fases foram revistas: conceito, local, orientação
  prática e exemplo parcial no quarto passo.

## Verificação

TDD: os primeiros 14 testes falharam antes do formatador e da correção de
posição; o teste de interface reproduziu linha lógica 1 contra linha visual
13. Após implementar, esses testes passaram. Cinco casos adicionais
reproduziram instruções genéricas da primeira fase e uma orientação de escape
incompatível com o tokenizer; também foram corrigidos.

EditMode: 499 testes, 497 aprovados, incluindo os 19 novos casos. Duas falhas
já conhecidas: referência antiga a `Art/Mago-pixel.png` e contagem de objetos
168 versus 172 após preparar a cena.

PlayMode: os seis testes de faixa vermelha passaram. A execução completa
cobriu 145 testes; os 81 fora de GameplaySceneTests passaram. Quatro testes
de gameplay ainda cobravam os códigos técnicos na tela e foram atualizados
para verificar a explicação legível. A nova execução de GameplaySceneTests
teve 64 testes: 63 aprovados e uma falha. Permanece a falha já conhecida
de enquadramento do cenário: esperado 0,5, obtido 0,464062542.

Conferência visual na fase 4, em 1920×1080 e 1280×720: mensagem do caso `;aaa`
inteira em três linhas, sem truncamento, faixa vermelha e número 6 corretos.
Capturas em `tmp/tcc50-compact-error-1920.png` e
`tmp/tcc50-compact-error-1280.png`. Progresso salvo, resolução e cena anteriores
restaurados; igualdade dos bytes do save confirmada.

Compilação sem erros ou avisos; verificação de whitespace dos fontes aprovada.
Alterações locais anteriores em configurações e MenuScene preservadas.

## Limite

O validador continua apontando o primeiro problema encontrado. Não é um
compilador Java completo: em casos não reconhecidos, o feedback informa o
trecho encontrado e a orientação existente, sem tentar adivinhar a causa.
Tutorial inicial, som de digitação e animações do mago continuam fora desta
entrega.
