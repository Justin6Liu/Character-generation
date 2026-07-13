import unittest

from src.char_gen.demo_registry import build_demo_registry
from src.char_gen.generator import generate_character, seed_from_prompt, validate_character_config
from src.char_gen.models import ValidationError


class GeneratorTests(unittest.TestCase):
    def setUp(self) -> None:
        self.registry = build_demo_registry()

    def test_seed_is_deterministic(self) -> None:
        prompt = "frost demon samurai"
        self.assertEqual(seed_from_prompt(prompt), seed_from_prompt(prompt))

    def test_generate_frost_demon_samurai(self) -> None:
        config = generate_character("frost demon samurai", self.registry)
        self.assertEqual(config.body_base, "body_demon_large_01")
        self.assertEqual(config.material_theme, "mat_frost_blue")
        self.assertEqual(config.attachments["right_hand_attachment"], ["weapon_katana_crystal_01"])
        self.assertIn("vfx_snow_particles", config.vfx)
        self.assertEqual(config.animation_set, "anim_one_hand_sword")

    def test_generate_angelic_knight(self) -> None:
        config = generate_character("angelic knight with giant hammer", self.registry)
        self.assertEqual(config.body_base, "body_knight_medium_01")
        self.assertEqual(config.material_theme, "mat_holy_gold")
        self.assertEqual(config.attachments["right_hand_attachment"], ["weapon_hammer_giant_01"])
        self.assertIn("helmet_iron_01", config.attachments["head_attachment"])
        self.assertEqual(config.animation_set, "anim_heavy_hammer")

    def test_generate_cyberpunk_frog_wizard(self) -> None:
        config = generate_character("cyberpunk frog wizard", self.registry)
        self.assertEqual(config.body_base, "body_frog_mage_01")
        self.assertEqual(config.material_theme, "mat_neon_steel")
        self.assertEqual(config.attachments["right_hand_attachment"], ["weapon_staff_arcane_01"])
        self.assertEqual(config.animation_set, "anim_staff_magic")

    def test_validation_catches_missing_asset(self) -> None:
        config = generate_character("angelic knight with giant hammer", self.registry)
        config.attachments["right_hand_attachment"] = ["missing_weapon_01"]
        with self.assertRaises(ValidationError):
            validate_character_config(config, self.registry)

    def test_registry_loader_includes_transform_metadata(self) -> None:
        helmet = self.registry.require("helmet_iron_01")
        self.assertEqual(helmet.attach_to_socket, "head")
        self.assertIn("position", helmet.local_transform)


if __name__ == "__main__":
    unittest.main()
