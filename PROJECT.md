PROJECT.md

AI Character Battle Game

Vision

This project is an AI-native game where players describe characters using natural language, generate approximate battle-ready 3D representations of those characters, and watch them fight automatically.

The main goal is to make character creation feel immediate and expressive.

A player should be able to describe almost any fictional character, creature, meme, historical figure, or original concept, and the system should translate that concept into:

* a recognizable 3D character;
* gameplay attributes;
* active abilities;
* passive abilities;
* combat behavior;
* a battle-ready Unity character.

Examples:

* “A knight blessed by lightning.”
* “A giant turtle with an indestructible shell.”
* “A vampire scientist carrying a portable black hole.”
* “A duck wearing power armor.”
* “A sorcerer who traps enemies inside a domain where time stops.”

The game does not need to reproduce every character perfectly. It only needs to preserve the most obvious visual and gameplay traits well enough that the generated result is recognizable and entertaining.

⸻

Core Philosophy

The project prioritizes:

* fast character generation;
* recognizable character traits;
* expressive and surprising abilities;
* emergent battles;
* rapid experimentation;
* fast iteration toward a playable prototype.

The project does not prioritize:

* perfect visual accuracy;
* realistic character proportions;
* detailed lore;
* balanced competitive gameplay;
* production-quality animation;
* polished sound design;
* large amounts of authored content.

Characters may look simplified, exaggerated, cute, awkward, or intentionally dumb.

A style similar to lightweight battle simulators is acceptable. The character only needs to communicate its key traits clearly.

For example:

* a lightning character should visibly use electricity;
* a heavily armored character should look bulky or protected;
* a flying character should have wings, hovering behavior, or another obvious visual cue;
* a fire creature should have flames or a strongly fire-themed appearance;
* a giant character should be visibly larger than normal characters.

Approximation is acceptable when it significantly reduces development effort.

⸻

Immediate MVP Goal

The MVP should reach a testable gameplay stage as quickly as possible.

The minimum complete gameplay loop is:

1. The player enters a character description.
2. The system interprets the description.
3. The system generates or assembles an approximate 3D character.
4. The system assigns stats, active abilities, passive effects, and combat behavior.
5. The generated character becomes battle ready.
6. A second character is generated through the same process.
7. Both characters are placed into a battle scene.
8. The characters fight automatically.
9. The player observes the result and generates another matchup.

The MVP is successful once two independently generated characters can enter a scene and complete a battle.

Anything that does not directly support this loop should usually be postponed.

⸻

Explicitly Deferred Features

The following are not required for the current MVP:

* character backstories;
* personality generation;
* dialogue;
* lore;
* relationship systems;
* detailed narrative descriptions;
* voice generation;
* advanced sound effects;
* cinematic presentation;
* perfect visual resemblance;
* fully AI-generated 3D models;
* extensive menus;
* progression systems;
* multiplayer;
* competitive balance;
* polished animation blending;
* large-scale content libraries.

Sound effects may be added later after the core generation and battle loop is working reliably.

⸻

Character Appearance Strategy

Goal

The visual system should create a recognizable approximation of the requested character as cheaply and quickly as possible.

The generated character does not need to be an exact recreation.

It should instead communicate a small number of highly visible traits.

These may include:

* body size;
* body shape;
* color scheme;
* species or creature type;
* armor;
* clothing;
* weapon;
* wings;
* horns;
* tail;
* elemental effects;
* accessories;
* aura;
* movement style;
* silhouette.

For the MVP, preserving two or three obvious traits is often enough.

Example:

Description:

“A giant armored fire turtle.”

An acceptable generated result could be:

* a large turtle-like body;
* visible armor plates;
* a red or orange color scheme;
* fire particles around the shell;
* slow movement;
* strong defensive and fire-based abilities.

It does not need to be a detailed or anatomically accurate model.

⸻

Visual Style

The project may use a deliberately simplified style.

Acceptable directions include:

* cute low-poly characters;
* toy-like models;
* exaggerated proportions;
* battle-simulator-style characters;
* modular characters assembled from mismatched but readable parts;
* simple creatures with obvious accessories and effects;
* intentionally comedic or awkward characters.

Visual consistency is useful, but speed and readability are more important than polish during the MVP stage.

⸻

Initial Implementation

Characters should initially be assembled from reusable assets.

Possible components include:

* base bodies;
* heads;
* torsos;
* arms;
* legs;
* weapons;
* armor;
* hats;
* accessories;
* wings;
* tails;
* horns;
* particle effects;
* materials;
* size and proportion modifiers.

A character generation system may select and combine these parts based on semantic tags extracted from the player’s description.

The system may also modify:

