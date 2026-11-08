using System.Collections;
using System.Collections.Generic;
using PrograMago.Domain;
using UnityEngine;

namespace PrograMago.UnityIntegration
{
    public sealed partial class GameplayBootstrapper
    {
        private readonly List<CombatProjectileView> projectiles = new List<CombatProjectileView>();
        private readonly Dictionary<CombatElement, GameObject> projectilePrefabs = new Dictionary<CombatElement, GameObject>();
        private readonly Queue<CombatEvent> trace = new Queue<CombatEvent>();
        private const float WizardCastDuration = 0.5f;
        private const float WizardCastReleaseProgress = 2f / 3f;
        private readonly Queue<CombatEvent> pendingWizardCasts = new Queue<CombatEvent>();
        private readonly Dictionary<string, int> pendingEnemyImpacts = new Dictionary<string, int>();
        private int presentationGeneration;
        private sealed class HitReaction
        {
            public GameObject Actor;
            public float Elapsed, Direction, Distance;
            public Vector3 Position, Scale;
            public bool Applied;

            public void Restore()
            {
                if (Applied && Actor != null) {
                    Actor.transform.position = Position;
                    Actor.transform.localScale = Scale;
                }
                Applied = false;
            }
        }
        private readonly Dictionary<GameObject, HitReaction> hitReactions = new Dictionary<GameObject, HitReaction>();
        private readonly List<GameObject> finishedHitReactions = new List<GameObject>();
        private const float HitReactionDuration = .18f;

        private void PlayCombatImpact(GameObject actor, float direction)
        {
            if (actor == null || !actor.activeInHierarchy) return;
            var sprite = actor.GetComponentInChildren<SpriteRenderer>();
            if (sprite == null) return;
            if (hitReactions.TryGetValue(actor, out var previous)) previous.Restore();
            float cellWidth = arenaWorldRect.width / CombatEngine.CellCount;
            hitReactions[actor] = new HitReaction {
                Actor = actor, Direction = direction < 0 ? -1 : 1,
                Distance = Mathf.Min(sprite.bounds.size.y * .08f, cellWidth * .12f)
            };
        }

        private void RestoreCombatImpacts()
        {
            foreach (var reaction in hitReactions.Values) reaction.Restore();
        }

        private void UpdateCombatImpacts()
        {
            finishedHitReactions.Clear();
            foreach (var pair in hitReactions) {
                var reaction = pair.Value;
                if (reaction.Actor == null || !reaction.Actor.activeInHierarchy || reaction.Elapsed >= HitReactionDuration) {
                    finishedHitReactions.Add(pair.Key); continue;
                }
                var actor = reaction.Actor.transform;
                reaction.Position = actor.position; reaction.Scale = actor.localScale;
                float strength = Mathf.Pow(1f - reaction.Elapsed / HitReactionDuration, 2);
                var feet = actor.Find("CombatFootAnchor");
                var sprite = actor.GetComponentInChildren<SpriteRenderer>();
                float ground = feet != null ? feet.position.y : sprite.bounds.min.y;
                actor.localScale = Vector3.Scale(reaction.Scale, new Vector3(1f + .06f * strength, 1f - .09f * strength, 1));
                float compressedGround = feet != null ? feet.position.y : sprite.bounds.min.y;
                actor.position += new Vector3(reaction.Direction * reaction.Distance * strength, ground - compressedGround, 0);
                reaction.Applied = true;
                if (combat == null || !combat.IsPaused) reaction.Elapsed += Time.unscaledDeltaTime;
            }
            foreach (var actor in finishedHitReactions) hitReactions.Remove(actor);
        }

        private void ClearCombatImpacts()
        {
            RestoreCombatImpacts();
            hitReactions.Clear();
        }

        private void OnDisable() => ClearCombatImpacts();
        private Coroutine wizardCastRoutine;
        private bool wizardCastActive;
        private string wizardPresentedCastForm;
        private AnimatorUpdateMode wizardCastPreviousUpdateMode;
        private float WizardAnimationPlaybackSpeed => wizardCastActive
            ? combat != null && combat.IsPaused ? 0f : 1f
            : CharacterAnimationSpeed;
        private float nextTraceTime;
        private bool HasCombatVisuals => wizardCastRoutine != null || pendingWizardCasts.Count > 0 ||
            projectiles.Exists(item => item != null) || hitReactions.Count > 0 ||
            movingActors.Count > 0 || IsAttackPlaying(wizardInstance) || enemyMarkers.Exists(IsAttackPlaying);

