"""Furniture, loot and hideout models. Origin is on the floor, front faces +z."""
import math
import sys

import numpy as np

import props_city
from kit import ball, box, cyl, lathe, Part, ring, rod, save, sheet, slab, star

GOLD, GOLD2, STEEL, IRON, INK = '#F2B632', '#D8901F', '#AEB9C5', '#66727F', '#262A33'
WOOD, WOOD2, OAK, PAPER, RED = '#8A5A36', '#6B4226', '#B98050', '#F4F0E4', '#C9393B'
GREEN, BLUE, STONE, STONE2, BRASS = '#3E9B5C', '#3D76C2', '#9AA0AA', '#7F8691', '#C99A3B'


def vault_door():
    d = [cyl(.86, .22, STEEL, sides=28).turn(rx=90), cyl(.72, .1, IRON, sides=28).turn(rx=90).move(z=.17),
         ring(.79, .045, BRASS, sides=28).turn(rx=90).move(z=.22), cyl(.18, .12, BRASS, sides=14).turn(rx=90).move(z=.27),
         ring(.33, .03, GOLD, sides=20).turn(rx=90).move(z=.42)]
    d += [rod((0, 0, .4), (.33 * math.cos(a), .33 * math.sin(a), .42), .025, GOLD) for a in np.linspace(0, 2 * math.pi, 5, False)]
    d += [cyl(.05, .05, BRASS, sides=8).turn(rx=90).move(.79 * math.cos(a), .79 * math.sin(a), .24) for a in np.linspace(0, 2 * math.pi, 12, False)]
    return [p.move(y=.88) for p in d]


def vault_frame():
    pts = [(math.cos(a) * .9, .88 + math.sin(a) * .9) for a in np.linspace(math.pi, 0, 15)]
    out = [slab([(-1.25, 0), (-.9, 0), *pts, (.9, 0), (1.25, 0), (1.25, 1.95), (-1.25, 1.95)][::-1][::-1], .3, IRON)]
    # The outline is concave, so build the frame from strips instead of one face.
    out = []
    arc = [(-.9, 0)] + pts + [(.9, 0)]
    for (x0, y0), (x1, y1) in zip(arc, arc[1:]):
        if abs(x1 - x0) > 1e-3:
            out.append(slab([(x0, y0), (x1, y1), (x1, 1.95), (x0, 1.95)], .3, IRON))
    out += [box(.36, 1.95, .3, IRON, (s * 1.07, 0, 0)) for s in (-1, 1)]
    out += [box(2.6, .1, .4, BRASS, (0, 1.93, 0), .02)]
    return out


def teller():
    out = [box(1.9, .85, .5, WOOD, (0, 0, 0), .02), box(2.0, .07, .62, PAPER, (0, .85, 0), .02), box(1.7, .5, .02, WOOD2, (0, .18, .25))]
    out += [box(.04, .6, .04, BRASS, (x, .92, .12)) for x in (-.93, -.31, .31, .93)] + [box(1.9, .05, .05, BRASS, (0, 1.5, .12))]
    out += [rod((x, .97, .12), (x, 1.5, .12), .01, BRASS, sides=6) for x in np.linspace(-.85, .85, 15)]
    return out


def deposit_boxes():
    out = [box(1.8, 1.5, .4, IRON, bevel=.02)]
    for i in range(6):
        for j in range(5):
            x, y = -.74 + i * .296, .08 + j * .275
            out += [box(.26, .24, .03, STEEL, (x, y, .2), .008), box(.05, .05, .03, BRASS, (x + .07, y + .1, .22), .008)]
    return out


def rope_stand():
    out = []
    for x in (-.5, .5):
        out += [cyl(.13, .03, BRASS, (x, 0, 0)), cyl(.022, .8, BRASS, (x, 0, 0), sides=8), ball(.045, GOLD, (x, .83, 0), sides=8, rings=5)]
    pts = [(-.5 + i / 8, .76 - .2 * math.sin(math.pi * i / 8), 0) for i in range(9)]
    return out + [rod(a, b, .025, RED, sides=6) for a, b in zip(pts, pts[1:])]


def ingot(w=.24, h=.09, d=.12, at=(0, 0, 0), color=GOLD):
    k = .78
    v = [(sx * w / 2 * (k if y else 1), y * h, sz * d / 2 * (k if y else 1)) for y in (0, 1) for sx, sz in ((-1, -1), (1, -1), (1, 1), (-1, 1))]
    f = [(0, 1, 2, 3), (7, 6, 5, 4), (4, 5, 1, 0), (5, 6, 2, 1), (6, 7, 3, 2), (7, 4, 0, 3)]
    return Part(v, f, color, 0).move(*at)


