from __future__ import annotations

from dataclasses import asdict, dataclass, field
from enum import Enum
from typing import Dict, List, Optional


class AssetType(str, Enum):
    BODY_BASE = "body_base"
    BODY_PART = "body_part"
    ATTACHMENT = "attachment"
    MATERIAL = "material"
    PALETTE = "palette"
    VFX = "vfx"
    ANIMATION_SET = "animation_set"


class SocketName(str, Enum):
    HEAD = "head"
    FACE = "face"
    RIGHT_HAND = "right_hand"
    LEFT_HAND = "left_hand"
    BACK = "back"
    CHEST = "chest"
    WAIST = "waist"
    SHOULDER_LEFT = "shoulder_left"
    SHOULDER_RIGHT = "shoulder_right"


class SlotName(str, Enum):
    BODY_BASE = "body_base"
    HEAD_ATTACHMENT = "head_attachment"
    RIGHT_HAND_ATTACHMENT = "right_hand_attachment"
    LEFT_HAND_ATTACHMENT = "left_hand_attachment"
    BACK_ATTACHMENT = "back_attachment"
    WAIST_ATTACHMENT = "waist_attachment"
    AURA_EFFECT = "aura_effect"


@dataclass(frozen=True)
class AssetDefinition:
    id: str
    type: AssetType
    slot: str
    body_family: Optional[str] = None
    skeleton: Optional[str] = None
    tags: List[str] = field(default_factory=list)
    requires_tags: List[str] = field(default_factory=list)
    requires_sockets: List[str] = field(default_factory=list)
    provides_sockets: List[str] = field(default_factory=list)
    conflicts_with_tags: List[str] = field(default_factory=list)
    conflicts_with_slots: List[str] = field(default_factory=list)
    animation_style: Optional[str] = None
    attach_to_socket: Optional[str] = None
    engine_path: Optional[str] = None
    linked_palette_id: Optional[str] = None
    effect_bias: List[str] = field(default_factory=list)
    colors: Dict[str, str] = field(default_factory=dict)
    local_transform: Dict[str, List[float]] = field(default_factory=dict)


@dataclass(frozen=True)
class StatProfile:
    hp: int
    speed: float
    attack: int


@dataclass
class PromptSemanticSpec:
    original_prompt: str
    normalized_prompt: str
    tags: List[str]
    requested_weapon_ids: List[str]
    requested_effect_ids: List[str]
    requested_material_ids: List[str]
    requested_body_ids: List[str]


@dataclass
class CharacterConfig:
    prompt: str
    seed: int
    body_family: str
    skeleton: str
    body_base: str
    attachments: Dict[str, List[str]]
    material_theme: str
    palette: str
    vfx: List[str]
    animation_set: str
    stats: StatProfile
    gameplay_tags: List[str]

    def to_dict(self) -> Dict[str, object]:
        data = asdict(self)
        data["stats"] = asdict(self.stats)
        return data


@dataclass(frozen=True)
class ValidationIssue:
    code: str
    message: str


class ValidationError(Exception):
    def __init__(self, issues: List[ValidationIssue]):
        self.issues = issues
        super().__init__("; ".join(issue.message for issue in issues))
