"""The comic scenes that come up during the story. trailer.py renders and packs them like the
panels of the first comic; their layout and timing are in comic.js of the WebGL template.

A scene is a page of its own: "fake" after Maple Street, "fingers" after the prison, "sal"
after Market Street, "deed" after the bank, "castle" before the castle and "ending" after it.
"""
import math

import numpy as np

import props
from kit import ball, box, cyl, lathe, ring, rod, slab
from trailer import COP, CONVICT, FINGERS, GOLD, INK, IRON, NAVY, RED, ROAD, SKIN, THIEF, Stage, ease, eyes, lamp_post, mix, room, star_field, van

SAL = dict(wear=['Mustach', 'Outfit2_Suit', 'Outfit2_Pants', 'Shoes_2'], wide=1.3,
           recolor={'02 - Defaultss': '#8E1B2C', '01 - Defaults': '#F2B632'})
VINNIE = dict(wear=['Cousin Vinnie', 'Outfit1_Suit', 'Outfit1_Pants', 'Shoes_1'], eyes=True, recolor={'Solid Glass': '#36B37E'})
GRANNY = dict(wear=['Outfit3_Suit', 'Outfit3_Pants', 'Shoes_3'], recolor={'03 - Default': '#8E4B7A', 'Wall Paints': '#E8C7DD', '02 - Defaultss': '#5A3A75'})
GANG = [dict(COP, recolor={'02 - Defaultss': c, 'Ceramic': c}) for c in ('#23252C', '#5A2E7A', '#1D6B57')]
WALL, CARPET, GREY = '#8A2740', '#5C1428', '#E9E6EE'


def actor(st, look, clip, **k):
    a = st.actor(look, clip, **k)
    if look.get('wide'):
        a.root.scale = (4 * look['wide'], 4.4, 4)
        a.hold([ring(.2, .025, GOLD, (0, .02, .16), sides=14).turn(rx=70), ball(.05, GOLD, (0, -.12, .3), sides=10)], 'Neck')
        a.hold(fedora() + [p.move(0, 0, .05) for p in eyes(angry=True)], 'Head', upright=True)
    if look is GRANNY:
        a.hold(granny_head(), 'Head', upright=True)
    return a


def fedora():
    return [p.turn(rx=-12).move(0, .47, -.05) for p in (cyl(.43, .03, '#F2C14E', sides=22), cyl(.29, .07, '#8E1B2C', (0, .02, 0), sides=18), cyl(.28, .22, '#F2C14E', (0, .08, 0), top=.21, sides=18))]


def granny_head():
    hair = [ball(.335, GREY, (0, .27, -.05), sides=16, lo=-5, hi=90), ball(.16, GREY, (0, .64, -.1), sides=12), ball(.09, GREY, (.27, .2, -.02)), ball(.09, GREY, (-.27, .2, -.02))]
    glass = [ring(.095, .012, INK, sides=16).turn(rx=90).move(s * .11, .245, .33) for s in (-1, 1)]
    smile = [rod((-.07, .1, .3), (0, .075, .315), .012, '#8E2F2F'), rod((0, .075, .315), (.07, .1, .3), .012, '#8E2F2F')]
    return hair + eyes() + glass + smile + [rod((-.03, .27, .33), (.03, .27, .33), .012, INK)] + [ball(.02, '#FFFFFF', (x, -.09, .17), sides=8) for x in (-.09, -.045, 0, .045, .09)]


def painting():
    return props.PROPS['grandma']()


def castle():
    c, d, roof = '#8E8AA3', '#747089', '#8E1B2C'
    out = [box(6, 3, 2, c, (0, 0, 0)), box(1.1, 1.7, .1, '#4A2F22', (0, 0, 1.02)), box(1.3, .2, .16, d, (0, 1.7, 1.02))]
    out += [box(.4, .4, .4, c, (x, 3, .8)) for x in np.arange(-2.6, 2.7, .8)]
    for x, h, r in ((-3.2, 5.0, .85), (3.2, 5.0, .85), (0, 6.2, 1.0)):
        z = -.6 if x == 0 else .4
        out += [cyl(r, h, c, (x, 0, z), sides=14), cyl(r * 1.15, .35, d, (x, h, z), sides=14), cyl(r * 1.2, 1.7, roof, (x, h + .35, z), top=.02, sides=14)]
        out += [box(.34, .7, .1, '#FFE28A', (x, h - 1.3, z + r - .02), glow=True)]
    out += [box(.34, .6, .1, '#FFE28A', (x, 1.7, 1.0), glow=True) for x in (-1.7, 1.7)]
    return out + [box(.5, 1.5, .06, RED, (s * 1.0, 1.35, 1.06)) for s in (-1, 1)]


