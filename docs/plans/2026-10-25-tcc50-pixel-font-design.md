# TCC-50 — Pixel Code em todos os textos

Solicitação aprovada: usar a mesma Pixel Code do editor em todos os textos do
jogo. Definir o font asset como padrão do TextMesh Pro e aplicar o mesmo asset
aos textos já existentes ao carregar cada cena, incluindo objetos inativos.
Textos criados depois herdam o padrão ou as referências já atualizadas.

Aplicar a troca em runtime evita regravar a MenuScene com alterações locais
anteriores e garante menus, mapa, gameplay, modais, grimório e tutorial com a
mesma fonte. Preservar tamanhos e estilos; ajustar encaixe somente onde a
conferência visual identificar necessidade. Não alterar o editor de código.

Validação: auditoria dos assets de fonte em todas as cenas e em textos novos,
conferência visual de menus, mapa, grimório e tutorial. Troca de fonte é uma
alteração visual reversível; usar as verificações do jogo e a inspeção de
layout em vez de adicionar testes que apenas repitam a atribuição da fonte.
