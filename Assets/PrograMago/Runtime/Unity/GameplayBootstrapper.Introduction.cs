using UnityEngine;
using TMPro;

namespace PrograMago.UnityIntegration
{
    public sealed partial class GameplayBootstrapper
    {
        private GameIntroduction introduction;
        private bool introductionPending;
        private bool introductionPausedCombat;
        private bool introductionInputEnabled, introductionBattleEnabled;
        public bool IsIntroductionActive => introduction != null && introduction.IsActive;

        private void InitializeIntroduction(bool pending)
        {
            introductionPending = pending && learningFlowPresenter.Progress.CurrentBattleIndex == 0;
            var root = new GameObject("GameIntroduction", typeof(RectTransform), typeof(Canvas),
                typeof(UnityEngine.UI.CanvasScaler), typeof(UnityEngine.UI.GraphicRaycaster), typeof(CanvasGroup), typeof(GameIntroduction));
            introduction = root.GetComponent<GameIntroduction>();
            introduction.Initialize(this, objectiveText.font, wizardPrefab.GetComponent<SpriteRenderer>()?.sprite);
            var help = CreateButton("IntroductionHelpButton", titleText.transform.parent, "?",
                new Vector2(.88f, .94f), new Vector2(.98f, .995f));
            help.GetComponentInChildren<TMP_Text>().fontSizeMax = 23;
            help.onClick.AddListener(() => introduction.Begin());
            if (introductionPending) introduction.Begin();
        }

        internal bool BeginIntroduction()
        {
            if (IsMapActive || mapTransition || IsGrimoireActive || grimoireTransition) return false;
            introductionInputEnabled = codeInput.interactable;
            introductionBattleEnabled = battleButton.interactable;
            codeInput.DeactivateInputField();
            codeInput.interactable = battleButton.interactable = false;
            introductionPausedCombat = combat != null && combat.Outcome == PrograMago.Domain.CombatOutcome.InProgress && !combat.IsPaused;
            if (introductionPausedCombat) combat.Pause();
            return true;
        }

        internal void EndIntroduction()
        {
            introductionPending = false;
            codeInput.interactable = introductionInputEnabled;
            battleButton.interactable = introductionBattleEnabled;
            if (introductionPausedCombat && combat != null && combat.Outcome == PrograMago.Domain.CombatOutcome.InProgress)
                combat.Resume();
            introductionPausedCombat = false;
            SaveProgress();
        }

        internal RectTransform IntroductionTarget(int step)
        {
            switch(step)
            {
                case 1: return codeInput.transform.parent as RectTransform;
                case 2: return arenaFrame;
                case 3: return Grimoire == null ? null : Grimoire.IntroductionBook;
                case 4: return Grimoire == null ? null : Grimoire.IntroductionHints;
                case 5: return arenaFrame.Find("OpenLevelMapButton") as RectTransform;
                default: return null;
            }
        }

        internal bool IntroductionBookReady => IsGrimoireActive && !grimoireTransition && Grimoire != null;
        internal void CloseIntroductionBook()
        {
            if (Grimoire != null) Grimoire.RequestClose();
        }
    }
}
