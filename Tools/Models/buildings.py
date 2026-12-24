"""Layouts of the hand-built buildings and the hideout.

Each building is written to Assets/Resources/Buildings/<name>.txt, one thing per line, and
put together in the game by Assets/Scripts/Levels/BuildingLoader.cs.

Seen on screen: -z is up-left (away from the van), +x is down-left. The van stands at
(-5, 8.3) and the front door is the gap in the wall at z = 5 between x = -6.1 and -3.9.
Models face +z; turn them 90 to face +x.
"""
import functools
import glob
import math
import os
import re
import sys

import numpy as np

import city_buildings
import kit
import props

STOREY = 2.5
OUT = os.path.join(kit.ROOT, 'Assets', 'Resources', 'Buildings')


def original_items():
    """Size, height and kind of the original loot, read from its prefabs."""
    out = {}
    for p in glob.glob(os.path.join(kit.ROOT, 'Assets/Prefabs/Valuables/CarryOrDrag/*.prefab')):
        s = open(p).read()
        i = re.search(r'ItemIndex: (-?\d+)', s)
        c = re.search(r'BoxCollider:.*?m_Size: \{x: (.*?), y: (.*?), z: (.*?)\}', s, re.S)
        if i and c:
            out[int(i[1])] = tuple(float(x) for x in c.groups())
    return out


ITEMS = original_items()
LOOT = dict(gold_stack=(.6, .33, .42), money_bag=(.5, .57, .5), trophy=(.36, .55, .25), evidence=(.53, .45, .4), armour=(.6, 1.4, .45),
            throne=(.8, 1.4, .8), chest=(.8, .55, .5), vase=(.4, .64, .4), candelabra=(.42, .75, .26), grandma=(.8, .9, .2), crown=(.3, .2, .3), guitar=(.46, 1.1, .3), diamond=(.32, .4, .32), arcade=(.72, 1.78, .74), server=(.7, 1.6, .74), laptop=(.42, .32, .34),
            gold_statue=(.55, 1.08, .42), briefcase=(.52, .42, .2), motorbike=(.7, 1.0, 1.7), glow_rod=(.44, .84, .44), dino_skull=(.7, .8, .6), lucky_hat=(.5, .24, .5), cheese=(.5, .16, .5),
            gnome=(.36, .78, .34), aquarium=(1.1, 1.04, .5), roulette=(1.7, .85, .85))
LOOT_ID = dict(gold_stack=32, money_bag=33, trophy=34, evidence=35, armour=36, throne=37, chest=38, vase=39, grandma=41, crown=42, candelabra=43,
               guitar=44, diamond=45, arcade=46, server=47, laptop=48, gold_statue=49, briefcase=50, motorbike=51, glow_rod=52, dino_skull=53, lucky_hat=54, cheese=55, gnome=56, aquarium=57, roulette=58)
PRISONER = 40
# These original models look towards -z.
BACKWARDS = {0, 2, 3, 9, 12, 15, 17, 19, 23, 26, 27}
SOLID = dict(teller=(2.0, 1.0, .6), deposit_boxes=(1.8, 1.5, .4), rope_stand=(1.2, .9, .25), gold_pile=(1.4, .5, .8), bunk=(.95, 1.2, 1.8), toilet=(.4, .8, .6),
             banner=None, fireplace=(1.75, 1.2, .6), royal_bed=(1.5, 1.0, 1.95), pedestal=(.42, .82, .42), bookshelf=(1.35, 1.5, .36), cell_bars=None, vault_frame=None, battlement=(.5, .5, .3),
             workbench=(2.2, .9, .75), barrel=(.56, .84, .56), sofa=(1.8, .9, .75), spool_table=(1.0, .5, 1.0), shelves=(1.5, 1.8, .5), tyres=(.8, .8, .8),
             plant=(.4, .8, .4), single_bed=(1.0, .7, 1.95), bathtub=(.85, .6, 1.7), kitchen=(2.0, .86, .64), washer=(.65, .85, .64), bicycle=(.35, 1.0, 1.55), mailboxes=(1.3, 1.2, .25),
             shop_shelf=(1.75, 1.38, .56), freezer=(1.8, .85, .82), fruit_stand=(1.6, .9, .85), glass_case=(1.55, .97, .64), record_rack=(1.5, .8, .7), drum_kit=(1.35, 1.0, 1.1), vending=(.85, 1.75, .7),
             cubicle=(1.76, 1.1, .8), water_cooler=(.4, 1.3, .4), meeting_table=(3.0, 1.0, 2.0), reception=(2.4, 1.0, .7), elevator=(1.7, 1.85, .2), whiteboard=(1.7, 1.6, .4), globe=(.7, 1.1, .7),
             pool_table=(2.0, .8, 1.1), slot_machine=(.62, 1.5, .6), bar_counter=(2.45, 1.1, .6), crates=(1.25, 1.1, .7), crystal_table=(.9, 1.0, .9), reactor=(2.0, 2.0, 2.0), control_panel=(2.0, 1.5, .56),
             pipes=(2.4, 1.4, .35), hazard_barrel=(.56, .86, .56), turbine=(2.2, 1.3, 1.0), dino=(3.2, 1.2, 1.1), sarcophagus=(.68, 1.8, .46), museum_sign=(.4, .95, .3), lockers=(1.5, 1.6, .48),
             wanted_board=(1.7, 1.6, .15), column=(.5, 1.7, .5), neon_note=None, neon_gem=None, neon_star=None, shark=None, dance_floor=None)


