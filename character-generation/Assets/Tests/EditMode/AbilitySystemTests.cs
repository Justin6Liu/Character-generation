using System.Linq;
using NUnit.Framework;
using UnityEngine;

namespace CharacterGeneration.Core.Tests
{
    public class AbilitySystemTests
    {
        [Test]
        public void AbilityValidation_FlagsInvalidDefinitions()
        {
            var invalidStatus = new StatusEffectDefinition(
                string.Empty,
                "Invalid",
                0f,
                StatusStackingPolicy.RefreshDuration,
                0f,
                new AbilityEffectDefinition[]
                {
                    new HealEffectDefinition(5),
                });

            var invalidAbility = new AbilityDefinition(
                string.Empty,
                string.Empty,
                -1f,
                new AbilityTargetingRule(AbilityTargetingType.Point, true, false),
                new AbilityEffectDefinition[]
                {
                    new RepeatedEffectDefinition(0f, 0, new AbilityEffectDefinition[] { new DamageEffectDefinition(5) }),
                    new ApplyStatusEffectDefinition(invalidStatus),
                });

            var errors = invalidAbility.Validate();

            Assert.That(errors, Is.Not.Empty);
            Assert.That(errors.Any(error => error.Contains("missing an id")));
            Assert.That(errors.Any(error => error.Contains("negative cooldown")));
            Assert.That(errors.Any(error => error.Contains("Point targeting")));
            Assert.That(errors.Any(error => error.Contains("invalid repeat interval")));
            Assert.That(errors.Any(error => error.Contains("invalid duration")));
        }

        [Test]
        public void AbilityValidation_RejectsUnsupportedTargetingAndEffectCompositions()
        {
            var pointDirectDamage = new AbilityDefinition(
                "bad-point",
                "Bad Point",
                0f,
                AbilityTargetingRule.Point(),
                new AbilityEffectDefinition[]
                {
                    new DamageEffectDefinition(10),
                });

            var entityArea = new AbilityDefinition(
                "bad-entity",
                "Bad Entity",
                0f,
                AbilityTargetingRule.SingleEnemy(),
                new AbilityEffectDefinition[]
                {
                    new AreaEffectDefinition(
                        2f,
                        AreaTargetFilter.Enemies,
                        new AbilityEffectDefinition[]
                        {
                            new DamageEffectDefinition(10),
                        }),
                });

            Assert.That(pointDirectDamage.Validate().Any(error => error.Contains("not supported by Point targeting")), Is.True);
            Assert.That(entityArea.Validate().Any(error => error.Contains("not supported by SingleEnemy targeting")), Is.True);
        }

        [Test]
        public void DirectDamageAbility_RespectsCooldownAndDamagesEnemy()
        {
            var simulation = new BattleSimulation(new CircularAreaQuery());
            var attacker = CreateEntity("attacker", TeamAlignment.TeamA, new Vector2(0f, 0f), 100);
            var defender = CreateEntity("defender", TeamAlignment.TeamB, new Vector2(1f, 0f), 100);
            simulation.AddEntity(attacker);
            simulation.AddEntity(defender);

            var strike = ExampleAbilityCatalog.CreateDirectDamageAttack();
            attacker.RegisterAbility(strike);

            var ability = attacker.GetAbility(strike.Id);
            var result = ability.TryActivate(simulation, new AbilityActivationRequest(attacker, defender, null));

            Assert.That(result.Succeeded, Is.True);
            Assert.That(defender.HealthPool.CurrentHealth, Is.EqualTo(75));
            Assert.That(ability.IsAvailable, Is.False);

            var secondAttempt = ability.TryActivate(simulation, new AbilityActivationRequest(attacker, defender, null));
            Assert.That(secondAttempt.Succeeded, Is.False);

            simulation.Tick(1.5f);
            Assert.That(ability.IsAvailable, Is.True);
        }

