# AI-Assisted Sandbox Battle Simulator Research Brief

Date: 2026-05-22

## Executive Summary

Your core direction is correct: do not make fully arbitrary AI-generated character meshes the center of the runtime pipeline.

For a TABS/Spore/roguelite-style sandbox battle game, the practical path is:

1. Use a small set of stylized humanoid base bodies with shared topology and one or two shared rigs.
2. Use text prompts only to produce a structured character spec.
3. Assemble the final unit from modular parts, materials, decals, VFX, and gameplay tags.
4. Use AI selectively for offline or asynchronous asset styling:
   - texture generation
   - emblem/decal generation
   - surface pattern generation
   - material suggestions
   - flavor text and gameplay trait synthesis
5. Keep simulation deterministic at the gameplay layer, with physics treated as a controlled presentation system rather than an unconstrained emergent solver.

This gives you:

- consistent deformation and animation reuse
- low runtime cost
- multiplayer-friendly replication
- predictable content moderation and balance hooks
- much better production scalability than text-to-full-character 3D

## What AI Should And Should Not Do

### Good AI responsibilities

- Parse prompts into semantic tags and config fields
- Generate texture variants for fixed UV layouts
- Generate decals, symbols, cloth patterns, emissives, and masks
- Suggest accessory loadouts from a curated catalog
- Produce gameplay traits from a controlled ruleset
- Produce portraits, cards, thumbnails, and codex art

### Bad AI responsibilities for this game

- Generate arbitrary final runtime humanoid topology
- Generate unique skeletons per unit
- Generate animation-ready production rigs at scale
- Generate per-match heavy inference assets
- Decide gameplay values without constraint or schema validation

## Recommended System Architecture

### Layer 1: Controlled Asset Grammar

Build a library of:

- `body_base`: small, medium, bulky, lanky, frog-humanoid, demon-humanoid
- `head_shapes`: knight helm, frog face, skull, oni mask, angel face
- `attachment_slots`: head, face, back, shoulders, hip, chest, hands
- `attachments`: horns, halo, visor, cape, wings, hat, backpack, pauldrons
- `weapons`: hammer, katana, staff, spear, rifle, shield
- `materials`: steel, bone, cloth, leather, ice, neon, gold
- `fx`: frost aura, sparks, holy glow, smoke, poison drip
- `anim_sets`: humanoid melee, heavy hammer, caster, spear, gunner

Everything the generator emits must resolve into this grammar.

### Layer 2: Prompt Understanding

The LLM converts a user prompt into:

- archetype tags
- silhouette goals
- material/style goals
- weapon class
- mobility/behavior hints
- rarity/fantasy intensity
- explicit negatives

Example input:

`"angelic knight with giant hammer"`

Example interpretation:

- archetypes: `angelic`, `knight`, `heavy_melee`
- body: `medium_tall_humanoid`
- headgear: `closed_helm`
- back_attachment: `wings_feathered_large`
- weapon: `hammer_2h_giant`
- materials: `steel_polished`, `white_cloth`, `gold_trim`
- fx: `holy_glow`
- palette: `white`, `gold`, `silver`, `pale_blue`
- gameplay tags: `tank`, `slow_swing`, `knockback`, `morale_aura`

### Layer 3: Constraint Solver

Add a validation pass before assembly:

- resolve slot conflicts
- enforce skeleton compatibility
- clamp polygon/attachment budgets
- map unsupported concepts to nearest valid style
- enforce gameplay caps

This is the layer that turns "creative" into "shippable."

### Layer 4: Procedural Assembly

Assembler responsibilities:

- choose base mesh
- attach modular meshes by named sockets
- swap material instances
- apply color palette and masks
- enable particle systems
- assign animation set
- generate gameplay component bundle

### Layer 5: AI-Assisted Surface Styling

Use AI after the geometry decision, not before it.

Best uses:

- UV texture generation for predefined meshes
- mask-conditioned recolors
- emblem generation
- banner/cloth/pattern generation
- toon ramp or stylized normal/emissive variations

### Layer 6: Runtime Gameplay Representation

The generated unit at runtime should reduce to:

- asset references
- seed
- color/material parameters
- attachment ids
- weapon id
- VFX ids
- stats/behavior tags

Do not replicate generated geometry blobs in live matches unless you later prove a strong need.

## Why This Beats Full AI Character Generation

### Rigging and animation consistency

Adobe states Mixamo's auto-rigger and animation library are for bipedal humanoids only, and it lists common failure cases including wings, extra appendages, large props, asymmetry, and messy meshes. That is exactly why a shared-topology modular system is safer for a battle sandbox.

### Better visual variance per unit-cost

Players usually perceive variation from silhouette, palette, props, VFX, and behavior more than from arbitrary topology differences.

### Better networking and simulation

A battle sandbox needs thousands of state updates over time. Replicating stable ids and parameterized configs is radically cheaper than replicating bespoke mesh data and per-asset runtime fixes.