class Building:
    def __init__(self, name, wall, floor, title=''):
        self.name, self.wall_color, self.floor_color = name, wall, floor
        self.lines, self.y = [], 0
        self.put('storey', STOREY)

    def put(self, *a):
        self.lines.append(' '.join(('%.3f' % x).rstrip('0').rstrip('.') if isinstance(x, float) else str(x) for x in a))

    def storey(self, n, floor=None):
        self.y = n * STOREY
        if floor:
            self.floor_color = floor
        self.put('floor', n)

    def ground(self, x0, z0, x1, z1, color=None, lift=0.0):
        """Floor. With a lift it is a rug or a stripe that only decorates."""
        if lift:
            self.put('box', (x0 + x1) / 2, self.y, (z0 + z1) / 2, x1 - x0, lift, z1 - z0, color, 0)
        else:
            self.put('box', (x0 + x1) / 2, self.y - .3, (z0 + z1) / 2, x1 - x0, .3, z1 - z0, color or self.floor_color, 1)

    def wall(self, x0, z0, x1, z1, h=1.0, color=None, *gaps):
        """A wall along x or z. Gaps are (from, to) positions along it left open as doorways."""
        along = 0 if abs(x1 - x0) > abs(z1 - z0) else 1
        a, b = sorted((x0, x1) if along == 0 else (z0, z1))
        cuts = [a - .125] + [v for g in sorted(gaps) for v in g] + [b + .125]
        for s, e in zip(cuts[::2], cuts[1::2]):
            if e - s > .02:
                c, l = (s + e) / 2, e - s
                x, z, w, d = (c, z0, l, .25) if along == 0 else (x0, c, .25, l)
                self.put('box', x, self.y, z, w, h, d, color or self.wall_color, 1)

    def block(self, x, z, w, h, d, color, solid=1, lift=0.0):
        self.put('box', x, self.y + lift, z, w, h, d, color, solid)

    def prop(self, name, x, z, ry=0, lift=0.0):
        s = SOLID.get(name) or (0, 0, 0)
        self.put('prop', name, x, self.y + lift, z, ry, *s)

    def loot(self, name, x, z, ry=0, lift=0.0):
        self.put('loot', name, LOOT_ID[name], x, self.y + lift, z, ry, *LOOT[name])

    def item(self, index, x, z, ry=0, lift=0.0):
        self.put('item', index, x, self.y + lift, z, (ry + 180 * (index in BACKWARDS)) % 360)

    def cash(self, x, z, lift=0.0):
        self.put('cash', x, self.y + lift, z)

    def coffee(self, x, z, lift=0.0):
        self.put('coffee', x, self.y + lift, z)

    def camera(self, x, z, a, b):
        self.put('camera', x, self.y, z, a, b)

    def sensor(self, x, z, a, b):
        """A motion sensor on a wall: it only notices people who walk. Turns between two directions, like a camera."""
        self.put('sensor', x, self.y, z, a, b)

    def guard(self, *points):
        self.put('guard', *[v for x, z in points for v in (x, self.y, z)])

    def guard_as(self, look, *points):
        self.look(look)
        self.guard(*points)

    def look(self, name):
        """What the guards after this wear: old, uniform, gang or worker. See Costume.cs."""
        self.put('look', name)

    def escape(self, seconds):
        self.put('escape', seconds)

    def stairs(self, x, z):
        """Up from the floor in use. Climbs towards -z: 3 long, 1.2 wide."""
        self.put('stairs', x, self.y, z)

    def well(self, x, z):
        """Railing round the hole that stairs starting at x, z leave in this floor."""
        for side in (-1, 1):
            self.railing(x + side * .69, z - 1.45, 0, 3.0)
        self.railing(x, z + .09, 1.38, 0)

    def railing(self, x, z, w, d):
        self.put('box', x, self.y, z, w or .08, .9, d or .08, '#000000', 2)
        self.put('box', x, self.y + .82, z, w or .08, .08, d or .08, '#8A5A36', 0)
        for i in range(5):
            t = (i / 4 - .5)
            self.put('box', x + t * (w and w - .06), self.y, z + t * (d and d - .06), .05, .82, .05, '#6B4226', 0)

    def goal(self, text, count, pocket, *items, when='goal'):
        """when='again' is a goal for visits after the prisoner was freed."""
        self.put(when, count, int(pocket), ','.join(str(i) for i in items), text)

    def save(self):
        os.makedirs(OUT, exist_ok=True)
        with open(os.path.join(OUT, self.name + '.txt'), 'w') as f:
            f.write('\n'.join(self.lines) + '\n')


