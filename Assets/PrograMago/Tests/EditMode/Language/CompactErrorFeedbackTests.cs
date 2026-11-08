using System;
using NUnit.Framework;
using PrograMago.Application;
using PrograMago.Domain;
using PrograMago.Language;

namespace PrograMago.Tests.Language
{
    public sealed class CompactErrorFeedbackTests
    {
        private static string Describe(Diagnostic diagnostic, string source)
        {
            Type type = typeof(CodeBlockDocument).Assembly.GetType("PrograMago.Application.CodeErrorFeedback");
            Assert.That(type, Is.Not.Null, "Apresentar o erro concreto sem códigos técnicos.");
            return (string)type.GetMethod("Describe").Invoke(null, new object[] { diagnostic, source });
        }

        [TestCase("aaa")]
        [TestCase("lixo")]
        public void ConstructorDiagnostic_StrayTextAfterField_ExplainsActualToken(string extra)
        {
            string source = "public class Mago {\nprivate int vida; private int dano; private int alcance;\n" +
                "private int iniciativa; private int velocidadeAtaque;" + extra +
                "\npublic Mago(int vida, int dano, int alcance, int iniciativa, int velocidadeAtaque) {" +
                "this.vida = vida; this.dano = dano; this.alcance = alcance;" +
                "this.iniciativa = iniciativa; this.velocidadeAtaque = velocidadeAtaque;} }" +
                "Mago mago = new Mago(5,5,5,5,5);";
            var tokens = new CodeTokenizer().Tokenize(source);
            var result = new ExerciseCodeValidator().Validate(tokens.Tokens,
                new ExerciseDefinition("test", "Mago", "Tarefa"), ValidationCriterion.ConstructAndInstantiateMago);
            Assert.That(result.IsSuccess, Is.False);
            Assert.That(source.Substring(result.Diagnostic.Position.Offset), Does.StartWith(extra));
            string message = Describe(result.Diagnostic, source);
            Assert.That(message, Does.Contain("'" + extra + "'").And.Contain("';'"));
            Assert.That(message, Does.Not.Contain("construtor").And.Not.Contain("STRUCT005"));
            Assert.That(message.Length, Is.LessThan(115));
        }

        [Test]
        public void ConstructorDiagnostic_MissingConstructor_DoesNotSuggestRemovingClosingBrace()
        {
            string message = Describe(new Diagnostic("STRUCT005", new SourcePosition(0, 1, 1),
                "Declare um construtor público para Mago."), "}");
            Assert.That(message, Does.Contain("construtor público Mago"));
            Assert.That(message, Does.Not.Contain("Remova"));
        }

        [Test]
        public void WrongClassName_ShowsActualAndExpectedName()
        {
            string message = Describe(new Diagnostic("CLASS001", new SourcePosition(13, 1, 14), "Mago"),
                "public class mago {}");
            Assert.That(message, Does.Contain("'mago'").And.Contain("'Mago'"));
        }

        [TestCase("LEX001", "#", "Caractere não reconhecido: '#'.", "Remova")]
        [TestCase("LEX002", "\"oi", "String não terminada.", "aspas")]
        [TestCase("LEX003", "12abc", "Número malformado: '12abc'.", "12abc")]
        [TestCase("LEX004", "\\q", "Sequência de escape não permitida: 'q'.", "escape")]
        [TestCase("CONCEPT002", "5.5", "Os pontos dos atributos devem ser inteiros.", "5.5")]
        public void CommonErrors_GiveConcreteShortGuidance(string code, string source, string detail, string expected)
        {
            string message = Describe(new Diagnostic(code, new SourcePosition(0, 1, 1), detail), source);
            Assert.That(message, Does.Contain(expected).And.Not.Contain(code));
            Assert.That(message.Length, Is.LessThan(145));
        }

        [Test]
        public void UnknownDiagnostic_ShowsFoundTextAndExistingGuidance()
        {
            string message = Describe(new Diagnostic("OTHER001", new SourcePosition(0, 1, 1),
                "Use um parâmetro do tipo Inimigo."), "alvoErrado");
            Assert.That(message, Does.Contain("'alvoErrado'").And.Contain("Use um parâmetro do tipo Inimigo."));
        }

        [Test]
        public void LongToken_IsBoundedWithoutLosingGuidance()
        {
            string message = Describe(new Diagnostic("OTHER001", new SourcePosition(0, 1, 1),
                "Confira o nome."), new string('a', 500));
            Assert.That(message.Length, Is.LessThan(85));
            Assert.That(message, Does.Contain("Confira o nome."));
        }

        [Test]
        public void EndOfSource_DoesNotInventFoundText()
        {
            string message = Describe(new Diagnostic("SYN004", new SourcePosition(1, 1, 2),
                "Feche a classe Mago com }."), "{");
            Assert.That(message, Is.EqualTo("Feche a classe Mago com }."));
        }

        [Test]
        public void UnsupportedEscape_DoesNotRecommendEscapesRejectedByGame()
        {
            const string source = "\"texto\\n\"";
            var result = new CodeTokenizer().Tokenize(source);
            string message = Describe(result.Diagnostic, source);
            Assert.That(message, Does.Contain("não aceita").And.Contain("\\n"));
        }

        [TestCase("public class Mago", "Falta '{' para abrir a classe.")]
        [TestCase("public class Mago {", "Falta '}' para fechar a classe.")]
        [TestCase("public Mago {}", "Falta 'class' depois de 'public'.")]
        public void FirstPhase_IncompleteClass_ExplainsMissingPart(string source, string expected)
        {
            var result = new ClassDeclarationValidator().Validate(new CodeTokenizer().Tokenize(source).Tokens,
                new ExerciseDefinition("test", "Mago", "Tarefa"));
            Assert.That(result.Diagnostic.Detail, Is.EqualTo(expected));
        }

        [Test]
        public void FirstPhase_ExtraContent_PointsToFirstExtraToken()
        {
            const string source = "public class Mago {} aaa bbb";
            var result = new ClassDeclarationValidator().Validate(new CodeTokenizer().Tokenize(source).Tokens,
                new ExerciseDefinition("test", "Mago", "Tarefa"));
            Assert.That(result.Diagnostic.Position.Offset, Is.EqualTo(source.IndexOf("aaa", StringComparison.Ordinal)));
        }

        [TestCase(ValidationCriterion.AddPrivateAttributes)]
        [TestCase(ValidationCriterion.ConstructAndInstantiateMago)]
        public void MissingSemicolon_HighlightsIncompleteDeclarationInsteadOfNextLine(ValidationCriterion criterion)
        {
            const string source = "public class Mago {\nprivate int vida\nprivate int dano; }";
            var result = new ExerciseCodeValidator().Validate(new CodeTokenizer().Tokenize(source).Tokens,
                new ExerciseDefinition("test", "Mago", "Tarefa"), criterion);
            Assert.That(result.Diagnostic.Code, Is.EqualTo("SYN003"));
            Assert.That(result.Diagnostic.Position.Line, Is.EqualTo(2));
            string message = Describe(result.Diagnostic, source);
            Assert.That(message, Is.EqualTo("Falta ';' após 'vida'."));
        }
    }
}