def gold_stack():
    out = [box(.6, .06, .42, WOOD, bevel=.01)]
    for n, y in ((0, .06), (1, .15), (2, .24)):
        for i in range(2 if n < 2 else 1):
            for j in range(3 - n):
                out.append(ingot(at=((-.13 + .26 * i) if n < 2 else 0, y, (-.13 + .13 * j + .065 * n)), color=GOLD if (i + j + n) % 2 else '#FFCB4D'))
    return out


def gold_pile():
    out = []
    for n in range(4):
        for i in range(4 - n):
            for j in range(4 - n):
                out.append(ingot(.3, .12, .16, (-.48 + .32 * i + .16 * n, .12 * n, -.27 + .18 * j + .09 * n), GOLD if (i + j) % 2 else '#FFCB4D'))
    return out


def money_bag():
    return [lathe([(.17, 0), (.25, .08), (.26, .2), (.19, .36), (.075, .43), (.06, .47), (.12, .56), (.09, .57)], '#C9AE7C', sides=12, smooth=45),
            ring(.07, .02, WOOD2, (0, .455, 0), sides=10),
            slab([(math.cos(a) * .1, math.sin(a) * .1) for a in np.linspace(0, 2 * math.pi, 14, False)], .03, GREEN).turn(rx=-12).move(0, .2, .25),
            box(.03, .13, .02, PAPER, (0, .135, .262)).turn(rx=-12, about=(0, .2, .26)), box(.08, .025, .02, PAPER, (0, .19, .266)).turn(rx=-12, about=(0, .2, .26))]


def bars(w=1.25, h=1.35, door=False):
    c = IRON if not door else STEEL
    out = [box(w, .05, .07, c, (0, y, 0)) for y in (.02, h * .5, h - .05)]
    n = int(w / .14)
    out += [rod((x, 0, 0), (x, h, 0), .018, c, sides=6) for x in np.linspace(-w / 2 + .03, w / 2 - .03, n)]
    if door:
        out += [box(.05, h, .08, STEEL, (s * (w / 2 - .03), 0, 0)) for s in (-1, 1)] + [box(.16, .2, .12, BRASS, (w / 2 - .14, .55, 0), .015), cyl(.02, .02, INK, sides=8).turn(rx=90).move(w / 2 - .14, .66, .06)]
    return out


def bunk():
    out = [box(.05, 1.15, .05, IRON, (x, 0, z)) for x in (-.42, .42) for z in (-.85, .85)]
    for y in (.25, .85):
        out += [box(.86, .05, 1.74, IRON, (0, y, 0)), box(.8, .1, 1.66, '#D7DBE0', (0, y + .05, 0), .03), box(.82, .04, 1.05, '#7C8FA8', (0, y + .12, .28), .015), box(.55, .08, .28, PAPER, (0, y + .14, -.62), .03)]
    return out + [rod((.45, 0, .5), (.45, 1.0, .5), .015, IRON, sides=6), rod((.45, 0, .8), (.45, 1.0, .8), .015, IRON, sides=6)] + [rod((.45, y, .5), (.45, y, .8), .012, IRON, sides=6) for y in (.2, .4, .6, .8)]


def toilet():
    return [lathe([(.14, 0), (.11, .1), (.13, .22), (.21, .36), (.21, .4), (.17, .4), (.12, .3)], '#E8ECEF', sides=14).move(z=.08), box(.36, .34, .15, '#E8ECEF', (0, .36, -.18), .03), ring(.18, .025, '#C9D0D6', (0, .41, .08), sides=16), box(.07, .02, .05, STEEL, (0, .7, -.18), .008)]


def trophy():
    return [box(.22, .1, .22, INK, bevel=.015), box(.14, .05, .01, GOLD2, (0, .03, .11)), lathe([(.07, .1), (.03, .16), (.03, .24), (.1, .3), (.15, .44), (.16, .54), (.14, .54), (.1, .36)], GOLD, sides=14),
            *[ring(.07, .014, GOLD, arc=220, sides=10).turn(rz=0, rx=90).turn(rz=s * 90 + 70).move(s * .15, .42, 0) for s in (-1, 1)],
            slab(star(.06, .025), .02, PAPER).move(0, .43, .145)]


