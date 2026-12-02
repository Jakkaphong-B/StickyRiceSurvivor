"""Generate the small pixel-art sprites used by Sticky Rice Survivor (32x32, transparent)."""
from pathlib import Path
from PIL import Image, ImageDraw

OUT = Path(__file__).resolve().parent.parent / "Assets" / "Sprites"
OUT.mkdir(parents=True, exist_ok=True)


def canvas(n=32):
    return Image.new("RGBA", (n, n), (0, 0, 0, 0))


def outline(im, color=(20, 20, 28, 255)):
    src = im.copy()
    px, sp = im.load(), src.load()
    w, h = im.size
    for x in range(w):
        for y in range(h):
            if sp[x, y][3] == 0:
                for dx, dy in ((1, 0), (-1, 0), (0, 1), (0, -1)):
                    nx, ny = x + dx, y + dy
                    if 0 <= nx < w and 0 <= ny < h and sp[nx, ny][3] > 0:
                        px[x, y] = color
                        break
    return im


def eyes(d, y, xs, white=(255, 255, 255, 255), pupil=(20, 20, 28, 255), size=4):
    for x in xs:
        d.rectangle([x, y, x + size - 1, y + size - 1], fill=white)
        d.rectangle([x + size // 2, y + 1, x + size - 1, y + size - 1], fill=pupil)


# player: round blue hero with a cap
im = canvas(); d = ImageDraw.Draw(im)
d.ellipse([5, 6, 26, 27], fill=(59, 130, 246, 255))
d.ellipse([8, 8, 15, 13], fill=(147, 197, 253, 255))
d.pieslice([5, 2, 26, 22], 180, 360, fill=(250, 204, 21, 255))
eyes(d, 14, (10, 18))
d.rectangle([13, 22, 18, 23], fill=(30, 58, 138, 255))
outline(im).save(OUT / "player.png")

# slime: green blob
im = canvas(); d = ImageDraw.Draw(im)
d.pieslice([3, 6, 28, 40], 180, 360, fill=(74, 222, 128, 255))
d.rectangle([3, 22, 28, 27], fill=(74, 222, 128, 255))
d.rectangle([5, 25, 26, 27], fill=(34, 197, 94, 255))
d.ellipse([7, 10, 12, 14], fill=(187, 247, 208, 255))
eyes(d, 15, (10, 18))
outline(im).save(OUT / "slime.png")

# big slime: angry orange-red blob
im = canvas(); d = ImageDraw.Draw(im)
d.pieslice([2, 5, 29, 41], 180, 360, fill=(248, 113, 113, 255))
d.rectangle([2, 22, 29, 28], fill=(248, 113, 113, 255))
d.rectangle([4, 26, 27, 28], fill=(220, 38, 38, 255))
d.ellipse([6, 9, 11, 13], fill=(254, 202, 202, 255))
eyes(d, 16, (9, 19))
d.line([8, 13, 13, 15], fill=(20, 20, 28, 255), width=2)
d.line([23, 13, 18, 15], fill=(20, 20, 28, 255), width=2)
outline(im).save(OUT / "bigslime.png")

# bat: purple with wings
im = canvas(); d = ImageDraw.Draw(im)
d.polygon([(1, 12), (11, 10), (11, 20), (5, 18)], fill=(126, 34, 206, 255))
d.polygon([(30, 12), (20, 10), (20, 20), (26, 18)], fill=(126, 34, 206, 255))
d.ellipse([9, 8, 22, 23], fill=(168, 85, 247, 255))
d.polygon([(10, 9), (12, 4), (14, 9)], fill=(168, 85, 247, 255))
d.polygon([(17, 9), (19, 4), (21, 9)], fill=(168, 85, 247, 255))
d.rectangle([12, 13, 14, 15], fill=(239, 68, 68, 255))
d.rectangle([17, 13, 19, 15], fill=(239, 68, 68, 255))
outline(im).save(OUT / "bat.png")

# crate: wooden box
im = canvas(); d = ImageDraw.Draw(im)
d.rectangle([2, 2, 29, 29], fill=(180, 120, 60, 255))
d.rectangle([2, 2, 29, 5], fill=(140, 90, 40, 255)); d.rectangle([2, 26, 29, 29], fill=(140, 90, 40, 255))
d.rectangle([2, 2, 5, 29], fill=(140, 90, 40, 255)); d.rectangle([26, 2, 29, 29], fill=(140, 90, 40, 255))
d.line([6, 6, 25, 25], fill=(140, 90, 40, 255), width=3); d.line([25, 6, 6, 25], fill=(140, 90, 40, 255), width=3)
outline(im).save(OUT / "crate.png")

# bullet: glowing yellow orb (16x16)
im = canvas(16); d = ImageDraw.Draw(im)
d.ellipse([2, 2, 13, 13], fill=(250, 204, 21, 255))
d.ellipse([5, 5, 10, 10], fill=(255, 255, 255, 255))
im.save(OUT / "bullet.png")

# white square for UI bars
Image.new("RGBA", (8, 8), (255, 255, 255, 255)).save(OUT / "white.png")

# grass tile
im = Image.new("RGBA", (32, 32), (46, 94, 52, 255)); d = ImageDraw.Draw(im)
for x, y in ((4, 6), (20, 3), (12, 18), (27, 22), (6, 27), (17, 11)):
    d.line([x, y, x + 1, y - 3], fill=(66, 124, 70, 255))
    d.line([x + 2, y, x + 3, y - 2], fill=(66, 124, 70, 255))
im.save(OUT / "grass.png")
print("sprites ->", OUT)