def hill(st):
    st.add([ball(9, '#33507A', (0, -8.2, -1), sides=24)], outline=.03)


def throne_room(st):
    st.add(room(WALL, CARPET, 11, 6, 6), outline=0)
    st.add([box(.7, 3.4, .06, GOLD, (x, 1.1, -2.85)) for x in (-3.4, 3.4)] + [box(.55, 3.2, .08, RED, (x, 1.2, -2.83)) for x in (-3.4, 3.4)])


# --- the fake painting --------------------------------------------------------------------

def fake1():
    st = Stage('#2F8FA8', 1.0, 2.4)
    st.add(room('#4FA3B8', '#8A5A3C'), outline=0)
    st.add(props.PROPS['sofa'](), (2.4, 0, -2.0))
    st.add(props.PROPS['lamp'](), (-2.6, 2.4, -1.6))
    v = actor(st, VINNIE, 'Cheering', start=70, speed=1.1)
    p = st.add(painting(), (0, 0, 0))
    t2 = actor(st, THIEF, 'Standing W_Briefcase Idle', start=60)

    def frame(t):
        v.place((1.3, 0, -.5), -14)
        t2.place((-1.35, 0, -.2), 40)
        st.move(p, (0, 1.0 + .12 * abs(math.sin(t * 9)) * (1 - t), .2), 12 * math.sin(t * 5), scale=.6 + .75 * ease(t * 1.6))
        return dict(eye=mix((.4, 1.4, 4.9), (.1, 1.35, 4.0), ease(t)), target=(0, 1.15, 0), fov=50)
    return st, frame


def fake2():
    st = Stage('#C9803B', 1.0, 2.4)
    st.add([box(14, 9, .2, '#F2A93B', (0, -2, -3))], outline=0)
    p = st.add(painting(), (0, 0, 0))
    a = actor(st, THIEF, 'Pushing (1)', start=20, speed=.3)
    drips = [(st.add([ball(.045, c, (0, 0, 0)), rod((0, 0, 0), (0, .3, 0), .024, c)], outline=.006), x, d) for x, d, c in ((-.42, .1, '#8E4B7A'), (-.1, .3, '#5E7FA3'), (.28, .0, '#F7A823'), (.5, .45, '#8E4B7A'))]

    def frame(t):
        st.move(p, (.35, .35, -.7), 0, scale=2.1)
        a.place((-1.15, 0, -.15), 160)
        for e, x, d in drips:
            st.move(e, (.35 + x, .62 - .7 * ease((t - d) / .6), -.5), scale=.9 + .4 * t)
        return dict(eye=mix((-.3, 1.4, 3.6), (0, 1.25, 2.9), ease(t)), target=(-.05, 1.2, -.7), fov=48)
    return st, frame


def fake3():
    st = Stage('#C9303B', .8, 2.6)
    st.add([box(14, 9, .2, '#E0424B', (0, -2, -3)), *[slab([(0, 0), (9 * math.cos(a), 9 * math.sin(a)), (9 * math.cos(a + .14), 9 * math.sin(a + .14))], .02, '#F2B632', (0, 1.3, -2.8)) for a in np.arange(0, 6.2, .42)]], outline=0)
    s = actor(st, SAL, 'Cheering', start=70, speed=1.7)

    def frame(t):
        s.place((0, .05 * abs(math.sin(t * 22)), 0), 6 * math.sin(t * 8))
        return dict(eye=mix((0, .8, 3.0), (0, .95, 2.2), ease(t)), target=(0, 1.4, 0), fov=54, roll=-4 + 6 * t)
    return st, frame


# --- freeing Fingers ----------------------------------------------------------------------

