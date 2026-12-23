"""Furniture and loot of the apartments, shops, offices, gang houses and special jobs.
Origin is on the floor, front faces +z, the same as props.py."""
import math

import numpy as np

from kit import ball, box, cyl, lathe, ring, rod, sheet, slab, star

GOLD, GOLD2, STEEL, IRON, INK = '#F2B632', '#D8901F', '#AEB9C5', '#66727F', '#262A33'
WOOD, WOOD2, OAK, PAPER, RED = '#8A5A36', '#6B4226', '#B98050', '#F4F0E4', '#C9393B'
GREEN, BLUE, BRASS, GLASS, BONE = '#3E9B5C', '#3D76C2', '#C99A3B', '#BFE4F2', '#EFE6CF'
HAZARD, GLOW, TEAL, PINK, ORANGE = '#F2C230', '#8CFF4A', '#2FA39A', '#F06FA8', '#F28C38'


def circle(r, n=18, x=0, y=0, sx=1):
    return [(x + math.cos(a) * r * sx, y + math.sin(a) * r) for a in np.linspace(0, 2 * math.pi, n, False)]


# --- loot ---------------------------------------------------------------------------------

def guitar():
    body = lambda k: [(x * k, y * k) for x, y in [(0, .0), (.17, .04), (.22, .17), (.15, .3), (.17, .42), (.08, .52), (-.08, .52), (-.17, .42), (-.15, .3), (-.22, .17), (-.17, .04)]]
    return [box(.3, .04, .24, INK, bevel=.01), rod((-.1, .02, -.08), (0, .5, -.09), .015, IRON), rod((.1, .02, -.08), (0, .5, -.09), .015, IRON),
            slab(body(1), .09, RED, (0, .1, 0)), slab(body(.78), .1, ORANGE, (0, .15, 0)), slab(circle(.05), .012, INK, (0, .38, .053)), box(.05, .5, .03, WOOD2, (0, .5, .045)), box(.09, .14, .03, INK, (0, .98, .045), .008),
            box(.12, .02, .03, INK, (0, .24, .055)), *[box(.004, .74, .004, STEEL, (x, .26, .064)) for x in (-.015, 0, .015)], *[box(.02, .02, .02, GOLD, (s * .055, y, .045)) for s in (-1, 1) for y in (1.01, 1.05, 1.09)]]


def diamond():
    d = lathe([(0, 0), (.16, .17), (.16, .18), (.1, .25)], '#5FD4FF', sides=8, smooth=0, glow=True)
    return [box(.3, .06, .3, '#2E2A55', bevel=.02), cyl(.05, .05, GOLD, (0, .06, 0), sides=8), d.move(0, .1, 0), *[box(.02, .1, .02, '#FFFFFF', (x, y, .1), glow=True) for x, y in ((.12, .3), (-.14, .22))]]


def arcade():
    side = [(.32, 0), (.32, .75), (.38, .82), (.38, .9), (.1, 1.05), (.05, 1.5), (.2, 1.62), (.2, 1.78), (-.32, 1.78), (-.32, 0)]
    out = [slab(side, .05, BLUE, (0, 0, 0)).turn(ry=-90).move(s * .33) for s in (-1, 1)]
    out += [box(.62, 1.7, .4, '#2E2A55', (0, 0, -.13)), box(.62, .78, .3, '#2E2A55', (0, 0, .14)), box(.62, .16, .3, '#2E2A55', (0, 1.6, 0)), box(.6, .16, .1, PINK, (0, 1.6, .16), glow=True), slab(star(.07, .03), .02, HAZARD, (0, 1.68, .22), glow=True)]
    out += [box(.5, .48, .02, '#35E0C2', (0, 1.02, .12), glow=True).turn(rx=-8, about=(0, 1.02, .12)), box(.62, .05, .32, INK, (0, .85, .23)), rod((-.15, .9, .25), (-.15, 1.0, .25), .012, STEEL), ball(.03, RED, (-.15, 1.01, .25), sides=8, rings=5)]
    out += [cyl(.025, .02, c, (x, .9, .28), sides=8) for x, c in ((.02, HAZARD), (.1, RED), (.18, GREEN))] + [box(.12, .16, .02, HAZARD, (0, .35, .3)), box(.03, .06, .02, INK, (0, .4, .31))]
    return out


def server():
    out = [box(.7, 1.6, .7, INK, bevel=.02)]
    for i in range(7):
        y = .12 + i * .2
        out += [box(.6, .16, .02, IRON, (0, y, .35)), *[box(.03, .03, .01, c, (x, y + .06, .365), glow=True) for x, c in ((-.24, GLOW), (-.18, GLOW if i % 2 else ORANGE), (-.12, '#4AC8FF'))], box(.26, .03, .01, INK, (.12, y + .07, .365))]
    return out


def laptop():
    return [box(.42, .03, .3, STEEL, bevel=.008), box(.34, .005, .14, INK, (0, .03, -.03)), box(.1, .005, .06, IRON, (0, .03, .1)), box(.42, .28, .02, STEEL, (0, .03, -.15)).turn(rx=-16, about=(0, .03, -.15)), box(.38, .24, .01, '#62C9F2', (0, .05, -.137), glow=True).turn(rx=-16, about=(0, .03, -.15))]


def gold_statue():
    """A gang boss who ordered a statue of himself."""
    g = GOLD
    return [box(.42, .16, .42, INK, bevel=.02), box(.24, .07, .01, GOLD2, (0, .04, .21)), *[box(.09, .28, .1, g, (s * .06, .16, 0), .02) for s in (-1, 1)], lathe([(.13, .42), (.17, .52), (.15, .68), (.06, .76)], g, sides=12), ball(.13, g, (0, .86, 0)), lathe([(.19, .93), (.19, .95), (.11, .95), (.1, 1.05), (0, 1.06)], GOLD2, sides=14),
            rod((-.14, .68, 0), (-.22, .5, .06), .035, g), rod((-.22, .5, .06), (-.1, .48, .14), .032, g), rod((.14, .68, 0), (.26, .8, .02), .035, g), rod((.26, .8, .02), (.26, .98, .02), .032, g), ball(.045, g, (.26, 1.0, .02), sides=8, rings=5), box(.12, .03, .04, GOLD2, (0, .8, .12))]


