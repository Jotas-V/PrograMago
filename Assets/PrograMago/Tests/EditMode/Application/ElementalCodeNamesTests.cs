using System;
using NUnit.Framework;
using PrograMago.Application;

namespace PrograMago.Tests.Application
{
    public sealed class ElementalCodeNamesTests
    {
        [TestCase("Piromante", "Fire")]
        [TestCase("Eletromante", "Lightning")]
        [TestCase("Hidromante", "Water")]
        [TestCase("piromante", "None")]
        [TestCase("PiromanteExtra", "None")]
        [TestCase("MeuPiromante", "None")]
        [TestCase("Piromante$", "None")]
        [TestCase("\"Piromante\"", "None")]
        [TestCase("// Piromante", "None")]
        [TestCase("/* Piromante */", "None")]
        public void Classify_OnlyExactCodeNamesReceiveElement(string source, string expected)
        {
            Type type = typeof(CodeBlockDocument).Assembly.GetType("PrograMago.Application.ElementalCodeNames");
            Assert.That(type, Is.Not.Null, "Identificar os nomes sem animar comentários ou partes de identificadores.");
            var result = (Array)type.GetMethod("Classify").Invoke(null, new object[] { source });
            Assert.That(result.Length, Is.EqualTo(source.Length));
            int offset = source.IndexOf('P');
            if (offset < 0) offset = 0;
            Assert.That(result.GetValue(offset).ToString(), Is.EqualTo(expected));
        }

        [Test]
        public void Classify_DeclarationConstructorAndInstantiationAreCovered()
        {
            const string source = "public class Piromante extends Mago { public Piromante() {} } Piromante mago = new Piromante();";
            Type type = typeof(CodeBlockDocument).Assembly.GetType("PrograMago.Application.ElementalCodeNames");
            Assert.That(type, Is.Not.Null);
            var result = (Array)type.GetMethod("Classify").Invoke(null, new object[] { source });
            for (int offset = source.IndexOf("Piromante", StringComparison.Ordinal); offset >= 0;
                offset = source.IndexOf("Piromante", offset + 9, StringComparison.Ordinal))
                for (int i = offset; i < offset + 9; i++)
                    Assert.That(result.GetValue(i).ToString(), Is.EqualTo("Fire"));
            Assert.That(result.GetValue(0).ToString(), Is.EqualTo("None"));
        }
    }
}