        private static bool IsAttackPlaying(GameObject actor)
        {
            if (actor == null || !actor.activeInHierarchy) return false;
            Animator animator = actor.GetComponent<Animator>();
            if (animator == null || !animator.isActiveAndEnabled || animator.runtimeAnimatorController == null)
                return false;
            return animator.GetCurrentAnimatorStateInfo(0).IsName("Attack") ||
                (animator.IsInTransition(0) && animator.GetNextAnimatorStateInfo(0).IsName("Attack"));
        }

        private void PresentCombatStep(CombatEvent step)
        {
            if (step.BlockIndex >= 0) trace.Enqueue(step);
            if (step.Kind != CombatEventKind.Hit && step.Kind != CombatEventKind.Ineffective) return;
            if (step.Actor == "Mago")
            {
                if (step.Target != null)
                {
                    pendingEnemyImpacts.TryGetValue(step.Target, out int pending);
                    pendingEnemyImpacts[step.Target] = pending + 1;
                }
                pendingWizardCasts.Enqueue(step);
                if (wizardCastRoutine == null) wizardCastRoutine = StartCoroutine(PresentWizardCasts());
                return;
            }
            LaunchCombatProjectile(step);
        }

        private IEnumerator PresentWizardCasts()
        {
            // Let StartCoroutine return its handle before a fallback can complete the queue.
            yield return null;
            while (pendingWizardCasts.Count > 0)
            {
                CombatEvent step = pendingWizardCasts.Dequeue();
                Animator animator = wizardInstance == null ? null : wizardInstance.GetComponent<Animator>();
                if (animator == null || !animator.isActiveAndEnabled || animator.runtimeAnimatorController == null)
                {
                    LaunchCombatProjectile(step);
                    continue;
                }
                wizardCastPreviousUpdateMode = animator.updateMode;
                wizardPresentedCastForm = step.Element switch
                {
                    CombatElement.Fire => "piromante",
                    CombatElement.Water => "hidromante",
                    CombatElement.Electric => "eletromante",
                    _ => "neutro"
                };
                wizardCastActive = true;
                ApplyWizardAppearance(wizardPresentedCastForm);
                animator.updateMode = AnimatorUpdateMode.UnscaledTime;
                PlayWizardAttack();
                bool released = false;
                float elapsed = 0f;
                while (elapsed < WizardCastDuration)
                {
                    yield return null;
                    if (combat != null && combat.IsPaused) continue;
                    elapsed += Time.unscaledDeltaTime;
                    if (!released && animator != null &&
                        animator.GetCurrentAnimatorStateInfo(0).IsName("Attack") &&
                        animator.GetCurrentAnimatorStateInfo(0).normalizedTime >= WizardCastReleaseProgress)
                    {
                        LaunchCombatProjectile(step);
                        released = true;
                    }
                }
                if (!released) LaunchCombatProjectile(step);
                FinishWizardCast();
            }
            wizardCastRoutine = null;
        }

        private void FinishWizardCast()
        {
            if (!wizardCastActive) return;
            wizardCastActive = false;
            wizardPresentedCastForm = null;
            Animator animator = wizardInstance == null ? null : wizardInstance.GetComponent<Animator>();
            if (animator == null || !animator.isActiveAndEnabled) return;
            animator.updateMode = wizardCastPreviousUpdateMode;
            animator.speed = CharacterAnimationSpeed;
            ApplyWizardAppearance(combat == null ? "neutro" : combat.WizardForm);
            animator.Play("Idle", 0, 0f);
            animator.Update(0f);
        }

