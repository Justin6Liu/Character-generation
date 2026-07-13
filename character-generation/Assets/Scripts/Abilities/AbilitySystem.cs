using System;
using System.Collections.Generic;
using UnityEngine;

namespace CharacterGeneration.Core
{
    public interface IHealthPool
    {
        int CurrentHealth { get; }
        int MaxHealth { get; }
        void TakeDamage(int amount);
        void Heal(int amount);
        bool IsDead();
    }

    public enum TeamAlignment
    {
        Neutral = 0,
        TeamA = 1,
        TeamB = 2,
    }

    public enum AbilityTargetingType
    {
        Self = 0,
        SingleAlly = 1,
        SingleEnemy = 2,
        Point = 3,
    }

    public enum AreaTargetFilter
    {
        Any = 0,
        Allies = 1,
        Enemies = 2,
    }

    public enum StatusStackingPolicy
    {
        Replace = 0,
        RefreshDuration = 1,
        Independent = 2,
    }

    [Serializable]
    public sealed class AbilityTargetingRule
    {
        [SerializeField] private AbilityTargetingType targetingType = AbilityTargetingType.SingleEnemy;
        [SerializeField] private bool requiresEntityTarget = true;
        [SerializeField] private bool requiresPointTarget;

        public AbilityTargetingType TargetingType => targetingType;
        public bool RequiresEntityTarget => requiresEntityTarget;
        public bool RequiresPointTarget => requiresPointTarget;

        public static AbilityTargetingRule Self()
        {
            return new AbilityTargetingRule(AbilityTargetingType.Self, true, false);
        }

        public static AbilityTargetingRule SingleAlly()
        {
            return new AbilityTargetingRule(AbilityTargetingType.SingleAlly, true, false);
        }

        public static AbilityTargetingRule SingleEnemy()
        {
            return new AbilityTargetingRule(AbilityTargetingType.SingleEnemy, true, false);
        }

        public static AbilityTargetingRule Point()
        {
            return new AbilityTargetingRule(AbilityTargetingType.Point, false, true);
        }

        public AbilityTargetingRule(AbilityTargetingType targetingType, bool requiresEntityTarget, bool requiresPointTarget)
        {
            this.targetingType = targetingType;
            this.requiresEntityTarget = requiresEntityTarget;
            this.requiresPointTarget = requiresPointTarget;
        }

        public List<string> Validate()
        {
            var errors = new List<string>();

            switch (targetingType)
            {
                case AbilityTargetingType.Self:
                case AbilityTargetingType.SingleAlly:
                case AbilityTargetingType.SingleEnemy:
                    if (!requiresEntityTarget)
                    {
                        errors.Add("Entity targeting rules must require an entity target.");
                    }

                    if (requiresPointTarget)
                    {
                        errors.Add("Entity targeting rules cannot require a point target.");
                    }

                    break;
                case AbilityTargetingType.Point:
                    if (requiresEntityTarget)
                    {
                        errors.Add("Point targeting cannot require an entity target.");
                    }

                    if (!requiresPointTarget)
                    {
                        errors.Add("Point targeting must require a point target.");
                    }

                    break;
                default:
                    errors.Add("Unsupported targeting type.");
                    break;
            }

            return errors;
        }
    }

    [Serializable]
    public sealed class AbilityDefinition
    {
        [SerializeField] private string id;
        [SerializeField] private string displayName;
        [SerializeField] private float cooldownSeconds;
        [SerializeField] private AbilityTargetingRule targetingRule;
        [SerializeReference] private List<AbilityEffectDefinition> effects = new List<AbilityEffectDefinition>();

        public string Id => id;
        public string DisplayName => displayName;
        public float CooldownSeconds => cooldownSeconds;
        public AbilityTargetingRule TargetingRule => targetingRule;
        public IReadOnlyList<AbilityEffectDefinition> Effects => effects;

        public AbilityDefinition(string id, string displayName, float cooldownSeconds, AbilityTargetingRule targetingRule, IEnumerable<AbilityEffectDefinition> effects)
        {
            this.id = id;
            this.displayName = displayName;
            this.cooldownSeconds = cooldownSeconds;
            this.targetingRule = targetingRule;
            this.effects = effects != null ? new List<AbilityEffectDefinition>(effects) : new List<AbilityEffectDefinition>();
        }