def briefcase():
    return [box(.52, .36, .16, WOOD2, bevel=.025), box(.53, .03, .17, WOOD, (0, .2, 0)), *[box(.06, .06, .02, GOLD, (s * .15, .18, .085)) for s in (-1, 1)], *[box(.02, .06, .03, INK, (s * .08, .36, 0)) for s in (-1, 1)], box(.18, .025, .04, INK, (0, .41, 0), .008), box(.1, .02, .02, '#6FCF7C', (.05, .35, .06)), box(.12, .02, .02, '#6FCF7C', (-.1, .355, .06))]


def motorbike():
    out = [ring(.25, .08, INK, sides=18, around=8).turn(rz=90).move(0, .33, z) for z in (-.55, .6)] + [cyl(.14, .06, STEEL, sides=12).turn(rz=90).move(.03, .33, z) for z in (-.55, .6)]
    out += [box(.2, .28, .4, IRON, (0, .28, 0), .04), ball(.19, RED, (0, .72, .12)).scale(.8, .75, 1.5, about=(0, .72, .12)), box(.24, .1, .5, INK, (0, .66, -.3), .04), box(.2, .06, .3, RED, (0, .62, -.55), .03)]
    out += [rod((s * .1, .33, .6), (s * .1, .9, .4), .025, STEEL) for s in (-1, 1)] + [rod((-.32, .97, .3), (.32, .97, .3), .02, STEEL), ball(.1, HAZARD, (0, .85, .5), sides=10), ball(.07, '#FFF6C9', (0, .85, .56), sides=10, glow=True)]
    return out + [rod((s * .15, .27, .1), (s * .17, .3, -.75), .045, STEEL) for s in (-1, 1)] + [rod((s * .24, .97, .3), (s * .36, .97, .24), .03, INK) for s in (-1, 1)]


def glow_rod():
    """What Fingers wants from the power plant."""
    return [cyl(.22, .08, HAZARD, sides=8), cyl(.17, .05, INK, (0, .08, 0), sides=8), cyl(.09, .5, GLOW, (0, .13, 0), sides=10, glow=True), cyl(.17, .06, INK, (0, .62, 0), sides=8), cyl(.12, .06, HAZARD, (0, .68, 0), sides=8), *[rod((.15 * math.cos(a), .1, .15 * math.sin(a)), (.15 * math.cos(a), .64, .15 * math.sin(a)), .018, STEEL) for a in np.linspace(0, 2 * math.pi, 4, False)], ring(.08, .018, INK, (0, 0, 0), arc=180, sides=8).turn(rx=90).turn(rz=90).move(0, .74, 0)]


def dino_skull():
    b = BONE
    out = [box(.7, .08, .5, WOOD2, bevel=.02), rod((0, .08, 0), (0, .35, 0), .03, IRON), ball(.24, b, (0, .55, -.06)).scale(1, .95, 1.1, about=(0, .55, -.06)), box(.34, .2, .36, b, (0, .42, .18), .05), box(.28, .08, .36, b, (0, .3, .15), .03).turn(rx=14, about=(0, .34, -.05))]
    out += [ball(.075, INK, (s * .15, .6, .11), sides=10) for s in (-1, 1)] + [ball(.025, INK, (s * .06, .57, .36), sides=6, rings=4) for s in (-1, 1)]
    return out + [lathe([(.022, 0), (0, -.07)][::-1], '#FFFFFF', (s * x, .43, z), sides=5, smooth=0) for s in (-1, 1) for x, z in ((.14, .34), (.05, .355), (.155, .25), (.155, .17))]


def lucky_hat():
    """Fingers' hat, kept as evidence."""
    return [lathe([(.24, 0), (.25, .015), (.14, .03)], '#7A4FA0', sides=18), lathe([(.145, .02), (.15, .1), (.12, .19), (.06, .2), (0, .17)], '#7A4FA0', sides=16), lathe([(.152, .03), (.155, .07)], HAZARD, sides=16, cap=False), slab([(0, 0), (.05, .1), (.02, .2), (-.03, .1)], .01, GREEN, (.15, .06, .03)).turn(rz=-14, about=(.15, .06, 0))]


def cheese():
    return [cyl(.24, .16, '#F7C948', sides=20), cyl(.245, .03, RED, (0, .0, 0), sides=20), cyl(.245, .03, RED, (0, .125, 0), sides=20), *[cyl(r, .015, '#C98A1C', (x, .155, z), sides=8) for x, z, r in ((.08, .06, .04), (-.1, .02, .03), (.0, -.12, .035), (.13, -.08, .02))]]


def gnome():
    return [cyl(.17, .06, GREEN, sides=12), lathe([(.11, .06), (.15, .16), (.11, .34), (.05, .38)], BLUE, sides=12), box(.24, .03, .02, INK, (0, .18, .13)), ball(.09, '#F7B98A', (0, .43, .01), sides=10), lathe([(.02, .25), (.09, .36), (.09, .43)], PAPER, (0, 0, .05), sides=10), ball(.025, '#F28C6A', (0, .44, .11), sides=6, rings=4), lathe([(.12, .47), (.07, .6), (0, .78)], RED, sides=12), *[ball(.04, '#F7B98A', (s * .15, .24, .06), sides=7, rings=5) for s in (-1, 1)], rod((.17, .05, .08), (.17, .5, .08), .012, WOOD), lathe([(.05, .5), (.02, .52), (0, .56)], STEEL, (.17, 0, .08), sides=6)]


