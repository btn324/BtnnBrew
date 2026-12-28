#!/usr/bin/env python3
"""Generate the text-only BtnnBrew splash image (1280x720 PNG).

The PNG is generated, not committed, so the repo stays text-only.
Run before building:  python3 tools/make_splash.py
Requires Pillow:      pip install pillow
"""
import os
from PIL import Image, ImageDraw, ImageFont

OUT = os.path.join(os.path.dirname(__file__), "..", "src", "BtnnBrew", "SplashScreenImage.png")
W, H = 1280, 720
BG = (7, 10, 8)
WHITE = (244, 247, 242)
GREEN = (111, 220, 78)
GREY = (150, 160, 150)

FONT_CANDIDATES = [
    "/usr/share/fonts/truetype/dejavu/DejaVuSans-Bold.ttf",
    "/usr/share/fonts/truetype/liberation/LiberationSans-Bold.ttf",
    "C:/Windows/Fonts/segoeuib.ttf",
    "C:/Windows/Fonts/arialbd.ttf",
]

def font(size):
    for path in FONT_CANDIDATES:
        if os.path.exists(path):
            return ImageFont.truetype(path, size)
    return ImageFont.load_default()

def main():
    img = Image.new("RGB", (W, H), BG)
    d = ImageDraw.Draw(img)
    title_font = font(92)
    sub_font = font(26)
    left, right = "Btnn", "Brew"
    lw = d.textlength(left, font=title_font)
    rw = d.textlength(right, font=title_font)
    x = (W - lw - rw) / 2
    y = H / 2 - 90
    d.text((x, y), left, font=title_font, fill=WHITE)
    d.text((x + lw, y), right, font=title_font, fill=GREEN)
    sub = "B T N N ' S   C U S T O M   H O M E B R E W"
    sw = d.textlength(sub, font=sub_font)
    d.text(((W - sw) / 2, y + 125), sub, font=sub_font, fill=GREY)
    os.makedirs(os.path.dirname(OUT), exist_ok=True)
    img.save(OUT)
    print("wrote", os.path.normpath(OUT))

if __name__ == "__main__":
    main()
