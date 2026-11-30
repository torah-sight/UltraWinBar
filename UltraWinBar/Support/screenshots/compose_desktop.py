"""Puts the pictures of hidden_shots.py on a desktop: a wallpaper, the glass blur behind every window, the windows where they stood.

usage: python compose_desktop.py FOLDER   (the folder of one language that hidden_shots.py filled)  ->  FOLDER/final/*.png and *.webp
"""
import json
import pathlib
import sys

import random

from PIL import Image, ImageChops, ImageDraw, ImageEnhance, ImageFilter


NEON = [(255, 43, 214), (0, 229, 255), (138, 43, 255), (57, 255, 120), (255, 122, 0), (255, 60, 90), (60, 120, 255)]


def screen_add(base, layer):
    """Light on light, the way neon adds up: a screen blend."""
    return ImageChops.screen(base, layer)


def neon_wallpaper(width, height, seed=5787):
    """A dark night with blurred neon lights: wide soft glows, bokeh discs and a few tubes of neon, all out of focus."""
    rng = random.Random(seed)
    base = Image.new("RGB", (width, height))
    draw = ImageDraw.Draw(base)
    top, bottom = (5, 7, 22), (16, 9, 40)
    for y in range(height):
        t = y / (height - 1)
        draw.line([(0, y), (width, y)], fill=tuple(round(a + (b - a) * t) for a, b in zip(top, bottom)))

    def layer():
        return Image.new("RGB", (width, height), (0, 0, 0))

    glows = layer()
    glow_draw = ImageDraw.Draw(glows)
    for _ in range(12):
        x, y, r = rng.randrange(-100, width + 100), rng.randrange(-100, height + 100), rng.randrange(120, 340)
        color = tuple(int(c * rng.uniform(0.22, 0.5)) for c in rng.choice(NEON))
        glow_draw.ellipse((x - r, y - r, x + r, y + r), fill=color)
    base = screen_add(base, glows.filter(ImageFilter.GaussianBlur(110)))

    tubes = layer()
    tube_draw = ImageDraw.Draw(tubes)
    for _ in range(8):
        color = rng.choice(NEON)
        x, y = rng.randrange(0, width), rng.randrange(0, height)
        points = [(x, y)]
        for _ in range(rng.randrange(2, 4)):
            x, y = x + rng.randrange(-520, 520), y + rng.randrange(-300, 300)
            points.append((x, y))
        tube_draw.line(points, fill=color, width=rng.randrange(7, 15), joint="curve")
    base = screen_add(base, tubes.filter(ImageFilter.GaussianBlur(46)))
    base = screen_add(base, Image.eval(tubes.filter(ImageFilter.GaussianBlur(14)), lambda v: int(v * 0.95)))

    for size_range, count, blur, alpha in (((70, 130), 8, 20, 0.34), ((30, 70), 22, 10, 0.42), ((8, 30), 55, 4.5, 0.6)):
        discs = layer()
        disc_draw = ImageDraw.Draw(discs)
        for _ in range(count):
            x, y, r = rng.randrange(0, width), rng.randrange(0, height), rng.randrange(*size_range)
            color = tuple(int(c * alpha * rng.uniform(0.5, 1.0)) for c in rng.choice(NEON))
            disc_draw.ellipse((x - r, y - r, x + r, y + r), fill=color, outline=tuple(min(255, int(c * 1.25)) for c in color), width=max(2, r // 7))
        base = screen_add(base, discs.filter(ImageFilter.GaussianBlur(blur)))
    # The night closes in at the edges.
    vignette = Image.radial_gradient("L").resize((width, height))
    dark = Image.new("RGB", (width, height), (0, 0, 0))
    night = Image.composite(dark, base, vignette.point(lambda v: int(max(0, v - 90) * 0.9)))
    return ImageEnhance.Brightness(ImageEnhance.Color(night).enhance(1.6)).enhance(1.3)


def glass(canvas, picture, rect, radius=18):
    """Blurs what is under the window, then lays the window (it carries its own tint and transparency) over it."""
    x, y, width, height = rect
    under = canvas.crop((x, y, x + width, y + height)).filter(ImageFilter.GaussianBlur(radius))
    canvas.paste(under, (x, y))
    canvas.alpha_composite(picture, (x, y))


PANELS = ("panel-top", "panel-left", "panel-right", "panel-bottom")


def put(canvas, folder, layout, name):
    glass(canvas, Image.open(folder / (name + ".png")).convert("RGBA"), layout[name])


def desktop(folder, layout, wallpaper_image, windows=()):
    """The wallpaper with the four panels, and over them the windows (in the order they lie)."""
    canvas = wallpaper_image.copy()
    for name in PANELS:
        put(canvas, folder, layout, name)
    for name in windows:
        put(canvas, folder, layout, name)
    return canvas


def clocks_card(folder, wallpaper_image):
    """The clocks, large: the column of the three time zones and the Hebrew date, on the glass over the lights."""
    width, height = 1280, 720
    canvas = wallpaper_image.crop((320, 120, 320 + width, 120 + height))
    column = Image.open(folder / "clock-right.png").convert("RGBA")
    scale = min((height - 120) / column.height, 1.0)
    column = column.resize((round(column.width * scale), round(column.height * scale)), Image.LANCZOS)
    x, y = (width - column.width) // 2, (height - column.height) // 2
    pad = 28
    glass(canvas, Image.new("RGBA", (column.width + 2 * pad, column.height + 2 * pad), (255, 255, 255, 38)), (x - pad, y - pad, column.width + 2 * pad, column.height + 2 * pad), 26)
    canvas.alpha_composite(column, (x, y))
    return canvas


def save(image, folder, name):
    image.convert("RGB").save(folder / (name + ".png"))
    image.convert("RGB").save(folder / (name + ".webp"), quality=84, method=6)


def changed_rows(picture):
    """For each row of a picture of the calendar's column: whether it differs from the window behind the cards (a gap between cards does not)."""
    background = picture.getpixel((5, picture.height - 1))
    differs = ImageChops.difference(picture, Image.new("RGBA", picture.size, background)).convert("L").point(lambda v: 255 if v > 3 else 0)
    return [differs.crop((0, y, picture.width, y + 1)).getbbox() is not None for y in range(picture.height)]


def split_at_gap(picture):
    """Cuts the column of cards in two at the gap between cards nearest to the middle; returns (upper, lower), the blank end cut off."""
    rows = changed_rows(picture)
    # The cards end at the last row that has some rows of cards above it (the window's own edge is a line of one row).
    bottom = max(y for y in range(3, len(rows)) if all(rows[y - 3:y + 1])) + 1
    gaps = [y for y in range(1, bottom) if not rows[y]]
    cut = min(gaps, key=lambda y: abs(y - bottom / 2))
    return picture.crop((0, 0, picture.width, cut)), picture.crop((0, cut, picture.width, bottom)), bottom >= picture.height - 4


def times_card(folder, wallpaper_image):
    """The details of a rich day, large: the column is cut in two at a gap between cards and set side by side on the glass."""
    upper, lower, overflows = split_at_gap(Image.open(folder / "times.png").convert("RGBA"))
    if overflows:
        print("WARNING: the column of details fills the window to its end: it may be cut off, choose a shorter day")
    gap, margin, limit = 40, 40, wallpaper_image.height
    tallest = max(upper.height, lower.height)
    scale = min(1.0, (limit - 2 * margin) / tallest)
    parts = [part if scale == 1 else part.resize((round(part.width * scale), round(part.height * scale)), Image.LANCZOS) for part in (upper, lower)]
    width = 1280
    height = max(720, round(tallest * scale) + 2 * margin)
    canvas = wallpaper_image.crop((320, 0, 320 + width, height))
    x = (width - (parts[0].width + gap + parts[1].width)) // 2
    for part in parts:
        glass(canvas, part, (x, margin, part.width, part.height), 26)
        x += part.width + gap
    return canvas


def closeup(wallpaper_image, picture, size=(1280, 720), pad=0, offset=(320, 120)):
    """A picture of a part of the program, as large as the card allows, centred on the glass over the lights."""
    width, height = size
    canvas = wallpaper_image.crop((offset[0], offset[1], offset[0] + width, offset[1] + height))
    room = 0.86
    scale = min(width * room / picture.width, height * room / picture.height)
    picture = picture.resize((round(picture.width * scale), round(picture.height * scale)), Image.LANCZOS)
    x, y = (width - picture.width) // 2, (height - picture.height) // 2
    if pad:
        glass(canvas, Image.new("RGBA", (picture.width + 2 * pad, picture.height + 2 * pad), (255, 255, 255, 38)), (x - pad, y - pad, picture.width + 2 * pad, picture.height + 2 * pad), 26)
    glass(canvas, picture, (x, y, picture.width, picture.height))
    return canvas


# The block of the month grid shown up close: its columns (0 Sunday .. 6 Shabbat), its rows (weeks of the month), and how many rows
# the month has.
CELL_COLUMNS, CELL_ROWS, GRID_ROWS = (4, 5, 6), (0, 1, 2), 5


def cells_card(folder, wallpaper_image, rtl=False):
    """Nine cells of the grid, large. The grid of a right-to-left language runs the other way: its columns are counted from the right."""
    grid = Image.open(folder / "cells.png").convert("RGBA")
    cell_width, cell_height = grid.width / 7, grid.height / GRID_ROWS
    columns = [6 - c if rtl else c for c in CELL_COLUMNS]
    left, right = round(min(columns) * cell_width), round((max(columns) + 1) * cell_width)
    top, bottom = round(CELL_ROWS[0] * cell_height), round((CELL_ROWS[-1] + 1) * cell_height)
    return closeup(wallpaper_image, grid.crop((left, top, right, bottom)), size=(1280, 960), offset=(320, 60))


def checkbox_card(folder, wallpaper_image):
    """The tick that turns the Hebrew date on, large: the strip of the short settings window with its tab, the tick and its note."""
    window = Image.open(folder / "settings-date-big.png").convert("RGBA")
    return closeup(wallpaper_image, window.crop((0, 262, window.width, 522)), size=(1280, 520), offset=(320, 280))


def main():
    root = pathlib.Path(sys.argv[1])
    folder = root / "raw"
    layout = json.loads((folder / "layout.json").read_text())
    _, _, width, height = layout["screen"]
    wallpaper_image = neon_wallpaper(width, height).convert("RGBA")
    final = root / "final"
    final.mkdir(exist_ok=True)
    save(desktop(folder, layout, wallpaper_image), final, "screen")
    save(clocks_card(folder, wallpaper_image), final, "clocks")
    save(desktop(folder, layout, wallpaper_image, ["calendar"]), final, "calendar")
    save(desktop(folder, layout, wallpaper_image, ["calendar-hanukkah"]), final, "calendar-hanukkah")
    save(times_card(folder, wallpaper_image), final, "calendar-times")
    save(cells_card(folder, wallpaper_image, rtl=root.parent.name == "he"), final, "calendar-cells")
    save(checkbox_card(folder, wallpaper_image), final, "settings-checkbox")
    # The settings windows alone and large, not lost in a desktop.
    for name in ("settings-date", "settings-zones", "calendar-place"):
        save(closeup(wallpaper_image, Image.open(folder / (name + "-big.png")).convert("RGBA")), final, name)
    print("written:", ", ".join(sorted(p.name for p in final.glob("*.webp"))))


if __name__ == "__main__":
    main()