* scale;
* proportions;
* color;
* material;
* movement type;
* attached effects;
* equipped items.

Fully AI-generated 3D models are not required for the MVP.

⸻

Character Generation Output

For the MVP, generated characters only need the information necessary to appear and fight.

Each generated character should contain:

* character identifier;
* display name;
* semantic tags;
* visual component selection;
* visual modifiers;
* base stats;
* active abilities;
* passive abilities;
* targeting behavior;
* movement behavior;
* ability priorities;
* required Unity prefab or runtime configuration.

The system should not generate story, personality, biography, dialogue, or unrelated descriptive content.

⸻

Combat Philosophy

Combat should be automatic and readable.

Characters should:

* locate enemies;
* move when appropriate;
* select valid targets;
* use abilities according to cooldowns and conditions;
* react to status effects;
* die or otherwise lose when defeat conditions are met.

The player is primarily an observer during battles.

The first version should support one-versus-one combat. The architecture may later support teams or larger battles, but that should not slow down the MVP.

The system should not be designed around strict balance.

Extremely strong, strange, or unfair abilities are allowed.

The appeal comes from seeing how generated concepts interact.

⸻

Ability Design System

Importance

The ability system is one of the most important parts of the project.

It should receive very high architectural and development priority.

The long-term objective is to support a sufficiently comprehensive library of reusable effects and rules so that the system can approximate the abilities and passive traits of most well-known fictional characters.

The AI should generally create abilities by combining existing gameplay primitives rather than generating arbitrary custom code for every character.

The system should be expressive enough to represent:

* standard attacks;
* projectiles;
* melee attacks;
* area damage;
* damage over time;
* healing;
* shields;
* buffs;
* debuffs;
* summons;
* transformations;
* movement abilities;
* teleports;
* crowd control;
* environmental effects;
* rule-changing zones;
* time manipulation;
* conditional passives;
* death-triggered effects;
* resource systems;
* chained effects;
* highly unbalanced fictional powers.

⸻

Ability Composition Model

An ability should be constructed from reusable components.

A conceptual ability may contain:

* trigger;
* targeting rule;
* shape;
* range;
* duration;
* effect list;
* condition list;
* cost;
* cooldown;
* execution sequence;
* area rules;
* interruption rules;
* cleanup behavior;
* visual representation.

For example:

“Throw a fireball that explodes and burns nearby enemies.”

This may be composed from:

* trigger: active cast;
* targeting: enemy position;
* delivery: projectile;
* impact effect: direct damage;
* impact area: radial area;
* secondary effect: burning status;
* burning behavior: damage over time;
* visuals: projectile and fire particles.

The ability system should favor composition over one-off implementations.

⸻

Core Effect Categories

The system should gradually build a broad library of reusable effects.

Damage Effects

Examples:

* instant damage;
* damage over time;
* percentage-health damage;
* missing-health damage;
* current-health damage;
* execute below threshold;
* armor-piercing damage;
* shield damage;
* reflected damage;
* delayed damage;
* repeated damage;
* chained damage;
* shared damage;
* redirected damage.

Healing and Protection

Examples:

* instant healing;
* healing over time;
* shields;
* temporary invulnerability;
* damage reduction;
* damage immunity by type;
* death prevention;
* resurrection;
* life steal;
* damage absorption;
* shared health;
* temporary extra health.

Movement Effects

Examples:

* dash;
* teleport;
* knockback;
* pull;
* leap;
* charge;
* forced movement;
* movement lock;
* flight;
* hovering;
* phasing;
* position swap;
* return to previous position.

Crowd Control

Examples:

* stun;
* root;
* slow;
* silence;
* disarm;
* fear;
* taunt;
* sleep;
* freeze;
* confusion;
* charm;
* banishment;
* suspension;
* ability lock;
* forced targeting.

Stat Modification

Examples:

* attack increase;
* defense increase;
* speed increase;
* range increase;
* cooldown reduction;
* size modification;
* regeneration;
* accuracy modification;
* critical chance;
* damage amplification;
* damage suppression;
* resistance modification.

Summoning and Creation

Examples:

* summon units;
* create clones;
* create projectiles;
* create barriers;
* create traps;
* create terrain;
* create temporary objects;
* spawn hazards;
* summon a weapon;
* summon a companion;
* duplicate an ability.

Transformation

Examples:

* change model;
* change scale;
* replace ability set;
* replace stats;
* enter an empowered state;
* enter a defensive form;
* transform at low health;
* transform after a timer;
* transform after satisfying a condition.

Time Effects

Examples:

* slow time in an area;
* accelerate time;
* stop time globally;
* stop time within a region;
* delay incoming effects;
* repeat a previous action;
* rewind position;
* rewind health;
* reduce or extend durations;
* suspend projectiles;
* pause selected entities while others continue.