def bank():
    cream, trim = '#EADBB8', '#B9975A'
    b = Building('Bank', cream, '#5E8C83')
    b.ground(-10, -10, 5, 5)
    b.ground(-5.8, .9, -4.2, 5, '#B8433F', .015)
    b.ground(-10, -10, -4, -4.6, '#59616E', .012)
    b.ground(0, 0, 5, 5, '#8A5F43', .012)
    # Outside walls
    b.wall(-10, 5, 5, 5, 1, None, (-6.1, -3.9))
    b.wall(-10, -10, 5, -10, 1.6)
    b.wall(-10, -10, -10, 5, 1.6)
    b.wall(5, -10, 5, 5)
    # Office, strong room, security room
    b.wall(0, 0, 0, 5, 1, None, (1.6, 3.0))
    b.wall(0, 0, 5, 0, 1)
    b.wall(-10, -4.6, 5, -4.6, 1.3, None, (-8.25, -5.75), (1.0, 2.4))
    b.wall(-4, -10, -4, -4.6, 1.3)
    # Pillars either side of the entrance
    for x in (-8.6, -1.4):
        for z in (4.1, 1.6):
            b.block(x, z, .55, .12, .55, trim)
            b.block(x, z, .38, 1.7, .38, '#FBF5E6', 0, .12)
            b.block(x, z, .55, .12, .55, trim, 0, 1.8)
    for x in (-8.9, -6.9, -3.1):
        b.prop('teller', x, .2)
    b.block(-5.0, .2, 1.75, .92, .5, '#8A5A36')
    b.item(14, -5.0, .2, 0, .93)
    b.prop('rope_stand', -6.4, 2.6, 90)
    b.prop('rope_stand', -3.6, 2.6, 90)
    # Behind the tellers
    b.item(14, -8.9, -.6, 180)
    b.loot('money_bag', -7.6, -1.0)
    b.loot('money_bag', -3.4, -1.3)
    b.item(13, -9.3, 3.0, 90)
    b.item(6, -3.4, -4.1)
    b.item(11, -6.9, -.75, 180)
    b.cash(-2.0, -3.9)
    b.coffee(-9.4, -2.4)
    # Manager
    b.item(10, 2.6, 1.6)
    b.item(11, 2.6, .8)
    b.item(19, 2.6, 1.6, 180, .62)
    b.item(22, 4.35, 4.2, -90)
    b.item(4, 1.0, .3, 0, .2)
    b.item(18, 4.5, .6)
    b.cash(1.2, 4.3)
    # Strong room, behind the vault door
    b.prop('vault_frame', -7.0, -4.6)
    b.put('vault', -7.0, 0.0, -4.42, 'vault_door')
    b.prop('gold_pile', -7.0, -9.1)
    for x in (-9.2, -4.9):
        b.prop('deposit_boxes', x if x > -9 else -8.95, -9.7)
    b.loot('gold_stack', -8.6, -7.0)
    b.loot('gold_stack', -7.0, -7.4)
    b.loot('gold_stack', -5.4, -7.0)
    b.loot('money_bag', -9.4, -5.6)
    b.cash(-5.0, -5.5)
    # Security
    b.item(26, -1.2, -9.5)
    b.item(7, 3.3, -7.6)
    b.item(2, 4.3, -5.4, -90)
    b.item(9, -3.0, -9.2, 0)
    b.loot('evidence', 3.9, -9.3)
    b.coffee(-3.4, -5.4)
    b.guard((1.7, -8.6), (1.7, -2.4), (-8.4, -2.4))
    b.camera(-.15, .18, 200, 290)
    b.camera(-3.05, -4.45, -45, 45)
    b.put('escape', 16)
    b.goal('money bags', 2, False, 33)
    b.goal('cash register', 1, False, 14)
    return b


