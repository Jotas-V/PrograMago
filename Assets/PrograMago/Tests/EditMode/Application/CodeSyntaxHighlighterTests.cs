using System;
using NUnit.Framework;
using PrograMago.Application;

namespace PrograMago.Tests.Application
{
    public sealed class CodeSyntaxHighlighterTests
    {
        private static Array Classify(string source)
        {
            Type type = typeof(CodeBlockDocument).Assembly.GetType("PrograMago.Application.CodeSyntaxHighlighter");
            Assert.That(type, Is.Not.Null, "A classificação visual deve funcionar sem a cena e sem validar o programa.");
            return (Array)type.GetMethod("Classify").Invoke(null, new object[] { source });
        }

        [TestCase("pu¦blic", "Keyword")]
        [TestCase("pri¦vate", "Keyword")]
        [TestCase("cl¦ass", "Keyword")]
        [TestCase("n¦ew", "Keyword")]
        [TestCase("th¦is", "Keyword")]
        [TestCase("ext¦ends", "Keyword")]
        [TestCase("su¦per", "Keyword")]
        [TestCase("ret¦urn", "Keyword")]
        [TestCase("i¦f", "Keyword")]
        [TestCase("el¦se", "Keyword")]
        [TestCase("tr¦ue", "Keyword")]
        [TestCase("fa¦lse", "Keyword")]
        [TestCase("nu¦ll", "Keyword")]
        [TestCase("i¦nt", "Type")]
        [TestCase("fl¦oat", "Type")]
        [TestCase("vo¦id", "Type")]
        [TestCase("Str¦ing", "Type")]
        [TestCase("Ma¦go", "Type")]
        [TestCase("Ini¦migo", "Type")]
        [TestCase("Piro¦mante", "Type")]
        [TestCase("12.¦5", "Number")]
        [TestCase("@Over¦ride", "Annotation")]
        [TestCase("\"pu¦blic class\"", "String")]
        [TestCase("\"texto \\\"pu¦blic\\\"\"", "String")]
        [TestCase("'¦{'", "String")]
        [TestCase("// pu¦blic", "Comment")]
        [TestCase("/* pu¦blic\nint */", "Comment")]
        [TestCase("/* pu¦blic", "Comment")]
        [TestCase("\"pu¦blic", "String")]
        [TestCase("/* class */ pu¦blic", "Keyword")]
        [TestCase("\"texto\npu¦blic", "Keyword")]
        [TestCase("# pu¦blic", "Keyword")]
        [TestCase("pu¦bl", "Plain")]
        [TestCase("pu¦blico", "Plain")]
        [TestCase("Pu¦blic", "Plain")]
        [TestCase("vida¦1", "Plain")]
        [TestCase("123pu¦blic", "Plain")]
        [TestCase("/* 🧙 */ pu¦blic", "Keyword")]
        [TestCase("Br¦uxo mago; public class Bruxo {}", "Type")]
        [TestCase("public class Br¦uxo {}", "Type")]
        public void Classify_RecognizesWholeTokensAndRecoversFromIncompleteCode(string marked, string expected)
        {
            int index = marked.IndexOf('¦');
            string source = marked.Remove(index, 1);
            Array kinds = Classify(source);
            Assert.That(kinds.Length, Is.EqualTo(source.Length));
            Assert.That(kinds.GetValue(index).ToString(), Is.EqualTo(expected));
        }

        [TestCase(null)]
        [TestCase("")]
        public void Classify_EmptyDocumentHasNoCharacters(string source)
        {
            Assert.That(Classify(source).Length, Is.Zero);
        }
    }
}
