# TCC-50 — Indentação automática: validação

## Entrega

Enter e Enter numérico agora mantêm o recuo e acrescentam um nível de quatro
espaços ao entrar em blocos de classe, método e condicionais. Tabulações
existentes são preservadas. A hierarquia considera chaves estruturais, ignorando
as que aparecem em comentários e literais.

Entre `{}` o editor abre uma linha interna, posiciona o cursor nela e coloca a
chave de fechamento na linha seguinte com seu recuo. O caso `} else {` abre
corretamente um novo corpo, mesmo quando a profundidade total não muda.
Após fechar blocos, o recuo da nova linha volta ao nível externo.

O texto selecionado é substituído, e a quebra com seu recuo constitui uma
única edição no histórico. Digitar logo depois inicia outra edição; desfazer
restaura também o cursor e a seleção anteriores. Colagem, substituição
programática e campo somente leitura mantêm o comportamento original.

## Integração

- `CodeIndentation` contém a regra de texto/cursor, sem dependência de Unity.
- `CodeInputField` especializa TMP_InputField e diferencia Append(char), usado
  pela tecla Enter, de Append(string), usado pela colagem.
- `CodeEditorSession` integra a edição ao histórico independente por documento.
- O componente original de CodeInput na MainScene preservou sua identidade,
  configurações serializadas e referência no bootstrapper. Apenas o script e a
  identificação do tipo foram alterados na cena pelo Editor Unity.

## Testes e evidências

Antes da implementação, 18 testes de regra falharam pela ausência do recurso e
três testes nativos reproduziram a falta de recuo. A verificação de colagem e
somente leitura já passava e foi preservada. Os dois casos de else adicionados
durante a revisão também falharam antes do ajuste.

Na versão final, passaram os 21 testes de regra e os cinco de entrada nativa:
blocos aninhados, chaves existentes, comentários, strings, caracteres, tabs,
seleção em ambos os sentidos, cursor, desfazer, Enter numérico e digitação
imediata, else, colagem e somente leitura.

| Suíte completa | Aprovados | Falhas |
| --- | --- | --- |
| EditMode | 435 / 437 | 2 |
| PlayMode | 124 / 125 | 1 |

São as mesmas falhas anteriores de MagoPrefab_UsesProjectPixelArtWithPointFiltering,
Scene_PreparingPresentationAgainReusesAuthoredObjects e
Arena_BackdropFillsFrameEvenUnderScaledParent. Nenhuma falha nova de edição,
histórico, numeração ou progressão foi introduzida.

Conferência visual em PlayMode, com avanço de frames confirmado: Enter em um
else dentro de um método posicionou o cursor após 12 espaços, mantendo o
fechamento do else com oito, o método com quatro e a classe sem recuo.
Captura local: `tmp/tcc50-auto-indent-final.png`.

Resultados locais: `tmp/tcc50-indent-rule-red.json`,
`tmp/tcc50-indent-native-red.json`, `tmp/tcc50-indent-else-red.json`,
`tmp/tcc50-indent-editmode-final.json` e `tmp/tcc50-indent-playmode-final.json`.

O save foi restaurado e comparado byte a byte após a sessão visual. A cena
anterior e as configurações da Game View também foram restauradas.

## Escopo

Esta entrega implementa a indentação ao pressionar Enter. Tab/Shift+Tab,
reformatação integral, alinhamento de argumentos e os outros itens da TCC-50
continuam fora deste escopo. Alterações locais anteriores de cena,
renderização, fonte e configurações ficaram fora dos commits.