def evidence():
    return [box(.5, .34, .36, '#C79A63', bevel=.01), box(.53, .08, .39, '#B5864F', (0, .33, 0), .01), box(.28, .12, .01, PAPER, (0, .1, .182)), box(.22, .025, .01, RED, (0, .17, .188)), rod((-.1, .41, 0), (.12, .55, .05), .03, STEEL, r2=.025), box(.12, .08, .06, INK, (.13, .4, -.08), .01)]


def key():
    r = [ring(.09, .02, GOLD, sides=14).turn(rx=90).move(0, .36, 0), rod((0, .28, 0), (0, .02, 0), .018, GOLD), box(.08, .035, .025, GOLD, (.045, .03, 0)), box(.06, .035, .025, GOLD, (.035, .09, 0))]
    return r


def guard_cap():
    c = '#2C3E66'
    return [p.move(0, 1.585, .005) for p in (lathe([(.3, .1), (.31, .19), (.37, .27), (.36, .31), (.0, .34)], c, sides=18, smooth=35, cap=False), lathe([(.305, .1), (.315, .1), (.32, .17), (.31, .17)], INK, sides=18, cap=False),
            sheet([[(math.sin(a) * r, y, math.cos(a) * r) for a in np.linspace(.95, -.95, 9)] for r, y in ((.3, .11), (.37, .09), (.44, .055))], INK, .02), slab(star(.06, .03), .02, GOLD).turn(rx=-14).move(0, .23, .355))]


def gang_hat():
    c, band = '#2A2230', '#C9393B'
    return [p.move(0, 1.585, .005) for p in (lathe([(.44, .1), (.45, .12), (.3, .135)], c, sides=20, smooth=35), lathe([(.31, .1), (.32, .2), (.29, .36), (.12, .37), (.0, .31)], c, sides=18, smooth=35, cap=False), lathe([(.318, .13), (.328, .2)], band, sides=18, cap=False))]


def hard_hat():
    c = '#F2C230'
    return [p.move(0, 1.585, .005) for p in (lathe([(.3, .09), (.38, .1), (.37, .12), (.32, .14), (.31, .24), (.22, .34), (.0, .38)], c, sides=18, smooth=35, cap=False), box(.07, .05, .5, '#FFFFFF', (0, .33, 0), .02), box(.16, .1, .03, '#FFFFFF', (0, .17, .31), .01))]


def stairs(rise=2.5, run=3.0, w=1.2, color=STONE, tread='#C6443F'):
    out, n = [], 10
    for i in range(n):
        h = rise * (i + 1) / n
        z = run * (i + .5) / n
        out += [box(w, h - (.5 if h > .6 else 0), run / n, color, (0, .5 if h > .6 else 0, z)), box(w * .6, .02, run / n + .01, tread, (0, h, z))]
        out += [box(w * .6, rise / n, .01, tread, (0, h - rise / n, z - run / n / 2))]
    for s in (-1, 1):
        out += [rod((s * w / 2, .55, 0), (s * w / 2, rise + .55, run), .04, WOOD2, sides=8)]
        out += [box(.06, .55, .06, WOOD, (s * w / 2, rise * k, run * k)) for k in (0, .33, .66, .97)] + [ball(.07, GOLD, (s * w / 2, .62, 0), sides=8, rings=5)]
    # Climbs away from the viewer.
    return [p.scale(1, 1, 1).turn(ry=180) for p in out]


def armour():
    a = STEEL
    return [box(.42, .06, .42, WOOD2, bevel=.015), *[box(.13, .06, .24, a, (s * .09, .06, .03), .02) for s in (-1, 1)], *[lathe([(.065, .1), (.075, .3), (.06, .34), (.08, .4), (.085, .6)], a, (s * .09, 0, 0), sides=9, smooth=25) for s in (-1, 1)],
            lathe([(.2, .56), (.17, .66), (.21, .85), (.2, .98), (.08, 1.05)], a, sides=12, smooth=25).scale(1, 1, .75), box(.03, .34, .03, GOLD, (0, .64, .15)), cyl(.19, .05, WOOD2, (0, .64, 0)).scale(1, 1, .78),
            *[ball(.085, a, (s * .23, .95, 0), sides=9, rings=6) for s in (-1, 1)], *[rod((s * .25, .92, 0), (s * .27, .72, .04), .045, a) for s in (-1, 1)], *[rod((s * .27, .72, .04), (s * .2, .62, .2), .042, a) for s in (-1, 1)],
            lathe([(.1, 1.03), (.125, 1.08), (.125, 1.2), (.08, 1.3), (0, 1.33)], a, sides=10, smooth=20), box(.17, .022, .04, INK, (0, 1.17, .108)), *[ball(.04 - .004 * i, RED, (0, 1.35 + .02 * i, -.03 * i), sides=7, rings=5) for i in range(4)],
            rod((.2, .06, .22), (.2, 1.35, .22), .015, WOOD), slab([(-.05, 0), (.05, 0), (0, .16)], .02, STEEL, (.2, 1.33, .22))]


