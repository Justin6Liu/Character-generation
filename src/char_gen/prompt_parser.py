from __future__ import annotations

import re
from typing import Dict, List, Set, Tuple

from .models import PromptSemanticSpec


TAG_KEYWORDS: Dict[str, List[str]] = {
    "frost": ["frost", "ice", "frozen", "snow"],
    "demon": ["demon", "infernal", "oni", "devil"],
    "samurai": ["samurai", "ronin"],
    "cyberpunk": ["cyberpunk", "neon", "cyber", "augmented"],
    "frog": ["frog", "toad", "amphibian"],
    "wizard": ["wizard", "mage", "sorcerer"],
    "angelic": ["angelic", "angel", "holy", "divine"],
    "knight": ["knight", "paladin"],
    "heavy": ["giant", "heavy", "massive"],
    "hammer": ["hammer", "maul"],
    "katana": ["katana"],
    "staff": ["staff"],
    "shield": ["shield"],
    "glow": ["glow", "glowing", "radiant"],
}

BODY_HINTS: Dict[str, List[str]] = {
    "body_demon_large_01": ["heavy", "demon"],
    "body_frog_mage_01": ["frog", "wizard", "cyberpunk"],
    "body_knight_medium_01": ["knight", "samurai", "angelic"],
}

WEAPON_HINTS: Dict[str, List[str]] = {
    "weapon_hammer_giant_01": ["hammer", "heavy"],
    "weapon_katana_crystal_01": ["samurai", "katana", "frost"],
    "weapon_staff_arcane_01": ["wizard", "staff"],
    "weapon_shield_wood_01": ["shield"],
}

EFFECT_HINTS: Dict[str, List[str]] = {
    "vfx_snow_particles": ["frost"],
    "vfx_blue_glow": ["frost", "glow"],
    "vfx_holy_glow": ["angelic", "glow"],
    "vfx_neon_sparks": ["cyberpunk", "glow"],
}

MATERIAL_HINTS: Dict[str, List[str]] = {
    "mat_frost_blue": ["frost"],
    "mat_holy_gold": ["angelic", "knight"],
    "mat_neon_steel": ["cyberpunk"],
    "mat_arcane_cloth": ["wizard"],
    "mat_infernal_bone": ["demon"],
}


def normalize_prompt(prompt: str) -> str:
    return re.sub(r"\s+", " ", prompt.strip().lower())


def extract_tags(prompt: str) -> Set[str]:
    normalized = normalize_prompt(prompt)
    tags: Set[str] = set()
    for tag, keywords in TAG_KEYWORDS.items():
        if any(keyword in normalized for keyword in keywords):
            tags.add(tag)
    return tags


def _ordered_matches(normalized: str, hint_map: Dict[str, List[str]]) -> List[str]:
    matches: List[Tuple[int, str]] = []
    for item_id, keywords in hint_map.items():
        indices = [normalized.find(keyword) for keyword in keywords if keyword in normalized]
        if indices:
            matches.append((min(indices), item_id))
    matches.sort(key=lambda item: (item[0], item[1]))
    return [item_id for _, item_id in matches]


def parse_prompt(prompt: str) -> PromptSemanticSpec:
    normalized = normalize_prompt(prompt)
    tags = sorted(extract_tags(normalized))

    return PromptSemanticSpec(
        original_prompt=prompt,
        normalized_prompt=normalized,
        tags=tags,
        requested_weapon_ids=_ordered_matches(normalized, WEAPON_HINTS),
        requested_effect_ids=_ordered_matches(normalized, EFFECT_HINTS),
        requested_material_ids=_ordered_matches(normalized, MATERIAL_HINTS),
        requested_body_ids=_ordered_matches(normalized, BODY_HINTS),
    )
