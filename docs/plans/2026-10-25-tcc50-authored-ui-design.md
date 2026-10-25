# TCC-50 — apresentação pronta no Editor

Direção aprovada pelo usuário: interface montada antes do Play, editável na cena
e nos prefabs. Reutilizar os objetos salvos; não refazer a aparência ao iniciar.

Salvar Pixel Code nas cenas, preparar abas, navegação, modal e tutorial no
Editor. Inicialização liga referências e eventos. O layout responsivo da coluna
direita deve usar componentes de layout visíveis no Editor, sem sobrescrever
posições por fase. O mapa também deve salvar seus cartões e títulos. A prévia
da arena deve usar arte real e continuar explicitamente separada do combate.

Manter dinâmicos: conteúdo da fase, progresso, código, feedback, combate,
animações e realce do tutorial. Objetos de combate e efeitos transitórios
continuam vindo de prefabs/dados quando necessários.

Sequência: testes dos objetos/fontes salvos; separar preparação e conexão de
eventos; preparar e salvar cenas pelo Unity; testes EditMode e PlayMode. Conferir
idempotência da preparação e preservar modificações locais já existentes.