def throne():
    out = [box(.8, .12, .8, STONE2, bevel=.02), box(.66, .34, .6, GOLD, (0, .12, 0), .03), box(.54, .08, .5, RED, (0, .45, .03), .03), box(.66, .85, .12, GOLD, (0, .45, -.26), .03), box(.5, .62, .06, RED, (0, .55, -.2), .02)]
    out += [slab([(-.33, 0), (.33, 0), (.33, .06), (.2, .1), (.12, .05), (0, .2), (-.12, .05), (-.2, .1), (-.33, .06)][:2] + [(.33, .08), (-.33, .08)], .12, GOLD, (0, 1.28, -.26))]
    for s in (-1, 1):
        out += [box(.1, .28, .52, GOLD, (s * .31, .45, .03), .03), ball(.065, GOLD2, (s * .31, .74, .27), sides=8, rings=5), ball(.065, RED, (s * .3, 1.41, -.26), sides=8, rings=5)]
    return out + [ball(.09, '#3FA7E0', (0, 1.4, -.24), sides=8, rings=5), slab(star(.09, .045), .03, GOLD2, (0, 1.17, -.19))]


def banner(color='#8E2F4F'):
    return [rod((-.36, 1.7, 0), (.36, 1.7, 0), .025, BRASS), ball(.04, GOLD, (-.38, 1.7, 0), sides=8, rings=5), ball(.04, GOLD, (.38, 1.7, 0), sides=8, rings=5), slab([(-.3, .75), (0, .55), (.3, .75), (.3, 1.7), (-.3, 1.7)], .03, color, (0, 0, .02)),
            slab(star(.16, .07), .02, GOLD, (0, 1.2, .045)), box(.6, .05, .035, GOLD, (0, 1.55, .025)), rod((-.3, .75, .03), (0, .55, .03), .015, GOLD), rod((0, .55, .03), (.3, .75, .03), .015, GOLD)]


def fireplace():
    out = [box(.35, 1.1, .5, STONE, (s * .6, 0, 0), .02) for s in (-1, 1)] + [box(1.75, .16, .6, STONE2, (0, 1.1, 0), .03), box(1.0, .3, .45, STONE, (0, .8, 0)), box(.9, .8, .05, INK, (0, 0, -.2)), box(.95, .04, .6, STONE2, (0, 0, .05))]
    out += [rod((-.3, .1, .05), (.3, .1, -.02), .06, WOOD2), rod((-.25, .1, -.08), (.28, .14, .1), .06, WOOD)]
    for x, h, c in ((-.14, .42, '#F26B2B'), (.12, .5, '#F26B2B'), (0, .36, '#FFD23F')):
        out.append(lathe([(.02, 0), (.13, .12), (.09, .28), (0, h)], c, (x, .1, .04), sides=7, smooth=0, glow=True))
    return out + [box(.06, .22, .06, GOLD, (-.55, 1.26, 0)), box(.06, .22, .06, GOLD, (.55, 1.26, 0))]


def royal_bed():
    c = '#8E2F4F'
    out = [box(1.5, .3, 1.9, WOOD2, (0, .08, 0), .03), box(1.4, .18, 1.8, PAPER, (0, .36, 0), .05), box(1.46, .1, 1.25, c, (0, .47, .3), .04), box(1.46, .02, .18, GOLD, (0, .565, -.25)), *[box(.55, .14, .35, PAPER, (s * .33, .52, -.65), .05) for s in (-1, 1)], box(1.5, .75, .1, WOOD2, (0, .3, -.93), .03), box(1.1, .4, .03, c, (0, .55, -.87), .01)]
    out += [cyl(.045, 1.55, WOOD, (x, 0, z), sides=8) for x in (-.72, .72) for z in (-.92, .92)] + [ball(.07, GOLD, (x, 1.58, z), sides=8, rings=5) for x in (-.72, .72) for z in (-.92, .92)]
    return out