        [Test]
        public void Activation_FailsForDeadOrRemovedParticipants()
        {
            var simulation = new BattleSimulation(new CircularAreaQuery());
            var attacker = CreateEntity("attacker", TeamAlignment.TeamA, new Vector2(0f, 0f), 100);
            var defender = CreateEntity("defender", TeamAlignment.TeamB, new Vector2(1f, 0f), 100);
            simulation.AddEntity(attacker);
            simulation.AddEntity(defender);

            var strike = ExampleAbilityCatalog.CreateDirectDamageAttack();
            attacker.RegisterAbility(strike);
            var ability = attacker.GetAbility(strike.Id);

            attacker.TakeDamage(100);
            var deadSourceResult = ability.TryActivate(simulation, new AbilityActivationRequest(attacker, defender, null));
            Assert.That(deadSourceResult.Succeeded, Is.False);

            var attacker2 = CreateEntity("attacker-2", TeamAlignment.TeamA, new Vector2(0f, 0f), 100);
            var defender2 = CreateEntity("defender-2", TeamAlignment.TeamB, new Vector2(1f, 0f), 100);
            simulation.AddEntity(attacker2);
            simulation.AddEntity(defender2);
            attacker2.RegisterAbility(strike);
            defender2.RemoveFromBattle();

            var removedTargetResult = attacker2.GetAbility(strike.Id).TryActivate(
                simulation,
                new AbilityActivationRequest(attacker2, defender2, null));

            Assert.That(removedTargetResult.Succeeded, Is.False);
        }

        [Test]
        public void HealOverTimeAbility_HealsOverDurationAndExpires()
        {
            var simulation = new BattleSimulation(new CircularAreaQuery());
            var caster = CreateEntity("caster", TeamAlignment.TeamA, new Vector2(0f, 0f), 100);
            var ally = CreateEntity("ally", TeamAlignment.TeamA, new Vector2(1f, 0f), 100);
            ally.TakeDamage(40);

            simulation.AddEntity(caster);
            simulation.AddEntity(ally);

            var renew = ExampleAbilityCatalog.CreateHealOverTimeAbility();
            caster.RegisterAbility(renew);

            var ability = caster.GetAbility(renew.Id);
            var result = ability.TryActivate(simulation, new AbilityActivationRequest(caster, ally, null));

            Assert.That(result.Succeeded, Is.True);
            Assert.That(ally.HasStatus("regeneration"), Is.True);

            simulation.Tick(1f);
            Assert.That(ally.HealthPool.CurrentHealth, Is.EqualTo(70));

            simulation.Tick(1f);
            Assert.That(ally.HealthPool.CurrentHealth, Is.EqualTo(80));

            simulation.Tick(1f);
            Assert.That(ally.HealthPool.CurrentHealth, Is.EqualTo(90));
            Assert.That(ally.HasStatus("regeneration"), Is.False);
        }

        [Test]
        public void AreaAttack_AppliesAreaEffectsAndTemporaryStatus()
        {
            var simulation = new BattleSimulation(new CircularAreaQuery());
            var caster = CreateEntity("caster", TeamAlignment.TeamA, new Vector2(0f, 0f), 100);
            var enemyNear = CreateEntity("enemy-near", TeamAlignment.TeamB, new Vector2(1f, 0f), 100);
            var enemyFar = CreateEntity("enemy-far", TeamAlignment.TeamB, new Vector2(5f, 0f), 100);
            var allyNear = CreateEntity("ally-near", TeamAlignment.TeamA, new Vector2(1f, 0f), 100);

            simulation.AddEntity(caster);
            simulation.AddEntity(enemyNear);
            simulation.AddEntity(enemyFar);
            simulation.AddEntity(allyNear);

            var shockwave = ExampleAbilityCatalog.CreateAreaAttackWithStatus();
            caster.RegisterAbility(shockwave);

            var result = caster.GetAbility(shockwave.Id).TryActivate(
                simulation,
                new AbilityActivationRequest(caster, null, new Vector2(0f, 0f)));

            Assert.That(result.Succeeded, Is.True);
            Assert.That(enemyNear.HealthPool.CurrentHealth, Is.EqualTo(85));
            Assert.That(enemyNear.HasStatus("scorched"), Is.True);
            Assert.That(enemyFar.HealthPool.CurrentHealth, Is.EqualTo(100));
            Assert.That(allyNear.HealthPool.CurrentHealth, Is.EqualTo(100));

            simulation.Tick(2f);
            Assert.That(enemyNear.HasStatus("scorched"), Is.False);
        }

