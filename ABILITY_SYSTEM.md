# Ability System

## Purpose

This document defines a practical ability-system direction for the current MVP of the AI Character Battle Game.

It is intended to guide future implementation without forcing the project into a large framework too early.

The immediate goal is not to support every fictional power perfectly.

The immediate goal is to support enough reusable combat primitives that two generated characters can:

1. receive believable active and passive abilities from a text description;
2. enter a Unity scene;
3. use those abilities automatically;
4. produce readable and entertaining battle outcomes.

## Current Project Context

Based on the current repository state:

- the implemented prototype is a deterministic Python character generator;
- prompt parsing is tag-driven and rule-based;
- generated output currently includes body, attachments, materials, VFX, animation set, stats, and gameplay tags;
- there is not yet a Unity battle runtime, behavior system, or ability execution system.

Because of that, the ability system should be designed to extend the existing generator shape instead of replacing it.

The cleanest next step is:

- keep generation data-driven;
- map semantic tags to reusable ability definitions;
- keep runtime execution generic;
- avoid hard-coded bespoke logic for each character concept.

## Design Priorities

The ability system should prioritize:

- fast MVP implementation;
- readability in battle;
- deterministic and debuggable behavior;
- data-driven composition;
- broad expressive range from a small number of reusable primitives;
- compatibility with strange, unfair, and exaggerated fictional powers.

The ability system should not prioritize:

- perfect balance;
- advanced authoring tools before the runtime exists;
- full simulation realism;
- arbitrary code generation per character;
- deep combo scripting before the core battle loop works.

## MVP Ability Scope

The first playable version only needs a small but expressive subset.

Recommended MVP support:

- basic attack;
- melee strike;
- projectile attack;
- area burst;
- damage over time;
- heal;
- shield;
- buff;
- debuff;
- stun or root;
- dash or short teleport;
- aura or persistent zone;
- passive stat modifier;
- passive trigger on hit or on low health;
- death-triggered explosion or summon.

This is enough to approximate many concepts:

- fire mage;
- lightning knight;
- poison monster;
- tank with shell;
- vampire bruiser;
- summoner;
- time-themed controller;
- domain-style caster.

## High-Level Architecture

The system should be split into four layers.

### 1. Semantic Interpretation Layer

Input:

- prompt text;
- extracted tags;
- selected visual assets;
- generated stats.

Output:

- combat identity tags;
- preferred range;
- movement style;
- targeting preference;
- active ability candidates;
- passive ability candidates.

This layer should remain deterministic and mostly rule-based for the MVP.

Example:

`"knight blessed by lightning"` might map to:

- tags: `knight`, `lightning`, `heavy`, `melee`
- combat style: melee bruiser
- active candidates: dash strike, chain lightning burst
- passive candidates: shock retaliation, bonus armor

### 2. Ability Definition Layer

This layer stores reusable ability templates as structured data.

An ability definition should describe:

- identity;
- category;
- trigger type;
- target rule;
- delivery method;
- cast conditions;
- cooldown;
- range;
- priority;
- ordered effect list;
- visual hooks;
- AI hints.

This layer should be engine-agnostic where possible.

### 3. Runtime Execution Layer

This layer exists in Unity and executes generic gameplay primitives.

It should know how to:

- find targets;
- check range and conditions;
- start casts;
- spawn projectiles;
- apply effects;
- create zones;
- manage durations;
- resolve death and cleanup.

The runtime should execute data, not special-case concepts like "vampire scientist" or "time stop sorcerer."

### 4. Character Loadout Layer

Each generated character should receive:

- base stats;
- active ability list;
- passive ability list;
- behavior profile;
- priority weights;
- visual references for ability presentation.

This becomes the bridge between the generator and the battle scene.

## Ability Composition Model

Each ability should be built from reusable parts.

Suggested structure:

```text
Ability
- id
- display_name
- kind: active | passive
- tags
- trigger
- targeting
- delivery
- conditions
- cooldown
- cast_time
- duration
- priority
- effects[]
- visuals
```

### Trigger Types

Recommended initial triggers:

- active_cast
- passive_always_on
- on_basic_attack
- on_hit
- on_take_damage
- on_kill
- on_death
- on_low_health
- periodic
- on_enter_zone
- on_exit_zone

### Targeting Rules

Recommended initial targeting rules:

- self
- current_enemy
- nearest_enemy
- lowest_health_enemy
- highest_health_enemy
- random_enemy
- allied_self
- lowest_health_ally
- position_at_target
- position_at_self

### Delivery Methods

Recommended initial delivery methods:

- instant
- melee_hitbox
- projectile
- area_at_target
- area_around_self
- dash_then_hit
- teleport_then_effect
- persistent_zone

### Core Effect Types

Recommended initial effect primitives:

- damage
- apply_status
- heal
- shield
- stat_modifier
- move_entity
- summon_entity
- create_zone
- transform_state
- cleanse_status
- kill

## Status System

The ability system needs a simple shared status-effect model.

Recommended MVP statuses:

- burning
- poisoned
- frozen
- stunned
- rooted
- slowed
- silenced
- shielded
- enraged
- armored
- weakened

Each status should define:

- id;
- stacking rule;
- duration;
- periodic tick behavior if any;
- stat modifications if any;
- cleanse category;
- visual indicator.

Avoid building separate bespoke logic for each themed ability when a status plus effect combination is enough.

## Zone And Domain Support

`PROJECT.md` makes clear that rule-changing areas matter, including domain-like powers and time manipulation.

The MVP does not need the full final complexity, but the architecture should support zones early.

A zone should contain:

- id;
- owner;
- team relation rules;
- shape;
- size;
- duration;
- follow mode;
- enter effects;
- exit effects;
- periodic effects;
- rule modifiers;
- visuals.

Examples:

- fire aura that burns nearby enemies;
- healing circle for self;
- lightning field that shocks periodically;
- frozen area that slows movement;
- time domain that heavily slows enemies inside.

For the MVP, "time stop" can be approximated as an extreme slow, stun, or action lock inside a zone rather than true global time control.

## Passive Ability Model

Passives should be first-class abilities, not a separate ad hoc system.

A passive is just an ability whose trigger is not manual casting.

Examples:

- `spiked_shell`: on_take_damage -> reflect damage
- `vampiric_hunger`: on_hit -> heal self for percent of damage
- `berserk_threshold`: on_low_health -> gain attack and speed
- `holy_armor`: passive_always_on -> increase defense
- `death_burst`: on_death -> area damage plus burning

This keeps the system conceptually small.

## AI Decision Model

The first battle AI should be simple.

Each character should:

1. acquire a target;
2. move toward or away based on preferred range;
3. evaluate available abilities in priority order;
4. cast the highest-priority valid ability;
5. fall back to basic attack.

Each active ability should include lightweight AI fields:

- preferred_range;
- minimum_range;
- valid_target_types;
- use_when_low_health;
- use_when_enemy_clustered;
- use_when_enemy_far;
- use_when_self_has_status;
- priority_score.

This is enough for believable automation without a heavy behavior tree system.

## Data Model Direction

The current generator outputs:

- stats
- gameplay_tags
- visual selections

It should eventually expand to include combat data.

Suggested future `CharacterConfig` additions:

```text
- active_abilities: List[str]
- passive_abilities: List[str]
- targeting_behavior: str
- movement_behavior: str
- ability_priorities: Dict[str, int]
```

Ability definitions themselves should live in a data file similar to the current asset registry.

Suggested future data files:

- `src/char_gen/data/ability_registry.json`
- `src/char_gen/data/status_registry.json`

This matches the existing registry-driven prototype structure.

## Generation Strategy

For the MVP, do not generate abilities from free-form code or arbitrary logic.

Instead:

1. parse prompt into semantic tags;
2. infer combat role and theme tags;
3. choose from a curated ability library;
4. combine 1 to 3 active abilities plus 1 to 3 passives;
5. assign simple priorities and behavior hints;
6. validate the resulting loadout.

Example mapping:

- `fire` -> projectile burst, burning aura, fire explosion on death
- `knight` -> melee strike, charge, armor passive, taunt
- `lightning` -> chain hit, shock zone, dash strike
- `turtle` -> shell armor, slow body slam, damage reflect
- `vampire` -> life steal, dash bite, low-health transformation
- `scientist` -> gadget projectile, trap zone, summon device
- `time` -> slow field, delayed burst, action lock

This keeps generation expressive while staying controllable.

## Validation Rules

The ability system should include a validation pass before a character becomes battle-ready.

Recommended checks:

- referenced ability ids exist;
- referenced status ids exist;
- passive and active counts are within allowed limits;
- range values are sensible;
- cooldowns are non-negative;
- summon limits are respected;
- zone durations are valid;
- effects reference legal target groups;
- visuals reference known runtime assets if required;
- mutually exclusive states are not assigned together unless explicitly allowed.

Validation is important because the generator is expected to compose unusual combinations.

## Recommended MVP Limits

To keep scope under control, the first implementation should impose hard limits.

Recommended initial limits:

- 1 basic attack;
- up to 2 active abilities beyond basic attack;
- up to 2 passive abilities;
- up to 1 summoned companion at a time;
- up to 1 persistent zone per character at a time;
- no nested summons;
- no true rewinds;
- no full global time stop;
- no arbitrary terrain deformation.

These limits can be relaxed later.

## Example Ability Templates

### Fireball

- trigger: active_cast
- targeting: nearest_enemy
- delivery: projectile
- effects:
  - direct damage
  - area damage on impact
  - apply burning

### Shield Bash

- trigger: active_cast
- targeting: current_enemy
- delivery: melee_hitbox
- effects:
  - direct damage
  - short stun
  - knockback

### Frozen Aura

- trigger: passive_always_on
- delivery: persistent_zone
- effects:
  - periodic slow
  - optional frost damage

### Vampiric Strike

- trigger: on_basic_attack
- effects:
  - bonus damage
  - self heal based on damage dealt

### Last Stand

- trigger: on_low_health
- effects:
  - shield
  - attack increase
  - temporary size increase

## Suggested Implementation Order

The likely safest order is:

1. define data schemas for abilities and statuses;
2. add generator support for active and passive ability ids;
3. add deterministic mapping from tags to curated abilities;
4. build a very small Unity runtime that supports basic attack, projectile, damage, cooldown, and death;
5. add statuses and buffs;
6. add zones;
7. add summons and transformations;
8. expand the library and validation rules.

This order reaches the MVP loop quickly without blocking on advanced powers.

## Non-Goals For The First Implementation

The first version should explicitly avoid:

- scripting every fictional ability individually;
- designing for competitive balance;
- full authored combo trees;
- large resource-system complexity;
- custom logic per prompt;
- advanced timeline-based cinematic abilities;
- exact simulation of extreme time powers.

Approximation is acceptable if the resulting battle is readable and fun.

## Summary

The correct near-term ability-system direction is:

- compositional;
- data-driven;
- tag-to-template based;
- generic at runtime;
- small enough to ship quickly;
- broad enough to approximate many character fantasies.

The system should aim to make generated characters feel recognizable in combat, not perfect.

If a "lightning knight" charges, shocks enemies, and looks armored, the system is doing its job.
