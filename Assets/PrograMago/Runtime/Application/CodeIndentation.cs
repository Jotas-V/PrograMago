using System;
using System.Collections.Generic;

namespace PrograMago.Application
{
    public static class CodeIndentation
    {
        public readonly struct Edit
        {
            public Edit(string text, int caretPosition) { Text = text; CaretPosition = caretPosition; }
            public string Text { get; }
            public int CaretPosition { get; }
        }

        private readonly struct Block
        {
            public Block(string indent, int lineStart) { Indent = indent; LineStart = lineStart; }
            public string Indent { get; }
            public int LineStart { get; }
        }

        private readonly struct Context
        {
            public Context(int depth, string blockIndent, int blockLineStart, char last, bool isCode)
            { Depth = depth; BlockIndent = blockIndent; BlockLineStart = blockLineStart; Last = last; IsCode = isCode; }
            public int Depth { get; }
            public string BlockIndent { get; }
            public int BlockLineStart { get; }
            public char Last { get; }
            public bool IsCode { get; }
        }

        public static Edit InsertNewline(string text, int anchor, int focus)
        {
            text ??= string.Empty;
            int start = Math.Max(0, Math.Min(Math.Min(anchor, focus), text.Length));
            int end = Math.Max(start, Math.Min(Math.Max(anchor, focus), text.Length));
            text = text.Remove(start, end - start);
            int lineStart = start == 0 ? 0 : text.LastIndexOf('\n', start - 1) + 1;
            int indentEnd = lineStart;
            while (indentEnd < start && IsIndent(text[indentEnd])) indentEnd++;
            string indent = text.Substring(lineStart, indentEnd - lineStart);
            Context beforeLine = Scan(text, lineStart);
            Context context = Scan(text, start);
            bool openedHere = context.BlockLineStart == lineStart;
            if (openedHere) indent = context.BlockIndent + IndentUnit(context.BlockIndent);
            if (context.Depth < beforeLine.Depth)
                indent = context.BlockIndent == null ? string.Empty :
                    context.BlockIndent + IndentUnit(context.BlockIndent);

            int next = start;
            while (next < text.Length && IsIndent(text[next])) next++;
            if (context.IsCode && next < text.Length && text[next] == '}')
            {
                string closingIndent = context.BlockIndent ?? string.Empty;
                if (openedHere && context.Last == '{')
                {
                    string insertion = "\n" + indent + "\n" + closingIndent;
                    return new Edit(text.Substring(0, start) + insertion + text.Substring(next),
                        start + 1 + indent.Length);
                }
                string closingLine = "\n" + closingIndent;
                return new Edit(text.Substring(0, start) + closingLine + text.Substring(next),
                    start + closingLine.Length);
            }
            string line = "\n" + indent;
            return new Edit(text.Insert(start, line), start + line.Length);
        }

        private static bool IsIndent(char c) => c == ' ' || c == '\t';
        private static string IndentUnit(string indent) => indent.IndexOf('\t') >= 0 ? "\t" : "    ";

        private static Context Scan(string text, int end)
        {
            var blocks = new Stack<Block>();
            char quote = '\0', last = '\0';
            bool lineComment = false, blockComment = false;
            int lineStart = 0;
            for (int i = 0; i < end; i++)
            {
                char c = text[i];
                char next = i + 1 < end ? text[i + 1] : '\0';
                if (c == '\n') { lineStart = i + 1; lineComment = false; }
                if (lineComment) continue;
                if (blockComment)
                {
                    if (c == '*' && next == '/') { blockComment = false; i++; }
                    continue;
                }
                if (quote != '\0')
                {
                    if (c == '\\') i++;
                    else if (c == quote) quote = '\0';
                    continue;
                }
                if (c == '/' && next == '/') { lineComment = true; i++; continue; }
                if (c == '/' && next == '*') { blockComment = true; i++; continue; }
                if (c == '"' || c == '\'') { quote = c; last = '\0'; continue; }
                if (char.IsWhiteSpace(c)) continue;
                last = c;
                if (c == '{')
                {
                    int indentEnd = lineStart;
                    while (indentEnd < i && IsIndent(text[indentEnd])) indentEnd++;
                    string indent = text.Substring(lineStart, indentEnd - lineStart);
                    if (blocks.Count > 0 && blocks.Peek().LineStart == lineStart)
                        indent = blocks.Peek().Indent + IndentUnit(blocks.Peek().Indent);
                    blocks.Push(new Block(indent, lineStart));
                }
                else if (c == '}' && blocks.Count > 0) blocks.Pop();
            }
            return new Context(blocks.Count, blocks.Count == 0 ? null : blocks.Peek().Indent,
                blocks.Count == 0 ? -1 : blocks.Peek().LineStart,
                last, !lineComment && !blockComment && quote == '\0');
        }
    }
}
