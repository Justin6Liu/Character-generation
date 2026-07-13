from __future__ import annotations

from typing import Dict, List, Optional, Sequence, Set

from .asset_registry import AssetRegistry
from .models import AssetDefinition, AssetType, CharacterConfig, SlotName, ValidationError, ValidationIssue


def choose_requested_or_best(
    registry: AssetRegistry,
    requested_ids: List[str],
    fallback_assets: List[AssetDefinition],
    tags: List[str],
) -> Optional[AssetDefinition]:
    for asset_id in requested_ids:
        asset = registry.get(asset_id)
        if asset is not None:
            return asset
    scored = registry.score_by_tags(fallback_assets, tags)
    return scored[0][2] if scored and scored[0][0] > 0 else None


def select_body_base(registry: AssetRegistry, requested_body_ids: List[str], tags: List[str]) -> AssetDefinition:
    bodies = registry.list_by_type(AssetType.BODY_BASE)
    body = choose_requested_or_best(registry, requested_body_ids, bodies, tags)
    if body is None:
        raise ValueError("No compatible body base found.")
    return body


def select_material(registry: AssetRegistry, requested_material_ids: List[str], tags: List[str]) -> AssetDefinition:
    materials = registry.list_by_type(AssetType.MATERIAL)
    material = choose_requested_or_best(registry, requested_material_ids, materials, tags)
    if material is None:
        raise ValueError("No compatible material theme found.")
    return material


def select_palette(registry: AssetRegistry, material: AssetDefinition, tags: List[str]) -> AssetDefinition:
    if material.linked_palette_id:
        return registry.require(material.linked_palette_id)
    palettes = registry.list_by_type(AssetType.PALETTE)
    palette = choose_requested_or_best(registry, [], palettes, tags)
    if palette is None:
        raise ValueError("No compatible palette found.")
    return palette


def selected_asset_ids(
    body_base: AssetDefinition,
    attachments: Dict[str, List[str]],
    material: AssetDefinition,
    palette: AssetDefinition,
    vfx_ids: List[str],
    animation_set: AssetDefinition,
) -> List[str]:
    ids = [body_base.id, material.id, palette.id, animation_set.id]
    for slot_assets in attachments.values():
        ids.extend(slot_assets)
    ids.extend(vfx_ids)
    return ids


def has_slot_conflict(asset: AssetDefinition, used_slots: Set[str]) -> bool:
    return asset.slot in used_slots or any(conflict in used_slots for conflict in asset.conflicts_with_slots)


def has_tag_conflict(asset: AssetDefinition, selected_tags: Set[str]) -> bool:
    return any(tag in selected_tags for tag in asset.conflicts_with_tags)


def build_attachment_plan(registry: AssetRegistry, body_base: AssetDefinition, tags: List[str], requested_weapon_ids: List[str]) -> Dict[str, List[str]]:
    attachments: Dict[str, List[str]] = {
        SlotName.HEAD_ATTACHMENT.value: [],
        SlotName.RIGHT_HAND_ATTACHMENT.value: [],
        SlotName.LEFT_HAND_ATTACHMENT.value: [],
        SlotName.BACK_ATTACHMENT.value: [],
    }
    available_sockets = set(body_base.provides_sockets)
    selected_tags = set(body_base.tags) | set(tags)
    used_slots: Set[str] = set()

    slot_preferences = [
        (SlotName.HEAD_ATTACHMENT.value, ["helmet", "horned", "angelic"], None),
        (SlotName.BACK_ATTACHMENT.value, ["wings", "cape", "backpack", "frost"], None),
        (SlotName.RIGHT_HAND_ATTACHMENT.value, ["weapon", "melee", "staff", "hammer", "samurai", "wizard"], requested_weapon_ids),
        (SlotName.LEFT_HAND_ATTACHMENT.value, ["shield", "defense", "knight"], None),
    ]

    for slot_name, preferred_tags, requested_ids in slot_preferences:
        candidates = registry.find_assets(
            asset_type=AssetType.ATTACHMENT,
            slot=slot_name,
            body_family=body_base.body_family,
            skeleton=body_base.skeleton,
        )

        valid_candidates: List[AssetDefinition] = []
        for asset in candidates:
            if asset.requires_sockets and not set(asset.requires_sockets).issubset(available_sockets):
                continue
            if asset.attach_to_socket and asset.attach_to_socket not in available_sockets:
                continue
            if asset.requires_tags and not set(asset.requires_tags).issubset(selected_tags):
                continue
            if has_slot_conflict(asset, used_slots):
                continue
            if has_tag_conflict(asset, selected_tags):
                continue
            direct_score = len(selected_tags & set(asset.tags))
            category_score = len(set(preferred_tags) & set(asset.tags))
            score = direct_score + category_score
            if direct_score > 0 and score > 0:
                valid_candidates.append(asset)

        chosen = choose_requested_or_best(registry, requested_ids or [], valid_candidates, list(selected_tags | set(preferred_tags)))
        if chosen is None:
            continue

        attachments[slot_name].append(chosen.id)
        used_slots.add(chosen.slot)
        selected_tags.update(chosen.tags)
        available_sockets.update(chosen.provides_sockets)

    return attachments


def select_vfx(registry: AssetRegistry, requested_effect_ids: List[str], tags: List[str], material: AssetDefinition) -> List[str]:
    selected: List[str] = []
    for asset_id in requested_effect_ids + material.effect_bias:
        asset = registry.get(asset_id)
        if asset and asset.type == AssetType.VFX and asset_id not in selected:
            selected.append(asset_id)

    if selected:
        return selected

    scored = registry.score_by_tags(registry.list_by_type(AssetType.VFX), tags)
    return [scored[0][2].id] if scored and scored[0][0] > 0 else []