def aquarium():
    out = [box(1.1, .45, .5, WOOD2, bevel=.02), box(1.04, .5, .44, '#4FB6DE', (0, .47, 0)), box(1.1, .05, .5, INK, (0, .45, 0)), box(1.1, .07, .5, INK, (0, .97, 0)), box(1.0, .06, .45, '#E8C98A', (0, .5, .005))]
    for x, y, c, s in ((-.25, .75, ORANGE, 1), (.2, .83, PINK, -1), (.05, .64, HAZARD, 1)):
        out += [slab([(-.09 * s, 0), (0, .05), (.09 * s, 0), (.14 * s, .05), (.14 * s, -.05), (.09 * s, 0), (0, -.05)][::s], .02, c, (x, y, .235)), box(.015, .015, .01, INK, (x - .05 * s, y, .25))]
    return out + [slab([(-.03, 0), (.03, 0), (.05, .2), (0, .3), (-.04, .15)], .02, GREEN, (x, .55, .23)) for x in (-.42, .4)]


def roulette():
    out = [box(1.7, .1, .85, WOOD2, (0, .62, 0), .03), box(1.56, .02, .72, GREEN, (0, .72, 0)), *[cyl(.06, .62, WOOD, (s * .68, 0, z), sides=8) for s in (-1, 1) for z in (-.28, .28)], lathe([(.3, .72), (.32, .8), (.28, .82), (.2, .76), (0, .77)], WOOD, (-.45, 0, 0), sides=20)]
    out += [box(.04, .015, .1, RED if i % 2 else INK, (0, .785, .23)).turn(ry=i * 30).move(-.45) for i in range(12)] + [cyl(.03, .1, GOLD, (-.45, .77, 0), sides=8)]
    return out + [box(.13, .005, .13, RED if (i + j) % 2 else INK, (.12 + .16 * i, .741, -.2 + .18 * j)) for i in range(4) for j in range(3)] + [cyl(.035, .04 + .02 * i, c, (.2 + .16 * i, .745, .29), sides=10) for i, c in enumerate((RED, BLUE, HAZARD))]


# --- homes --------------------------------------------------------------------------------

def plant():
    out = [lathe([(.14, 0), (.19, .28), (.2, .32), (.16, .32)], '#D9734E', sides=12), cyl(.16, .02, WOOD2, (0, .29, 0), sides=12)]
    for i in range(7):
        a = i * 2.4
        out.append(slab([(-.05, 0), (.05, 0), (.09, .3), (0, .55), (-.09, .3)], .015, GREEN if i % 2 else '#57B86F').turn(rx=16 + 5 * (i % 3), ry=0).turn(ry=math.degrees(a)).move(0, .3, 0))
    return out


def single_bed():
    return [box(1.0, .28, 1.9, OAK, (0, .06, 0), .03), box(.94, .16, 1.8, PAPER, (0, .3, 0), .05), box(.98, .09, 1.2, TEAL, (0, .4, .3), .04), box(.6, .12, .34, PAPER, (0, .44, -.66), .05), box(1.0, .6, .08, OAK, (0, .2, -.94), .03)]


def bathtub():
    return [box(.85, .5, 1.7, '#F2F5F7', (0, .06, 0), .1), box(.65, .02, 1.45, '#7CCBEA', (0, .55, 0)), *[ball(r, '#FFFFFF', (x, .57, z), sides=8, rings=5) for x, z, r in ((-.1, .3, .12), (.12, .42, .1), (.05, .15, .09), (-.18, .05, .07))], rod((0, .5, -.8), (0, .85, -.8), .025, STEEL), rod((0, .85, -.8), (0, .8, -.62), .022, STEEL), box(.12, .09, .08, HAZARD, (.18, .56, -.1), .03), ball(.035, HAZARD, (.18, .68, -.07), sides=7, rings=5)]


def kitchen():
    out = [box(2.0, .8, .6, '#E9EDF0', (0, 0, 0), .015), box(2.06, .06, .66, OAK, (0, .8, 0), .015), *[box(.44, .6, .02, TEAL, (-.73 + i * .49, .12, .3), .008) for i in range(4)], *[box(.12, .02, .03, STEEL, (-.73 + i * .49, .62, .32)) for i in range(4)]]
    out += [box(.5, .02, .4, STEEL, (-.6, .86, 0)), rod((-.6, .86, -.2), (-.6, 1.1, -.2), .02, STEEL), rod((-.6, 1.1, -.2), (-.6, 1.08, -.05), .018, STEEL), box(.55, .02, .5, INK, (.55, .86, 0)), *[ring(.08, .012, RED, (.55 + x, .885, z), sides=10, glow=True) for x in (-.13, .13) for z in (-.12, .12)]]
    return out + [cyl(.11, .16, RED, (.42, .88, .12), sides=12), rod((.52, 1.0, .12), (.72, 1.0, .16), .015, INK), cyl(.05, .1, PAPER, (0, .86, .1), sides=8)]


def washer():
    return [box(.65, .85, .62, '#EEF2F5', bevel=.03), box(.6, .12, .02, STEEL, (0, .7, .31)), cyl(.03, .03, INK, sides=8).turn(rx=90).move(.2, .76, .32), ring(.19, .03, STEEL, sides=16).turn(rx=90).move(0, .37, .32), cyl(.17, .02, '#4F87B8', sides=16).turn(rx=90).move(0, .37, .31), box(.12, .1, .02, PINK, (-.03, .3, .33), .02)]


