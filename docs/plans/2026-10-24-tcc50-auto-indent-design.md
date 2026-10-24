# TCC-50 — Indentação ao pressionar Enter

Entrega autorizada pelo usuário em 24/10/2026 na branch `feedbacks`.
Issue: https://linear.app/jotas/issue/TCC-50

## Comportamento

- Enter mantém o recuo da linha atual; cada bloco aberto acrescenta quatro
  espaços. Recuos existentes com tabulações são preservados.
- Chaves em strings, caracteres e comentários não alteram a hierarquia.
- Entre `{}` o Enter cria uma linha interna, coloca o cursor nela e alinha a
  chave de fechamento abaixo. Antes de um fechamento existente, o recuo da
  nova linha corresponde ao fechamento.
- O texto selecionado é substituído; cursor, seleção e desfazer continuam
  funcionando. Enter e seu recuo são uma única edição no histórico.
- Colar código e substituir texto programaticamente preservam o conteúdo.
- Esta etapa cobre Enter e Enter numérico. Tab/Shift+Tab, reformatação integral
  e alinhamento de argumentos não fazem parte desta entrega.

## Integração

Recomendada uma especialização mínima de TMP_InputField: sobrescrever os dois
Append nativos permite distinguir a tecla Enter da colagem de um texto,
preservando os mecanismos existentes de seleção, teclado e rolagem. Manter os
campos serializados e referências do componente na cena ao trocar seu script
pelo subtipo compatível, usando o Editor Unity.

Alternativas: formatar depois de qualquer mudança de texto (poderia alterar
colagens) ou reformatar o documento inteiro (ampliaria o escopo e afetaria o
cursor). A especialização limita o comportamento ao Enter nativo.

A regra de recuo e o resultado texto/cursor ficam na camada Application,
testáveis sem a cena. CodeEditorSession integra a edição estruturada ao seu
histórico por documento. A coluna de números continua baseada no texto real.

## Execução e validação

1. Testes de regra para recuos, blocos aninhados, par de chaves, seleção e
   chaves dentro de comentários/literais.
2. Testes com eventos nativos de Enter, Enter numérico, seleção, desfazer,
   colagem e campo somente leitura, observando falhas antes da implementação.
3. Implementar a regra e integrar ao campo real; modificar apenas o script do
   componente serializado, preservando os demais dados da cena.
4. Testes focados, suítes EditMode e PlayMode e conferência visual em execução.
5. Preservar save e alterações locais, versionar a entrega e registrar na issue.