        public List<string> Validate()
        {
            var errors = new List<string>();

            if (string.IsNullOrWhiteSpace(id))
            {
                errors.Add("Ability is missing an id.");
            }

            if (string.IsNullOrWhiteSpace(displayName))
            {
                errors.Add("Ability is missing a display name.");
            }

            if (cooldownSeconds < 0f)
            {
                errors.Add($"Ability '{id}' has a negative cooldown.");
            }

            if (targetingRule == null)
            {
                errors.Add($"Ability '{id}' is missing a targeting rule.");
            }
            else
            {
                errors.AddRange(targetingRule.Validate());
            }

            if (effects == null || effects.Count == 0)
            {
                errors.Add($"Ability '{id}' must define at least one effect.");
            }
            else
            {
                var visited = new HashSet<AbilityEffectDefinition>();
                for (var index = 0; index < effects.Count; index++)
                {
                    errors.AddRange(effects[index].Validate($"Ability '{id}' effect {index}", visited));
                    if (targetingRule != null && !effects[index].SupportsAbilityTargeting(targetingRule.TargetingType))
                    {
                        errors.Add($"Ability '{id}' effect {index} is not supported by {targetingRule.TargetingType} targeting.");
                    }
                }
            }

            return errors;
        }
    }

    [Serializable]
    public sealed class StatusEffectDefinition
    {
        [SerializeField] private string id;
        [SerializeField] private string displayName;
        [SerializeField] private float durationSeconds;
        [SerializeField] private StatusStackingPolicy stackingPolicy;
        [SerializeField] private float tickIntervalSeconds;
        [SerializeReference] private List<AbilityEffectDefinition> periodicEffects = new List<AbilityEffectDefinition>();

        public string Id => id;
        public string DisplayName => displayName;
        public float DurationSeconds => durationSeconds;
        public StatusStackingPolicy StackingPolicy => stackingPolicy;
        public float TickIntervalSeconds => tickIntervalSeconds;
        public IReadOnlyList<AbilityEffectDefinition> PeriodicEffects => periodicEffects;

        public StatusEffectDefinition(
            string id,
            string displayName,
            float durationSeconds,
            StatusStackingPolicy stackingPolicy,
            float tickIntervalSeconds,
            IEnumerable<AbilityEffectDefinition> periodicEffects)
        {
            this.id = id;
            this.displayName = displayName;
            this.durationSeconds = durationSeconds;
            this.stackingPolicy = stackingPolicy;
            this.tickIntervalSeconds = tickIntervalSeconds;
            this.periodicEffects = periodicEffects != null ? new List<AbilityEffectDefinition>(periodicEffects) : new List<AbilityEffectDefinition>();
        }

        public List<string> Validate(string context, HashSet<AbilityEffectDefinition> visited)
        {
            var errors = new List<string>();

            if (string.IsNullOrWhiteSpace(id))
            {
                errors.Add($"{context} is missing a status id.");
            }

            if (durationSeconds <= 0f)
            {
                errors.Add($"{context} has an invalid duration.");
            }

            if (periodicEffects.Count > 0 && tickIntervalSeconds <= 0f)
            {
                errors.Add($"{context} has periodic effects but no valid tick interval.");
            }

            if (tickIntervalSeconds < 0f)
            {
                errors.Add($"{context} has a negative tick interval.");
            }

            for (var index = 0; index < periodicEffects.Count; index++)
            {
                errors.AddRange(periodicEffects[index].Validate($"{context} periodic effect {index}", visited));
            }

            return errors;
        }
    }

    [Serializable]
    public abstract class AbilityEffectDefinition
    {
        internal List<string> Validate(string context, HashSet<AbilityEffectDefinition> visited)
        {
            var errors = new List<string>();
            if (!visited.Add(this))
            {
                errors.Add($"{context} contains a recursive or reused effect reference.");
                return errors;
            }

            errors.AddRange(ValidateSelf(context, visited));
            visited.Remove(this);
            return errors;
        }

        internal abstract List<string> ValidateSelf(string context, HashSet<AbilityEffectDefinition> visited);
        internal abstract void Execute(AbilityExecutionContext context);
        internal abstract bool SupportsAbilityTargeting(AbilityTargetingType targetingType);
    }

    [Serializable]
    public sealed class DamageEffectDefinition : AbilityEffectDefinition
    {
        [SerializeField] private int amount;

        public DamageEffectDefinition(int amount)
        {
            this.amount = amount;
        }

        internal override List<string> ValidateSelf(string context, HashSet<AbilityEffectDefinition> visited)
        {
            return amount > 0 ? new List<string>() : new List<string> { $"{context} has invalid damage." };
        }