def prison():
    grey, floor = '#8FA3B8', '#56616F'
    b = Building('Prison', grey, floor)
    b.ground(-10, -10, 5, 5)
    b.ground(-10, -4.7, 5, -4.45, '#E8B93A', .012)
    b.ground(-10, -1.45, 5, -1.2, '#E8B93A', .012)
    b.ground(0, 0, 5, 5, '#7A5A48', .012)
    b.wall(-10, 5, 5, 5, 1, None, (-6.1, -3.9))
    b.wall(-10, -10, 5, -10, 1.6)
    b.wall(-10, -10, -10, 5, 1.6)
    b.wall(5, -10, 5, 5)
    b.wall(0, 0, 0, 5, 1, None, (.8, 2.2))
    b.wall(-10, 0, 5, 0, 1, None, (-9.2, -7.6), (-3.0, -1.4), (2.6, 4.0))
    # Four cells
    edges = (-10, -6.25, -2.5, 1.25, 5)
    for x in edges[1:-1]:
        b.wall(x, -10, x, -6.1, 1.35)
    for i, (l, r) in enumerate(zip(edges, edges[1:])):
        door = l + .95
        for x in (l + .19, ):
            b.block(x, -6, .4, 1.35, .14, '#66727F')
        n = 2 if i else 2
        b.prop('cell_bars', l + 2.13, -6)
        b.prop('cell_bars', l + 3.1, -6)
        b.block(l + 2.6, -6, 2.25, 1.3, .1, '#000000', 2)
        b.prop('bunk', r - .75, -8.9)
        b.prop('toilet', l + .7, -9.55)
    b.put('celldoor', -2.5 + .95, 0.0, -6.0, 'cell_door')
    b.put('prisoner', -1.2, 0.0, -8.2)
    for x in (-9.05, -5.3, 2.2):  # the other cells stand open
        b.put('prop', 'cell_door', x - .5, 0.0, -5.5, 90, 0, 0, 0)
    b.loot('evidence', -8.6, -7.6)
    b.loot('trophy', -4.6, -8.2)
    b.item(23, 2.6, -8.0)
    # Reception
    b.item(10, -7.2, 1.9)
    b.item(11, -7.2, 1.1)
    b.item(19, -7.2, 1.9, 180, .62)
    b.loot('evidence', -9.4, 3.9, 90)
    b.loot('evidence', -9.4, 3.1, 90)
    b.prop('rope_stand', -3.4, 3.6, 90)
    b.item(12, -9.3, .65, 90)
    b.item(2, -1.0, 4.4, 180)
    b.coffee(-9.4, 2.2)
    b.cash(-2.4, 4.3)
    # Warden
    b.item(10, 2.7, 2.6)
    b.item(11, 2.7, 1.7)
    b.loot('trophy', 4.5, .6)
    b.item(22, .7, 4.3, 180)
    b.item(18, 4.5, 4.4)
    b.item(4, 1.1, .3, 0, .2)
    b.put('key', 4.3, 0.0, 2.9)
    b.coffee(4.4, -1.0)
    b.guard((-9.2, -3.1), (4.2, -3.1))
    b.guard((-1.0, 3.6), (-1.0, 1.5), (-3.4, 1.5))
    b.camera(-4.3, -.15, 135, 225)
    b.put('escape', 18)
    b.put('opening', 'Break out')
    b.goal('Fingers', 1, True, PRISONER)
    b.goal('evidence boxes', 2, False, 35, when='again')
    return b


