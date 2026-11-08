using System;

namespace PrograMago.Application
{
    public sealed class IntroductionDialogue
    {
        private static readonly string[] Titles = {
            "Boas-vindas", "Blocos de código", "Arena", "Grimório", "Dicas", "Mapa", "Agora é com você!"
        };
        private static readonly string[] Bodies = {
            "No PrograMago, você criará códigos com base na linguagem Java e verá alguns conceitos de Programação Orientada a Objetos (POO). Seu código cria e prepara o mago para superar os desafios!",
            "Aqui você escreve seu código. Os blocos organizam o Mago, os Inimigos e a Estratégia. Leia a tarefa de cada fase para saber o que preparar!",
            "Aqui você acompanha o resultado do que programou e as batalhas do seu mago. As primeiras fases ajudam você a prepará-lo para esses desafios!",
            "Este é o grimório! Ele reúne as explicações, tarefas e exemplos de cada fase. Consulte sempre que precisar entender um conceito.",
            "Travou? Revele as dicas aos poucos por este botão. Elas orientam seu próximo passo; a última traz um exemplo parcial para ajudar você a continuar.",
            "No mapa você acompanha sua jornada e acessa as fases liberadas. Cada desafio apresenta novos conceitos. Use este botão ou a tecla M para visitá-lo!",
            "Agora é com você! Leia a tarefa, experimente seu código e consulte o grimório sempre que precisar. Estarei na ajuda se quiser rever estas orientações. Boa jornada!"
        };
        private float revealed;
        public int StepIndex { get; private set; }
        public string Title => Titles[StepIndex];
        public string Text => Bodies[StepIndex];
        public int VisibleCharacters => Math.Min(Text.Length, (int)revealed);
        public bool IsFinished { get; private set; }
        public bool IsTyping => VisibleCharacters < Text.Length && !IsFinished;
        public void Tick(float seconds)
        {
            if (!IsFinished) revealed = Math.Min(Text.Length, revealed + Math.Max(0, seconds) * 40);
        }
        public void Click()
        {
            if (IsFinished) return;
            if (IsTyping) { revealed = Text.Length; return; }
            if (StepIndex == Titles.Length - 1) { IsFinished = true; return; }
            StepIndex++; revealed = 0;
        }
        public void Previous()
        {
            if (IsFinished || StepIndex == 0) return;
            StepIndex--; revealed = 0;
        }
        public void Skip() => IsFinished = true;
    }
}
