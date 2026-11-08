using System;
using PrograMago.Language;

namespace PrograMago.Application
{
    public static class CodeErrorFeedback
    {
        public static string Describe(Diagnostic diagnostic, string source)
        {
            if (diagnostic == null) return "Não foi possível validar o código. Tente novamente.";
            source = source ?? string.Empty;
            int offset = diagnostic.Position.Offset;
            string found = ReadToken(source, offset);
            string detail = diagnostic.Detail ?? "Confira o trecho destacado.";
            switch (diagnostic.Code)
            {
                case "CLASS001":
                    return $"Nome de classe '{found}' incorreto. Use '{detail}'.";
                case "LEX001":
                    if (found == "'") return "Use aspas duplas (\") para escrever textos neste jogo.";
                    return $"Caractere '{found}' não aceito. Remova-o ou substitua-o.";
                case "LEX002":
                    return "Faltam aspas para fechar o texto. Adicione \" ao final.";
                case "LEX003":
                    return $"Número inválido '{found}'. Confira a escrita do valor.";
                case "LEX004":
                    string escape = offset >= 0 && offset < source.Length
                        ? source.Substring(offset, Math.Min(2, source.Length - offset)) : found;
                    return $"O jogo não aceita a sequência de escape '{escape}'. Remova-a do texto.";
                case "SYN003":
                    const string prefix = "Finalize o atributo ";
                    if (detail.StartsWith(prefix, StringComparison.Ordinal))
                    {
                        int end = detail.IndexOf(" com ", prefix.Length, StringComparison.Ordinal);
                        if (end > prefix.Length)
                            return $"Falta ';' após '{detail.Substring(prefix.Length, end - prefix.Length)}'.";
                    }
                    break;
                case "STRUCT005":
                    if (detail == "Declare um construtor público para Mago.")
                    {
                        if (found.Length == 0 || found == "}") return "Falta o construtor público Mago.";
                        if (offset >= 0 && offset < source.Length &&
                            (char.IsLetter(source[offset]) || source[offset] == '_'))
                        {
                            int previous = offset - 1;
                            while (previous >= 0 && char.IsWhiteSpace(source[previous])) previous--;
                            string after = previous >= 0 && source[previous] == ';' ? " após ';'" : string.Empty;
                            return $"Texto inesperado '{found}'{after}. Remova-o ou complete a declaração.";
                        }
                    }
                    break;
                case "CONCEPT002":
                    if (offset >= 0 && offset < source.Length && char.IsDigit(source[offset]))
                        return $"Use um inteiro, como 5, no lugar de '{found}'.";
                    break;
            }

            // Preserve the validator's guidance for cases without a specific translation.
            // Showing what was found helps without claiming to know the player's intent.
            if (found.Length == 0 || detail.IndexOf(found, StringComparison.Ordinal) >= 0)
                return detail;
            return $"Encontrado '{found}'. {detail}";
        }

        private static string ReadToken(string source, int offset)
        {
            if (offset < 0 || offset >= source.Length) return string.Empty;
            int end = offset + 1;
            bool word = char.IsLetterOrDigit(source[offset]) || source[offset] == '_';
            bool number = char.IsDigit(source[offset]);
            if (word)
                while (end < source.Length &&
                    (char.IsLetterOrDigit(source[end]) || source[end] == '_' || (number && source[end] == '.')))
                    end++;
            int length = end - offset;
            return source.Substring(offset, Math.Min(24, length)) + (length > 24 ? "…" : string.Empty);
        }
    }
}