        [Test]
        public void ScheduledEffects_StopAfterSourceRemoval()
        {
            var simulation = new BattleSimulation(new CircularAreaQuery());
            var caster = CreateEntity("caster", TeamAlignment.TeamA, new Vector2(0f, 0f), 100);
            var enemy = CreateEntity("enemy", TeamAlignment.TeamB, new Vector2(1f, 0f), 100);
            simulation.AddEntity(caster);
            simulation.AddEntity(enemy);

            var delayedStrike = new AbilityDefinition(
                "delayed-strike",
                "Delayed Strike",
                0f,
                AbilityTargetingRule.SingleEnemy(),
                new AbilityEffectDefinition[]
                {
                    new DelayedEffectDefinition(
                        1f,
                        new AbilityEffectDefinition[]
                        {
                            new DamageEffectDefinition(20),
                        }),
                });

            caster.RegisterAbility(delayedStrike);
            var result = caster.GetAbility(delayedStrike.Id).TryActivate(simulation, new AbilityActivationRequest(caster, enemy, null));
            Assert.That(result.Succeeded, Is.True);

            caster.RemoveFromBattle();
            simulation.Tick(1f);

            Assert.That(enemy.HealthPool.CurrentHealth, Is.EqualTo(100));
        }

        [Test]
        public void DelayedAndRepeatedEffects_RunThroughSimulationScheduler()
        {
            var simulation = new BattleSimulation(new CircularAreaQuery());
            var caster = CreateEntity("caster", TeamAlignment.TeamA, new Vector2(0f, 0f), 100);
            var enemy = CreateEntity("enemy", TeamAlignment.TeamB, new Vector2(1f, 0f), 100);
            simulation.AddEntity(caster);
            simulation.AddEntity(enemy);

            var bombard = new AbilityDefinition(
                "bombard",
                "Bombard",
                0f,
                AbilityTargetingRule.SingleEnemy(),
                new AbilityEffectDefinition[]
                {
                    new DelayedEffectDefinition(
                        0.5f,
                        new AbilityEffectDefinition[]
                        {
                            new RepeatedEffectDefinition(
                                0.5f,
                                2,
                                new AbilityEffectDefinition[]
                                {
                                    new DamageEffectDefinition(10),
                                }),
                        }),
                });

            caster.RegisterAbility(bombard);
            var result = caster.GetAbility("bombard").TryActivate(simulation, new AbilityActivationRequest(caster, enemy, null));

            Assert.That(result.Succeeded, Is.True);
            Assert.That(enemy.HealthPool.CurrentHealth, Is.EqualTo(100));

            simulation.Tick(0.5f);
            Assert.That(enemy.HealthPool.CurrentHealth, Is.EqualTo(100));

            simulation.Tick(0.5f);
            Assert.That(enemy.HealthPool.CurrentHealth, Is.EqualTo(90));

            simulation.Tick(0.5f);
            Assert.That(enemy.HealthPool.CurrentHealth, Is.EqualTo(80));
        }

        [Test]
        public void Statuses_AreCleanedUpImmediatelyOnDeath()
        {
            var simulation = new BattleSimulation(new CircularAreaQuery());
            var caster = CreateEntity("caster", TeamAlignment.TeamA, new Vector2(0f, 0f), 100);
            var ally = CreateEntity("ally", TeamAlignment.TeamA, new Vector2(1f, 0f), 100);
            simulation.AddEntity(caster);
            simulation.AddEntity(ally);

            var renew = ExampleAbilityCatalog.CreateHealOverTimeAbility();
            caster.RegisterAbility(renew);
            caster.GetAbility(renew.Id).TryActivate(simulation, new AbilityActivationRequest(caster, ally, null));

            Assert.That(ally.ActiveStatuses.Count, Is.EqualTo(1));
            ally.TakeDamage(100);
            Assert.That(ally.ActiveStatuses.Count, Is.EqualTo(0));
        }

        [Test]
        public void RemoveStatusEffect_RemovesExistingStatus()
        {
            var simulation = new BattleSimulation(new CircularAreaQuery());
            var caster = CreateEntity("caster", TeamAlignment.TeamA, new Vector2(0f, 0f), 100);
            var ally = CreateEntity("ally", TeamAlignment.TeamA, new Vector2(1f, 0f), 100);
            simulation.AddEntity(caster);
            simulation.AddEntity(ally);

            var renew = ExampleAbilityCatalog.CreateHealOverTimeAbility();
            caster.RegisterAbility(renew);
            caster.GetAbility(renew.Id).TryActivate(simulation, new AbilityActivationRequest(caster, ally, null));
            Assert.That(ally.HasStatus("regeneration"), Is.True);

            var cleanse = new AbilityDefinition(
                "cleanse",
                "Cleanse",
                0f,
                AbilityTargetingRule.SingleAlly(),
                new AbilityEffectDefinition[]
                {
                    new RemoveStatusEffectDefinition("regeneration"),
                });

            caster.RegisterAbility(cleanse);
            var result = caster.GetAbility(cleanse.Id).TryActivate(
                simulation,
                new AbilityActivationRequest(caster, ally, null));

            Assert.That(result.Succeeded, Is.True);
            Assert.That(ally.HasStatus("regeneration"), Is.False);
        }