def castle():
    stone, dark, wood = '#A7A3B5', '#6E6A80', '#9B6B45'
    b = Building('Castle', stone, '#5A566B')
    # Ground floor: the great hall
    b.ground(-10, -9, 5, 5)
    b.ground(-5.9, -2.2, -4.1, 5, '#A8323E', .015)
    b.wall(-10, 5, 5, 5, 1.1, None, (-6.1, -3.9))
    b.wall(-10, -9, 5, -9, 1.8)
    b.wall(-10, -9, -10, 5, 1.8)
    b.wall(5, -9, 5, 5, 1.1)
    b.wall(0, -9, 0, 5, 1.1, None, (-1.2, .4), (-7.4, -5.8))
    b.wall(0, -3.4, 5, -3.4, 1.1, None, (1.8, 3.2))
    for x in (-9.4, -7.2, -2.8, -.7):
        b.prop('battlement', x, 5, 0, 1.1)
    for x in (.9, 2.6, 4.3):
        b.prop('battlement', x, 5, 0, 1.1)
    b.stairs(-5.0, -2.4)
    b.prop('fireplace', -9.62, .8, 90)
    b.prop('banner', -9.84, 3.4, 90, .05)
    b.prop('banner', -9.84, -1.8, 90, .05)
    b.prop('banner', -7.6, -8.84, 0, .05)
    b.prop('banner', -2.4, -8.84, 0, .05)
    b.loot('armour', -6.6, -2.0)
    b.loot('armour', -3.4, -2.0)
    b.item(7, -8.0, 2.6)
    b.loot('candelabra', -9.0, 4.4)
    b.loot('vase', -.7, 4.3)
    b.item(9, -8.6, -4.6, 90)
    b.item(18, -9.3, -7.9)
    b.cash(-1.0, -8.0)
    b.coffee(-.8, 1.4)
    # Kitchen and trophy room
    b.item(12, 1.0, -8.3)
    b.item(3, 4.4, -8.4)
    b.item(7, 3.8, -6.0)
    b.item(25, 1.0, -4.1)
    b.prop('bookshelf', 3.6, -3.05)
    b.item(24, 4.4, 1.6, -90)
    b.loot('trophy', .8, 4.3)
    b.loot('trophy', 1.5, 4.3)
    b.item(9, 3.0, 3.9, 180)
    b.cash(4.2, -1.0)
    b.guard((-7.6, -3.6), (-7.6, .8), (-2.4, .8), (-2.4, -7.6))
    b.guard((2.4, 2.4), (2.4, -7.2))
    b.sensor(-9.85, 1.37, 45, 135)
    # First floor: bedroom, library and gallery. The hole is over the stairs.
    b.storey(1, wood)
    b.ground(-10, -9, -5.65, 0)
    b.ground(-4.35, -9, 5, 0)
    b.ground(-5.65, -9, -4.35, -5.45)
    b.ground(-5.65, -2.35, -4.35, 0)
    b.ground(-5.8, -7.9, -4.2, -5.6, '#A8323E', .015)
    b.wall(-10, -9, 5, -9, 1.6)
    b.wall(-10, -9, -10, 0, 1.6)
    b.wall(-10, 0, 5, 0, 1.0)
    b.wall(5, -9, 5, 0, 1.0)
    b.wall(-7.2, -9, -7.2, 0, 1.0, None, (-7.4, -6.0))
    b.wall(-1.6, -9, -1.6, 0, 1.0, None, (-7.4, -6.0), (-2.0, -.6))
    b.prop('royal_bed', -8.9, -2.4, 0)
    b.loot('chest', -8.4, -8.3)
    b.loot('vase', -9.5, -8.4)
    b.item(18, -7.8, -.7)
    b.cash(-9.4, -5.2)
    b.prop('bookshelf', -3.4, -8.75)
    b.prop('bookshelf', -6.4, -8.75)
    b.item(0, -2.4, -4.2, -90)
    b.loot('candelabra', -6.6, -4.4)
    b.coffee(-2.3, -8.2)
    b.prop('pedestal', 1.8, -5.0)
    b.loot('crown', 1.8, -5.0, 0, .83)
    b.item(4, -.6, -8.7, 0, .2)
    b.item(4, .9, -8.7, 0, .2)
    b.loot('grandma', 3.4, -8.5)
    b.loot('armour', 4.4, -8.3)
    b.stairs(3.6, -2.4)
    b.well(-5.0, -2.4)
    b.item(26, 4.55, -.8, -90)
    b.guard((.6, -1.4), (.6, -6.6), (-2.2, -6.6))
    b.camera(.97, -8.85, -45, 45)
    # Second floor: the tower, with the treasury
    b.storey(2, '#7C7890')
    b.ground(-1.6, -9, 2.95, 0)
    b.ground(2.95, -9, 5, -5.45)
    b.ground(4.25, -5.45, 5, 0)
    b.ground(2.95, -2.35, 4.25, 0)
    b.well(3.6, -2.4)
    b.wall(-1.6, -9, 5, -9, 1.4)
    b.wall(-1.6, -9, -1.6, 0, 1.4)
    b.wall(-1.6, 0, 5, 0, .8)
    b.wall(5, -9, 5, 0, .8)
    b.wall(-1.6, -4.2, 1.6, -4.2, 1.3, None, (-.5, .5))
    b.wall(1.6, -9, 1.6, -4.2, 1.3)
    for x in (-1.2, .2, 1.6, 3.0, 4.4):
        b.prop('battlement', x, 0, 0, .8)
    for z in (-8.4, -7.0, -5.6, -4.2, -2.8, -1.4):
        b.prop('battlement', 5, z, 90, .8)
    b.put('vault', 0.0, b.y, -4.2, 'locked_door')
    b.loot('throne', 0, -8.3)
    b.loot('chest', -1.1, -6.2, 90)
    b.loot('gold_stack', .9, -5.6)
    b.loot('gold_stack', .9, -6.8)
    b.loot('candelabra', -1.1, -8.4)
    b.loot('money_bag', 1.0, -8.4)
    b.cash(3.4, -8.2)
    b.loot('vase', -1.0, -.8)
    b.item(8, .4, -1.6)
    b.put('escape', 24)
    b.goal('Grandma painting', 1, False, 41)
    b.goal('crown', 1, True, 42)
    return b


