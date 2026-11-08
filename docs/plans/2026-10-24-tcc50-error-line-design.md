# TCC-50: destacar a linha do erro

Entrega autorizada pelo usuário: linha do erro em vermelho. Fundo vermelho translúcido e número vermelho escuro preservam a legibilidade das cores de sintaxe. Reutilizar a geometria e o ciclo de atualização de CodeLineNumbers, sem outra camada de texto nem alterações de cena serializada.

Diagnósticos estruturados fornecem bloco, linha lógica e coluna. Abrir o bloco correspondente e mapear essa posição ao índice UTF-16 local e então à linha visual do TMP. Somente a linha visual da posição reportada recebe destaque, inclusive em texto longo sem Enter. EOF e documento vazio devem ter posição válida. A indicação acompanha rolagem e redimensionamento, e a linha é trazida para a área visível quando o diagnóstico aparece.

Remover marcação ao editar (também alteração sem notificação), desfazer, carregar documento, limpar feedback ou validar com sucesso. Mensagens genéricas sem posição não devem marcar arbitrariamente a linha 1. O painel continua exibindo o diagnóstico atual; melhoria geral das mensagens é outro item da TCC-50.

Plano: testes reais de submissão inválida/sucesso, wrap, bloco diferente, EOF/vazio, rolagem e limpeza; observar falha; implementar destaque no componente existente e ligação no fluxo ShowError/Clear; conferir no jogo e executar regressões.
