"""Compare actual before/after runtime meshes with the same software shading.

Both sides use the same lighting, framing, material colors, and source albedo
tiles. The narrower render re-aims the orthographic camera at existing gear;
it is not a crop of a concept image and is not a Unity animation or gameplay shot.
"""
import argparse
from pathlib import Path

import numpy as np
from PIL import Image, ImageDraw, ImageFont

from review_ashbound_full_roster import ROSTER, frame, load, palette_from_mtl, tiles_from_export

SIGNATURES = (
    "Forager_hooked_route_reader", "Striker_right_arm_impact_housing",
    "Castigator_right_forearm_cage", "Wrecker_right_anchor_contact-pad",
    "Seer_offset_Wake_capture_cassette", "Witness_right_camp_registry_satchel",
)


def focus_for(path, object_name):
    positions = []
    active = False
    for line in path.read_text(encoding="utf-8").splitlines():
        if line.startswith("o "):
            active = line[2:] == object_name
        elif active and line.startswith("v "):
            positions.append([float(c) for c in line.split()[1:4]])
    if not positions:
        raise ValueError(f"Missing exact source gear {object_name}")
    points = np.asarray(positions)
    return (points.min(axis=0) + points.max(axis=0)) * .5


def isolate_piece(model, path, object_name):
    active = False
    faces = []
    for line in path.read_text(encoding="utf-8").splitlines():
        if line.startswith("o "):
            active = line[2:] == object_name
        elif line.startswith("f "):
            faces.append(active)
    v, f, colors, objects, materials, coords, indices, tiles = model
    mask = np.asarray(faces, dtype=bool)
    if not mask.any() or len(mask) != len(f):
        raise ValueError(f"Missing indexed faces for {object_name}")
    return v, f[mask], colors[mask], objects, materials, coords, indices[mask], tiles


def render(before, after, output, detail=False):
    w, h = (330, 332) if detail else (330, 402)
    height = 115 + 3 * (h + 30) + 16
    width = 4 * w + 54
    sheet = Image.new("RGB", (width, height), (16, 20, 28))
    draw = ImageDraw.Draw(sheet)
    label = ImageFont.load_default(size=17)
    heading = ImageFont.load_default(size=30)
    draw.text((18, 13), "NINEFOLD: FRONTIERS  /  WORLD FIVE", font=label, fill=(210, 183, 135))
    draw.text((18, 42), "ASHBOUND  /  " + ("MODELED GEAR CLOSE-UPS" if detail else "FULL ROSTER DETAIL PASS"),
              font=heading, fill=(242, 233, 214))
    draw.text((18, 86), "Actual rest meshes  |  same base colors, source tiles, and light  |  offline review, not Unity",
              font=label, fill=(170, 183, 195))
    palette = palette_from_mtl(after / "AshboundRuntime.mtl")
    tiles = tiles_from_export(after, required=True)
    for i, (role, part) in enumerate(zip(ROSTER, SIGNATURES)):
        left = 18 + (i % 2) * (2 * w + 18)
        top = 115 + (i // 2) * (h + 30)
        filename = role + "-CompleteRuntime.obj"
        focus = focus_for(before / filename, part) if detail else None
        for j, (phase, source) in enumerate((("BEFORE", before), ("DEEPER DETAIL", after))):
            x = left + j * w
            draw.rectangle((x, top, x + w - 1, top + 24),
                           fill=(41, 42, 49) if j == 0 else (63, 48, 41))
            draw.text((x + 8, top + 3), phase, font=label,
                      fill=(186, 194, 204) if j == 0 else (246, 213, 162))
            path = source / filename
            model = load(path, palette, tiles)
            if detail:
                model = isolate_piece(model, path, part)
            sheet.paste(frame(model, role, 34, 12, w, h, .40 if detail else 1.07, focus),
                        (x, top + 25))
    sheet.save(output, optimize=True)


if __name__ == "__main__":
    ap = argparse.ArgumentParser(description=__doc__)
    ap.add_argument("before", type=Path)
    ap.add_argument("after", type=Path)
    ap.add_argument("output", type=Path)
    ap.add_argument("--detail", action="store_true")
    args = ap.parse_args()
    render(args.before, args.after, args.output, args.detail)