Time manipulation may be intentionally unfair.

The architecture should support such effects without requiring every ability to be hard-coded separately.

⸻

Rule Zones and Domains

The ability system must support persistent areas that apply special rules.

These areas may be called:

* zones;
* domains;
* fields;
* arenas;
* barriers;
* environmental effects;
* rule regions.

A zone may have:

* a center;
* a shape;
* a radius or dimensions;
* a duration;
* an owner;
* valid targets;
* entry behavior;
* exit behavior;
* periodic effects;
* visual representation;
* custom combat rules.

Possible zone rules include:

* damage all enemies inside;
* heal allies inside;
* slow time inside;
* stop time inside;
* prevent enemies from leaving;
* prevent teleportation;
* increase the owner’s abilities;
* disable enemy abilities;
* force attacks to hit;
* redirect projectiles;
* change gravity;
* alter movement;
* apply a permanent or repeating status;
* create destructible boundaries;
* end when the owner dies;
* end when a barrier is broken.

⸻

Example: Domain Expansion

An ability inspired by a domain expansion should not require an entirely unique system.

It should be created from general-purpose components.

Example composition:

* create a persistent zone;
* define a circular or enclosed region;
* apply area damage over time;
* apply additional rules while entities remain inside;
* prevent targets from leaving normally;
* optionally create a destructible boundary;
* allow escape only if the boundary is broken;
* amplify the caster’s abilities;
* optionally guarantee certain attacks;
* end after a duration, caster death, or barrier destruction.

The exact implementation may vary by character, but all versions should be composed from reusable zone and rule primitives.

⸻

Example: Regional Time Stop

A time-stop ability may be composed from:

* create a persistent zone;
* identify affected entities;
* pause movement;
* pause ability execution;
* pause cooldown progression;
* pause animation or use a frozen visual state;
* optionally pause projectiles;
* allow the caster or selected allies to continue acting;
* restore entities when the duration ends or the zone is destroyed.

The system should permit highly unbalanced implementations because fictional accuracy and experimentation are more important than competitive fairness.

⸻

Passive Ability System

Passive abilities should use the same compositional philosophy.

A passive may respond to events such as:

* battle start;
* taking damage;
* dealing damage;
* using an ability;
* enemy entering range;
* health crossing a threshold;
* shield breaking;
* killing an enemy;
* receiving a status;
* entering a zone;
* leaving a zone;
* dying;
* another unit dying;
* time elapsed;
* cooldown completed.

Examples:

* become stronger below 30% health;
* revive once after death;
* reflect projectiles while shielded;
* freeze nearby enemies when damaged;
* summon a clone after losing half health;
* become invisible while not attacking;
* stop time briefly after taking lethal damage;
* gain permanent strength after each kill.

Passive effects should generally be built from:

* event triggers;
* conditions;
* target selection;
* effect sequences;
* limits;
* cooldowns;
* counters;
* state variables.

⸻

Ability Generation Process

The AI should not directly generate unrestricted runtime code for every ability.

A safer and more reliable process is:

1. Interpret the character description.
2. Extract semantic traits.
3. Map traits to gameplay concepts.
4. Select known ability templates or effect primitives.
5. Combine them into active and passive abilities.
6. Validate that the generated composition is structurally valid.
7. Convert the composition into runtime gameplay data.
8. Spawn and test the battle-ready character.

Example:

Description:

“A swordsman who cuts through space.”

Possible interpretation:

* melee fighter;
* high damage;
* spatial theme;
* long-range slash;
* teleport;
* armor-piercing attack;
* temporary zone that slices enemies inside.

The system should generate these abilities from reusable components rather than creating a custom C# script for that character.

⸻

Ability System Requirements

The ability architecture should support:

* reusable effect primitives;
* nested effects;
* effect sequencing;
* delayed effects;
* repeated effects;
* conditional effects;
* event-driven effects;
* persistent state;
* area-based rules;
* entity filtering;
* stacking rules;
* duration handling;
* dispelling;
* interruption;
* cancellation;
* ownership;
* source tracking;
* target tracking;
* cleanup when an entity dies;
* cleanup when a scene ends;
* serialization;
* AI-generated configuration;
* validation before runtime.

The system should be data driven wherever practical.

Unity-specific presentation should remain separate from core gameplay logic where possible.

⸻

Ability Validation

Because abilities may be AI-generated, every generated ability should pass validation before use.

Validation should check:

* required fields;
* supported effect types;
* valid targets;
* valid ranges;
* valid durations;
* valid conditions;
* valid references;
* recursive or cyclic definitions;
* impossible execution sequences;
* unsupported combinations;
* missing cleanup behavior;
* potentially infinite loops;
* excessively large spawn counts;
* excessively frequent repeated effects;
* invalid zone ownership;
* effects that reference destroyed entities.

The MVP does not need perfect balancing validation.

It does need structural and runtime safety validation.

⸻

AI Combat Behavior

The AI controlling a generated character should initially remain simple.

It should use generated metadata such as:

* preferred combat range;
* aggression;
* movement type;
* target priority;
* ability priority;
* retreat threshold;
* casting conditions.

The first version may use straightforward rules:

* approach the enemy if out of range;
* use the highest-priority valid ability;
* use basic attacks when no ability is available;
* avoid or enter zones based on simple utility rules;
* stop acting when defeated.

Advanced personality simulation is unnecessary.

Combat behavior exists only to make generated abilities function in battle.

⸻

Technical Direction

The project is being built in Unity.

Preferred principles:

* modular architecture;
* data-driven character definitions;
* data-driven ability definitions;
* reusable effect components;
* minimal coupling;
* testable gameplay logic;
* clear separation between simulation and presentation;
* deterministic behavior where practical;
* simple systems that can expand later.

Gameplay systems should not depend on specific character models.

Visual models should act as interchangeable representations of gameplay definitions.

⸻

Recommended System Separation

The project should distinguish between:

Character Concept

The original natural-language description and extracted semantic tags.

Character Definition

The generated gameplay data, including:

* stats;
* abilities;
* passives;
* behavior;
* visual requirements.

Visual Representation

The selected or assembled 3D model, materials, accessories, effects, scale, and animations.

Battle Runtime

The instantiated combat entity operating inside the scene.

This separation allows the gameplay system to function even when visual generation remains approximate.

⸻

Asset Strategy

The MVP should use existing free or inexpensive assets whenever possible.

Asset selection should prioritize:

* readability;
* modularity;
* consistent scale;
* simple licensing;
* Unity compatibility;
* low integration effort;
* broad reuse across many generated characters.

Perfect stylistic consistency is not required.

Assets should be managed through semantic tags, such as:

* humanoid;
* creature;
* armored;
* robotic;
* undead;
* flying;
* aquatic;
* giant;
* small;
* fire;
* ice;
* lightning;
* magic;
* sword;
* ranged;
* cute;
* low-poly.

The generator can use these tags to select an approximate visual representation.

⸻

Current Development Priorities

Development priority should be:

1. Establish a minimal battle scene.
2. Create a generic battle-ready character architecture.
3. Support two characters fighting automatically.
4. Build the foundational ability-effect system.
5. Build active and passive ability composition.
6. Build persistent zones and rule-changing effects.
7. Add structural validation for generated abilities.
8. Connect natural-language character descriptions to gameplay definitions.
9. Connect gameplay definitions to approximate 3D representations.
10. Automate the full description-to-battle pipeline.
11. Improve visual variety and clarity.
12. Add sound effects and presentation polish later.

The ability system and the end-to-end battle-generation loop should receive substantially more attention than story, personality, or visual accuracy.

⸻

First Playable Milestone

The first playable milestone should include:

* one battle scene;
* two spawn locations;
* one reusable character prefab or runtime character structure;
* basic movement;
* basic targeting;
* health and death;
* basic attacks;
* cooldown handling;
* a small initial library of active effects;
* a small initial library of passive triggers;
* at least one persistent area effect;
* two manually defined test characters;
* automatic one-versus-one combat.

The next milestone should replace manually defined characters with generated character definitions.

Visual assembly may initially use placeholder models.

⸻

Success Criteria

The prototype is successful if a player can:

* enter two character descriptions;
* generate two recognizable approximate characters;
* see those characters receive appropriate stats and abilities;
* place them into a battle scene;
* watch them fight automatically;
* recognize how their descriptions influenced the battle;
* immediately want to try another matchup.

The prototype does not need to be polished.

It needs to demonstrate that natural-language character concepts can become interesting battle-ready entities.

⸻

Development Philosophy

Reach the first testable battle as quickly as possible.

Do not build unrelated systems before the core loop works.

Use placeholders freely.

Approximate visuals instead of pursuing perfect models.

Prefer reusable gameplay primitives over character-specific scripts.

Prioritize ability expressiveness over competitive balance.

Allow absurd, unfair, and surprising powers.

Build the smallest implementation that can later expand into a broad compositional ability system.

Whenever there is a choice between:

* visual polish and battle functionality;
* lore and gameplay;
* exact resemblance and recognizable approximation;
* balance and expressive abilities;
* broad menus and a complete generation-to-battle loop;

choose the option that reaches a working generated battle sooner.