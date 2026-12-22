"""The five full outfits: astronaut, knight, pirate captain, chef and superhero.

Clothes start from the character's own skin (body.pkl, made by body.py), pushed outwards,
so they bend with the body. Hats, buckles and capes are added as separate parts.
"""
import math
import os
import pickle
import sys

import numpy as np

from kit import ball, box, cyl, lathe, Part, ring, rod, save, sheet, slab, star

BODY, BONES = pickle.load(open(os.path.join(os.path.dirname(__file__), 'body.pkl'), 'rb'))
SKIN = BODY['StickmanFull']
M = 'mixamorig:'
HEAD, NECK, CHEST, SPINE, WAIST, HIPS = (M + n for n in ('Head', 'Neck', 'Spine2', 'Spine1', 'Spine', 'Hips'))
HC = np.array([0, 1.585, 0.005])  # centre of the head
HR = 0.31


def normals():
    v, n = SKIN['v'], np.zeros_like(SKIN['v'])
    for f in SKIN['f']:
        q = v[list(f)]
        c = np.cross(q[1] - q[0], q[2] - q[0])
        for i in f:
            n[i] += c
    # The same point can be several vertices; give them one normal so the cloth has no gaps.
    at = {}
    for i, p in enumerate(v):
        at.setdefault(tuple(np.round(p, 4)), []).append(i)
    for ids in at.values():
        n[ids] = n[ids].sum(0)
    return n / (np.linalg.norm(n, axis=1, keepdims=True) + 1e-9)


NORMAL = normals()


def limb(i):
    """Which part of the body a skin vertex belongs to."""
    w = SKIN['w'][i]
    b = max(w, key=w.get).replace(M, '') if w else 'Hips'
    for part, keys in (('head', ('Head',)), ('hand', ('Hand',)), ('fore', ('ForeArm',)), ('arm', ('Arm', 'Shoulder')),
                       ('foot', ('Foot', 'Toe')), ('thigh', ('UpLeg',)), ('shin', ('Leg',))):
        if any(k in b for k in keys):
            return part
    return 'torso'


LIMB = [limb(i) for i in range(len(SKIN['v']))]


def cloth(where, thick, color, smooth=50):
    """Cloth over the skin faces for which where(limb set, centre) is true.
    `thick` and `color` can be functions of the point and the face centre."""
    v, faces = SKIN['v'], []
    for f in SKIN['f']:
        c = v[list(f)].mean(0)
        if where({LIMB[i] for i in f}, c):
            faces.append((f, c))
    key = lambda i: tuple(np.round(v[i], 4))
    count = {}
    for f, _ in faces:
        for i in range(len(f)):
            a, b = key(f[i]), key(f[(i + 1) % len(f)])
            count[(a, b)] = count.get((a, b), 0) + 1
    t = thick if callable(thick) else (lambda p: thick)
    parts = {}
    for f, c in faces:
        col = color(c) if callable(color) else color
        vv, ff, ww = parts.setdefault(col, ([], [], []))
        o = len(vv)
        for i in f:
            vv.append(v[i] + NORMAL[i] * t(v[i]))
            ww.append(SKIN['w'][i])
        ff.append(tuple(range(o, o + len(f))))
        for k in range(len(f)):  # close the hem down to the skin
            i, j = f[k], f[(k + 1) % len(f)]
            if (key(j), key(i)) not in count:
                o = len(vv)
                vv += [v[j] + NORMAL[j] * t(v[j]), v[i] + NORMAL[i] * t(v[i]), v[i] - NORMAL[i] * .01, v[j] - NORMAL[j] * .01]
                ww += [SKIN['w'][j], SKIN['w'][i], SKIN['w'][i], SKIN['w'][j]]
                ff.append((o, o + 1, o + 2, o + 3))
    return [Part(vv, ff, col, smooth, ww) for col, (vv, ff, ww) in parts.items()]


TORSO = lambda s, c: 'torso' in s and not s & {'thigh'} or (s <= {'torso', 'arm'} and c[1] > .9)


def top(sleeve=.8, low=.62):
    """Torso and arms, sleeves down to height `sleeve`."""
    def where(s, c):
        if 'head' in s or 'hand' in s or c[1] > 1.235:
            return False
        if s & {'arm', 'fore'} and abs(c[0]) > .12:
            return c[1] > sleeve
        return 'torso' in s and c[1] > low or ('arm' in s and c[1] > low)
    return where