def bicycle():
    out = [ring(.3, .025, INK, sides=18).turn(rz=90).move(0, .33, z) for z in (-.48, .48)] + [rod((0, .33, -.48), (0, .4, 0), .02, TEAL), rod((0, .4, 0), (0, .8, .36), .02, TEAL), rod((0, .8, -.18), (0, .8, .36), .02, TEAL), rod((0, .4, 0), (0, .88, -.22), .02, TEAL), rod((0, .33, .48), (0, .92, .34), .02, TEAL), rod((0, .33, -.48), (0, .8, -.18), .018, TEAL)]
    return out + [rod((-.24, .94, .33), (.24, .94, .33), .018, STEEL), box(.13, .05, .24, INK, (0, .88, -.22), .02), box(.3, .2, .22, OAK, (0, .72, .52), .02)]


def mailboxes():
    return [box(1.3, 1.2, .25, IRON, bevel=.015), *[box(.28, .25, .02, BRASS, (-.45 + .3 * i, .1 + .28 * j, .125), .006) for i in range(4) for j in range(4)], *[box(.14, .02, .01, INK, (-.45 + .3 * i, .24 + .28 * j, .14)) for i in range(4) for j in range(4)]]


# --- shops --------------------------------------------------------------------------------

def goods(seed, w, y, z, h=.26, colours=(RED, HAZARD, GREEN, BLUE, ORANGE, PINK, TEAL, PAPER)):
    r = np.random.RandomState(seed)
    out, x = [], -w / 2
    while x < w / 2 - .1:
        k = r.uniform(.09, .15)
        c = colours[r.randint(len(colours))]
        if r.rand() < .35:
            out.append(cyl(k / 2, r.uniform(.6, 1) * h, c, (x + k / 2, y, z), sides=8))
        else:
            out.append(box(k, r.uniform(.6, 1) * h, .16, c, (x + k / 2, y, z)))
        x += k + .015
    return out


def shop_shelf():
    out = [box(1.7, 1.35, .06, '#DDE4EA', (0, 0, 0)), *[box(.06, 1.38, .56, STEEL, (s * .85, 0, 0)) for s in (-1, 1)]]
    for i, y in enumerate((.08, .5, .92)):
        out.append(box(1.7, .04, .56, STEEL, (0, y, 0)))
        out += goods(i, 1.55, y + .04, .17) + goods(i + 10, 1.55, y + .04, -.17)
        out += [box(1.7, .05, .01, HAZARD, (0, y - .01, s * .285)) for s in (-1, 1)]
    return out


def freezer():
    out = [box(1.8, .75, .8, '#E8F1F6', bevel=.04), box(1.6, .02, .6, '#7CC7E8', (0, .7, 0)), box(1.82, .1, .82, BLUE, (0, .2, 0), .01), box(1.8, .08, .06, STEEL, (0, .75, .37)), box(1.8, .08, .06, STEEL, (0, .75, -.37)), *[box(.06, .08, .8, STEEL, (x, .75, 0)) for x in (-.88, 0, .88)]]
    return out + [p.move(0, 0, z) for i, z in enumerate((-.18, 0, .18)) for p in goods(20 + i, 1.5, .7, 0, .14)]


def fruit_stand():
    out = [box(1.5, .5, .8, OAK, bevel=.02), box(1.6, .05, .06, WOOD, (0, .62, .4)), box(1.6, .22, .06, WOOD, (0, .5, -.4))]
    for i, (c, r) in enumerate(((RED, .075), (ORANGE, .08), (GREEN, .075), (HAZARD, .07))):
        x = -.55 + i * .37
        out += [box(.33, .1, .7, WOOD2, (x, .5, 0), .01), *[ball(r, c, (x + dx, .64 + dy, z), sides=8, rings=5) for z in (-.24, -.08, .08, .24) for dx, dy in ((-.08, 0), (.08, 0))]]
    return out + [box(.02, 1.5, .02, WOOD, (s * .75, 0, -.36)) for s in (-1, 1)] + [sheet([[(x, 1.55 - .3 * t, -.45 + 1.0 * t) for x in np.linspace(-.85, .85, 3)] for t in (0, 1)], c, .03) for c in (RED,)]


def glass_case():
    out = [box(1.5, .62, .6, '#4B3A78', bevel=.02), box(1.56, .05, .64, GOLD, (0, .6, 0), .01), box(1.42, .03, .52, '#EFE7FB', (0, .65, 0)), *[box(.03, .3, .03, GOLD, (sx * .73, .65, sz * .28)) for sx in (-1, 1) for sz in (-1, 1)], *[box(1.5, .03, .03, GOLD, (0, .94, z)) for z in (-.28, .28)], *[box(.03, .03, .58, GOLD, (x, .94, 0)) for x in (-.73, .73)]]
    for i, c in enumerate(('#5FD4FF', '#FF6A8A', '#7CF29A', '#FFD84A', '#C79BFF')):
        out += [cyl(.07, .05, INK, (-.54 + .27 * i, .68, .02), sides=10), lathe([(0, 0), (.055, .06), (.035, .09)], c, (-.54 + .27 * i, .72, .02), sides=6, smooth=0, glow=True)]
    return out


def record_rack():
    out = [box(1.5, .55, .7, WOOD, bevel=.02), box(1.5, .3, .04, WOOD2, (0, .5, -.33)), box(1.5, .16, .04, WOOD2, (0, .5, .33))]
    r = np.random.RandomState(3)
    cols = (RED, HAZARD, TEAL, PINK, BLUE, INK, ORANGE)
    return out + [box(.32, .3, .015, cols[r.randint(7)], (-.55 + .37 * i, .5, -.24 + .07 * j)).turn(rx=-14, about=(0, .5, -.24 + .07 * j)) for i in range(4) for j in range(7)]