        internal override void Execute(AbilityExecutionContext context)
        {
            context.ApplyToResolvedTargets(target => target.TakeDamage(amount));
        }

        internal override bool SupportsAbilityTargeting(AbilityTargetingType targetingType)
        {
            return targetingType != AbilityTargetingType.Point;
        }
    }

    [Serializable]
    public sealed class HealEffectDefinition : AbilityEffectDefinition
    {
        [SerializeField] private int amount;

        public HealEffectDefinition(int amount)
        {
            this.amount = amount;
        }

        internal override List<string> ValidateSelf(string context, HashSet<AbilityEffectDefinition> visited)
        {
            return amount > 0 ? new List<string>() : new List<string> { $"{context} has invalid healing." };
        }

        internal override void Execute(AbilityExecutionContext context)
        {
            context.ApplyToResolvedTargets(target => target.Heal(amount));
        }

        internal override bool SupportsAbilityTargeting(AbilityTargetingType targetingType)
        {
            return targetingType != AbilityTargetingType.Point;
        }
    }

    [Serializable]
    public sealed class ApplyStatusEffectDefinition : AbilityEffectDefinition
    {
        [SerializeField] private StatusEffectDefinition statusDefinition;

        public ApplyStatusEffectDefinition(StatusEffectDefinition statusDefinition)
        {
            this.statusDefinition = statusDefinition;
        }

        internal override List<string> ValidateSelf(string context, HashSet<AbilityEffectDefinition> visited)
        {
            if (statusDefinition == null)
            {
                return new List<string> { $"{context} is missing a status definition." };
            }

            return statusDefinition.Validate(context, visited);
        }

        internal override void Execute(AbilityExecutionContext context)
        {
            context.ApplyToResolvedTargets(target => target.ApplyStatus(statusDefinition, context.Source));
        }

        internal override bool SupportsAbilityTargeting(AbilityTargetingType targetingType)
        {
            return targetingType != AbilityTargetingType.Point;
        }
    }

    [Serializable]
    public sealed class RemoveStatusEffectDefinition : AbilityEffectDefinition
    {
        [SerializeField] private string statusId;

        public RemoveStatusEffectDefinition(string statusId)
        {
            this.statusId = statusId;
        }

        internal override List<string> ValidateSelf(string context, HashSet<AbilityEffectDefinition> visited)
        {
            return string.IsNullOrWhiteSpace(statusId) ? new List<string> { $"{context} is missing a status id." } : new List<string>();
        }

        internal override void Execute(AbilityExecutionContext context)
        {
            context.ApplyToResolvedTargets(target => target.RemoveStatus(statusId));
        }

        internal override bool SupportsAbilityTargeting(AbilityTargetingType targetingType)
        {
            return targetingType != AbilityTargetingType.Point;
        }
    }

    [Serializable]
    public sealed class DelayedEffectDefinition : AbilityEffectDefinition
    {
        [SerializeField] private float delaySeconds;
        [SerializeReference] private List<AbilityEffectDefinition> delayedEffects = new List<AbilityEffectDefinition>();

        public DelayedEffectDefinition(float delaySeconds, IEnumerable<AbilityEffectDefinition> delayedEffects)
        {
            this.delaySeconds = delaySeconds;
            this.delayedEffects = delayedEffects != null ? new List<AbilityEffectDefinition>(delayedEffects) : new List<AbilityEffectDefinition>();
        }

        internal override List<string> ValidateSelf(string context, HashSet<AbilityEffectDefinition> visited)
        {
            var errors = new List<string>();
            if (delaySeconds < 0f)
            {
                errors.Add($"{context} has an invalid delay.");
            }

            if (delayedEffects.Count == 0)
            {
                errors.Add($"{context} must contain at least one delayed effect.");
            }

            for (var index = 0; index < delayedEffects.Count; index++)
            {
                errors.AddRange(delayedEffects[index].Validate($"{context} delayed effect {index}", visited));
            }

            return errors;
        }

        internal override void Execute(AbilityExecutionContext context)
        {
            var scheduledContext = context.Clone();
            context.Simulation.Schedule(delaySeconds, scheduledContext, delayedEffects);
        }

        internal override bool SupportsAbilityTargeting(AbilityTargetingType targetingType)
        {
            for (var index = 0; index < delayedEffects.Count; index++)
            {
                if (!delayedEffects[index].SupportsAbilityTargeting(targetingType))
                {
                    return false;
                }
            }

            return true;
        }
    }