### Better content pipeline

You can QA and optimize each module once:

- LODs
- collision proxies
- rig behavior
- material masks
- animation clipping

## Assessment Of Relevant Technologies

### 1. Hunyuan3D / Hunyuan3D-Paint

Most relevant use:

- offline exploration
- concept mesh generation
- texturing handcrafted or generated meshes

Why it matters:

- The official repo describes a two-stage pipeline that separates shape generation from texture synthesis.
- It explicitly supports texture synthesis for generated or handcrafted meshes.
- The current repo shows active 2025 updates, including Hunyuan3D 2.1 and texture-related releases.

Recommendation:

- Use it for concept exploration and texture experiments.
- Do not depend on it for your core runtime humanoid generation loop.

### 2. TEXGen

Most relevant use:

- high-quality UV texture generation for fixed meshes

Why it matters:

- TEXGen targets direct high-resolution UV texture generation guided by text or images.
- That aligns well with your "fixed mesh, variable surface style" strategy.

Recommendation:

- Strong research candidate for offline texture baking.
- Especially useful if you standardize UV layouts across modular gear families.

### 3. Point-UV Diffusion

Most relevant use:

- research reference for mesh-consistent texture synthesis

Why it matters:

- It is explicitly designed for 3D-consistent texture generation on meshes through UV-space generation.

Recommendation:

- Good conceptual foundation.
- Likely more valuable as inspiration or benchmark than as your first production integration.

### 4. TRELLIS

Most relevant use:

- ideation, prop generation, one-off stylized accessories, and R&D

Why it matters:

- TRELLIS is a versatile 3D generation system with multiple output representations.
- Its own repo notes that text-to-3D is better approached by first generating images, then using image-conditioned 3D generation.

Recommendation:

- Useful for generating props or exploratory content libraries.
- Not ideal as the primary generator for battle-ready humanoids with shared animation constraints.

### 5. Meshy / Tripo

Most relevant use:

- fast external prototyping
- asset exploration
- prop generation
- API-driven content experiments

Why they matter:

- Meshy exposes text-to-3D as a preview-then-refine workflow and also exposes rigging, animation, retexture, and engine plugin surfaces in its docs.
- Tripo exposes text/image/multiview generation with optional textures, PBR maps, face limits, low-poly optimization, remeshing, and segmentation parameters.

Recommendation:

- Use these to quickly test player-facing creative loops.
- Prefer them for props, accessories, or art exploration, not authoritative runtime humanoid bodies.

### 6. Mixamo / AccuRig

Most relevant use:

- bootstrapping animation reuse
- validating rig assumptions
- speeding up early pipeline work

Why they matter:

- Mixamo remains useful if your characters stay within biped humanoid constraints.
- AccuRig is explicitly positioned for bringing meshes to life for cartoon characters and digital human avatars.

Recommendation:

- Very good for early prototyping.
- Long term, move toward one internal rig standard and retarget external motions into that standard.

### 7. UniRig / RigAnything

Most relevant use:

- research for future automation
- handling nonstandard creatures later

Recommendation:

- Important to track, but not necessary for your first shipped architecture.
- Your first milestone should avoid needing automatic rigging entirely.

## Prototype Strategy

### Phase 1: No AI Geometry At Runtime

Build:

- 3 to 5 humanoid bases
- 30 to 60 modular attachments
- 10 to 20 weapons
- 6 to 10 material families
- 6 gameplay archetypes
- 1 shared humanoid rig
- 3 to 5 animation sets

User flow:

1. Prompt in
2. LLM returns config JSON
3. Constraint pass resolves conflicts
4. Procedural assembler builds unit
5. Unit enters battle sim

This is the correct MVP.

### Phase 2: AI Surface Generation

Add:

- AI emblem generation
- cloth/banner pattern generation
- texture variants for armor/skin/robes
- stylized emissive maps

Run generation:

- offline
- on save
- in background jobs

Not per frame, and ideally not blocking the match.

### Phase 3: AI Prop And Accessory Expansion

Add:

- AI-assisted prop ideation
- one-click cleanup/remesh/re-topology review
- import into the curated modular library after approval

This makes AI a content multiplier for developers rather than a fragile runtime dependency.

### Phase 4: Limited Non-Humanoid Expansion

Only after the humanoid pipeline is stable:

- frog-humanoid
- skeleton variants
- demon variants
- squat goblin variants

Still keep shared rig families. Do not jump straight to arbitrary creatures.

## Character Config Schema