def drum_kit():
    out = [cyl(.3, .32, RED, sides=16).turn(rx=90).move(0, .32, .0), cyl(.285, .335, PAPER, sides=16).turn(rx=90).move(0, .32, -.005), slab(star(.12, .05), .01, HAZARD, (0, .32, .34)), cyl(.16, .15, RED, (-.2, .68, .1), sides=14), cyl(.16, .15, RED, (.2, .68, .1), sides=14), cyl(.2, .22, RED, (.5, .35, -.2), sides=14), cyl(.17, .12, STEEL, (-.5, .45, -.2), sides=14)]
    for x, h, z in ((-.6, 1.0, .15), (.62, 1.05, .1)):
        out += [rod((x, 0, z), (x, h, z), .015, STEEL), lathe([(.24, 0), (.03, .04)], GOLD, (x, h, z), sides=16)]
    return out + [rod((x, 0, z), (x, .5, z), .015, STEEL) for x, z in ((.5, -.1), (.4, -.3), (.62, -.3), (-.5, -.2))] + [cyl(.16, .06, INK, (0, .45, -.55), sides=12), rod((0, 0, -.55), (0, .45, -.55), .02, STEEL)]


def neon(shape='star'):
    out = [box(1.3, .7, .04, INK, (0, 0, -.02), .02)]
    if shape == 'note':
        out += [ball(.09, '#FF5FB2', (-.2, .2, .03), glow=True), rod((-.12, .2, .03), (-.12, .55, .03), .02, '#FF5FB2', glow=True), rod((-.12, .55, .03), (.16, .6, .03), .035, '#FF5FB2', glow=True), rod((.16, .25, .03), (.16, .6, .03), .02, '#FF5FB2', glow=True), ball(.09, '#FF5FB2', (.08, .25, .03), glow=True)]
    elif shape == 'gem':
        p = [(-.3, .45), (-.16, .6), (.16, .6), (.3, .45), (0, .12), (-.3, .45), (.3, .45)]
        out += [rod((*a, .03), (*b, .03), .02, '#5FE8FF', glow=True) for a, b in zip(p, p[1:])]
    else:
        p = [(x, y + .35) for x, y in star(.28, .12)]
        out += [rod((*a, .03), (*b, .03), .02, HAZARD, glow=True) for a, b in zip(p, p[1:] + p[:1])]
    return out + [rod((*a, .02), (*b, .02), .014, '#FF6A5F', glow=True) for a, b in (((-.6, .05), (.6, .05)), ((.6, .05), (.6, .65)), ((.6, .65), (-.6, .65)), ((-.6, .65), (-.6, .05)))]


def vending():
    return [box(.85, 1.75, .7, RED, bevel=.04), box(.55, 1.1, .02, '#DFF4FF', (-.1, .5, .35), glow=True), *[cyl(.05, .15, (BLUE, GREEN, ORANGE, HAZARD)[(i + j) % 4], (-.29 + .13 * i, .56 + .26 * j, .37), sides=8) for i in range(4) for j in range(4)], box(.16, .5, .02, INK, (.31, .9, .35)), box(.5, .16, .03, INK, (-.1, .2, .35)), box(.8, .1, .02, PAPER, (0, 1.63, .35))]


# --- offices ------------------------------------------------------------------------------

def cubicle():
    out = [box(1.7, .05, .7, PAPER, (0, .7, .05), .01), box(1.76, 1.1, .06, '#6C8EAE', (0, 0, -.33), .01), *[box(.06, 1.1, .75, '#6C8EAE', (s * .85, 0, .02), .01) for s in (-1, 1)]]
    out += [box(.5, .34, .04, INK, (-.2, .84, -.1), .01), box(.44, .28, .01, '#8FE3FF', (-.2, .87, -.075), glow=True), box(.08, .1, .06, INK, (-.2, .75, -.12)), box(.36, .02, .14, INK, (-.2, .75, .15)), box(.2, .03, .28, PAPER, (.35, .75, .1)), box(.1, .1, .01, HAZARD, (.2, .85, -.295)), box(.1, .1, .01, PINK, (.4, .8, -.295)), cyl(.04, .09, RED, (.6, .75, 0), sides=8)]
    return out + [box(.42, .08, .42, INK, (-.1, .4, .62), .03), rod((-.1, .05, .62), (-.1, .4, .62), .03, IRON), box(.42, .42, .06, INK, (-.1, .52, .83), .03), ring(.2, .02, IRON, (-.1, .04, .62), sides=10)]


def water_cooler():
    return [box(.36, .85, .36, PAPER, bevel=.03), cyl(.15, .4, '#7CCBEA', (0, .87, 0), sides=14), cyl(.08, .06, '#5AA9CF', (0, .84, 0), sides=10), box(.2, .16, .04, IRON, (0, .5, .17)), box(.04, .04, .05, BLUE, (-.05, .62, .2)), box(.04, .04, .05, RED, (.05, .62, .2)), cyl(.04, .3, '#FFFFFF', (.21, .5, .05), sides=8)]


def meeting_table():
    out = [box(3.0, .08, 1.1, WOOD, (0, .66, 0), .03), *[box(.5, .66, .5, WOOD2, (s * .9, 0, 0), .02) for s in (-1, 1)]]
    for i, x in enumerate((-1.0, 0, 1.0)):
        out += [box(.22, .01, .3, PAPER, (x, .74, s * .32)) for s in (-1, 1)] + [cyl(.035, .1, BLUE, (x + .2, .74, .3), sides=8)]
        for s in (-1, 1):
            out += [box(.42, .08, .4, INK, (x, .38, s * .85), .02), box(.42, .45, .06, INK, (x, .5, s * 1.03), .02), box(.06, .38, .06, IRON, (x, 0, s * .85))]
    return out


def reception():
    out = [box(2.4, .95, .6, '#F2F5F7', bevel=.03), box(2.5, .06, .75, WOOD, (0, .95, 0), .015), box(2.0, .1, .02, '#35C2E0', (0, .45, .31), glow=True), slab(star(.18, .09, 6), .03, INK, (0, .68, .31))]
    return out + [box(.4, .3, .04, INK, (-.6, 1.03, -.1)), box(.2, .1, .12, INK, (.5, 1.01, 0), .02), cyl(.03, .12, RED, (.85, 1.01, .1), sides=8), ball(.06, PINK, (.85, 1.17, .1), sides=8, rings=5)]


