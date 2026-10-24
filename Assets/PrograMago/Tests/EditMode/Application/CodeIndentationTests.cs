using System;
using NUnit.Framework;
using PrograMago.Application;

namespace PrograMago.Tests.Application
{
    public sealed class CodeIndentationTests
    {
        private static object Insert(string text, int anchor, int focus)
        {
            Type type = typeof(CodeBlockDocument).Assembly.GetType("PrograMago.Application.CodeIndentation");
            Assert.That(type, Is.Not.Null, "A regra de indentação deve ser testável sem a cena.");
            return type.GetMethod("InsertNewline").Invoke(null, new object[] { text, anchor, focus });
        }

        private static void AssertEdit(object edit, string markedExpected)
        {
            int caret = markedExpected.IndexOf('¦');
            Assert.That(edit.GetType().GetProperty("Text").GetValue(edit),
                Is.EqualTo(markedExpected.Remove(caret, 1)));
            Assert.That(edit.GetType().GetProperty("CaretPosition").GetValue(edit), Is.EqualTo(caret));
        }

        [TestCase("¦", "\n¦")]
        [TestCase("    vida = 5;¦", "    vida = 5;\n    ¦")]
        [TestCase("public class Mago {¦", "public class Mago {\n    ¦")]
        [TestCase("public class Mago {¦}", "public class Mago {\n    ¦\n}")]
        [TestCase("class Mago {\n    void atacar() {¦}", "class Mago {\n    void atacar() {\n        ¦\n    }")]
        [TestCase("class Mago {\n    void atacar() {\n        if (ativo) {¦", "class Mago {\n    void atacar() {\n        if (ativo) {\n            ¦")]
        [TestCase("class Mago {\n    void f() {\n    }¦", "class Mago {\n    void f() {\n    }\n    ¦")]
        [TestCase("class Mago {\n    }¦", "class Mago {\n    }\n¦")]
        [TestCase("class Mago {\n    vida = 5;¦}", "class Mago {\n    vida = 5;\n¦}")]
        [TestCase("    // usar {¦", "    // usar {\n    ¦")]
        [TestCase("    String simbolo = \"{\";¦", "    String simbolo = \"{\";\n    ¦")]
        [TestCase("    char simbolo = '{';¦", "    char simbolo = '{';\n    ¦")]
        [TestCase("    /* {¦", "    /* {\n    ¦")]
        [TestCase("    if (ativo) { // bloco¦", "    if (ativo) { // bloco\n        ¦")]
        [TestCase("if (ativo) {\n} else {¦", "if (ativo) {\n} else {\n    ¦")]
        [TestCase("if (ativo) {\n} else {¦}", "if (ativo) {\n} else {\n    ¦\n}")]
        [TestCase("if (a) { if (b) {¦", "if (a) { if (b) {\n        ¦")]
        [TestCase("\tif (ativo) {¦}", "\tif (ativo) {\n\t\t¦\n\t}")]
        [TestCase("class Mago {\n    void f() {¦   }", "class Mago {\n    void f() {\n        ¦\n    }")]
        public void Enter_RespectsCurrentIndentAndStructuralBraces(string markedSource, string markedExpected)
        {
            int caret = markedSource.IndexOf('¦');
            AssertEdit(Insert(markedSource.Remove(caret, 1), caret, caret), markedExpected);
        }

        [TestCase(false)]
        [TestCase(true)]
        public void Enter_ReplacesSelectionInEitherDirection(bool reversed)
        {
            const string text = "public class Mago {remover}";
            int start = text.IndexOf("remover", StringComparison.Ordinal);
            int end = start + "remover".Length;
            AssertEdit(Insert(text, reversed ? end : start, reversed ? start : end),
                "public class Mago {\n    ¦\n}");
        }
    }
}