def hideout():
    """Seen from the menu camera, which stands at the origin 2.8 up and looks along -z.

    The van stands around x = .25, z = -10.9 and the character around x = -.56, z = -4.8.
    """
    wall, band, frame = '#4B6284', '#34455F', '#2A3446'
    b = Building('Hideout', wall, '#7C8590')
    b.ground(-14, -15, 14, 2)
    b.wall(-4.3, -14.6, 4.3, -14.6, 6.5)
    b.wall(-4.3, -14.6, -4.3, -6, 6.5)
    b.wall(4.3, -14.6, 4.3, -6, 6.5)
    b.block(0, -14.45, 8.4, .9, .06, band, 0)
    b.block(-4.15, -10.3, .06, .9, 8.4, band, 0)
    b.block(4.15, -10.3, .06, .9, 8.4, band, 0)
    for z in (-13.2, -10.2):
        b.block(0, z, 8.6, .22, .22, frame, 0, 5.6)
    for x in (-2.4, 2.9):  # parking bay
        b.block(x, -10.4, .12, .012, 6.4, '#F2C230', 0)
    b.prop('garage_door', 2.25, -14.4)
    b.prop('workbench', -2.4, -13.9)
    b.prop('shelves', -3.85, -11.9, 90)
    b.prop('tyres', 3.6, -12.7, -20)
    b.prop('barrel', 3.75, -11.4)
    b.prop('barrel', 3.8, -10.6, 40)
    b.prop('sofa', -3.35, -8.9, 65)
    b.prop('spool_table', -2.3, -8.3)
    b.prop('lamp', -1.5, -12.6, 0, 4.6)
    b.prop('lamp', 1.6, -12.6, 0, 4.6)
    b.put('board', -1.55, 1.3, -14.4, 1.25)
    return b