def bottom(low=.12, high=.72):
    def where(s, c):
        return not s & {'arm', 'fore', 'hand', 'head'} and 'foot' not in s and low < c[1] < high
    return where


def feet(high=.12):
    return lambda s, c: not s & {'arm', 'fore', 'hand'} and c[1] < high


def pick(p, options):
    d = {n: np.linalg.norm(np.array(BONES[n]) - p) for n in options}
    return min(d, key=d.get)


def spine_weight(x, y, z):
    ys = [(HIPS, .62), (WAIST, .78), (SPINE, .91), (CHEST, 1.05)]
    if y >= ys[-1][1]:
        return {CHEST: 1}
    for (a, ya), (b, yb) in zip(ys, ys[1:]):
        if y <= yb:
            k = min(max((y - ya) / (yb - ya), 0), 1)
            return {a: 1 - k, b: k} if 0 < k < 1 else {(b if k else a): 1}


def belt(y, r, h, color, depth=.78, z=0.0):
    p = lathe([(r, 0), (r + .012, .01), (r + .012, h - .01), (r, h)], color, sides=16)
    return p.scale(1, 1, depth).move(0, y, z).bone_by(spine_weight)


def skirt(y0, y1, r0, r1, color, arc=360, turn=0, z=-.01, thick=.02, waves=0):
    """A flaring skirt or coat tail from y0 down to y1."""
    rows = []
    for i in range(5):
        k = i / 4
        r, y = r0 + (r1 - r0) * k, y0 + (y1 - y0) * k
        row = []
        for j in range(17):
            a = math.radians(turn + arc * (j / 16 - .5))
            q = r * (1 + waves * k * math.cos(a * 8))
            row.append((q * math.sin(a), y, q * .8 * math.cos(a) + z))
        rows.append(row)
    p = sheet(rows, color, thick)

    def w(x, y, z):
        k = min(max((y0 - .08 - y) / .5, 0), .6)
        return {HIPS: 1 - k, M + ('LeftUpLeg' if x < 0 else 'RightUpLeg'): k} if k else spine_weight(x, y, z)
    return p.bone_by(w)


def head(*parts):
    return [p.bone(HEAD) for p in parts]


def on_head(yaw, pitch, r=HR):
    a, b = math.radians(yaw), math.radians(pitch)
    return HC + r * np.array([math.sin(a) * math.cos(b), math.sin(b), math.cos(a) * math.cos(b)])


def sleeves_band(y, h, r, color):
    out = []
    for s, side in ((-1, 'Left'), (1, 'Right')):
        a, b = np.array(BONES[M + side + 'Arm']), np.array(BONES[M + side + 'ForeArm'])
        lo = np.array(BONES[M + side + 'Hand'])
        def at(yy):
            p, q = (a, b) if yy > b[1] else (b, lo)
            return p + (q - p) * (p[1] - yy) / (p[1] - q[1])
        up = at(y + h)
        out.append(rod(at(y), up, r, color, sides=10, smooth=40).bone(M + side + ('Arm' if y > b[1] else 'ForeArm')))
    return out


# --- astronaut ----------------------------------------------------------------------------

WHITE, STEEL, GOLD, INK = '#EDEFF2', '#A9B4C0', '#F2B01E', '#23262E'


