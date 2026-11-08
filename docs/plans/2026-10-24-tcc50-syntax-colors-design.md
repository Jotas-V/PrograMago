# TCC-50 — Cores de sintaxe

Entrega autorizada pelo usuário em 24/10/2026 na branch `feedbacks`.
Issue: https://linear.app/jotas/issue/TCC-50

## Desenho

Colorir a sintaxe enquanto o jogador digita, sem modificar o código, adicionar
tags ou habilitar rich text. Preservar cursor, seleção, cópia, rolagem,
indentação, numeração, troca de documentos e desfazer.

| Categoria | Cor sobre o pergaminho |
| --- | --- |
| Palavras-chave e anotações | Roxo escuro `#6B32A0` |
| Tipos | Azul-petróleo `#006174` |
| Textos e caracteres | Verde escuro `#2D632E` |
| Números | Laranja escuro `#8A430D` |
| Comentários | Cinza quente `#625D50` |
| Restante do código | Cor original do editor |

Uma análise lexical tolerante na camada Application classifica cada posição
UTF-16. Reconhece palavras completas com distinção de maiúsculas, tipos da
linguagem e do jogo, tipos declarados pelo usuário, strings/caracteres com
escapes, números decimais, comentários e anotações. Código incompleto não
interrompe o destaque do resto do documento. Isso não altera a validação do
programa nem passa a aceitar recursos adicionais de Java.

A integração Unity modifica somente RGB dos vértices do texto em
OnPreRenderText, preservando transparência e geometria. Não criar objetos,
alterar materiais ou disparar uma nova reconstrução do texto dentro desse
callback. Classificações são recalculadas somente quando o texto renderizado
muda, incluindo atualizações sem evento e composição de texto.

Alternativas: inserir tags de cor (afetaria o texto editável) ou duplicar a
camada de texto (exigiria sincronizar duas geometrias). Cores nos vértices
mantêm uma única representação do código e seu comportamento nativo.

## Plano

1. Testes da classificação e cores reais dos vértices antes da implementação.
2. Implementar o classificador tolerante sem dependência de Unity.
3. Integrar o componente ao início de CodeEditorSession, sem alterar a cena.
4. Verificar edição, desfazer, trocas, substituições silenciosas e rolagem.
5. Executar EditMode e PlayMode, conferir legibilidade visual, preservar save
   e alterações locais e registrar a entrega na TCC-50.
