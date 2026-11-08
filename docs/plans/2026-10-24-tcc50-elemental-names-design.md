# TCC-50 — nomes elementais no editor

Desenho aprovado: efeitos contínuos suaves nos identificadores completos
Piromante, Eletromante e Hidromante. Piromante usa vermelho, oscilação e
pequenas chamas; Eletromante usa amarelo dourado, pulsos e raios; Hidromante
usa azul, ondas e gotas. Aplicar somente ao código, sem modificar strings,
comentários ou identificadores que apenas contenham esses nomes.

O editor mantém texto, cursor, seleção, histórico, rolagem e pop existentes.
As animações compartilham a geometria de referência do pop para impedir
acúmulo de deformação. Partículas são desenhadas por um único Graphic uGUI,
com formas de pixels distintas, sem texturas novas ou objetos por partícula.
O viewport recorta os efeitos; somente palavras visíveis emitem partículas,
com limite de 16 grupos e 64 partículas. O dourado deve contrastar com o papel.

Plano: escrever testes de identificação, cores, animação sem deriva, pop,
limpeza ao editar/trocar documento e limites/recorte; confirmar falhas antes
de implementar; integrar classificação e desenho à camada visual atual;
executar os testes e conferir visualmente os três elementos em duas resoluções.
Registrar resultado na TCC-50 e manter configurações locais já alteradas.
