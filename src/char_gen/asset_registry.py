from __future__ import annotations

from dataclasses import dataclass, field
from typing import Dict, Iterable, List, Optional

from .models import AssetDefinition, AssetType


@dataclass
class AssetRegistry:
    assets: Dict[str, AssetDefinition] = field(default_factory=dict)

    def add_asset(self, asset: AssetDefinition) -> None:
        self.assets[asset.id] = asset

    def get(self, asset_id: str) -> Optional[AssetDefinition]:
        return self.assets.get(asset_id)

    def require(self, asset_id: str) -> AssetDefinition:
        asset = self.get(asset_id)
        if asset is None:
            raise KeyError(f"Unknown asset id: {asset_id}")
        return asset

    def list_by_type(self, asset_type: AssetType) -> List[AssetDefinition]:
        return [asset for asset in self.assets.values() if asset.type == asset_type]

    def find_assets(
        self,
        *,
        asset_type: Optional[AssetType] = None,
        slot: Optional[str] = None,
        body_family: Optional[str] = None,
        skeleton: Optional[str] = None,
        attach_to_socket: Optional[str] = None,
        required_tags: Optional[Iterable[str]] = None,
    ) -> List[AssetDefinition]:
        required = set(required_tags or [])
        results: List[AssetDefinition] = []
        for asset in self.assets.values():
            if asset_type and asset.type != asset_type:
                continue
            if slot and asset.slot != slot:
                continue
            if body_family and asset.body_family and asset.body_family != body_family:
                continue
            if skeleton and asset.skeleton and asset.skeleton != skeleton:
                continue
            if attach_to_socket and asset.attach_to_socket != attach_to_socket:
                continue
            if required and not required.issubset(set(asset.tags)):
                continue
            results.append(asset)
        return results

    def score_by_tags(self, assets: Iterable[AssetDefinition], tags: Iterable[str]) -> List[tuple[int, str, AssetDefinition]]:
        tag_set = set(tags)
        scored = []
        for asset in assets:
            score = len(tag_set & set(asset.tags))
            scored.append((score, asset.id, asset))
        scored.sort(key=lambda item: (-item[0], item[1]))
        return scored
