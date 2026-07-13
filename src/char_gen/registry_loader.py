from __future__ import annotations

import json
from pathlib import Path

from .asset_registry import AssetRegistry
from .models import AssetDefinition, AssetType


def load_registry_from_json(path: Path) -> AssetRegistry:
    data = json.loads(path.read_text())
    registry = AssetRegistry()

    for item in data["assets"]:
        asset = AssetDefinition(
            id=item["id"],
            type=AssetType(item["type"]),
            slot=item["slot"],
            body_family=item.get("body_family"),
            skeleton=item.get("skeleton"),
            tags=item.get("tags", []),
            requires_tags=item.get("requires_tags", []),
            requires_sockets=item.get("requires_sockets", []),
            provides_sockets=item.get("provides_sockets", []),
            conflicts_with_tags=item.get("conflicts_with_tags", []),
            conflicts_with_slots=item.get("conflicts_with_slots", []),
            animation_style=item.get("animation_style"),
            attach_to_socket=item.get("attach_to_socket"),
            engine_path=item.get("engine_path"),
            linked_palette_id=item.get("linked_palette_id"),
            effect_bias=item.get("effect_bias", []),
            colors=item.get("colors", {}),
            local_transform=item.get("local_transform", {}),
        )
        registry.add_asset(asset)

    return registry
