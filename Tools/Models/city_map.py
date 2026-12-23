"""Draws the city map on the hideout's board. The pins sit at the same places as in
Assets/Scripts/Locations/LocationCatalog.cs (0 to 1 from the bottom left)."""
import math
import os
import random

from PIL import Image, ImageDraw

import kit

W, H, S = 1180, 840, 2
PINS = dict(maple=(.13, .22), flats=(.37, .19), prison=(.62, .22), market=(.87, .27), downtown=(.71, .55), bank=(.45, .53), gangs=(.18, .56), castle=(.15, .86))
SIDE_JOBS = dict(power=(.90, .76), museum=(.65, .85), police=(.40, .85))
PAPER, ROAD, WATER, PARK = '#EFE3C4', '#FFFBEF', '#8CC4DE', '#A9CB8B'
TINT = dict(maple='#E9C08A', flats='#D9A58B', market='#C9B5DE', downtown='#A9C4E0', gangs='#D48E8A')


def px(u, v):
    return u * W * S, (1 - v) * H * S


def curve(points, n=24):
    out = []
    p = [points[0], *points, points[-1]]
    for i in range(1, len(p) - 2):
        for k in range(n):
            t = k / n
            out.append(tuple(.5 * (2 * p[i][j] + (p[i + 1][j] - p[i - 1][j]) * t + (2 * p[i - 1][j] - 5 * p[i][j] + 4 * p[i + 1][j] - p[i + 2][j]) * t * t + (3 * p[i][j] - p[i - 1][j] - 3 * p[i + 1][j] + p[i + 2][j]) * t ** 3) for j in (0, 1)))
    return out + [points[-1]]