        [Test]
        public void StatusStackingPolicy_Replace_OverwritesExistingStatusInstance()
        {
            var simulation = new BattleSimulation(new CircularAreaQuery());
            var caster = CreateEntity("caster", TeamAlignment.TeamA, new Vector2(0f, 0f), 100);
            var enemy = CreateEntity("enemy", TeamAlignment.TeamB, new Vector2(1f, 0f), 100);
            simulation.AddEntity(caster);
            simulation.AddEntity(enemy);

            var weakBurn = CreateStatusAbility("weak-burn", 3f, StatusStackingPolicy.Replace, 1f, 5);
            var strongBurn = CreateStatusAbility("strong-burn", 3f, StatusStackingPolicy.Replace, 1f, 12);

            caster.RegisterAbility(weakBurn);
            caster.RegisterAbility(strongBurn);

            caster.GetAbility("weak-burn").TryActivate(simulation, new AbilityActivationRequest(caster, enemy, null));
            caster.GetAbility("strong-burn").TryActivate(simulation, new AbilityActivationRequest(caster, enemy, null));

            Assert.That(enemy.ActiveStatuses.Count, Is.EqualTo(1));
            simulation.Tick(1f);
            Assert.That(enemy.HealthPool.CurrentHealth, Is.EqualTo(88));
        }

        [Test]
        public void StatusStackingPolicy_Independent_AllowsMultipleInstances()
        {
            var simulation = new BattleSimulation(new CircularAreaQuery());
            var caster = CreateEntity("caster", TeamAlignment.TeamA, new Vector2(0f, 0f), 100);
            var enemy = CreateEntity("enemy", TeamAlignment.TeamB, new Vector2(1f, 0f), 100);
            simulation.AddEntity(caster);
            simulation.AddEntity(enemy);

            var bleed = CreateStatusAbility("bleed", 3f, StatusStackingPolicy.Independent, 1f, 5);
            caster.RegisterAbility(bleed);

            caster.GetAbility("bleed").TryActivate(simulation, new AbilityActivationRequest(caster, enemy, null));
            caster.GetAbility("bleed").TryActivate(simulation, new AbilityActivationRequest(caster, enemy, null));

            Assert.That(enemy.ActiveStatuses.Count, Is.EqualTo(2));
            simulation.Tick(1f);
            Assert.That(enemy.HealthPool.CurrentHealth, Is.EqualTo(90));
        }

        [Test]
        public void RemovingEntity_CleansUpOwnedStatuses()
        {
            var simulation = new BattleSimulation(new CircularAreaQuery());
            var caster = CreateEntity("caster", TeamAlignment.TeamA, new Vector2(0f, 0f), 100);
            var ally = CreateEntity("ally", TeamAlignment.TeamA, new Vector2(1f, 0f), 100);
            simulation.AddEntity(caster);
            simulation.AddEntity(ally);

            var renew = ExampleAbilityCatalog.CreateHealOverTimeAbility();
            caster.RegisterAbility(renew);
            caster.GetAbility(renew.Id).TryActivate(simulation, new AbilityActivationRequest(caster, ally, null));

            Assert.That(ally.ActiveStatuses.Count, Is.EqualTo(1));
            ally.RemoveFromBattle();
            Assert.That(ally.ActiveStatuses.Count, Is.EqualTo(0));
        }

        private static AbilityEntity CreateEntity(string id, TeamAlignment team, Vector2 position, int maxHealth)
        {
            return new AbilityEntity(id, team, position, new MemoryHealthPool(maxHealth));
        }

        private static AbilityDefinition CreateStatusAbility(
            string abilityId,
            float durationSeconds,
            StatusStackingPolicy stackingPolicy,
            float tickIntervalSeconds,
            int damagePerTick)
        {
            return new AbilityDefinition(
                abilityId,
                abilityId,
                0f,
                AbilityTargetingRule.SingleEnemy(),
                new AbilityEffectDefinition[]
                {
                    new ApplyStatusEffectDefinition(
                        new StatusEffectDefinition(
                            "test-dot",
                            "Test Dot",
                            durationSeconds,
                            stackingPolicy,
                            tickIntervalSeconds,
                            new AbilityEffectDefinition[]
                            {
                                new DamageEffectDefinition(damagePerTick),
                            })),
                });
        }
    }
}