def elevator():
    return [box(1.7, 1.85, .2, IRON, bevel=.02), box(.64, 1.6, .04, STEEL, (-.34, .02, .1), .008), box(.64, 1.6, .04, STEEL, (.34, .02, .1), .008), box(.02, 1.6, .05, INK, (0, .02, .1)), box(.3, .1, .02, ORANGE, (0, 1.68, .1), glow=True), box(.08, .16, .02, BRASS, (.76, .8, .1)), cyl(.02, .02, HAZARD, sides=8).turn(rx=90).move(.76, .9, .11)]


def whiteboard():
    pts = [(-.6, .85), (-.35, 1.0), (-.1, .92), (.15, 1.2), (.35, 1.1), (.6, 1.4)]
    return [box(1.7, .95, .04, STEEL, (0, .65, 0), .01), box(1.6, .85, .02, '#FFFFFF', (0, .7, .02)), *[rod((*a, .035), (*b, .035), .012, RED) for a, b in zip(pts, pts[1:])], box(1.0, .03, .06, STEEL, (0, .63, .04)), *[box(.03, .7, .03, IRON, (s * .7, 0, -.02)) for s in (-1, 1)], *[box(.03, .03, .5, IRON, (s * .7, 0, 0)) for s in (-1, 1)]]


def globe():
    return [box(.5, .1, .5, INK, bevel=.02), cyl(.05, .3, BRASS, (0, .1, 0), sides=8), ball(.34, '#3D8FC9', (0, .74, 0), sides=18, rings=10), ring(.38, .02, GOLD, sides=20).turn(rx=90, rz=0).turn(ry=30).move(0, .74, 0), *[ball(r, GREEN, (.34 * math.cos(b) * math.sin(a) * .82, .74 + .34 * math.sin(b) * .82, .34 * math.cos(b) * math.cos(a) * .82), sides=8, rings=6) for a, b, r in ((.2, .4, .11), (1.6, -.2, .12), (-1.1, .1, .1), (3, .5, .11), (.5, -.6, .09))]]


# --- gang houses --------------------------------------------------------------------------

def pool_table():
    out = [box(2.0, .2, 1.1, WOOD2, (0, .5, 0), .04), box(1.8, .03, .9, GREEN, (0, .69, 0)), *[box(2.0, .1, .1, WOOD, (0, .66, s * .5), .02) for s in (-1, 1)], *[box(.1, .1, 1.1, WOOD, (s * .95, .66, 0), .02) for s in (-1, 1)], *[cyl(.09, .5, WOOD, (sx * .85, 0, sz * .4), sides=8) for sx in (-1, 1) for sz in (-1, 1)]]
    out += [cyl(.07, .015, INK, (x, .755, z), sides=10) for x in (-.9, 0, .9) for z in (-.46, .46)]
    return out + [ball(.04, c, (x, .76, z), sides=8, rings=5) for x, z, c in ((.4, 0, RED), (.48, .05, HAZARD), (.48, -.05, BLUE), (.56, .1, INK), (.56, 0, ORANGE), (.56, -.1, PINK), (-.5, .06, '#FFFFFF'))] + [rod((-.6, .76, .07), (-1.3, .86, .16), .012, OAK)]


def slot_machine():
    return [box(.62, 1.0, .55, RED, bevel=.04), box(.62, .55, .4, RED, (0, .95, -.06), .05), box(.46, .26, .02, PAPER, (0, 1.08, .15)), *[box(.13, .2, .01, '#FFFFFF', (x, 1.11, .165)) for x in (-.15, 0, .15)], *[slab(star(.05, .025), .01, GOLD, (x, 1.21, .175)) for x in (-.15, .15)], ball(.045, RED, (0, 1.2, .16), sides=8, rings=5), box(.5, .12, .02, HAZARD, (0, 1.42, .14), glow=True), box(.4, .1, .1, INK, (0, .3, .27)), rod((.34, .95, .0), (.38, 1.3, .05), .018, STEEL), ball(.05, HAZARD, (.38, 1.33, .05), sides=8, rings=5), box(.62, .04, .2, GOLD, (0, .96, .22), .01)]


def bar_counter():
    out = [box(2.4, 1.0, .5, WOOD2, bevel=.02), box(2.5, .07, .66, WOOD, (0, 1.0, .03), .02), rod((-1.1, .2, .3), (1.1, .2, .3), .025, BRASS), *[box(.5, .7, .02, WOOD, (-.85 + .57 * i, .18, .25)) for i in range(4)]]
    return out + [cyl(.045, .2, c, (x, 1.07, -.08), top=.045, sides=8) for x, c in ((-.8, GREEN), (-.65, BRASS), (.7, RED))] + [cyl(.018, .1, c, (x, 1.27, -.08), sides=6) for x, c in ((-.8, GREEN), (-.65, BRASS), (.7, RED))] + [lathe([(.05, 0), (.012, .02), (.012, .1), (.06, .18)], GLASS, (x, 1.07, .1), sides=8) for x in (0, .15)]


def crates():
    out = []
    for x, y, z, s, q in ((-.3, 0, 0, .6, 0), (.33, 0, .04, .55, 8), (-.02, .6, 0, .5, -14)):
        out += [p.turn(ry=q).move(x, y, z) for p in [box(s - .02, s - .02, s - .02, OAK, bevel=.01), *[box(s + .02, .07, s + .02, WOOD, (0, h, 0)) for h in (0, s - .07)], box(.08, s, s + .03, WOOD), box(s + .03, s, .08, WOOD)]]
    return out