def astronaut():
    red, blue = '#E2453C', '#2F6FD0'
    helmet = ball(.405, WHITE, HC + (0, .01, 0), sides=16, rings=9)
    visor = ball(.345, '#F0A21B', HC + (0, .0, .115), sides=16, rings=9).scale(1, .82, 1, about=HC)
    rim = ring(.262, .028, STEEL, sides=18).turn(rx=90).scale(1, .82, 1).move(0, HC[1], HC[2] + .31)
    hat = head(helmet, visor, rim, cyl(.07, .05, STEEL, sides=10).turn(rz=90).move(-.39, HC[1], 0),
               cyl(.07, .05, STEEL, sides=10).turn(rz=-90).move(.39, HC[1], 0),
               rod((.36, 1.68, -.05), (.39, 1.98, -.05), .012, STEEL), ball(.035, red, (.39, 1.99, -.05), sides=8, rings=5),
               ring(.26, .05, STEEL, (0, 1.235, -.01), sides=16))
    suit = cloth(top(.79, .6), lambda p: .05, WHITE)
    suit += sleeves_band(1.0, .05, .125, red) + sleeves_band(.78, .06, .1, STEEL)
    suit += [box(.24, .15, .07, STEEL, (0, .9, .165), .015).bone(SPINE),
             cyl(.022, .02, red, sides=8).turn(rx=90).move(-.07, .975, .2).bone(SPINE),
             cyl(.022, .02, GOLD, sides=8).turn(rx=90).move(0, .975, .2).bone(SPINE),
             cyl(.022, .02, '#38B36A', sides=8).turn(rx=90).move(.07, .975, .2).bone(SPINE),
             box(.36, .42, .16, WHITE, (0, .82, -.29), .04).bone(CHEST),
             box(.26, .08, .03, blue, (0, 1.1, -.38), .01).bone(CHEST),
             belt(.7, .25, .06, blue, .82)]
    pants = cloth(bottom(.14, .74), .045, WHITE)
    for side, x in (('Left', -.12), ('Right', .15)):
        pants.append(ring(.115, .025, blue, (x, .33, .02), sides=12).bone(M + side + 'Leg'))
    shoes = cloth(feet(.2), lambda p: .04, STEEL)
    for side, x in (('Left', -.115), ('Right', .17)):
        shoes += [box(.2, .05, .36, INK, (x, -.005, .035), .02).bone(M + side + 'Foot'),
                  ring(.1, .025, red, (x, .19, -.005), sides=12).bone(M + side + 'Foot')]
    return dict(hat_space_helmet=hat, suit_space=suit, pants_space=pants, shoes_moon_boots=shoes)


# --- knight -------------------------------------------------------------------------------

def knight():
    iron, dark, red = '#B9C3CE', '#6B7683', '#C93A32'
    y = HC[1]
    helm = lathe([(.33, 1.29), (.355, 1.33), (.35, 1.62), (.3, 1.83), (.17, 1.95), (.0, 1.985)], iron, sides=12, smooth=20, cap=False)
    hat = head(helm.move(0, 0, .005),
               box(.46, .05, .06, INK, (0, y + .02, .325), .01), box(.05, .42, .05, GOLD, (0, y - .28, .345), .01),
               box(.5, .035, .04, GOLD, (0, y + .08, .335), .008), box(.5, .035, .04, GOLD, (0, y - .025, .335), .008),
               *[rod((x, y - .1 - .06 * j, .3), (x, y - .1 - .06 * j, .352), .014, INK) for x in (-.09, -.15, .09, .15) for j in range(2)],
               ring(.345, .02, GOLD, (0, 1.32, .005), sides=16),
               *[ball(.075 - .006 * i, red, (0, 2.0 + .05 * math.sin(i * .8), -.02 - .07 * i), sides=8, rings=5) for i in range(6)])
    suit = cloth(lambda s, c: top(.76, .62)(s, c) and abs(c[0]) > .13, .018, dark)
    plate = lathe([(.215, .72), (.235, .8), (.26, .98), (.255, 1.1), (.19, 1.2), (.13, 1.235)], iron, sides=14, smooth=30)
    suit += [plate.scale(1, 1, .82).move(0, 0, -.035).bone_by(spine_weight),
             slab([(-.02, .8), (.02, .8), (.02, 1.16), (-.02, 1.16)], .04, GOLD, (0, 0, .185)).bone(SPINE),
             belt(.69, .23, .06, '#7A4A2B', .85, -.02), box(.09, .08, .03, GOLD, (0, .68, .19), .01).bone(HIPS)]
    for x, side in ((-.19, 'Left'), (.18, 'Right')):
        suit += [ball(.115, iron, (x, 1.13, -.05), sides=10, rings=6, lo=-20).bone(M + side + 'Arm'),
                 ring(.112, .014, GOLD, (x, 1.095, -.05), sides=12).bone(M + side + 'Arm')]
    suit += sleeves_band(.77, .13, .075, iron)
    suit.append(skirt(.71, .5, .23, .28, red, thick=.02))
    pants = cloth(bottom(.12, .7), .012, dark)
    for x, z, side in ((-.12, .015, 'Left'), (.15, .02, 'Right')):
        pants += [ball(.085, iron, (x, .34, z + .035), sides=10, rings=6).bone(M + side + 'Leg'),
                  lathe([(.075, .12), (.088, .2), (.09, .3)], iron, sides=10, smooth=30).move(x, 0, z - .01).bone(M + side + 'Leg'),
                  box(.02, .15, .02, GOLD, (x, .13, z + .075), .005).bone(M + side + 'Leg')]
    shoes = cloth(feet(.13), .022, iron, 25)
    for x, side in ((-.115, 'Left'), (.175, 'Right')):
        shoes += [slab([(-.09, 0), (.09, 0), (.055, .13), (0, .24), (-.055, .13)], .05, iron, smooth=20).turn(rx=90).move(x, .035, .08).bone(M + side + 'ToeBase'),
                  ring(.085, .015, GOLD, (x, .13, -.01), sides=12).bone(M + side + 'Foot')]
    return dict(hat_knight_helm=hat, suit_knight=suit, pants_knight=pants, shoes_knight=shoes)