    [Serializable]
    public sealed class RepeatedEffectDefinition : AbilityEffectDefinition
    {
        [SerializeField] private float intervalSeconds;
        [SerializeField] private int repeatCount;
        [SerializeReference] private List<AbilityEffectDefinition> repeatedEffects = new List<AbilityEffectDefinition>();

        public RepeatedEffectDefinition(float intervalSeconds, int repeatCount, IEnumerable<AbilityEffectDefinition> repeatedEffects)
        {
            this.intervalSeconds = intervalSeconds;
            this.repeatCount = repeatCount;
            this.repeatedEffects = repeatedEffects != null ? new List<AbilityEffectDefinition>(repeatedEffects) : new List<AbilityEffectDefinition>();
        }

        internal override List<string> ValidateSelf(string context, HashSet<AbilityEffectDefinition> visited)
        {
            var errors = new List<string>();
            if (intervalSeconds <= 0f)
            {
                errors.Add($"{context} has an invalid repeat interval.");
            }

            if (repeatCount <= 0)
            {
                errors.Add($"{context} has an invalid repeat count.");
            }

            if (repeatedEffects.Count == 0)
            {
                errors.Add($"{context} must contain at least one repeated effect.");
            }

            for (var index = 0; index < repeatedEffects.Count; index++)
            {
                errors.AddRange(repeatedEffects[index].Validate($"{context} repeated effect {index}", visited));
            }

            return errors;
        }

        internal override void Execute(AbilityExecutionContext context)
        {
            for (var iteration = 1; iteration <= repeatCount; iteration++)
            {
                context.Simulation.Schedule(intervalSeconds * iteration, context.Clone(), repeatedEffects);
            }
        }

        internal override bool SupportsAbilityTargeting(AbilityTargetingType targetingType)
        {
            for (var index = 0; index < repeatedEffects.Count; index++)
            {
                if (!repeatedEffects[index].SupportsAbilityTargeting(targetingType))
                {
                    return false;
                }
            }

            return true;
        }
    }

    [Serializable]
    public sealed class AreaEffectDefinition : AbilityEffectDefinition
    {
        [SerializeField] private float radius;
        [SerializeField] private AreaTargetFilter targetFilter;
        [SerializeReference] private List<AbilityEffectDefinition> areaEffects = new List<AbilityEffectDefinition>();

        public AreaEffectDefinition(float radius, AreaTargetFilter targetFilter, IEnumerable<AbilityEffectDefinition> areaEffects)
        {
            this.radius = radius;
            this.targetFilter = targetFilter;
            this.areaEffects = areaEffects != null ? new List<AbilityEffectDefinition>(areaEffects) : new List<AbilityEffectDefinition>();
        }

        internal override List<string> ValidateSelf(string context, HashSet<AbilityEffectDefinition> visited)
        {
            var errors = new List<string>();
            if (radius <= 0f)
            {
                errors.Add($"{context} has an invalid area radius.");
            }

            if (areaEffects.Count == 0)
            {
                errors.Add($"{context} must contain at least one area effect.");
            }

            for (var index = 0; index < areaEffects.Count; index++)
            {
                errors.AddRange(areaEffects[index].Validate($"{context} area effect {index}", visited));
            }

            return errors;
        }

        internal override void Execute(AbilityExecutionContext context)
        {
            if (!context.Point.HasValue)
            {
                return;
            }

            var targets = context.Simulation.QueryCircle(context.Source, context.Point.Value, radius, targetFilter);
            foreach (var target in targets)
            {
                var targetContext = context.WithResolvedTarget(target);
                AbilityRuntimeExecutor.ExecuteEffects(targetContext, areaEffects);
            }
        }

        internal override bool SupportsAbilityTargeting(AbilityTargetingType targetingType)
        {
            return targetingType == AbilityTargetingType.Point;
        }
    }

    public sealed class AbilityActivationRequest
    {
        public AbilityActivationRequest(AbilityEntity source, AbilityEntity targetEntity, Vector2? point)
        {
            Source = source;
            TargetEntity = targetEntity;
            Point = point;
        }

        public AbilityEntity Source { get; }
        public AbilityEntity TargetEntity { get; }
        public Vector2? Point { get; }
    }

    public sealed class AbilityExecutionResult
    {
        public static AbilityExecutionResult SuccessResult()
        {
            return new AbilityExecutionResult(true, null);
        }

        public static AbilityExecutionResult Failure(string error)
        {
            return new AbilityExecutionResult(false, error);
        }

        private AbilityExecutionResult(bool succeeded, string error)
        {
            Succeeded = succeeded;
            Error = error;
        }