def fing1():
    st = Stage(NIGHT_SKY, .8, 1.6)
    st.add([box(40, .2, 14, '#33405E', (0, -.2, 2)), box(26, 4.2, .6, '#59616E', (0, 0, -2)), box(26, .3, .9, '#454C59', (0, 4.2, -2))] + [box(1.4, .02, .05, '#454C59', (x + (.9 if j % 2 else 0), .5 + j * .7, -1.68)) for j in range(6) for x in range(-12, 13, 2)], outline=0)
    st.add([cyl(1.1, 6, '#59616E', (5.2, 0, -2.4), sides=10), cyl(1.5, .3, '#454C59', (5.2, 6, -2.4), sides=10), ball(.3, '#FFF6C9', (4.8, 5.6, -1.2), glow=True)])
    st.add(star_field(4, -14, 14, 5, 10, -6, 40), outline=0)
    a, b = actor(st, THIEF, 'Walking (1)', speed=.9), actor(st, CONVICT, 'Walking (1)', start=12, speed=.9)
    spot = st.add([cyl(1.25, .015, '#FFF3B0', (0, 0, 0), sides=28, glow=True)], outline=0)
    lamp = st.lamp((0, 3, 2), '#FFF3B0', 120, .3)

    def frame(t):
        x = -2.2 + 2.6 * t
        a.place((x + .9, 0, 1.2), 82)
        b.place((x - .6, 0, 1.0), 82)
        st.move(spot, (4.6 - 1.6 * math.sin(t * 3), .01, 1.3))
        return dict(eye=(x * .6, 1.2, 6.0), target=(x * .7, 1.45, 0), fov=52)
    return st, frame


NIGHT_SKY = '#25306B'


def close_up(look, clip, sky, ry, start=30, speed=.5, hold=None):
    def setup():
        st = Stage(sky, .9, 2.3)
        a = actor(st, look, clip, start=start, speed=speed)
        if hold:
            a.hold(hold(), 'RightHand', 'LeftHand', offset=(0, .02, .08))

        def frame(t):
            a.place((0, 0, 0), ry + 7 * math.sin(t * 6))
            return dict(eye=mix((0, 1.35, 2.7), (0, 1.45, 2.05), ease(t)), target=(0, 1.42, 0), fov=40)
        return st, frame
    return setup


def fing4():
    st = Stage('#F28C3B', 1.0, 2.4)
    st.add([ball(2.4, '#FFE28A', (-1.5, 1.6, -9), sides=28, glow=True)], outline=0)
    st.add([box(60, .3, 4, '#6B5B7A', (0, -.3, 0)), box(60, .3, 14, '#3F6FA8', (0, -1.7, -4)), *[box(1.5, .02, .16, '#F2D16B', (x, 0, 1.1)) for x in range(-14, 15, 3)]], outline=0)
    st.add([p for x in range(-12, 13, 4) for p in (rod((x, 0, -1.7), (x + 2, 2.6, -1.7), .08, RED), rod((x + 2, 2.6, -1.7), (x + 4, 0, -1.7), .08, RED))] + [box(30, .12, .12, RED, (0, y, -1.7)) for y in (.05, 2.6)])
    car = van(st)
    puffs = [st.add([ball(r, '#FFF6E8', (0, 0, 0), sides=12)], outline=.02) for r in (.5, .4, .34)]

    def frame(t):
        x = 6 - 6.3 * ease(t)
        st.move(car, (x, .06 * abs(math.sin(t * 22)), 0), -90)
        for i, p in enumerate(puffs):
            st.move(p, (x + 2.6 + i * .8, .35 + .15 * i, .2), scale=.6 + .6 * t)
        return dict(eye=(0, 1.5, 7.4), target=(0, 1.5, 0), fov=50, roll=-2)
    return st, frame


# --- Big Sal hears about it ---------------------------------------------------------------