def pedestal():
    return [box(.42, .08, .42, STONE2, bevel=.015), cyl(.14, .62, PAPER, (0, .08, 0), top=.12, sides=12), box(.38, .07, .38, STONE2, (0, .7, 0), .015), box(.3, .06, .3, '#8E2F4F', (0, .77, 0), .025)]


def crown():
    out = [lathe([(.13, 0), (.14, .0), (.145, .07), (.135, .07)], GOLD, sides=20, cap=False), ring(.14, .015, GOLD2, (0, .01, 0), sides=20)]
    for i in range(5):
        a = 2 * math.pi * i / 5
        x, z = math.sin(a) * .14, math.cos(a) * .14
        out += [slab([(-.045, 0), (.045, 0), (0, .11)], .015, GOLD).turn(ry=math.degrees(a)).move(x, .06, z), ball(.02, (RED, BLUE, GREEN)[i % 3], (x * 1.03, .18, z * 1.03), sides=7, rings=5), ball(.016, PAPER, (x * 1.08, .035, z * 1.08), sides=6, rings=4)]
    return out


def chest():
    lid = [Part(p.v, p.f, p.color, p.smooth) for p in ()]
    arc = [(.21 * math.cos(a), .21 * math.sin(a)) for a in np.linspace(0, math.pi, 9)]
    lid = [slab(arc, .74, WOOD, smooth=30).turn(ry=90).move(0, .36, 0)] + [slab([(x * 1.06, y * 1.06) for x, y in arc], .07, GOLD2, smooth=30).turn(ry=90).move(x, .36, 0) for x in (-.33, 0, .33)]
    out = [box(.74, .34, .42, WOOD, bevel=.01), *[box(.07, .36, .45, GOLD2, (x, 0, 0), .008) for x in (-.33, 0, .33)], box(.13, .15, .05, GOLD, (0, .27, .22), .012), cyl(.018, .02, INK, sides=8).turn(rx=90).move(0, .35, .245)]
    lid = [p.turn(rx=-38, about=(0, .36, -.21)) for p in lid]
    rnd = np.random.RandomState(4)
    coins = [cyl(.045, .015, GOLD if i % 2 else '#FFCB4D', sides=8).turn(rnd.uniform(-35, 35), 0, rnd.uniform(-35, 35)).move(rnd.uniform(-.29, .29), .35 + rnd.uniform(0, .07), rnd.uniform(-.13, .15)) for i in range(34)]
    return out + lid + coins + [box(.66, .05, .34, GOLD, (0, .31, 0)), ball(.035, RED, (-.12, .42, .05), sides=6, rings=4, smooth=0), ball(.035, '#3FA7E0', (.16, .42, .02), sides=6, rings=4, smooth=0), ball(.03, GREEN, (.02, .43, -.06), sides=6, rings=4, smooth=0)]


def vase():
    p = [(.09, 0), (.1, .02), (.08, .05), (.17, .22), (.19, .34), (.13, .47), (.07, .53), (.07, .58), (.11, .63), (.09, .63)]
    out = [lathe(p, '#2E6FB7', sides=16, smooth=50)]
    for y, r in ((.13, .127), (.34, .19), (.45, .143)):
        out.append(ring(r, .014, PAPER, (0, y, 0), sides=16))
    return out + [ring(.1, .015, GOLD, (0, .63, 0), sides=16), *[ball(.03, PAPER, (.185 * math.sin(a), .27, .185 * math.cos(a)), sides=7, rings=5) for a in np.linspace(0, 2 * math.pi, 8, False)]]


def candelabra():
    out = [lathe([(.13, 0), (.12, .03), (.03, .07), (.025, .3), (.045, .33), (.02, .37), (.02, .5)], GOLD, sides=12, smooth=35)]
    for s in (-1, 0, 1):
        x, y = s * .17, .5 if s == 0 else .44
        if s:
            out += [rod((0, .34, 0), (s * .1, .33, 0), .014, GOLD), rod((s * .1, .33, 0), (x, y, 0), .014, GOLD)]
        out += [cyl(.045, .02, GOLD, (x, y, 0), sides=10), cyl(.022, .14, PAPER, (x, y + .02, 0), sides=8), lathe([(.004, 0), (.018, .025), (0, .07)], '#FFB02E', (x, y + .165, 0), sides=6, smooth=0, glow=True)]
    return out


