from __future__ import annotations

import argparse

from .demo_registry import build_demo_registry
from .generator import config_to_json, generate_character


def main() -> None:
    parser = argparse.ArgumentParser(description="Structured procedural character generator demo")
    parser.add_argument("prompt", help="Character prompt, for example: frost demon samurai")
    parser.add_argument("--seed", type=int, default=None, help="Optional deterministic seed override")
    args = parser.parse_args()

    registry = build_demo_registry()
    config = generate_character(args.prompt, registry, seed=args.seed)
    print(config_to_json(config))


if __name__ == "__main__":
    main()