def castle_view(size, moving_van):
    def setup():
        st = Stage('#3A1F5C', .8, 1.8)
        hill(st)
        st.add([ball(1.5, '#FFF3C4', (-4.4, 7.4, -8), sides=24, glow=True)], outline=0)
        st.add(star_field(6, -14, 14, 3, 12, -9, 50), outline=0)
        st.add(castle(), (0, .7, -1.5), outline=.03)
        car = van(st) if moving_van else None
        flash = st.lamp((3, 7, 4), '#CFE0FF', 0, 1)

        def frame(t):
            if car:
                st.move(car, (3.6 - 2.6 * ease(t), -.55 + .05 * abs(math.sin(t * 20)), 3.4), -100, scale=.62)
            else:
                flash.energy = 5000 if .35 < t < .45 or .55 < t < .62 else 0
            return dict(eye=mix((0, 1.4, 13), (0, 1.8, 10.8), ease(t)), target=(0, 3.6 if size == 'wide' else 3.2, 0), fov=50, roll=0 if car else 3)
        return st, frame
    return setup


def phone():
    return [box(.09, .3, .07, INK, (0, -.1, 0), .02), box(.1, .09, .13, INK, (0, .16, .04), .02), box(.1, .09, .13, INK, (0, -.14, .04), .02)]


def sal2():
    st = Stage('#5C1428', .9, 2.2)
    throne_room(st)
    st.add(props.PROPS['throne'](), (0, 0, -1.7))
    s = actor(st, SAL, 'Cheering', start=74, speed=.5)
    s.hold(phone(), 'RightHand')

    def frame(t):
        s.place((0, 0, -.4 + .5 * ease(t)), 8 * math.sin(t * 5))
        return dict(eye=mix((.5, 1.1, 4.0), (.1, 1.2, 2.7), ease(t)), target=(0, 1.35, 0), fov=46, roll=3 * t)
    return st, frame


def sal3():
    st = Stage('#2B2140', .7, 2.0)
    st.add([box(16, .2, 8, '#3A2E55', (0, -.2, 0)), box(16, 7, .2, '#4A3A6B', (0, 0, -3))], outline=0)
    three = [actor(st, g, 'Standing W_Briefcase Idle' if i != 1 else 'Cheering', start=60 + 9 * i, speed=.6) for i, g in enumerate(GANG)]
    st.lamp((0, 3.4, 2.6), '#FFE0A0', 260)

    def frame(t):
        for i, a in enumerate(three):
            k = ease((t - .16 * i) / .4)
            a.place(((1 - i) * 1.45, 2.5 * (1 - k), -.2 + (i == 1) * .4), (i - 1) * 10)
        return dict(eye=mix((0, .9, 5.4), (0, .95, 4.7), ease(t)), target=(0, 1.25, 0), fov=48)
    return st, frame


# --- the deed -----------------------------------------------------------------------------

def card(color):
    return [box(.16, .24, .012, '#FFFDF2', (0, 0, 0), .004), box(.05, .07, .014, color, (0, .09, .002))]


def deed1():
    st = Stage('#C9A46B', 1.0, 2.2)
    st.add(room('#D9B877', '#8A6238'), outline=0)
    g, s = actor(st, GRANNY, 'Carrying', start=10, speed=.3), actor(st, SAL, 'Carrying', start=30, speed=.3)
    st.add([cyl(1.25, .1, '#2F7D4F', (0, .82, .5), sides=28), cyl(1.32, .07, '#6B4226', (0, .78, .5), sides=28), cyl(.16, .8, '#6B4226', (0, 0, .5))])
    st.add(props.gold_stack(), (.35, .92, .7), 20)
    st.add(props.gold_stack(), (-.2, .92, .45), -30)
    st.add([rod((0, 2.6, 0), (0, 5, 0), .02, INK), cyl(.5, .3, '#2F7D4F', (0, 2.45, 0), top=.12, sides=18), ball(.12, '#FFF3C4', (0, 2.45, 0), glow=True)], (0, .3, .3))
    fans = [st.add([p.turn(rz=(i - 2) * -16).move((i - 2) * .09, 0, .01 * i) for i in range(5) for p in card(c)], outline=.006) for c in (RED, INK)]

    def frame(t):
        g.place((1.35, 0, -.25), -42)
        s.place((-1.35, 0, -.25), 42)
        k = ease((t - .3) / .4)
        st.move(fans[0], (.75, 1.12 + .2 * k, .35), -30 + 30 * k, scale=1.2)
        st.move(fans[1], (-.75, 1.12, .35), 215, scale=1.2)
        return dict(eye=mix((0, 1.6, 5.4), (0, 1.5, 4.4), ease(t)), target=(0, 1.3, 0), fov=50)
    return st, frame