        private void LaunchCombatProjectile(CombatEvent step)
        {
            if (!projectilePrefabs.TryGetValue(step.Element, out GameObject prefab))
            {
                prefab = Resources.Load<GameObject>("Combat/" + step.Element + "Projectile");
                projectilePrefabs[step.Element] = prefab;
            }
            if (prefab == null) { FinishEnemyImpact(step); Debug.LogError("Prefab de magia ausente: " + step.Element); return; }
            Transform source = FindCombatActor(step.Actor);
            Transform target = FindCombatActor(step.Target);
            if (source == null || target == null) { FinishEnemyImpact(step); return; }
            var projectile = Instantiate(prefab).GetComponent<CombatProjectileView>();
            GameAudio.PlaySpell(step.Element);
            int generation = presentationGeneration;
            projectile.Launch(CombatActorVisualCenter(source), CombatActorVisualCenter(target),
                () => combat != null && combat.IsPaused, () =>
                {
                    if (generation == presentationGeneration) FinishEnemyImpact(step);
                }, () =>
                {
                    if (generation != presentationGeneration || step.Kind != CombatEventKind.Hit) return;
                    PresentHealthDamage(step);
                    if (target != null) {
                        FlashCombatTarget(target.gameObject, step.Element);
                        PlayCombatImpact(target.gameObject, target.position.x - (source != null ? source.position.x : target.position.x));
                    }
                    GameAudio.Play(GameSound.Damage);
                });
            projectiles.Add(projectile);
        }

        private void FinishEnemyImpact(CombatEvent step)
        {
            if (step.Actor != "Mago" || step.Target == null) return;
            if (pendingEnemyImpacts.TryGetValue(step.Target, out int pending))
            {
                if (pending <= 1) pendingEnemyImpacts.Remove(step.Target);
                else pendingEnemyImpacts[step.Target] = pending - 1;
            }
        }
        private static Vector3 CombatActorVisualCenter(Transform actor)
        {
            SpriteRenderer sprite = actor.GetComponentInChildren<SpriteRenderer>();
            return sprite != null ? sprite.bounds.center : actor.position;
        }

        private Transform FindCombatActor(string actor)
        {
            if (actor == "Mago") return wizardInstance == null ? null : wizardInstance.transform;
            for (int i = 0; i < CurrentEnemies.Count && i < enemyMarkers.Count; i++)
                if (CurrentEnemies[i].VariableName == actor) return enemyMarkers[i].transform;
            return null;
        }

        private void UpdateCombatPresentation()
        {
            if (wizardCastActive && wizardInstance != null)
            {
                Animator animator = wizardInstance.GetComponent<Animator>();
                if (animator != null) animator.speed = WizardAnimationPlaybackSpeed;
            }
            projectiles.RemoveAll(item => item == null);
            if (combat != null && !combat.IsPaused && trace.Count > 0 && Time.unscaledTime >= nextTraceTime)
            {
                CombatEvent step = trace.Dequeue();
                RefreshCombatActionButtons();
                var activeButton = TimelineButtonAt(step.BlockIndex);
                if (activeButton != null)
                    activeButton.targetGraphic.color =
                        step.Kind == CombatEventKind.NoTarget || step.Kind == CombatEventKind.MissingSpell
                        ? new Color32(170, 59, 68, 255) : new Color32(57, 132, 105, 255);
                nextTraceTime = Time.unscaledTime + 0.15f;
            }
            CompleteCombatWhenVisualsFinish();
        }

        private void CompleteCombatWhenVisualsFinish()
        {
            if (combat == null || combat.Outcome != CombatOutcome.Victory || HasCombatVisuals) return;
            PositionCombatActors();
            HideCombatControls();
            if (!ReportBattleVictory()) SetInteractionEnabled(true);
            combat = null;
            trace.Clear();
        }

        private void ClearCombatPresentation()
        {
            ClearCombatImpacts();
            ResetActorHealthBars();
            presentationGeneration++;
            if (wizardCastRoutine != null) StopCoroutine(wizardCastRoutine);
            wizardCastRoutine = null;
            pendingWizardCasts.Clear();
            FinishWizardCast();
            StopWizardMove();
            StopEnemyMoves();
            foreach (var projectile in projectiles) if (projectile != null) Destroy(projectile.gameObject);
            projectiles.Clear();
            pendingEnemyImpacts.Clear();
            trace.Clear();
            nextTraceTime = 0;
        }
    }
}