# --- pirate captain -----------------------------------------------------------------------

def pirate():
    red, black, bone, brown = '#B3262E', '#2A2530', '#F3EBDD', '#6B4226'
    y = 1.70

    def curl(x, yy, z):
        r, a = math.hypot(x, z), math.atan2(x, z)
        if r > .3:
            k = (r - .3) / .24
            lift = .23 * k * (.5 + .5 * math.cos(3 * a + math.pi)) + .03 * k
            pull = 1 - .27 * k * (.5 + .5 * math.cos(3 * a + math.pi))
            return x * pull, yy + lift, z * pull
        return x, yy, z
    brim = lathe([(.27, 0), (.36, -.012), (.45, -.012), (.54, 0), (.54, .025), (.45, .015), (.36, .015), (.28, .03)], black, sides=36, smooth=40, cap=False)
    trim = ring(.54, .018, GOLD, (0, .012, 0), sides=36)
    hat = [p.bend(curl).move(0, y, 0) for p in (brim, trim)]
    hat += [ball(.3, black, (0, y - .02, 0), sides=14, rings=6, lo=0).scale(1, .75, 1, about=(0, y, 0)),
            ball(.055, bone, (0, y + .165, .345), sides=10, rings=6), box(.06, .035, .05, bone, (0, y + .095, .35), .01),
            ball(.014, INK, (-.02, y + .168, .395), sides=6, rings=4), ball(.014, INK, (.02, y + .168, .395), sides=6, rings=4),
            rod((-.09, y + .09, .335), (.09, y + .2, .335), .012, bone), rod((.09, y + .09, .335), (-.09, y + .2, .335), .012, bone)]
    hat = head(*hat)
    patch = head(slab([(math.cos(a) * .085, math.sin(a) * .07) for a in np.linspace(0, 2 * math.pi, 12, False)], .025, INK)
                 .turn(ry=22, rx=-4).move(*on_head(22, 3, .315)),
                 ring(.314, .01, INK, sides=24, around=5).turn(rz=-10).move(*(HC + (0, .03, 0))))
    suit = cloth(top(.8, .6), .03, red)
    suit += [slab([(-.05, .72), (.05, .72), (.085, 1.2), (-.085, 1.2)], .03, bone, (0, 0, .165)).turn(rx=-6, about=(0, .9, .16)).bone(SPINE)]
    for s in (-1, 1):
        suit += [box(.022, .5, .03, GOLD, (s * .083, .71, .165), .005).turn(rx=-6, about=(0, .9, .16)).bone(SPINE)]
        suit += [cyl(.016, .015, GOLD, sides=8).turn(rx=90).move(s * .12, .8 + .1 * i, .165 - .012 * i).bone(SPINE) for i in range(4)]
        suit.append(box(.13, .035, .13, GOLD, (s * .19, 1.21, -.05), .015).bone(M + ('Left' if s < 0 else 'Right') + 'Shoulder'))
    suit += [skirt(.72, .3, .235, .36, red, arc=285, turn=180, thick=.025),
             belt(.7, .24, .07, brown, .85, -.01), box(.1, .1, .03, GOLD, (0, .685, .2), .01).bone(HIPS), box(.055, .055, .035, brown, (0, .707, .2)).bone(HIPS)]
    suit += sleeves_band(.79, .09, .095, GOLD) + sleeves_band(.765, .04, .08, bone)
    pants = cloth(bottom(.3, .7), .028, '#D9B27C') + cloth(bottom(.1, .31), .008, bone)
    shoes = cloth(feet(.13), .02, black)
    for x, side in ((-.115, 'Left'), (.175, 'Right')):
        shoes += [box(.17, .035, .32, brown, (x, -.005, .035), .012).bone(M + side + 'Foot'),
                  box(.09, .07, .02, GOLD, (x, .06, .13), .008).turn(rx=-35, about=(x, .09, .13)).bone(M + side + 'Foot'),
                  box(.15, .09, .03, black, (x, .09, .085), .01).turn(rx=-12, about=(x, .09, .08)).bone(M + side + 'Foot')]
    return dict(hat_tricorn=hat, face_eyepatch=patch, suit_pirate_coat=suit, pants_breeches=pants, shoes_buckle=shoes)