def select_animation_set(registry: AssetRegistry, body_base: AssetDefinition, attachments: Dict[str, List[str]]) -> AssetDefinition:
    right_hand_ids = attachments.get(SlotName.RIGHT_HAND_ATTACHMENT.value, [])
    left_hand_ids = attachments.get(SlotName.LEFT_HAND_ATTACHMENT.value, [])
    style = None

    for asset_id in right_hand_ids + left_hand_ids:
        asset = registry.require(asset_id)
        if asset.animation_style:
            style = asset.animation_style
            break

    if style is None:
        style = "unarmed"

    candidates = [
        asset
        for asset in registry.list_by_type(AssetType.ANIMATION_SET)
        if asset.animation_style == style and asset.skeleton == body_base.skeleton
    ]
    if not candidates:
        raise ValueError(f"No animation set available for style '{style}' and skeleton '{body_base.skeleton}'.")
    return sorted(candidates, key=lambda asset: asset.id)[0]


def validate_character_config(config: CharacterConfig, registry: AssetRegistry) -> None:
    issues: List[ValidationIssue] = []

    def require_asset(asset_id: str, expected_type: Optional[AssetType] = None) -> Optional[AssetDefinition]:
        asset = registry.get(asset_id)
        if asset is None:
            issues.append(ValidationIssue("missing_asset", f"Asset '{asset_id}' does not exist in registry."))
            return None
        if expected_type and asset.type != expected_type:
            issues.append(ValidationIssue("wrong_type", f"Asset '{asset_id}' is not of expected type '{expected_type.value}'."))
            return None
        return asset

    body_base = require_asset(config.body_base, AssetType.BODY_BASE)
    material = require_asset(config.material_theme, AssetType.MATERIAL)
    require_asset(config.palette, AssetType.PALETTE)
    animation_set = require_asset(config.animation_set, AssetType.ANIMATION_SET)

    for asset_id in config.vfx:
        require_asset(asset_id, AssetType.VFX)

    for slot_assets in config.attachments.values():
        for asset_id in slot_assets:
            require_asset(asset_id, AssetType.ATTACHMENT)

    if issues or body_base is None:
        raise ValidationError(issues)

    if body_base.body_family != config.body_family:
        issues.append(ValidationIssue("body_family_mismatch", "Body base does not match config body_family."))
    if body_base.skeleton != config.skeleton:
        issues.append(ValidationIssue("skeleton_mismatch", "Body base does not match config skeleton."))

    available_sockets = set(body_base.provides_sockets)
    used_slots: Set[str] = set()
    selected_tags = set(body_base.tags)

    for slot_name, slot_assets in config.attachments.items():
        for asset_id in slot_assets:
            asset = registry.require(asset_id)
            if asset.body_family and asset.body_family != config.body_family:
                issues.append(ValidationIssue("attachment_family_mismatch", f"Attachment '{asset_id}' has incompatible body_family."))
            if asset.skeleton and asset.skeleton != config.skeleton:
                issues.append(ValidationIssue("attachment_skeleton_mismatch", f"Attachment '{asset_id}' has incompatible skeleton."))
            if asset.slot != slot_name:
                issues.append(ValidationIssue("slot_mismatch", f"Attachment '{asset_id}' does not belong in slot '{slot_name}'."))
            if asset.attach_to_socket and asset.attach_to_socket not in available_sockets:
                issues.append(ValidationIssue("missing_socket", f"Attachment '{asset_id}' requires socket '{asset.attach_to_socket}'."))
            if asset.requires_sockets and not set(asset.requires_sockets).issubset(available_sockets):
                issues.append(ValidationIssue("missing_required_sockets", f"Attachment '{asset_id}' requires missing sockets {asset.requires_sockets}."))
            if asset.requires_tags and not set(asset.requires_tags).issubset(selected_tags):
                issues.append(ValidationIssue("missing_required_tags", f"Attachment '{asset_id}' requires tags {asset.requires_tags}."))
            if has_slot_conflict(asset, used_slots):
                issues.append(ValidationIssue("slot_conflict", f"Attachment '{asset_id}' conflicts with an already used slot."))
            if has_tag_conflict(asset, selected_tags):
                issues.append(ValidationIssue("tag_conflict", f"Attachment '{asset_id}' conflicts with selected tags."))
            used_slots.add(asset.slot)
            selected_tags.update(asset.tags)
            available_sockets.update(asset.provides_sockets)

    if animation_set and animation_set.skeleton != config.skeleton:
        issues.append(ValidationIssue("animation_skeleton_mismatch", "Animation set does not match config skeleton."))

    weapon_styles = {
        registry.require(asset_id).animation_style
        for asset_id in config.attachments.get(SlotName.RIGHT_HAND_ATTACHMENT.value, [])
        + config.attachments.get(SlotName.LEFT_HAND_ATTACHMENT.value, [])
        if registry.require(asset_id).animation_style
    }
    if weapon_styles and animation_set and animation_set.animation_style not in weapon_styles:
        issues.append(ValidationIssue("animation_style_mismatch", "Animation set does not match selected weapon/combat style."))

    if material and material.linked_palette_id and material.linked_palette_id != config.palette:
        issues.append(ValidationIssue("palette_mismatch", "Selected palette does not match material theme linkage."))

    if issues:
        raise ValidationError(issues)