        public bool Succeeded { get; }
        public string Error { get; }
    }

    public sealed class AbilityExecutionContext
    {
        public AbilityExecutionContext(BattleSimulation simulation, AbilityEntity source, AbilityEntity resolvedTarget, Vector2? point)
        {
            Simulation = simulation;
            Source = source;
            ResolvedTarget = resolvedTarget;
            Point = point;
        }

        public BattleSimulation Simulation { get; }
        public AbilityEntity Source { get; }
        public AbilityEntity ResolvedTarget { get; }
        public Vector2? Point { get; }

        public AbilityExecutionContext Clone()
        {
            return new AbilityExecutionContext(Simulation, Source, ResolvedTarget, Point);
        }

        public AbilityExecutionContext WithResolvedTarget(AbilityEntity target)
        {
            return new AbilityExecutionContext(Simulation, Source, target, Point);
        }

        public void ApplyToResolvedTargets(Action<AbilityEntity> action)
        {
            if (ResolvedTarget == null || !ResolvedTarget.CanParticipate)
            {
                return;
            }

            action(ResolvedTarget);
        }

        public bool IsValidForExecution()
        {
            if (Source == null || !Source.CanParticipate)
            {
                return false;
            }

            return ResolvedTarget == null || ResolvedTarget.CanParticipate;
        }
    }

    public sealed class AbilityRuntime
    {
        public AbilityRuntime(AbilityDefinition definition)
        {
            Definition = definition;
        }

        public AbilityDefinition Definition { get; }
        public float RemainingCooldown { get; private set; }

        public bool IsAvailable => RemainingCooldown <= 0f;

        public void Tick(float deltaTime)
        {
            RemainingCooldown = Mathf.Max(0f, RemainingCooldown - deltaTime);
        }

        public AbilityExecutionResult TryActivate(BattleSimulation simulation, AbilityActivationRequest request)
        {
            if (simulation == null)
            {
                return AbilityExecutionResult.Failure("Simulation is required.");
            }

            if (request == null || request.Source == null)
            {
                return AbilityExecutionResult.Failure("Activation request is missing a source.");
            }

            if (!request.Source.CanParticipate)
            {
                return AbilityExecutionResult.Failure("Ability source can no longer participate.");
            }

            if (!IsAvailable)
            {
                return AbilityExecutionResult.Failure("Ability is on cooldown.");
            }

            var validationErrors = Definition.Validate();
            if (validationErrors.Count > 0)
            {
                return AbilityExecutionResult.Failure(validationErrors[0]);
            }

            if (!AbilityTargetingValidator.IsValid(Definition.TargetingRule, request.Source, request.TargetEntity, request.Point, out var targetError))
            {
                return AbilityExecutionResult.Failure(targetError);
            }

            var resolvedTarget = ResolveTarget(request);
            var context = new AbilityExecutionContext(simulation, request.Source, resolvedTarget, request.Point);
            AbilityRuntimeExecutor.ExecuteEffects(context, Definition.Effects);
            RemainingCooldown = Definition.CooldownSeconds;
            return AbilityExecutionResult.SuccessResult();
        }

        private AbilityEntity ResolveTarget(AbilityActivationRequest request)
        {
            if (Definition.TargetingRule.TargetingType == AbilityTargetingType.Self)
            {
                return request.Source;
            }

            return request.TargetEntity;
        }
    }

    internal static class AbilityRuntimeExecutor
    {
        public static void ExecuteEffects(AbilityExecutionContext context, IReadOnlyList<AbilityEffectDefinition> effects)
        {
            if (!context.IsValidForExecution())
            {
                return;
            }

            for (var index = 0; index < effects.Count; index++)
            {
                effects[index].Execute(context);
            }
        }
    }

