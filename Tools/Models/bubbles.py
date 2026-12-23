"""The shapes of the comic speech bubbles, for Assets/Scripts/Buildings/Speech.cs."""
import math
import os

from PIL import Image, ImageDraw

import icons

OUT, S = os.path.join(icons.RES, 'Speech'), 4
INK, PAPER = '#16161D', '#FFFFFF'


def save(im, name, border=0):
    path = os.path.join(OUT, name + '.png')
    im.resize((im.width // S, im.height // S), Image.LANCZOS).save(path)
    icons.write_meta(path, border)


def main():
    os.makedirs(OUT, exist_ok=True)
    n, line = 128 * S, 9 * S
    im = Image.new('RGBA', (n, n))
    ImageDraw.Draw(im).rounded_rectangle((2 * S, 2 * S, n - 2 * S, n - 2 * S), 52 * S, PAPER, INK, line)
    save(im, 'cloud', 58)

    # The white of the tail covers the outline of the bubble above it.
    w, h = 96 * S, 88 * S
    im = Image.new('RGBA', (w, h))
    d = ImageDraw.Draw(im)
    d.polygon([(14 * S, 30 * S), (82 * S, 30 * S), (20 * S, 86 * S)], fill=INK)
    d.polygon([(25 * S, 0), (70 * S, 0), (67 * S, 34 * S), (30 * S, 68 * S)], fill=PAPER)
    save(im, 'tail')

    w, h = 384 * S, 256 * S
    im = Image.new('RGBA', (w, h))
    d = ImageDraw.Draw(im)
    spikes = 15
    long = [1, .93, 1, .9, .97, .92, 1, .95, .9, 1, .93, .98, .91, 1, .94]
    for grow, color in ((1, INK), (.93, '#FFE14A'), (.8, PAPER)):
        points = []
        for i in range(spikes * 2):
            a = math.pi * i / spikes
            r = grow * (long[i // 2] if i % 2 == 0 else .74 if grow > .9 else .8)
            points.append((w / 2 + math.cos(a) * r * (w / 2 - 2 * S), h / 2 + math.sin(a) * r * (h / 2 - 2 * S)))
        d.polygon(points, fill=color)
    save(im, 'burst')


main()
