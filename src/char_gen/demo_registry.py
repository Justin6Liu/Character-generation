from __future__ import annotations

from pathlib import Path

from .asset_registry import AssetRegistry
from .registry_loader import load_registry_from_json


def build_demo_registry() -> AssetRegistry:
    data_path = Path(__file__).resolve().parent / "data" / "registry_demo.json"
    return load_registry_from_json(data_path)