def deed2():
    st = Stage('#C9A46B', .9, 2.4)
    st.add([box(14, 9, .2, '#D9B877', (0, -2, -3))], outline=0)
    s = actor(st, SAL, 'Cheering', start=74, speed=.6)
    drops = [st.add([ball(.06, '#8CC4DE', (0, 0, 0)), rod((0, 0, 0), (0, .16, 0), .03, '#8CC4DE', r2=.004)], outline=.006) for _ in range(4)]

    def frame(t):
        s.place((.03 * math.sin(t * 60) * (t > .3), 0, 0), 4 * math.sin(t * 9))
        for i, d in enumerate(drops):
            side = -1 if i % 2 else 1
            st.move(d, (side * (.4 + .5 * t + .1 * i), 1.95 + .1 * i - .7 * t * t, .2), roll=side * 40)
        return dict(eye=mix((0, 1.3, 3.2), (0, 1.45, 2.1), ease(t)), target=(0, 1.45, 0), fov=44)
    return st, frame


def deed3():
    st = Stage('#3B3F78', .9, 2.4)
    st.add(room('#5C4C9C', '#3E3570'), outline=0)
    back = st.add([box(1.44, 1.72, .1, GOLD, (0, 0, 0), .04), box(1.2, 1.48, .06, '#8A5A3C', (0, .12, .05)), *[box(1.2, .05, .03, '#6B4226', (0, .4 + i * .38, .085)) for i in range(3)]])
    paper = st.add([box(.86, 1.06, .02, '#F6E9C8', (0, 0, 0), .01), box(.5, .07, .012, INK, (0, .86, .012)), *[box(.62, .025, .012, '#8A6B3E', (0, .32 + i * .11, .012)) for i in range(4)], cyl(.12, .03, RED, sides=14).turn(rx=90).move(.24, .16, .03)])
    a, b = actor(st, THIEF, 'Standing W_Briefcase Idle', start=60, speed=.6), actor(st, FINGERS, 'Cheering', start=74, speed=.9)
    glow = st.lamp((0, 1.4, 1.2), '#FFE3A0', 0, .4)

    def frame(t):
        k = ease((t - .25) / .5)
        st.move(back, (0, .55, -.6), 0)
        st.move(paper, (0, .85 + .16 * k, -.45 + .25 * k), 5 * math.sin(t * 6), scale=.9 + .2 * k)
        a.place((1.55, 0, -.5), -35)
        b.place((-1.55, 0, -.5), 35)
        glow.energy = 170 * k
        return dict(eye=mix((0, 1.4, 5.4), (0, 1.4, 4.2), ease(t)), target=(0, 1.32, 0), fov=50)
    return st, frame


# --- the castle ---------------------------------------------------------------------------

def castle2():
    st = Stage(NIGHT_SKY, .9, 1.8)
    st.add(star_field(9, -6, 6, 0, 6, -5, 40), outline=0)
    a, b = actor(st, THIEF, 'Standing W_Briefcase Idle', start=60, speed=.8), actor(st, FINGERS, 'Standing W_Briefcase Idle', start=90, speed=1.2)
    st.lamp((0, 2.4, 3), '#FFD98A', 120)

    def frame(t):
        a.place((.62, 0, 0), -10 - 14 * ease((t - .3) / .4))
        b.place((-.62, 0, -.1), 10 + 14 * ease((t - .5) / .4))
        return dict(eye=mix((0, 1.2, 4.3), (0, 1.3, 3.5), ease(t)), target=(0, 1.32, 0), fov=44)
    return st, frame


# --- the ending ---------------------------------------------------------------------------

def end1():
    st = Stage('#5C1428', .9, 2.2)
    throne_room(st)
    a = actor(st, THIEF, 'Jogging With Box', speed=1.1)
    a.hold(painting(), 'RightHand', 'LeftHand', offset=(0, -.25, .1), ry=-62)
    s = actor(st, SAL, 'Pushing (1)', start=30, speed=.9)

    def frame(t):
        x = -2.9 + 4.4 * ease(t * .9)
        a.place((x, 0, .7), 70)
        s.place((x - 2.0 - .4 * t, 0, -.2), 80)
        return dict(eye=(.2, 1.2, 5.8), target=(-.1, 1.3, 0), fov=54, roll=-4)
    return st, frame


