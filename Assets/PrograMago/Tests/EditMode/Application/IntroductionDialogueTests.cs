using System;
using NUnit.Framework;
using PrograMago.Application;

namespace PrograMago.Tests.Application
{
    public sealed class IntroductionDialogueTests
    {
        private object Model()
        {
            Type type = typeof(CodeBlockDocument).Assembly.GetType("PrograMago.Application.IntroductionDialogue");
            Assert.That(type, Is.Not.Null);
            return Activator.CreateInstance(type);
        }
        private T Read<T>(object model, string name) => (T)model.GetType().GetProperty(name).GetValue(model);
        private void Call(object model, string method, params object[] args) => model.GetType().GetMethod(method).Invoke(model, args);

        [Test] public void Opening_UsesApprovedTextAndFirstClickRevealsInsteadOfAdvancing()
        {
            object model = Model();
            Assert.That(Read<string>(model, "Text"), Is.EqualTo("No PrograMago, você criará códigos com base na linguagem Java e verá alguns conceitos de Programação Orientada a Objetos (POO). Seu código cria e prepara o mago para superar os desafios!"));
            Assert.That(Read<int>(model, "VisibleCharacters"), Is.EqualTo(0));
            Call(model, "Tick", .1f);
            Assert.That(Read<int>(model, "VisibleCharacters"), Is.InRange(1, 10));
            Call(model, "Click");
            Assert.That(Read<int>(model, "StepIndex"), Is.EqualTo(0));
            Assert.That(Read<int>(model, "VisibleCharacters"), Is.EqualTo(Read<string>(model, "Text").Length));
            Call(model, "Click");
            Assert.That(Read<int>(model, "StepIndex"), Is.EqualTo(1));
            Assert.That(Read<int>(model, "VisibleCharacters"), Is.EqualTo(0));
        }

        [Test] public void Tour_ContainsMainAreasAndFarewellBeforeFinishing()
        {
            object model = Model();
            foreach(string title in new[] { "Boas-vindas", "Blocos de código", "Arena", "Grimório", "Dicas", "Mapa", "Agora é com você!" })
            {
                Assert.That(Read<string>(model, "Title"), Is.EqualTo(title));
                Assert.That(Read<bool>(model, "IsFinished"), Is.False);
                Call(model, "Tick", 100f);
                Assert.That(Read<int>(model, "VisibleCharacters"), Is.EqualTo(Read<string>(model, "Text").Length));
                Call(model, "Click");
            }
            Assert.That(Read<bool>(model, "IsFinished"), Is.True);
            Call(model, "Click");
            Assert.That(Read<bool>(model, "IsFinished"), Is.True);
        }

        [Test] public void PreviousAndSkip_AreSafeAtBoundariesAndWhileTyping()
        {
            object model = Model(); Call(model, "Previous");
            Assert.That(Read<int>(model, "StepIndex"), Is.EqualTo(0));
            Call(model, "Tick", 100f); Call(model, "Click"); Call(model, "Previous");
            Assert.That(Read<int>(model, "StepIndex"), Is.EqualTo(0));
            Assert.That(Read<int>(model, "VisibleCharacters"), Is.EqualTo(0));
            Call(model, "Skip");
            Assert.That(Read<bool>(model, "IsFinished"), Is.True);
        }
    }
}
