from __future__ import annotations

import hashlib
import json
import random
from typing import Optional

from .asset_registry import AssetRegistry
from .models import CharacterConfig, StatProfile
from .prompt_parser import parse_prompt
from .resolver import (
    select_animation_set,
    select_body_base,
    select_material,
    select_palette,
    select_vfx,
    selected_asset_ids,
    build_attachment_plan,
    validate_character_config,
)


def seed_from_prompt(prompt: str) -> int:
    digest = hashlib.sha256(prompt.strip().lower().encode("utf-8")).hexdigest()
    return int(digest[:8], 16)


def _clamp(value: float, minimum: float, maximum: float) -> float:
    return max(minimum, min(maximum, value))


def generate_stats(tags: list[str], rng: random.Random) -> StatProfile:
    hp = 100
    speed = 1.0
    attack = 20

    if "heavy" in tags or "knight" in tags:
        hp += 35
        speed -= 0.15
    if "demon" in tags:
        hp += 20
        attack += 8
    if "angelic" in tags:
        hp += 10
        attack += 4
    if "wizard" in tags:
        attack += 10
        hp -= 10
    if "frog" in tags:
        speed += 0.1
        hp -= 5
    if "samurai" in tags:
        attack += 7
        speed += 0.05
    if "frost" in tags:
        attack += 4

    hp += rng.randint(-5, 10)
    speed += rng.uniform(-0.05, 0.05)
    attack += rng.randint(-2, 3)

    return StatProfile(
        hp=int(_clamp(hp, 60, 250)),
        speed=round(_clamp(speed, 0.55, 1.5), 2),
        attack=int(_clamp(attack, 8, 80)),
    )


def generate_character(prompt: str, registry: AssetRegistry, seed: Optional[int] = None) -> CharacterConfig:
    spec = parse_prompt(prompt)
    final_seed = seed if seed is not None else seed_from_prompt(prompt)
    rng = random.Random(final_seed)

    body_base = select_body_base(registry, spec.requested_body_ids, spec.tags)
    material = select_material(registry, spec.requested_material_ids, spec.tags)
    palette = select_palette(registry, material, spec.tags)
    attachments = build_attachment_plan(registry, body_base, spec.tags, spec.requested_weapon_ids)
    animation_set = select_animation_set(registry, body_base, attachments)
    vfx_ids = select_vfx(registry, spec.requested_effect_ids, spec.tags, material)
    stats = generate_stats(spec.tags, rng)

    selected_tags = set(spec.tags)
    for asset_id in selected_asset_ids(body_base, attachments, material, palette, vfx_ids, animation_set):
        selected_tags.update(registry.require(asset_id).tags)

    config = CharacterConfig(
        prompt=prompt,
        seed=final_seed,
        body_family=body_base.body_family or "unknown",
        skeleton=body_base.skeleton or "unknown",
        body_base=body_base.id,
        attachments=attachments,
        material_theme=material.id,
        palette=palette.id,
        vfx=vfx_ids,
        animation_set=animation_set.id,
        stats=stats,
        gameplay_tags=sorted(selected_tags),
    )
    validate_character_config(config, registry)
    return config


def config_to_json(config: CharacterConfig) -> str:
    return json.dumps(config.to_dict(), indent=2, sort_keys=True)