def end2():
    st = Stage('#5C1428', .9, 2.2)
    throne_room(st)
    st.add([p.move(0, 0, 0) for p in painting()], (0, 2.35, -2.75)).scale = (1.7,) * 3
    st.add(props.PROPS['throne'](), (0, 0, -1.5))
    g = actor(st, GRANNY, 'Cheering', start=70, speed=.7)
    g.hold([lathe([(.16, 0), (.2, .16)], GOLD, sides=16), *[slab([(-.045, 0), (.045, 0), (0, .12)], .03, GOLD, (0, .16, .19)).turn(ry=a) for a in range(0, 360, 45)]], 'Head', offset=(0, .78, -.1), upright=True)

    def frame(t):
        g.place((0, .0, -.3), 5 * math.sin(t * 6))
        return dict(eye=mix((-.4, 1.2, 3.6), (0, 1.3, 2.7), ease(t)), target=(0, 1.62, 0), fov=50)
    return st, frame


def end3():
    st = Stage('#8CC4DE', 1.0, 2.4)
    st.add(room('#A7D3D8', '#C9D6DA'), outline=0)
    s = actor(st, SAL, 'Carrying', start=20, speed=.6)
    s.hold([cyl(.24, .03, '#FFFFFF', sides=20).turn(rx=80)], 'RightHand', 'LeftHand', offset=(0, .1, .06))
    st.add([box(3.2, .85, .8, '#6E8FA6', (0, 0, .75)), box(3.4, .08, .95, '#F4F6FA', (0, .85, .75))])
    st.add([p for i in range(9) for p in [cyl(.26, .04, '#FFFFFF' if i % 2 else '#F2D9A8', (.95 + .03 * (i % 3), .93 + .055 * i, .75), sides=18)]])
    r = np.random.RandomState(3)
    foam = [(st.add([ball(q, '#EAF7FF', (0, 0, 0), sides=12)], outline=.008), (-1) ** i * r.uniform(.42, .95), r.uniform(0, 1)) for i, q in enumerate(r.uniform(.05, .13, 12))]

    def frame(t):
        s.place((-.1, 0, 0), 6 * math.sin(t * 12))
        for e, x, q in foam:
            st.move(e, (x, .98 + 1.1 * ((q + t * .6) % 1), .8), scale=1)
        return dict(eye=mix((0, 1.5, 3.9), (0, 1.45, 3.1), ease(t)), target=(.12, 1.35, 0), fov=46)
    return st, frame


def end4():
    st = Stage('#F2A93B', 1.0, 2.5)
    st.add([box(16, .2, 8, '#C46A2B', (0, -.2, 0)), box(16, 8, .2, '#F7B733', (0, 0, -3)), *[slab([(0, 0), (9 * math.cos(a), 9 * math.sin(a)), (9 * math.cos(a + .16), 9 * math.sin(a + .16))], .02, '#FFD15A', (0, 1.4, -2.85)) for a in np.arange(0, 6.2, .42)]], outline=0)
    who = [actor(st, look, 'Cheering', start=66 + 7 * i, speed=1.2) for i, look in enumerate((VINNIE, THIEF, GRANNY, FINGERS))]
    p = st.add(painting(), (0, 0, 0))
    r = np.random.RandomState(7)
    bits = [(st.add([box(.09, .09, .012, c)], outline=0), r.uniform(-3, 3), r.uniform(1, 5.6), r.uniform(-1, 1.6), r.uniform(0, 360)) for c in ('#E0353B', '#2C86C9', '#36B37E', '#FFFFFF', '#8E4B7A') * 9]

    def frame(t):
        for a, x, z in zip(who, (2.05, .72, -.68, -2.0), (-.3, 0, 0, -.3)):
            a.place((x, 0, z), -6 * x)
        st.move(p, (0, .0, .75), 0, scale=.92)
        for e, x, y, z, q in bits:
            st.move(e, (x + .2 * math.sin(q + 4 * t), y - 1.8 * t, z), q + 300 * t, tilt=q, roll=q * 2 + 200 * t)
        return dict(eye=mix((0, 1.0, 5.9), (0, 1.1, 4.9), ease(t)), target=(0, 1.3, 0), fov=52)
    return st, frame