def main():
    random.seed(4)
    im = Image.new('RGB', (W * S, H * S), PAPER)
    d = ImageDraw.Draw(im)
    river = [px(*p) for p in curve([(.70, -.05), (.72, .08), (.66, .20), (.66, .33), (.50, .38), (.25, .36), (.08, .40), (-.05, .38)])]
    # City blocks, tinted by neighbourhood
    cell = 62 * S
    for gx in range(0, W * S // cell + 1):
        for gy in range(0, H * S // cell + 1):
            x, y = gx * cell + 5 * S, gy * cell + 5 * S
            cx, cy = (x + cell / 2) / (W * S), 1 - (y + cell / 2) / (H * S)
            near = min(math.dist(((cx) * 1.4, cy), (px_[0] * 1.4, px_[1])) for k, px_ in [*PINS.items(), *SIDE_JOBS.items()] if k in ('prison', 'castle', 'power', 'museum', 'police'))
            if near < .15:
                continue
            name = min(TINT, key=lambda k: math.dist((cx * 1.4, cy), (PINS[k][0] * 1.4, PINS[k][1])))
            far = math.dist((cx * 1.4, cy), (PINS[name][0] * 1.4, PINS[name][1]))
            if random.random() < .1:
                d.rounded_rectangle((x, y, x + cell - 10 * S, y + cell - 10 * S), 8 * S, PARK)
                for _ in range(5):
                    a, b = x + random.randint(8, 42) * S, y + random.randint(8, 42) * S
                    d.ellipse((a - 5 * S, b - 5 * S, a + 5 * S, b + 5 * S), fill='#6FA35B')
                continue
            c = TINT[name] if far < .27 else '#E2D3AE'
            half = (cell - 10 * S) // 2
            for i in range(2):
                for j in range(2):
                    if random.random() < .85:
                        a, b = x + i * half, y + j * half
                        w, h = random.randint(17, 23) * S, random.randint(17, 23) * S
                        d.rounded_rectangle((a, b, a + w, b + h), 2 * S, c)
                        d.line((a, b + h / 2, a + w, b + h / 2), fill='#FFFFFF', width=S)
    # Main roads
    for road in ([(.0, .09), (.25, .08), (.5, .10), (.8, .12), (1, .10)], [(0, .70), (.3, .70), (.6, .70), (1, .62)], [(.27, 0), (.28, .4), (.29, 1)], [(.80, 0), (.79, .4), (.80, 1)], [(.29, .47), (.55, .44), (.79, .42)]):
        pts = [px(*p) for p in curve(road)]
        d.line(pts, fill='#D9C79B', width=24 * S, joint='curve')
        d.line(pts, fill=ROAD, width=18 * S, joint='curve')
        for a in range(0, len(pts) - 1, 3):
            d.line((pts[a], pts[a + 1]), fill='#E2B54A', width=2 * S)
    for r, c in ((31, '#6FAECB'), (27, WATER)):
        d.line(river, fill=c, width=2 * r * S, joint='curve')
        for a, b in river:
            d.ellipse((a - r * S, b - r * S, a + r * S, b + r * S), fill=c)
    for u, v in ((.28, .36), ):  # bridges
        x, y = px(u, v)
        d.rectangle((x - 13 * S, y - 40 * S, x + 13 * S, y + 40 * S), fill=ROAD, outline='#B99B62', width=3 * S)
    # Prison island and castle hill
    x, y = px(*PINS['prison'])
    d.rounded_rectangle((x - 78 * S, y - 58 * S, x + 78 * S, y + 58 * S), 12 * S, '#C7CCD1', '#8D969F', 4 * S)
    for i in range(6):
        d.rectangle((x - 56 * S + i * 20 * S, y + 8 * S, x - 46 * S + i * 20 * S, y + 40 * S), fill='#8D969F')
    x, y = px(*PINS['castle'])
    for r, c in ((128, '#BFD6A0'), (102, '#A9CB8B'), (76, '#93B976')):
        d.ellipse((x - r * S, y - r * .8 * S, x + r * S, y + r * .8 * S), fill=c)
    for dx, w, h in ((-46, 24, 44), (0, 44, 34), (46, 24, 44)):
        a, b = x + dx * S, y + 40 * S
        d.rectangle((a - w * S / 2, b - h * S, a + w * S / 2, b), fill='#8E8AA3')
        for k in range(3):
            q = a - w * S / 2 + k * w * S / 3
            d.rectangle((q, b - h * S - 7 * S, q + w * S / 6, b - h * S), fill='#8E8AA3')
    x, y = px(*PINS['bank'])
    d.polygon([(x - 44 * S, y + 18 * S), (x, y - 6 * S), (x + 44 * S, y + 18 * S)], fill='#7FA398')
    for k in range(4):
        d.rectangle((x - 36 * S + k * 21 * S, y + 21 * S, x - 26 * S + k * 21 * S, y + 46 * S), fill='#7FA398')
    d.rectangle((x - 44 * S, y + 47 * S, x + 44 * S, y + 54 * S), fill='#7FA398')
    # Side jobs: cooling towers, a temple front and a shield
    x, y = px(*SIDE_JOBS['power'])
    d.rounded_rectangle((x - 78 * S, y - 50 * S, x + 78 * S, y + 60 * S), 12 * S, '#D9DCC9', '#A8AD93', 3 * S)
    for dx in (-44, 44):
        a, b = x + dx * S, y + 44 * S
        d.polygon([(a - 26 * S, b), (a - 15 * S, b - 40 * S), (a - 19 * S, b - 72 * S), (a + 19 * S, b - 72 * S), (a + 15 * S, b - 40 * S), (a + 26 * S, b)], fill='#A9B2B8')
        d.ellipse((a - 19 * S, b - 77 * S, a + 19 * S, b - 67 * S), fill='#8CFF4A')
    x, y = px(*SIDE_JOBS['museum'])
    d.rounded_rectangle((x - 78 * S, y - 50 * S, x + 78 * S, y + 60 * S), 12 * S, '#E6D3A6', '#B99B62', 3 * S)
    d.polygon([(x - 58 * S, y - 10 * S), (x, y - 40 * S), (x + 58 * S, y - 10 * S)], fill='#B99B62')
    for k in range(5):
        d.rectangle((x - 50 * S + k * 22 * S, y - 6 * S, x - 38 * S + k * 22 * S, y + 40 * S), fill='#B99B62')
    x, y = px(*SIDE_JOBS['police'])
    d.rounded_rectangle((x - 70 * S, y - 50 * S, x + 70 * S, y + 60 * S), 12 * S, '#B9CBE6', '#6F8FC0', 3 * S)
    d.polygon([(x - 40 * S, y - 34 * S), (x, y - 44 * S), (x + 40 * S, y - 34 * S), (x + 32 * S, y + 20 * S), (x, y + 46 * S), (x - 32 * S, y + 20 * S)], fill='#6F8FC0')
    # The plan, in red marker
    order = [px(*p) for p in PINS.values()]
    for a, b in zip(order, order[1:]):
        n = math.dist(a, b)
        k = 26 * S
        while k < n - 26 * S:
            p, q = [(a[0] + (b[0] - a[0]) * t / n, a[1] + (b[1] - a[1]) * t / n) for t in (k, k + 11 * S)]
            d.line((p, q), fill='#D5433F', width=5 * S)
            k += 22 * S
    # Folds and compass
    for u in (.333, .667):
        d.line((*px(u, 0), *px(u, 1)), fill='#DFCFA6', width=S)
    x, y = px(.93, .13)
    d.ellipse((x - 34 * S, y - 34 * S, x + 34 * S, y + 34 * S), fill='#FBF5E2', outline='#8A6B3E', width=3 * S)
    d.polygon([(x, y - 28 * S), (x + 9 * S, y), (x - 9 * S, y)], fill='#D5433F')
    d.polygon([(x, y + 28 * S), (x + 9 * S, y), (x - 9 * S, y)], fill='#8A6B3E')
    im.resize((W, H), Image.LANCZOS).save(os.path.join(kit.ROOT, 'Assets', 'Resources', 'Hideout', 'city_map.png'))


main()