def grandma():
    """Grandma's painting, on its feet so it can be carried."""
    out = [box(.72, .86, .06, GOLD, (0, .02, 0), .025), box(.58, .72, .02, '#5E7FA3', (0, .09, .03)), box(.8, .05, .05, GOLD2, (0, 0, 0), .01)]
    c = lambda r, col, x, y, z, s=1: slab([(math.cos(a) * r * s, math.sin(a) * r) for a in np.linspace(0, 2 * math.pi, 16, False)], .012, col, (x, y, z))
    out += [slab([(-.22, .1), (.22, .1), (.16, .3), (.06, .36), (-.06, .36), (-.16, .3)], .012, '#8E4B7A', (0, 0, .044)), c(.19, '#E9E6EE', 0, .55, .044), c(.085, '#E9E6EE', 0, .74, .044), c(.13, '#F7A823', 0, .49, .054, .95)]
    out += [c(.038, INK, s * .05, .51, .06) for s in (-1, 1)] + [c(.029, '#CFE7F5', s * .05, .51, .066) for s in (-1, 1)] + [box(.03, .008, .012, INK, (0, .507, .062)), slab([(-.045, .43), (0, .41), (.045, .43), (0, .422)], .012, '#8E2F2F', (0, 0, .062)), *[c(.014, PAPER, x, .345 - .02 * math.cos(x * 20), .056) for x in (-.06, -.02, .02, .06)]]
    return out


def bookshelf():
    out = [box(1.3, 1.5, .06, WOOD2, (0, 0, -.14)), *[box(.06, 1.5, .34, WOOD, (s * .65, 0, 0)) for s in (-1, 1)], *[box(1.3, .05, .34, WOOD, (0, y, 0)) for y in (0, .36, .73, 1.1, 1.46)]]
    r = np.random.RandomState(2)
    cols = [RED, BLUE, GREEN, '#D9A441', '#7B4F9E', '#E4DCC8', '#2F4858']
    for y in (.05, .41, .78, 1.15):
        x = -.58
        while x < .55:
            w = r.uniform(.05, .1)
            out.append(box(w, r.uniform(.2, .28), .2, cols[r.randint(7)], (x + w / 2, y, .01)))
            x += w + (r.uniform(.05, .2) if r.rand() < .15 else .004)
    return out


def battlement():
    return [box(.5, .28, .3, STONE, bevel=.015)]


# --- hideout ------------------------------------------------------------------------------

def map_board():
    out = [box(3.1, .1, .12, WOOD, (0, y, 0), .015) for y in (0, 2.12)] + [box(.1, 2.22, .12, WOOD, (s * 1.5, 0, 0), .015) for s in (-1, 1)] + [box(2.95, 2.1, .04, '#EDE6D2', (0, .05, 0))]
    return out + [box(2.4, .04, .14, WOOD2, (0, -.03, .08))] + [cyl(.02, .16, c, (x, .01, .1), sides=8).turn(rz=90, about=(x, .03, .1)) for x, c in ((-.6, RED), (-.3, BLUE), (0, INK))] + [box(.16, .05, .08, '#5F6B78', (.5, .01, .1), .01)]


def pin(color):
    return [ball(.075, color, (0, 0, .13), sides=12, rings=7), lathe([(.04, 0), (.055, .05), (.03, .08)], color, sides=10).turn(rx=90).move(z=.0), rod((0, 0, 0), (0, 0, -.05), .008, STEEL, sides=6)]


def pin_star():
    """A favour for Fingers."""
    return [slab(star(.14, .065), .05, GOLD, (0, .01, .1)), slab(star(.17, .08), .02, '#7A4FA0', (0, .01, .07)), rod((0, 0, .07), (0, 0, -.05), .008, STEEL, sides=6)]


def workbench():
    out = [box(2.2, .1, .75, OAK, (0, .82, 0), .015), *[box(.1, .82, .1, WOOD2, (x, 0, z)) for x in (-1.0, 1.0) for z in (-.28, .28)], box(2.0, .06, .6, WOOD2, (0, .22, 0)), box(.55, .3, .35, RED, (-.6, .28, .05), .02), box(.56, .02, .36, INK, (-.6, .45, .05)), box(.5, .26, .4, '#C79A63', (.35, .28, 0), .01), box(.4, .22, .3, BLUE, (.82, .28, .05), .02)]
    out += [box(.2, .1, .16, IRON, (.8, .92, .15), .015), box(.08, .14, .16, IRON, (.72, 1.0, .15), .01), box(.08, .14, .16, IRON, (.9, 1.0, .15), .01), rod((.95, 1.06, .15), (1.08, 1.06, .15), .015, STEEL), rod((-.75, .94, .2), (-.35, .94, .1), .02, WOOD), box(.08, .08, .16, STEEL, (-.32, .91, .1), .01), cyl(.06, .16, GREEN, (.2, .92, -.15), sides=10), cyl(.05, .11, PAPER, (-.05, .92, .15), sides=10), ring(.04, .01, PAPER, sides=8).turn(rx=90).move(.0, .97, .15)]
    return out