PANELS = dict(
    fake1=((760, 480), 14, fake1), fake2=((420, 560), 14, fake2), fake3=((640, 560), 14, fake3),
    fing1=((760, 440), 16, fing1), fing2=((420, 520), 12, close_up(CONVICT, 'Cheering', '#8D99A8', -8, 70, .9)),
    fing3=((420, 520), 12, close_up(THIEF, 'Standing W_Briefcase Idle', '#5C4C9C', 8, 60, .7)), fing4=((760, 460), 16, fing4),
    sal1=((760, 480), 14, castle_view('wide', False)), sal2=((640, 640), 14, sal2), sal3=((760, 440), 14, sal3),
    deed1=((760, 520), 16, deed1), deed2=((420, 520), 12, deed2), deed3=((640, 560), 16, deed3),
    castle1=((640, 720), 16, castle_view('tall', True)), castle2=((760, 480), 14, castle2),
    end1=((760, 420), 14, end1), end2=((420, 600), 14, end2), end3=((420, 520), 14, end3), end4=((760, 500), 18, end4))

# See WORDS in trailer.py: (kind, text, letter size, colour).
YELLOW, COMIC_RED = '#FFD93B', '#E8262F'
WORDS = dict(
    fake_got=('left', 'I bought her back!\nOnly 500!', 24), fake_day=('caption', 'Vinnie has great news.', 24),
    fake_wet=('left', '...the paint\nis still wet.', 23), fake_drip=('sound', 'DRIP', 34, '#FFFFFF'),
    fake_ha=('sound', 'HA HA HA!', 56, YELLOW), fake_sal=('caption', 'Big Sal never sells.\nBig Sal cheats.', 26),
    fing_night=('caption', 'Riverside Prison, 3 AM.', 24), fing_tip=('sound', 'tip toe tip toe', 26, '#FFFFFF'),
    fing_came=('left', 'You came!\nWith snacks?', 24), fing_van=('right', 'With a van.', 26),
    fing_vroom=('sound', 'VROOOM!', 52, YELLOW), fing_two=('caption', 'Fingers built the lock on\nSal\'s castle. Now he is ours.', 24),
    sal_night=('caption', 'Meanwhile, on the hill...', 24), sal_boom=('sound', 'KRA-KOOM!', 48, '#FFFFFF'),
    sal_who=('burst', 'WHO ROBBED\nMY STREET?!', 27), sal_call=('caption', 'Call the gangs.', 25), sal_yes=('sound', 'YES, BOSS!', 40, YELLOW),
    deed_year=('caption', 'Many years ago...', 24), deed_flush=('left', 'Royal flush,\nSalvatore.', 24), deed_bet=('right', 'I bet my castle!', 22),
    deed_no=('burst', 'MY CASTLE?!', 28), deed_hid=('caption', 'So Grandma hid the deed where\nnobody looks: behind her painting.', 24),
    castle_here=('caption', "Big Sal's castle.\nGrandma's castle, really.", 26), castle_floors=('left', 'Three floors.', 23), castle_ready=('right', 'One Grandma.\nLet\'s go.', 23),
    end_stop=('burst', 'STOP! \u00d7@\u00a3&!', 32), end_run=('left', 'Got her!', 26), end_mine=('caption', '"MY castle,\nSalvatore."', 24),
    end_dish=('caption', 'Sal works\nhere now.', 24), end_end=('sound', 'THE END', 58, YELLOW), end_friday=('caption', 'Vinnie has a new card game on Friday.\nBetter keep the van warm.', 23))


def faces(folder):
    """The people of the story for the talks in the hideout: heads on a clear background."""
    import os
    for name, look, ry in (('you', THIEF, -12), ('fingers', FINGERS, 12), ('vinnie', VINNIE, 12), ('sal', SAL, 12), ('grandma', GRANNY, 12)):
        st = Stage('#FFFFFF', .9, 2.4)
        st.scene.render.film_transparent = True
        a = actor(st, look, 'Standing W_Briefcase Idle', start=60)
        a.place((0, 0, 0), ry)
        a.play(0)
        a.follow()
        st.shoot(os.path.join(folder, name + '.png'), (256, 256), (0, 1.55, 3.0), (0, 1.56, 0), 24, samples=24)
