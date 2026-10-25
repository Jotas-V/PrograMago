using System;
using PrograMago.Application;
using PrograMago.Domain;

namespace PrograMago.Presentation
{
    public sealed class GameplayPresenter
    {
        public event Action CodeValidated;
        private readonly SubmitCodeUseCase submitCode;
        private readonly ICodeEditorView editor;
        private readonly IFeedbackView feedback;
        private readonly IArenaView arena;
        private readonly LearningFlowPresenter learningFlow;

        public GameplayPresenter(
            SubmitCodeUseCase submitCode,
            ICodeEditorView editor,
            IFeedbackView feedback,
            IArenaView arena)
        {
            this.submitCode = submitCode ?? throw new ArgumentNullException(nameof(submitCode));
            this.editor = editor ?? throw new ArgumentNullException(nameof(editor));
            this.feedback = feedback ?? throw new ArgumentNullException(nameof(feedback));
            this.arena = arena ?? throw new ArgumentNullException(nameof(arena));
        }

        public GameplayPresenter(
            SubmitCodeUseCase submitCode,
            ICodeEditorView editor,
            IFeedbackView feedback,
            IArenaView arena,
            LearningFlowPresenter learningFlow)
            : this(submitCode, editor, feedback, arena)
        {
            this.learningFlow = learningFlow ?? throw new ArgumentNullException(nameof(learningFlow));
        }

        public void Battle()
        {
            SubmitCodeResult result = submitCode.Execute(editor.SourceCode, CurrentCriterion);

            if (result.IsSuccess)
            {
                if (string.IsNullOrWhiteSpace(result.Program.InstanceName))
                {
                    arena.CommitSilhouette();
                }
                else
                {
                    arena.ShowMago(MagoState.FromValidatedProgram(result.Program));
                }

                if (result.Enemies != null && result.Enemies.Count > 0)
                {
                    arena.ShowEnemies(result.Enemies);
                }

                feedback.Clear();
                CodeValidated?.Invoke();
                learningFlow?.HandleSubmission(result);
                return;
            }

            feedback.ShowError(result.Diagnostic);
            learningFlow?.HandleSubmission(result);
        }

        public void Preview()
        {
            feedback.Clear();
            arena.SetClassDeclared(submitCode.CanPreview(editor.SourceCode, CurrentCriterion));
        }

        private ValidationCriterion CurrentCriterion => learningFlow == null
            ? ValidationCriterion.DeclareMagoClass
            : learningFlow.Progress.CurrentBattle.Criterion;
    }
}