def city(name):
    furnish, wall, floor = city_buildings.CITY[name]
    b = Building(name, wall, floor)
    furnish(b)
    return b


BUILDINGS = dict(bank=bank, prison=prison, castle=castle, hideout=hideout, **{n: functools.partial(city, n) for n in city_buildings.CITY})


def preview(b, path, floors=(0,), center=(-2.5, -2), size=19, menu=False):
    import render as r
    r.reset()
    now = 0
    for line in b.lines:
        a = line.split()
        if a[0] == 'floor':
            now = int(a[1])
        if now not in floors:
            continue
        n = lambda i: float(a[i])
        if a[0] == 'box' and a[8] != '2':
            r.add([kit.box(n(4), n(5), n(6), a[7])], (n(1), n(2), n(3)))
        elif a[0] in ('prop', 'loot'):
            k = 2 + (a[0] == 'loot')
            r.add(props.PROPS[a[1]](), (n(k), n(k + 1), n(k + 2)), n(k + 3))
        elif a[0] == 'item':
            r.add([kit.box(*ITEMS[int(a[1])], '#E07BC0', bevel=.03)], (n(2), n(3), n(4)), n(5))
        elif a[0] == 'stairs':
            r.add(props.stairs(), (n(1), n(2), n(3)))
        elif a[0] in ('vault', 'celldoor'):
            r.add(props.PROPS[a[4]](), (n(1), n(2), n(3)))
        elif a[0] == 'board':
            r.add([p.scale(n(4), n(4), n(4)) for p in props.map_board()], (n(1), n(2), n(3)))
        elif a[0] == 'key':
            r.add(props.key(), (n(1), n(2) + .3, n(3)))
        elif a[0] in ('coffee', 'cash'):
            r.add([kit.cyl(.12, .2, '#FFFFFF' if a[0] == 'coffee' else '#3FBF5F')], (n(1), n(2), n(3)))
        elif a[0] == 'prisoner':
            r.add([kit.cyl(.25, 1.7, '#F26B2B')], (n(1), n(2), n(3)))
        elif a[0] == 'camera':
            for q in (n(4), n(5)):
                d = np.array([math.sin(math.radians(q)), 0, math.cos(math.radians(q))])
                r.add([kit.rod(np.array([0, .1, 0]), d * 3 + (0, .1, 0), .05, '#FF3030')], (n(1), n(2), n(3)))
        elif a[0] == 'guard':
            p = [np.array([n(i), n(i + 1) + .15, n(i + 2)]) for i in range(1, len(a), 3)]
            for u, v in zip(p, p[1:]):
                r.add([kit.rod(u, v, .06, '#4060FF')])
    if menu:
        r.add([kit.box(2.1, 1.9, 4.6, '#30343C')], (.25, .2, -10.9), 34)
        r.add([kit.cyl(.25, 1.9, '#F2C230')], (-.56, 0, -4.8))
        r.add([kit.cyl(.25, 1.9, '#F26B2B')], (-1.95, 0, -7.6))
        r.shoot(path, (0, 0, -9.35), 9.76, 0, 16.7, (450, 800), ortho=False, samples=8, fov=60)
        return
    r.add([kit.box(2, 1.2, 4, '#30343C')], (-5, 0, 8.3))
    r.shoot(path, (center[0], max(floors) * STOREY, center[1]), size, 45, 38, (1000, 900), samples=8)


if __name__ == '__main__':
    for n, f in BUILDINGS.items():
        b = f()
        b.save()
        if len(sys.argv) > 1 and (len(sys.argv) < 3 or n in sys.argv[2:]):
            if n == 'hideout':
                preview(b, sys.argv[1] + n + '.png', menu=True)
            else:
                floors = 1 + sum(line.startswith('floor') for line in b.lines)
                for i in range(floors):
                    preview(b, '%s%s%s.png' % (sys.argv[1], n, i if floors > 1 else ''), range(i + 1))
