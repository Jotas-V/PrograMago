namespace PrograMago.Application
{
    public enum CodeNameElement { None, Fire, Lightning, Water }

    public static class ElementalCodeNames
    {
        public static CodeNameElement[] Classify(string source)
        {
            source = source ?? string.Empty;
            CodeSyntaxKind[] syntax = CodeSyntaxHighlighter.Classify(source);
            var result = new CodeNameElement[source.Length];
            for (int start = 0; start < source.Length;)
            {
                if (!IsIdentifierPart(source[start])) { start++; continue; }
                int end = start + 1;
                while (end < source.Length && IsIdentifierPart(source[end])) end++;
                if (syntax[start] == CodeSyntaxKind.Type)
                {
                    string word = source.Substring(start, end - start);
                    CodeNameElement element = word == "Piromante" ? CodeNameElement.Fire
                        : word == "Eletromante" ? CodeNameElement.Lightning
                        : word == "Hidromante" ? CodeNameElement.Water : CodeNameElement.None;
                    for (int i = start; i < end; i++) result[i] = element;
                }
                start = end;
            }
            return result;
        }

        private static bool IsIdentifierPart(char character) =>
            char.IsLetterOrDigit(character) || character == '_' || character == '$';
    }
}
