# TCC-50: Pixel Code e pop de digitação

Design aprovado: aplicar Pixel Code ao código e à numeração; começar com pop simples para avaliação, deixando partículas para uma etapa posterior.

Reutilizar TMP_InputField/CodeInputField. A fonte será distribuída com licença OFL, asset TMP estático para ASCII/acentos latinos e fallback existente. Aplicação em runtime pelo editor, sem modificar fontes globais ou a cena serializada.

Animação de 140 ms por caractere digitado: escala de 0,78 até pequeno pico de 1,06 e retorno a 1, em torno do centro do glifo. Alterar somente vértices renderizados; avanço, baseline e área de seleção permanecem estáveis. Preservar cores da sintaxe e transparência. Não animar espaços, Enter, colagem, documentos carregados ou desfazer. Limitar caracteres simultâneos e encerrar sem atualizações por frame quando não há animações.

O campo distingue a inserção nativa de um caractere da colagem. Cada animação acompanha seu índice UTF-16; inserções seguintes reposicionam os índices, substituições removem os atingidos. Recalcular geometria-base após rebuild do TMP para evitar acúmulo de escala, e respeitar a ordem dos componentes de numeração e sintaxe.

Plano: testes de fonte/acentos/largura monoespaçada, digitação no meio do texto, seleção, cores, estabilização e ausência de animação em paste/undo/troca. Observar falhas; importar fonte do repositório oficial com revisão fixa e licença; gerar asset TMP no Editor; implementar componente visual e integração mínima; conferir nas duas resoluções e registrar resultados.