# --- chef ---------------------------------------------------------------------------------

def chef():
    white, shade, red = '#F7F5F0', '#D9D5CC', '#DC3B35'

    def pleat(x, y, z):
        a = math.atan2(x, z)
        k = 1 + .045 * math.cos(a * 12) * min(max((y - .12) / .1, 0), 1)
        return x * k, y, z * k
    hat = head(cyl(.285, .17, white, (0, 1.70, 0), top=.29, sides=24),
               lathe([(.28, .15), (.34, .22), (.39, .32), (.37, .42), (.26, .5), (.0, .53)], white, sides=48, smooth=35).bend(pleat).move(0, 1.70, 0),
               cyl(.293, .03, shade, (0, 1.70, 0), sides=24))
    tache = []
    for s in (-1, 1):
        pts = [on_head(s * a, p, .335) for a, p in ((0, -14), (10, -17), (20, -17), (29, -12), (34, -4), (31, 2), (27, 0))]
        rad = [.03, .036, .032, .024, .017, .012, .007]
        tache += [rod(pts[i], pts[i + 1], rad[i], '#4A2C1A', r2=rad[i + 1], sides=7) for i in range(6)]
        tache += [ball(rad[i] * .99, '#4A2C1A', pts[i], sides=7, rings=5) for i in range(1, 6)]
    suit = cloth(top(.79, .6), .026, white)
    suit += [cyl(.017, .015, INK, sides=8).turn(rx=90).move(s * .06, .78 + .1 * i, .172 - .008 * i).bone(SPINE) for s in (-1, 1) for i in range(4)]
    suit += [ring(.135, .035, red, (0, 1.225, -.03), sides=14).bone(CHEST),
             slab([(-.05, .0), (.0, .035), (.05, 0), (.07, -.12), (0, -.05), (-.07, -.12)], .03, red, (0, 1.19, .13)).bone(CHEST)]
    suit += sleeves_band(.78, .07, .09, shade)
    suit += [slab([(-.17, .36), (.17, .36), (.2, .7), (-.2, .7)], .02, white, (0, 0, .175)).bone(HIPS),
             belt(.69, .232, .03, shade, .85), box(.14, .09, .02, shade, (.06, .5, .185), .005).bone(HIPS)]
    check = lambda c: '#3A3F4B' if (math.floor(c[1] / .065) + math.floor(math.atan2(c[2], abs(c[0]) - .13) / .8)) % 2 else '#E9E9E6'
    pants = cloth(bottom(.11, .72), .026, check, smooth=0)
    shoes = cloth(feet(.1), .025, '#F2F2EF')
    for x, side in ((-.115, 'Left'), (.175, 'Right')):
        shoes += [box(.18, .05, .34, red, (x, -.005, .035), .015).bone(M + side + 'Foot')]
    return dict(hat_chef=hat, face_curly_moustache=tache, suit_chef=suit, pants_checked=pants, shoes_kitchen_clogs=shoes)


# --- superhero ----------------------------------------------------------------------------