def pegboard():
    out = [box(2.0, 1.0, .05, '#4F7C8A', bevel=.01), *[box(2.1, .06, .08, WOOD, (0, y, 0)) for y in (-.03, .97)]]
    out += [rod((-.8, .85, .05), (-.8, .4, .05), .025, WOOD), box(.24, .09, .07, STEEL, (-.8, .82, .06), .01), rod((-.45, .8, .05), (-.45, .3, .05), .02, STEEL), ring(.05, .018, STEEL, (0, 0, 0), arc=280, sides=10).turn(rx=90).turn(rz=140).move(-.45, .84, .05), rod((-.2, .75, .05), (-.2, .5, .05), .03, RED), rod((-.2, .5, .05), (-.2, .25, .05), .01, STEEL), rod((.0, .75, .05), (.0, .5, .05), .03, '#F2B632'), rod((.0, .5, .05), (.0, .25, .05), .01, STEEL)]
    out += [slab([(0, .0), (.55, .12), (.55, .24), (0, .24)], .015, STEEL, (.2, .55, .05)), box(.16, .16, .03, WOOD, (.22, .59, .055), .02), ring(.13, .03, '#F26B2B', sides=14).turn(rx=90).move(.42, .3, .06), ring(.08, .025, INK, sides=12).turn(rx=90).move(.8, .28, .06)]
    return out


def shelves():
    out = [box(.06, 1.7, .06, IRON, (x, 0, z)) for x in (-.7, .7) for z in (-.2, .2)] + [box(1.46, .05, .48, STEEL, (0, y, 0)) for y in (.1, .62, 1.14, 1.66)]
    items = [(-.4, .15, .5, .34, '#C79A63'), (.25, .15, .6, .28, '#B5864F'), (-.45, .67, .35, .3, RED), (.0, .67, .36, .36, '#C79A63'), (.45, .67, .3, .22, GREEN), (-.35, 1.19, .6, .3, '#B5864F'), (.35, 1.19, .4, .34, BLUE), (-.1, 1.71, .8, .3, '#C79A63')]
    for x, y, w, h, c in items:
        out += [box(w, h, .36, c, (x, y, 0), .012), box(w * .4, h * .3, .01, PAPER, (x, y + h * .35, .182))]
    return out


def tyres():
    out = []
    for i, (x, z) in enumerate(((0, 0), (.03, .02), (-.02, .01))):
        out += [ring(.25, .1, INK, (x, .1 + .2 * i, z), sides=18, around=8), ring(.16, .02, '#3A404C', (x, .19 + .2 * i, z), sides=18)]
    return out + [ring(.25, .1, INK, sides=18, around=8).turn(rx=78).move(.45, .34, .12), cyl(.15, .06, STEEL, sides=12).turn(rx=78).move(.45, .34, .09)]


def garage_door():
    out = [box(3.6, .36, .08, '#C9D2DA' if i % 2 else '#BBC5CE', (0, .02 + .38 * i, 0), .02) for i in range(7)]
    out += [box(.14, 2.75, .18, IRON, (s * 1.87, 0, 0)) for s in (-1, 1)] + [box(3.9, .2, .3, IRON, (0, 2.7, 0), .02), box(.3, .05, .06, INK, (0, .5, .06), .01)]
    return out + [box(.5, .22, .02, '#8FD0EE', (x, 1.94, .035), .005) for x in (-1.2, -.4, .4, 1.2)]


def lamp():
    return [rod((0, 0, 0), (0, 1.0, 0), .012, INK, sides=6), lathe([(.3, -.2), (.29, -.18), (.09, 0), (.06, .06)], GREEN, sides=16, cap=False), lathe([(.06, .06), (.09, -.01), (.28, -.19), (.3, -.2)][::1], '#F4F0E4', sides=16, cap=False).scale(.98, 1, .98), ball(.09, '#FFE9A0', (0, -.12, 0), sides=10, rings=6, glow=True)]


