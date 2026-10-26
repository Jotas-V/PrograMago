using PrograMago.Domain;
using TMPro;
using UnityEngine;

namespace PrograMago.UnityIntegration
{
    public sealed partial class GameplayBootstrapper
    {
        [SerializeField] private ActorHealthBar[] actorHealthBars = new ActorHealthBar[CombatEngine.CellCount];

        private void BindActorHealthBar(int index, bool reset)
        {
            var bar = actorHealthBars[index];
            if (bar == null) return;
            GameObject actor = index == 0 ? CurrentMago != null ? wizardInstance : null
                : index <= enemyMarkers.Count ? enemyMarkers[index - 1] : null;
            if (actor == null || !actor.activeInHierarchy || (index > 0 && index > CurrentEnemies.Count)) {
                bar.Hide(); return;
            }
            int maximum = index == 0 ? CurrentMago.Vida : CurrentEnemies[index - 1].Vida;
            int current = index == 0 ? combat != null ? combat.WizardLife
                : IsFinalEncounter && attemptLife >= 0 ? attemptLife : maximum
                : combat != null && index <= combat.Enemies.Count ? combat.Enemies[index - 1].Life : maximum;
            if (reset || bar.Target != actor || bar.MaximumLife != maximum) bar.Bind(actor, current, maximum);
        }

        private void UpdateActorHealthBars()
        {
            for (int i = 0; i < actorHealthBars.Length; i++) {
                BindActorHealthBar(i, false);
                var bar = actorHealthBars[i];
                if (bar == null || bar.Target == null) continue;
                bar.Tick(Time.unscaledDeltaTime, combat != null && combat.IsPaused);
                bar.Follow(arenaCamera, arenaFrame);
            }
        }

        private void ResetActorHealthBars()
        {
            for (int i = 0; i < actorHealthBars.Length; i++) BindActorHealthBar(i, true);
        }

        private void PresentHealthDamage(CombatEvent step)
        {
            int index = step.Target == "Mago" ? 0 : -1;
            if (index < 0)
                for (int i = 0; i < CurrentEnemies.Count; i++)
                    if (CurrentEnemies[i].VariableName == step.Target) { index = i + 1; break; }
            if (index < 0 || index >= actorHealthBars.Length) return;
            BindActorHealthBar(index, false);
            var bar = actorHealthBars[index];
            if (bar != null && bar.Target != null) bar.SetHealth(bar.CurrentLife - step.Amount, bar.MaximumLife, true);
        }

#if UNITY_EDITOR
        public void PrepareHealthBars()
        {
            if (UnityEngine.Application.isPlaying) return;
            if (actorHealthBars == null || actorHealthBars.Length != CombatEngine.CellCount)
                actorHealthBars = new ActorHealthBar[CombatEngine.CellCount];
            var font = Resources.Load<TMP_FontAsset>("Fonts/PixelCode SDF");
            for (int i = 0; i < actorHealthBars.Length; i++) {
                if (actorHealthBars[i] == null) {
                    var existing = arenaFrame.Find("ActorHealthBar" + i);
                    if (existing != null) actorHealthBars[i] = existing.GetComponent<ActorHealthBar>();
                    else {
                        var item = new GameObject("ActorHealthBar" + i, typeof(RectTransform), typeof(ActorHealthBar));
                        item.transform.SetParent(arenaFrame, false);
                        actorHealthBars[i] = item.GetComponent<ActorHealthBar>();
                    }
                }
                actorHealthBars[i].Prepare(font, i == 0);
                actorHealthBars[i].gameObject.SetActive(false);
            }
            UnityEditor.EditorUtility.SetDirty(this);
        }
#endif
    }
}