    internal static class AbilityTargetingValidator
    {
        public static bool IsValid(
            AbilityTargetingRule targetingRule,
            AbilityEntity source,
            AbilityEntity targetEntity,
            Vector2? point,
            out string error)
        {
            error = null;

            switch (targetingRule.TargetingType)
            {
                case AbilityTargetingType.Self:
                    if (targetEntity != null && targetEntity != source)
                    {
                        error = "Self-targeted abilities cannot target another entity.";
                        return false;
                    }

                    if (!source.CanParticipate)
                    {
                        error = "Ability source can no longer participate.";
                        return false;
                    }

                    return true;
                case AbilityTargetingType.SingleAlly:
                    if (targetEntity == null)
                    {
                        error = "Ability requires an ally target.";
                        return false;
                    }

                    if (!targetEntity.CanParticipate)
                    {
                        error = "Ability target can no longer participate.";
                        return false;
                    }

                    if (targetEntity.TeamAlignment != source.TeamAlignment)
                    {
                        error = "Ability requires an ally target.";
                        return false;
                    }

                    return true;
                case AbilityTargetingType.SingleEnemy:
                    if (targetEntity == null)
                    {
                        error = "Ability requires an enemy target.";
                        return false;
                    }

                    if (!targetEntity.CanParticipate)
                    {
                        error = "Ability target can no longer participate.";
                        return false;
                    }

                    if (targetEntity.TeamAlignment == source.TeamAlignment)
                    {
                        error = "Ability requires an enemy target.";
                        return false;
                    }

                    return true;
                case AbilityTargetingType.Point:
                    if (!point.HasValue)
                    {
                        error = "Ability requires a point target.";
                        return false;
                    }

                    return true;
                default:
                    error = "Unsupported targeting type.";
                    return false;
            }
        }
    }

    public sealed class AbilityEntity
    {
        private readonly List<StatusRuntimeInstance> activeStatuses = new List<StatusRuntimeInstance>();
        private readonly Dictionary<string, AbilityRuntime> abilitiesById = new Dictionary<string, AbilityRuntime>();

        public AbilityEntity(string id, TeamAlignment teamAlignment, Vector2 position, IHealthPool healthPool)
        {
            Id = id;
            TeamAlignment = teamAlignment;
            Position = position;
            HealthPool = healthPool;
        }

        public string Id { get; }
        public TeamAlignment TeamAlignment { get; }
        public Vector2 Position { get; set; }
        public IHealthPool HealthPool { get; }
        public bool IsRemoved { get; private set; }
        public bool CanParticipate => !IsRemoved && (HealthPool == null || !HealthPool.IsDead());
        public IReadOnlyList<StatusRuntimeInstance> ActiveStatuses => activeStatuses;

        public void RegisterAbility(AbilityDefinition definition)
        {
            abilitiesById[definition.Id] = new AbilityRuntime(definition);
        }

        public AbilityRuntime GetAbility(string abilityId)
        {
            AbilityRuntime abilityRuntime;
            abilitiesById.TryGetValue(abilityId, out abilityRuntime);
            return abilityRuntime;
        }

        public IEnumerable<AbilityRuntime> GetAllAbilities()
        {
            return abilitiesById.Values;
        }

        public void Tick(float deltaTime, BattleSimulation simulation)
        {
            foreach (var ability in abilitiesById.Values)
            {
                ability.Tick(deltaTime);
            }

            for (var index = activeStatuses.Count - 1; index >= 0; index--)
            {
                activeStatuses[index].Tick(deltaTime, simulation, this);
                if (activeStatuses[index].IsExpired)
                {
                    activeStatuses[index].Cleanup();
                    activeStatuses.RemoveAt(index);
                }
            }

            if (HealthPool != null && HealthPool.IsDead())
            {
                ClearStatuses();
            }
        }

        public void TakeDamage(int amount)
        {
            if (IsRemoved || HealthPool == null)
            {
                return;
            }

            HealthPool.TakeDamage(amount);
            if (HealthPool.IsDead())
            {
                ClearStatuses();
            }
        }

        public void Heal(int amount)
        {
            if (IsRemoved || HealthPool == null)
            {
                return;
            }

            HealthPool.Heal(amount);
        }

        public void ApplyStatus(StatusEffectDefinition definition, AbilityEntity source)
        {
            if (IsRemoved || definition == null || (HealthPool != null && HealthPool.IsDead()))
            {
                return;
            }

            if (definition.StackingPolicy == StatusStackingPolicy.Independent)
            {
                activeStatuses.Add(new StatusRuntimeInstance(definition, source));
                return;
            }

            var existing = FindStatus(definition.Id);
            if (existing == null)
            {
                activeStatuses.Add(new StatusRuntimeInstance(definition, source));
                return;
            }

            if (definition.StackingPolicy == StatusStackingPolicy.Replace)
            {
                existing.Replace(definition, source);
                return;
            }

            existing.Refresh(definition, source);
        }

        public void RemoveStatus(string statusId)
        {
            for (var index = activeStatuses.Count - 1; index >= 0; index--)
            {
                if (activeStatuses[index].Definition.Id != statusId)
                {
                    continue;
                }

                activeStatuses[index].ExpireNow();
                activeStatuses[index].Cleanup();
                activeStatuses.RemoveAt(index);
            }
        }