```json
{
  "id": "unit_angelic_knight_001",
  "prompt": "angelic knight with giant hammer",
  "base_body": "humanoid_medium_tall",
  "rig_family": "humanoid_a",
  "anim_set": "heavy_melee",
  "slots": {
    "head": "helm_closed_knight_01",
    "back": "wings_feathered_large_01",
    "shoulders": "pauldrons_knight_02",
    "chest": "tabard_holy_01",
    "hands": null,
    "face": null,
    "hip": "belt_guard_01"
  },
  "weapon": {
    "primary": "hammer_giant_01",
    "secondary": null
  },
  "materials": {
    "body": "cloth_white_clean",
    "armor": "metal_polished_silver",
    "trim": "metal_gold_bright",
    "weapon": "metal_hammer_holy"
  },
  "palette": {
    "primary": "#F4F1E8",
    "secondary": "#C9A64B",
    "accent": "#A8D8FF",
    "shadow": "#5B6270"
  },
  "effects": [
    "fx_holy_glow_soft",
    "fx_hammer_impact_gold"
  ],
  "gameplay_tags": [
    "tank",
    "slow",
    "knockback",
    "morale_aura"
  ],
  "stats": {
    "hp": 180,
    "move_speed": 2.8,
    "attack_rate": 0.65,
    "damage": 42,
    "mass_class": "heavy"
  },
  "generation": {
    "seed": 4819201,
    "style": "stylized_cartoon_lowpoly",
    "validation_profile": "pvp_safe_v1"
  }
}
```

## Prompt Parsing Design

Use a two-stage semantic parser:

### Stage A: Extract

Extract:

- species/class
- cultural/fantasy motifs
- emotional tone
- weapon intent
- movement fantasy
- material cues
- color cues

### Stage B: Ground

Map extracted semantics into:

- allowed body families
- allowed slot items
- allowed material families
- allowed VFX packages
- allowed stat templates

This avoids freeform hallucinated outputs like:

- nonexistent armor pieces
- impossible skeleton requests
- unsupported weapon classes

## Gameplay Generation Guidance

Treat gameplay generation as controlled composition, not open-ended invention.

Recommended method:

1. Prompt parser emits semantic tags.
2. Tags map to one or more archetype templates.
3. Archetype templates provide bounded stat ranges.
4. A balancing layer clamps final values.

Example:

- `frost demon samurai`
  - archetypes: `ice`, `demon`, `duelist`
  - behavior package: aggressive melee
  - passive: chill buildup
  - tradeoff: high burst, medium armor, low morale aura

This gives expressive outcomes without breaking balance.

## Major Risks

### Risk 1: Over-promising prompt freedom

If the prompt implies arbitrary morphology, user expectations will exceed what the asset grammar supports.

Mitigation:

- communicate "inspired by" generation
- show resolved tags/config before finalizing
- provide editable options after parsing

### Risk 2: Asset combinatorics explosion

Too many unrestricted modules create clipping, ugly silhouettes, and QA burden.

Mitigation:

- use slot compatibility matrices
- use per-body whitelist tables
- use rarity tiers and theme bundles

### Risk 3: Network and determinism drift

Physics-heavy games become unstable if gameplay authority depends on unconstrained simulation details.

Mitigation:

- server-authoritative outcomes
- deterministic stat/config generation from seeds
- simplified collision and mass classes
- treat ragdolls and some chaos as presentational where needed

### Risk 4: AI art style inconsistency

AI-generated textures can drift away from your house style.

Mitigation:

- fixed palette rules
- texture post-processing
- mask-based recoloring
- model prompts tuned around the art bible

## Best First Build

If starting this month, build exactly this:

1. Blender-authored modular low-poly humanoid kit
2. Shared rig and a small retargeted animation library
3. JSON character schema
4. LLM prompt-to-config parser
5. Constraint/validation layer
6. In-engine procedural assembler
7. Optional offline texture generation path

Skip for now:

- runtime AI mesh generation
- arbitrary creature rigging
- full text-to-animation generation
- automatic topology generation for multiplayer units

## Immediate Next Steps

1. Define your canonical rig family and socket naming convention.
2. Define your first 6 archetypes and first 40 modular assets.
3. Define the JSON schema and validation rules.
4. Build a prompt parser that targets only this schema.
5. Assemble 20 test prompts and measure coverage/failure cases.
6. Add texture-generation experiments only after the assembly pipeline works reliably.

## Sources

- Hunyuan3D official repo: https://github.com/Tencent-Hunyuan/Hunyuan3D-2
- TRELLIS official repo: https://github.com/microsoft/TRELLIS
- Adobe Mixamo FAQ: https://helpx.adobe.com/si/creative-cloud/faq/mixamo-faq.html
- Reallusion AccuRig: https://www.reallusion.com/auto-rig/accurig/
- Meshy Text to 3D API docs: https://docs.meshy.ai/en/api/text-to-3d
- Tripo API docs: https://www.3daistudio.com/Platform/API/Documentation/3d-generation/tripo
- Point-UV Diffusion paper: https://arxiv.org/abs/2308.10490
- TEXGen paper: https://arxiv.org/abs/2411.14740
- UniRig paper: https://arxiv.org/abs/2504.12451