def hero():
    teal, orange, yellow, deep = '#12908E', '#F26B2B', '#FFD23F', '#0B5F66'
    hair = [ball(.325, '#2B2140', HC + (0, .02, -.02), sides=16, rings=7, lo=8).turn(rx=-14, about=HC)]
    for i, (yaw, r) in enumerate(((-30, .1), (-14, .12), (4, .13), (22, .115), (38, .09))):
        p = on_head(yaw, 52, .33)
        hair += [ball(r, '#2B2140', p, sides=9, rings=6), rod(p, p + (.03, .13, .05), r * .8, '#2B2140', r2=.015, sides=8)]
    hair = head(*hair)
    grid = []
    for i, p in enumerate(np.linspace(14, -10, 5)):
        grid.append([on_head(a, p + 5 * math.cos(math.radians(a * 4.2)) * (1 if i < 2 else -.4 if i > 2 else 0), .322) for a in np.linspace(-68, 68, 17)])
    mask = [sheet([list(reversed(r)) for r in grid], orange, .025)]
    for s in (-1, 1):
        mask.append(slab([(-.055, -.012), (.0, -.03), (.055, .0), (.04, .035), (-.03, .025)] if s > 0 else [(-.055, .0), (.0, -.03), (.055, -.012), (.03, .025), (-.04, .035)],
                         .015, WHITE).turn(ry=s * 21).move(*on_head(s * 21, 2, .336)))
    mask.append(ring(.314, .014, orange, HC + (0, .012, 0), sides=24, around=5))
    mask = head(*mask)
    suit = cloth(top(.76, .6), .014, lambda c: deep if abs(c[0]) > .13 and c[1] < 1.02 else teal)
    bolt = [(.035, .13), (-.07, -.01), (-.005, -.01), (-.035, -.13), (.07, .02), (.005, .02)]
    suit += [slab([(math.cos(a) * .125, math.sin(a) * .125) for a in np.linspace(0, 2 * math.pi, 18, False)], .02, yellow).turn(rx=-8).move(0, 1.0, .14).bone(SPINE),
             slab(bolt, .02, orange).scale(.85).turn(rx=-8).move(0, 1.0, .155).bone(SPINE)]
    suit += [belt(.67, .23, .06, yellow, .85, -.01), box(.09, .08, .03, orange, (0, .66, .185), .01).bone(HIPS)]
    suit += sleeves_band(.77, .16, .078, orange)
    rows = []
    for i in range(8):
        k = i / 7
        y = 1.22 - .98 * k
        rows.append([((.15 + .17 * k) * (j / 6 - 1), y, -.17 - .2 * k ** 1.2 + .03 * k * math.cos(j * 1.6) - .02 * abs(j / 6 - 1)) for j in range(13)])
    cape = sheet(rows, orange, .025)

    def drape(x, y, z):
        if y > 1.0:
            return {CHEST: 1}
        k = min((1.0 - y) / .5, 1)
        return {CHEST: 1 - .55 * k, HIPS: .55 * k}
    suit += [cape.bone_by(drape), ring(.15, .035, orange, (0, 1.215, -.04), sides=14).bone(CHEST)]
    pants = cloth(bottom(.1, .72), lambda p: .014, lambda c: orange if c[1] > .56 else teal)
    shoes = cloth(feet(.28), .024, orange)
    for x, z, side in ((-.115, .01, 'Left'), (.16, .02, 'Right')):
        shoes.append(ring(.09, .02, yellow, (x, .285, z + .01), sides=12).bone(M + side + 'Leg'))
        shoes.append(box(.16, .035, .31, yellow, (x + (.01 if x > 0 else 0), -.005, .035), .012).bone(M + side + 'Foot'))
    return dict(hat_hero_hair=hair, face_hero_mask=mask, suit_hero=suit, pants_hero=pants, shoes_hero=shoes)


OUTFITS = dict(astronaut=astronaut, knight=knight, pirate=pirate, chef=chef, hero=hero)


def body_parts(name='Stickman', color='#F7A823', move=(0, 0, 0)):
    b = BODY[name]
    return Part(b['v'], b['f'], color, 60)


if __name__ == '__main__':
    pieces = {}
    for make in OUTFITS.values():
        pieces.update(make())
    for name, parts in pieces.items():
        print(name, save('Clothes/' + name, parts))
    if len(sys.argv) > 1:
        import render as r
        r.reset()
        for i, make in enumerate(OUTFITS.values()):
            for j, ry in enumerate((0, 150)):
                at = (i * 1.15, -j * 2.3, 0)
                r.add([body_parts()], at, ry)
                for parts in make().values():
                    r.add(parts, at, ry)
        r.shoot(sys.argv[1], (2.3, -.1, 0), 5.8, 18, 8, (1300, 1050))