        public void RemoveFromBattle()
        {
            IsRemoved = true;
            ClearStatuses();
        }

        public bool HasStatus(string statusId)
        {
            return FindStatus(statusId) != null;
        }

        private StatusRuntimeInstance FindStatus(string statusId)
        {
            for (var index = 0; index < activeStatuses.Count; index++)
            {
                if (activeStatuses[index].Definition.Id == statusId)
                {
                    return activeStatuses[index];
                }
            }

            return null;
        }

        private void ClearStatuses()
        {
            for (var index = activeStatuses.Count - 1; index >= 0; index--)
            {
                activeStatuses[index].Cleanup();
                activeStatuses.RemoveAt(index);
            }
        }
    }

    public sealed class StatusRuntimeInstance
    {
        private float remainingDuration;
        private float tickAccumulator;

        public StatusRuntimeInstance(StatusEffectDefinition definition, AbilityEntity source)
        {
            Definition = definition;
            Source = source;
            remainingDuration = definition.DurationSeconds;
        }

        public StatusEffectDefinition Definition { get; private set; }
        public AbilityEntity Source { get; private set; }
        public bool IsExpired => remainingDuration <= 0f;

        public void Tick(float deltaTime, BattleSimulation simulation, AbilityEntity owner)
        {
            if (IsExpired)
            {
                return;
            }

            remainingDuration -= deltaTime;

            if (Definition.PeriodicEffects.Count > 0 && Definition.TickIntervalSeconds > 0f)
            {
                tickAccumulator += deltaTime;
                while (tickAccumulator >= Definition.TickIntervalSeconds && !owner.IsRemoved)
                {
                    tickAccumulator -= Definition.TickIntervalSeconds;
                    var context = new AbilityExecutionContext(simulation, Source ?? owner, owner, owner.Position);
                    AbilityRuntimeExecutor.ExecuteEffects(context, Definition.PeriodicEffects);
                }
            }
        }

        public void Refresh(StatusEffectDefinition definition, AbilityEntity source)
        {
            Definition = definition;
            Source = source;
            remainingDuration = definition.DurationSeconds;
            tickAccumulator = 0f;
        }

        public void Replace(StatusEffectDefinition definition, AbilityEntity source)
        {
            Refresh(definition, source);
        }

        public void ExpireNow()
        {
            remainingDuration = 0f;
        }

        public void Cleanup()
        {
            tickAccumulator = 0f;
        }
    }

    public sealed class BattleSimulation
    {
        private readonly List<AbilityEntity> entities = new List<AbilityEntity>();
        private readonly List<ScheduledEffect> scheduledEffects = new List<ScheduledEffect>();

        public BattleSimulation(ICircleAreaQuery areaQuery)
        {
            AreaQuery = areaQuery;
        }

        public float TimeSeconds { get; private set; }
        public ICircleAreaQuery AreaQuery { get; }

        public void AddEntity(AbilityEntity entity)
        {
            entities.Add(entity);
        }

        public void Tick(float deltaTime)
        {
            TimeSeconds += deltaTime;

            for (var index = 0; index < scheduledEffects.Count; index++)
            {
                scheduledEffects[index].RemainingDelay -= deltaTime;
            }

            var dueEffects = new List<ScheduledEffect>();
            for (var index = scheduledEffects.Count - 1; index >= 0; index--)
            {
                if (scheduledEffects[index].RemainingDelay > 0f)
                {
                    continue;
                }

                var scheduledEffect = scheduledEffects[index];
                scheduledEffects.RemoveAt(index);
                dueEffects.Add(scheduledEffect);
            }

            dueEffects.Sort((left, right) => left.InitialDelay.CompareTo(right.InitialDelay));
            for (var index = 0; index < dueEffects.Count; index++)
            {
                AbilityRuntimeExecutor.ExecuteEffects(dueEffects[index].Context, dueEffects[index].Effects);
            }

            for (var index = entities.Count - 1; index >= 0; index--)
            {
                entities[index].Tick(deltaTime, this);
            }
        }

        public void Schedule(float delaySeconds, AbilityExecutionContext context, IReadOnlyList<AbilityEffectDefinition> effects)
        {
            scheduledEffects.Add(new ScheduledEffect(delaySeconds, context, effects));
        }

        public IReadOnlyList<AbilityEntity> QueryCircle(AbilityEntity source, Vector2 center, float radius, AreaTargetFilter filter)
        {
            return AreaQuery.QueryCircle(entities, source, center, radius, filter);
        }
    }