def sofa():
    c, d = '#C46A3A', '#A95530'
    return [box(1.8, .3, .75, d, (0, .1, 0), .04), *[box(.78, .16, .62, c, (s * .4, .38, .05), .05) for s in (-1, 1)], box(1.8, .55, .22, c, (0, .35, -.3), .07), *[box(.2, .42, .78, d, (s * .88, .2, 0), .06) for s in (-1, 1)], *[box(.08, .1, .08, INK, (x, 0, z)) for x in (-.8, .8) for z in (-.28, .28)], box(.3, .3, .1, '#3D76C2', (-.55, .5, -.08), .05).turn(rx=-18, about=(-.55, .5, -.1)), box(.18, .02, .14, PAPER, (.3, .545, .1)).turn(ry=20, about=(.3, .5, .1))]


def spool_table():
    return [cyl(.42, .06, OAK, sides=18), cyl(.2, .4, WOOD, (0, .06, 0), sides=14), cyl(.45, .06, OAK, (0, .46, 0), sides=18), cyl(.05, .1, RED, (.12, .52, .1), sides=10), box(.3, .015, .22, PAPER, (-.1, .52, -.08)).turn(ry=25), box(.12, .02, .17, '#2F4858', (-.02, .53, .2)).turn(ry=-15)]


def barrel():
    return [lathe([(.25, 0), (.27, .02), (.27, .27), (.285, .29), (.27, .31), (.27, .54), (.285, .56), (.27, .58), (.27, .82), (.25, .84)], BLUE, sides=16, smooth=25), box(.2, .2, .01, '#F2B632', (0, .3, .275)), cyl(.04, .03, STEEL, (.1, .84, .05), sides=8)]


def locked_door():
    """A steel door for rooms that need the safecracker. One metre wide."""
    return [box(1.0, 1.5, .14, IRON, bevel=.02), box(.84, 1.3, .04, STEEL, (0, .1, .07), .015), cyl(.17, .06, BRASS, sides=16).turn(rx=90).move(0, .85, .09), ring(.12, .02, GOLD, sides=14).turn(rx=90).move(0, .85, .16), *[rod((0, .85, .16), (.12 * math.cos(a), .85 + .12 * math.sin(a), .16), .012, GOLD, sides=6) for a in np.linspace(.4, .4 + 2 * math.pi, 3, False)], *[cyl(.025, .02, BRASS, sides=8).turn(rx=90).move(x, y, .09) for x in (-.36, .36) for y in (.18, .55, .95, 1.32)]]


PROPS = dict(vault_door=vault_door, vault_frame=vault_frame, teller=teller, deposit_boxes=deposit_boxes, rope_stand=rope_stand, gold_stack=gold_stack, gold_pile=gold_pile, money_bag=money_bag,
             cell_bars=bars, cell_door=lambda: bars(1.1, 1.35, True), bunk=bunk, toilet=toilet, trophy=trophy, evidence=evidence, key=key, guard_cap=guard_cap, gang_hat=gang_hat, hard_hat=hard_hat, pin_star=pin_star,
             stairs=stairs, armour=armour, throne=throne, banner=banner, fireplace=fireplace, royal_bed=royal_bed, pedestal=pedestal, crown=crown, chest=chest, vase=vase, candelabra=candelabra, grandma=grandma, bookshelf=bookshelf, battlement=battlement, locked_door=locked_door,
             map_board=map_board, pin_open=lambda: pin(RED), pin_done=lambda: pin(GREEN), pin_locked=lambda: pin('#8A919C'), workbench=workbench, pegboard=pegboard, shelves=shelves, tyres=tyres, garage_door=garage_door, lamp=lamp, sofa=sofa, spool_table=spool_table, barrel=barrel,
             **props_city.LOOT, **props_city.DECOR)

if __name__ == '__main__':
    made = {n: f() for n, f in PROPS.items()}
    print(sum(save('Props/' + n, p) for n, p in made.items()), 'triangles')
    if len(sys.argv) > 1:
        import render as r
        r.reset()
        made = {n: p for n, p in made.items() if n in sys.argv[2:] or len(sys.argv) < 3}
        for i, (n, p) in enumerate(made.items()):
            r.add([q.copy() for q in p], ((i % 9) * 2.6, -(i // 9) * 3.0, 0), 0)
        r.shoot(sys.argv[1], (10.4, -5.3, 0), 24, 25, 22, (1900, 1300))