def shark():
    """Big Tuna's favourite wall decoration."""
    c = '#6B8DA8'
    return [box(1.7, .5, .05, WOOD2, (0, .0, -.05), .03), ball(.26, c, (0, .28, .08)).scale(2.4, .8, .7, about=(0, .28, .08)), ball(.2, PAPER, (-.05, .2, .12)).scale(2.4, .6, .7, about=(-.05, .2, .12)), slab([(-.05, .45), (.15, .45), (.17, .75)], .04, c, (0, 0, .08)), slab([(.55, .28), (.85, .6), (.75, .28), (.85, .0)][::-1], .04, c, (0, 0, .08)), ball(.03, INK, (-.42, .34, .22), sides=6, rings=4), *[lathe([(.0, -.06), (.02, 0)], '#FFFFFF', (-.5 + .06 * i, .2, .2), sides=4, smooth=0) for i in range(5)]]


def dance_floor():
    cols = ('#FF5FB2', '#5FE8FF', HAZARD, '#8C6BFF')
    return [box(.7, .03, .7, cols[(i + j * 3) % 4] if (i + j) % 2 else '#33304F', (-1.08 + .72 * i, 0, -1.08 + .72 * j), glow=(i + j) % 2 == 1) for i in range(4) for j in range(4)]


def crystal_table():
    """A fortune teller's table."""
    return [lathe([(.5, 0), (.44, .3), (.4, .62)], '#6A2F86', sides=12, smooth=20), cyl(.44, .04, '#8E4BB0', (0, .62, 0), sides=16), cyl(.1, .06, GOLD, (0, .66, 0), sides=10), ball(.16, '#B9F0FF', (0, .86, 0), sides=14, glow=True), *[box(.1, .005, .15, PAPER, (x, .665, .27)).turn(ry=10 * i) for i, x in enumerate((-.16, 0, .16))]]


# --- power plant, museum, police ----------------------------------------------------------

def reactor():
    out = [cyl(1.1, .25, IRON, sides=20), cyl(.95, .06, HAZARD, (0, .25, 0), sides=20), cyl(.8, .9, '#5B6B78', (0, .3, 0), sides=16), ring(.82, .06, HAZARD, (0, .6, 0), sides=20), cyl(.55, .5, GLOW, (0, 1.15, 0), sides=14, glow=True), cyl(.75, .15, IRON, (0, 1.6, 0), sides=16), lathe([(.7, 1.75), (.4, 2.0), (0, 2.05)], '#5B6B78', sides=16)]
    return out + [rod((.65 * math.cos(a), 1.2, .65 * math.sin(a)), (.65 * math.cos(a), 1.62, .65 * math.sin(a)), .05, STEEL) for a in np.linspace(0, 2 * math.pi, 6, False)] + [box(.34, .3, .02, HAZARD, (0, .78, .81)), slab([(-.1, 0), (.1, 0), (0, .18)], .02, INK, (0, .84, .825))]


def control_panel():
    out = [box(2.0, .7, .5, IRON, bevel=.02), box(2.0, .06, .5, STEEL, (0, .72, .06)).turn(rx=18, about=(0, .72, 0)), box(2.0, .7, .1, IRON, (0, .8, -.22), .02), *[box(.42, .3, .02, c, (x, 1.05, -.16), glow=True) for x, c in ((-.7, '#4AC8FF'), (0, GLOW), (.7, ORANGE))]]
    r = np.random.RandomState(1)
    return out + [cyl(.028, .03, (RED, HAZARD, GLOW, '#4AC8FF')[r.randint(4)], (-.85 + .17 * i, .78 - .05 * j, .1 + .15 * j), sides=8, glow=bool(r.randint(2))) for i in range(11) for j in range(2)]


def pipes():
    out = []
    for i, c in enumerate((TEAL, ORANGE, STEEL)):
        y = .35 + .4 * i
        out += [rod((-1.2, y, 0), (1.2, y, 0), .1, c), *[ring(.12, .03, IRON, sides=12).turn(rz=90).move(x, y, 0) for x in (-.9, .1, .9)]]
    return out + [ring(.13, .02, RED, sides=12).turn(rx=90).move(.45, .75, .22), rod((.45, .75, .1), (.45, .75, .22), .02, STEEL), *[box(.08, 1.4, .08, IRON, (x, 0, -.1)) for x in (-1.1, 1.1)]]


def hazard_barrel():
    return [lathe([(.25, 0), (.27, .02), (.27, .27), (.285, .29), (.27, .31), (.27, .54), (.285, .56), (.27, .58), (.27, .82), (.25, .84)], HAZARD, sides=16, smooth=25), box(.22, .22, .01, INK, (0, .3, .275)), slab([(-.07, 0), (.07, 0), (0, .13)], .01, HAZARD, (0, .35, .285)), cyl(.13, .02, GLOW, (.04, .84, 0), sides=8, glow=True)]


def turbine():
    return [box(2.2, .3, 1.0, IRON, bevel=.03), cyl(.5, 1.5, TEAL, sides=18).turn(rz=90).move(.75, .75, 0), cyl(.3, .35, STEEL, sides=14).turn(rz=90).move(-.72, .75, 0), *[ring(.51, .035, BRASS, sides=18).turn(rz=90).move(x, .75, 0) for x in (-.55, 0, .55)], cyl(.12, .6, IRON, (.3, 1.2, 0), sides=10), box(.3, .2, .02, HAZARD, (-.5, .06, .5))]