    public interface ICircleAreaQuery
    {
        IReadOnlyList<AbilityEntity> QueryCircle(
            IReadOnlyList<AbilityEntity> availableEntities,
            AbilityEntity source,
            Vector2 center,
            float radius,
            AreaTargetFilter filter);
    }

    public sealed class CircularAreaQuery : ICircleAreaQuery
    {
        public IReadOnlyList<AbilityEntity> QueryCircle(
            IReadOnlyList<AbilityEntity> availableEntities,
            AbilityEntity source,
            Vector2 center,
            float radius,
            AreaTargetFilter filter)
        {
            var results = new List<AbilityEntity>();

            for (var index = 0; index < availableEntities.Count; index++)
            {
                var entity = availableEntities[index];
                if (!entity.CanParticipate)
                {
                    continue;
                }

                if (!MatchesFilter(source, entity, filter))
                {
                    continue;
                }

                if (Vector2.Distance(center, entity.Position) <= radius)
                {
                    results.Add(entity);
                }
            }

            return results;
        }

        private static bool MatchesFilter(AbilityEntity source, AbilityEntity entity, AreaTargetFilter filter)
        {
            switch (filter)
            {
                case AreaTargetFilter.Allies:
                    return entity.TeamAlignment == source.TeamAlignment;
                case AreaTargetFilter.Enemies:
                    return entity.TeamAlignment != source.TeamAlignment;
                default:
                    return true;
            }
        }
    }

    internal sealed class ScheduledEffect
    {
        public ScheduledEffect(float remainingDelay, AbilityExecutionContext context, IReadOnlyList<AbilityEffectDefinition> effects)
        {
            InitialDelay = remainingDelay;
            RemainingDelay = remainingDelay;
            Context = context;
            Effects = effects;
        }

        public float InitialDelay { get; }
        public float RemainingDelay { get; set; }
        public AbilityExecutionContext Context { get; }
        public IReadOnlyList<AbilityEffectDefinition> Effects { get; }
    }

    public sealed class MemoryHealthPool : IHealthPool
    {
        public MemoryHealthPool(int maxHealth)
        {
            MaxHealth = Mathf.Max(1, maxHealth);
            CurrentHealth = MaxHealth;
        }

        public int CurrentHealth { get; private set; }
        public int MaxHealth { get; }

        public void TakeDamage(int amount)
        {
            if (amount <= 0 || IsDead())
            {
                return;
            }

            CurrentHealth = Mathf.Max(0, CurrentHealth - amount);
        }

        public void Heal(int amount)
        {
            if (amount <= 0 || IsDead())
            {
                return;
            }

            CurrentHealth = Mathf.Min(MaxHealth, CurrentHealth + amount);
        }

        public bool IsDead()
        {
            return CurrentHealth <= 0;
        }
    }

    public static class ExampleAbilityCatalog
    {
        public static AbilityDefinition CreateDirectDamageAttack()
        {
            return new AbilityDefinition(
                "strike",
                "Strike",
                1.5f,
                AbilityTargetingRule.SingleEnemy(),
                new AbilityEffectDefinition[]
                {
                    new DamageEffectDefinition(25),
                });
        }

        public static AbilityDefinition CreateHealOverTimeAbility()
        {
            var regeneration = new StatusEffectDefinition(
                "regeneration",
                "Regeneration",
                3f,
                StatusStackingPolicy.RefreshDuration,
                1f,
                new AbilityEffectDefinition[]
                {
                    new HealEffectDefinition(10),
                });

            return new AbilityDefinition(
                "renew",
                "Renew",
                4f,
                AbilityTargetingRule.SingleAlly(),
                new AbilityEffectDefinition[]
                {
                    new ApplyStatusEffectDefinition(regeneration),
                });
        }

        public static AbilityDefinition CreateAreaAttackWithStatus()
        {
            var scorched = new StatusEffectDefinition(
                "scorched",
                "Scorched",
                2f,
                StatusStackingPolicy.RefreshDuration,
                0f,
                Array.Empty<AbilityEffectDefinition>());

            return new AbilityDefinition(
                "shockwave",
                "Shockwave",
                5f,
                AbilityTargetingRule.Point(),
                new AbilityEffectDefinition[]
                {
                    new AreaEffectDefinition(
                        2.5f,
                        AreaTargetFilter.Enemies,
                        new AbilityEffectDefinition[]
                        {
                            new DamageEffectDefinition(15),
                            new ApplyStatusEffectDefinition(scorched),
                        }),
                });
        }
    }
}
