using System;
using System.Collections.Generic;

namespace PrograMago.Application
{
    public enum CodeSyntaxKind : byte { Plain, Keyword, Type, String, Number, Comment, Annotation }

    public static class CodeSyntaxHighlighter
    {
        private static readonly HashSet<string> Keywords = new HashSet<string>(StringComparer.Ordinal)
        {
            "public", "private", "protected", "class", "new", "this", "extends", "super",
            "return", "if", "else", "true", "false", "null", "static", "final", "abstract",
            "implements", "interface", "enum", "for", "while", "do", "switch", "case",
            "break", "continue", "default", "try", "catch", "finally", "throw", "throws",
            "import", "package", "instanceof"
        };
        private static readonly HashSet<string> Types = new HashSet<string>(StringComparer.Ordinal)
        {
            "int", "float", "void", "boolean", "byte", "char", "short", "long", "double",
            "String", "Object", "Mago", "Inimigo", "Piromante", "Hidromante", "Eletromante"
        };

        public static CodeSyntaxKind[] Classify(string source)
        {
            source ??= string.Empty;
            var kinds = new CodeSyntaxKind[source.Length];
            var declaredTypes = new HashSet<string>(StringComparer.Ordinal);
            var identifiers = new List<(int Start, int End)>();
            bool typeNameExpected = false;
            int i = 0;
            while (i < source.Length)
            {
                char c = source[i];
                char next = i + 1 < source.Length ? source[i + 1] : '\0';
                int start = i;
                if (char.IsWhiteSpace(c)) { i++; continue; }
                if (c == '/' && (next == '/' || next == '*'))
                {
                    i += 2;
                    if (next == '/')
                    {
                        while (i < source.Length && source[i] != '\n' && source[i] != '\r') i++;
                    }
                    else
                    {
                        while (i < source.Length && !(source[i] == '*' && i + 1 < source.Length && source[i + 1] == '/')) i++;
                        if (i < source.Length) i += 2;
                    }
                    Paint(kinds, start, i, CodeSyntaxKind.Comment);
                    continue;
                }
                if (c == '"' || c == '\'')
                {
                    i++;
                    while (i < source.Length && source[i] != '\n' && source[i] != '\r')
                    {
                        if (source[i] == '\\' && i + 1 < source.Length && source[i + 1] != '\n' && source[i + 1] != '\r')
                        { i += 2; continue; }
                        if (source[i++] == c) break;
                    }
                    Paint(kinds, start, i, CodeSyntaxKind.String);
                    typeNameExpected = false;
                    continue;
                }
                if (c == '@' && IsIdentifierStart(next))
                {
                    i += 2;
                    while (i < source.Length && IsIdentifierPart(source[i])) i++;
                    Paint(kinds, start, i, CodeSyntaxKind.Annotation);
                    typeNameExpected = false;
                    continue;
                }
                if (IsIdentifierStart(c))
                {
                    i++;
                    while (i < source.Length && IsIdentifierPart(source[i])) i++;
                    string word = source.Substring(start, i - start);
                    if (Keywords.Contains(word))
                    {
                        Paint(kinds, start, i, CodeSyntaxKind.Keyword);
                        typeNameExpected = word == "class" || word == "interface" || word == "enum";
                    }
                    else
                    {
                        if (typeNameExpected) declaredTypes.Add(word);
                        if (Types.Contains(word) || typeNameExpected) Paint(kinds, start, i, CodeSyntaxKind.Type);
                        else identifiers.Add((start, i));
                        typeNameExpected = false;
                    }
                    continue;
                }
                if (char.IsDigit(c))
                {
                    while (i < source.Length && char.IsDigit(source[i])) i++;
                    if (i + 1 < source.Length && source[i] == '.' && char.IsDigit(source[i + 1]))
                    {
                        i++;
                        while (i < source.Length && char.IsDigit(source[i])) i++;
                    }
                    if (i < source.Length && IsIdentifierPart(source[i]))
                    {
                        // Don't color the keyword inside an invalid joined token such as 123public.
                        while (i < source.Length && IsIdentifierPart(source[i])) i++;
                    }
                    else Paint(kinds, start, i, CodeSyntaxKind.Number);
                    typeNameExpected = false;
                    continue;
                }
                typeNameExpected = false;
                i++;
            }
            foreach (var identifier in identifiers)
            {
                if (declaredTypes.Contains(source.Substring(identifier.Start, identifier.End - identifier.Start)))
                    Paint(kinds, identifier.Start, identifier.End, CodeSyntaxKind.Type);
            }
            return kinds;
        }

        private static bool IsIdentifierStart(char c) => char.IsLetter(c) || c == '_' || c == '$';
        private static bool IsIdentifierPart(char c) => char.IsLetterOrDigit(c) || c == '_' || c == '$';
        private static void Paint(CodeSyntaxKind[] kinds, int start, int end, CodeSyntaxKind kind)
        {
            for (int i = start; i < end; i++) kinds[i] = kind;
        }
    }
}