def dino():
    """A whole skeleton for the museum hall. Looks towards +x."""
    b, out = BONE, [box(3.2, .14, 1.1, WOOD2, bevel=.03)]
    spine = [(-1.45, .95, 0), (-1.0, .85, 0), (-.5, 1.1, 0), (0, 1.3, 0), (.45, 1.45, 0), (.75, 1.8, 0)]
    out += [rod(p, q, .055, b) for p, q in zip(spine, spine[1:])] + [ball(.075, b, p, sides=7, rings=5) for p in spine]
    for i, x in enumerate((-.3, -.1, .1, .3)):
        y = 1.2 + .3 * (x + .3)
        out += [rod((x, y, 0), (x + .05, y - .22, s * .26), .025, b) for s in (-1, 1)] + [rod((x + .05, y - .22, s * .26), (x + .1, y - .5, s * .14), .022, b) for s in (-1, 1)]
    for s in (-1, 1):
        out += [rod((-.5, 1.08, s * .12), (-.2, .7, s * .25), .06, b), rod((-.2, .7, s * .25), (-.4, .35, s * .25), .05, b), rod((-.4, .35, s * .25), (-.2, .17, s * .25), .045, b), box(.26, .06, .16, b, (-.12, .14, s * .25), .02), rod((.42, 1.35, s * .1), (.62, 1.1, s * .2), .03, b), rod((.62, 1.1, s * .2), (.72, 1.18, s * .2), .02, b)]
    out += [ball(.2, b, (.85, 1.92, 0)), box(.42, .16, .24, b, (1.08, 1.84, 0), .04), box(.38, .07, .2, b, (1.05, 1.68, 0), .02).turn(rz=-14, about=(.85, 1.75, 0)), *[ball(.05, INK, (.93, 1.98, s * .15), sides=7, rings=5) for s in (-1, 1)]]
    return out


def sarcophagus():
    o = [(-.24, 0), (.24, 0), (.34, 1.15), (.24, 1.45), (.2, 1.7), (.0, 1.8), (-.2, 1.7), (-.24, 1.45), (-.34, 1.15)]
    return [slab(o, .4, GOLD2), slab([(x * .86, .08 + y * .9) for x, y in o], .46, GOLD), ball(.17, '#E8B36A', (0, 1.42, .2)).scale(1, 1.15, .5, about=(0, 1.42, .2)), *[box(.05, .02, .02, INK, (s * .06, 1.44, .29)) for s in (-1, 1)], *[box(.4, .05, .02, BLUE if i % 2 else RED, (0, .25 + .14 * i, .235)) for i in range(5)], rod((-.16, .95, .26), (.1, 1.2, .26), .025, BLUE), rod((.16, .95, .26), (-.1, 1.2, .26), .025, BLUE), box(.05, .2, .03, INK, (0, 1.12, .28))]


def museum_sign():
    return [box(.4, .05, .3, INK), box(.05, .8, .05, INK, (0, 0, 0)), box(.5, .3, .03, PAPER, (0, .8, .05)).turn(rx=-35, about=(0, .8, .05)), *[box(.36, .02, .01, INK, (0, .86 + .06 * i, .075)).turn(rx=-35, about=(0, .8, .05)) for i in range(3)]]


def lockers():
    return [box(1.5, 1.6, .45, '#5C7FA6', bevel=.015), *[box(.33, 1.45, .02, '#6F94BD', (-.555 + .37 * i, .07, .225), .006) for i in range(4)], *[box(.2, .02, .01, INK, (-.555 + .37 * i, 1.3 + .05 * j, .24)) for i in range(4) for j in range(3)], *[box(.03, .1, .03, STEEL, (-.44 + .37 * i, .75, .24)) for i in range(4)]]


def wanted_board():
    """Wanted: a thief in a striped jumper."""
    out = [box(1.7, 1.0, .05, OAK, (0, .7, 0), .01), *[box(.05, .7, .05, WOOD2, (s * .75, 0, 0)) for s in (-1, 1)]]
    for x, y, c in ((-.5, 1.02, '#F7A823'), (.05, 1.12, '#F2C230'), (.55, 1.0, '#F7B98A')):
        out += [box(.36, .5, .012, PAPER, (x, y - .22, .03)), slab(circle(.1), .012, c, (x, y + .06, .042)), box(.2, .1, .012, INK if x < 0 else ORANGE, (x, y - .12, .042)), box(.24, .03, .012, RED, (x, y + .2, .042)), box(.03, .02, .012, INK, (x - .04, y + .07, .05)), box(.03, .02, .012, INK, (x + .04, y + .07, .05))]
    return out + [rod((-.4, 1.0, .05), (.1, 1.1, .05), .006, RED, sides=5), rod((.1, 1.1, .05), (.5, 1.0, .05), .006, RED, sides=5)]


def column():
    return [box(.56, .14, .56, PAPER, bevel=.02), cyl(.2, 1.5, '#E8E2D0', (0, .14, 0), top=.17, sides=12, smooth=0), box(.52, .12, .52, PAPER, (0, 1.64, 0), .02)]


LOOT = dict(guitar=guitar, diamond=diamond, arcade=arcade, server=server, laptop=laptop, gold_statue=gold_statue, briefcase=briefcase, motorbike=motorbike, glow_rod=glow_rod, dino_skull=dino_skull,
            lucky_hat=lucky_hat, cheese=cheese, gnome=gnome, aquarium=aquarium, roulette=roulette)
DECOR = dict(plant=plant, single_bed=single_bed, bathtub=bathtub, kitchen=kitchen, washer=washer, bicycle=bicycle, mailboxes=mailboxes, shop_shelf=shop_shelf, freezer=freezer, fruit_stand=fruit_stand, glass_case=glass_case,
             record_rack=record_rack, drum_kit=drum_kit, neon_note=lambda: neon('note'), neon_gem=lambda: neon('gem'), neon_star=neon, vending=vending, cubicle=cubicle, water_cooler=water_cooler, meeting_table=meeting_table,
             reception=reception, elevator=elevator, whiteboard=whiteboard, globe=globe, pool_table=pool_table, slot_machine=slot_machine, bar_counter=bar_counter, crates=crates, shark=shark, dance_floor=dance_floor,
             crystal_table=crystal_table, reactor=reactor, control_panel=control_panel, pipes=pipes, hazard_barrel=hazard_barrel, turbine=turbine, dino=dino, sarcophagus=sarcophagus, museum_sign=museum_sign, lockers=lockers,
             wanted_board=wanted_board, column=column)
