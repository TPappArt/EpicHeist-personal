"""The neighbourhoods: apartments, shops, offices, gang houses and the jobs for Fingers.

Every function gets an empty Building (see buildings.py for the directions) and furnishes it.
The front door is always the gap in the wall at z = 5 between x = -6.1 and -3.9.
"""


def shell(b, x0, z0, x1, z1, h=1.6, front=1.0):
    b.ground(x0, z0, x1, z1)
    b.wall(x0, z1, x1, z1, front, None, (-6.1, -3.9))
    b.wall(x0, z0, x1, z0, h)
    b.wall(x0, z0, x0, z1, h)
    b.wall(x1, z0, x1, z1, front)


def upper(b, n, floor, x0, z0, x1, z1, *stairs, h=1.6, front=1.0):
    """An upper floor with holes over the stairs that come up from below."""
    b.storey(n, floor)
    left = x0
    for x, z in sorted(stairs):
        b.ground(left, z0, x - .65, z1)
        b.ground(x - .65, z0, x + .65, z - 3.05)
        b.ground(x - .65, z + .05, x + .65, z1)
        left = x + .65
        b.well(x, z)
    b.ground(left, z0, x1, z1)
    b.wall(x0, z1, x1, z1, front)
    b.wall(x0, z0, x1, z0, h)
    b.wall(x0, z0, x0, z1, h)
    b.wall(x1, z0, x1, z1, front)


def rug(b, x0, z0, x1, z1, color):
    b.ground(x0, z0, x1, z1, color, .015)


def desk(b, x, z, ry=0, top=19):
    """Desk with a chair behind it and something on it. ry turns the side the chair is on."""
    dx, dz = {0: (0, -.85), 90: (-.85, 0), 180: (0, .85), -90: (.85, 0)}[ry]
    b.item(10, x, z, ry)
    b.item(11, x + dx, z + dz, ry)
    if top == 'laptop':
        b.loot('laptop', x, z, ry + 180, .62)
    elif top is not None:
        b.item(top, x, z, ry + 180, .62)


def necklace(b, x, z):
    """A necklace on its own little stand."""
    b.block(x, z, .46, .6, .46, '#4B3A78')
    b.item(17, x, z, 0, .61)


# --- Birchwood Apartments -----------------------------------------------------------------

def flat_2b(b):
    shell(b, -9, -6, 2, 5)
    b.wall(-9, 0, 2, 0, 1.2, None, (-7.9, -6.3), (-4.2, -2.9), (-.8, .8))
    b.wall(-5, -6, -5, 0, 1.2)
    b.wall(-2, -6, -2, 0, 1.2)
    # Living room
    rug(b, -8.3, 1.2, -6.0, 3.9, '#D9734E')
    b.block(-8.6, 2.5, .5, .4, 1.5, '#6B4226')
    b.item(26, -8.6, 2.5, 90, .4)
    b.item(9, -6.5, 2.5, -90)
    b.loot('guitar', -8.4, 4.4, 60)
    b.item(18, -8.6, .6)
    b.item(8, -2.6, 2.4)
    b.loot('laptop', -2.6, 2.4, 45, .49)
    b.prop('bicycle', 1.45, 2.2)
    b.prop('plant', 1.4, 4.3)
    b.item(23, -1.2, .55)
    b.cash(.2, 4.2)
    # Kitchen
    b.ground(-9, -6, -5, 0, '#D8D2C2', .012)
    b.prop('kitchen', -7.7, -5.55)
    b.item(2, -7.72, -5.55, 0, .87)
    b.item(12, -5.65, -5.4)
    b.item(7, -7.0, -2.8, 90)
    b.coffee(-8.5, -2.6)
    # Bathroom
    b.ground(-5, -6, -2, 0, '#9CCFD8', .012)
    b.prop('bathtub', -4.4, -4.8)
    b.prop('toilet', -2.5, -5.5)
    b.prop('washer', -2.5, -3.6, -90)
    b.cash(-3.4, -4.6)
    # Bedroom
    rug(b, -1.2, -4.6, .6, -2.4, '#5B7DB8')
    b.prop('single_bed', 1.35, -4.8)
    b.item(28, -.9, -5.6)
    b.item(10, -1.6, -2.3, 90)
    b.item(19, -1.6, -2.3, 90, .62)
    b.loot('gnome', 1.5, -.7)
    b.camera(-2.6, .15, -45, 45)
    b.goal('guitar', 1, False, 44)
    b.goal('laptop', 1, False, 48)


def laundry(b):
    """The ground floor of the block, with a caretaker who hears everything and says so."""
    shell(b, -10, -9, 4, 5)
    b.wall(-10, 0, 4, 0, 1.2, None, (-9.2, -7.6), (-1.0, .6))
    b.wall(-10, -4.6, -2.6, -4.6, 1.2, None, (-7.0, -5.4))
    b.wall(-2.6, -9, -2.6, -4.6, 1.2)
    b.wall(-.6, 0, -.6, 5, 1, None, (1.8, 3.3))
    # Lobby
    rug(b, -6, 1, -4, 5, '#7C4A8C')
    b.prop('mailboxes', -5.2, .27)
    b.prop('elevator', -3.0, .3)
    b.prop('plant', -9.4, .7)
    b.prop('plant', -1.2, 4.4)
    b.item(9, -9.4, 2.9, 90)
    b.loot('vase', -7.0, .55)
    b.cash(-8.0, 4.3)
    # Caretaker
    desk(b, 2.0, 1.6, 0, 27)
    b.loot('cheese', 3.4, .6)
    b.item(24, 3.4, 4.0, -90)
    b.loot('gnome', .2, .6)
    b.loot('gnome', .8, 4.4)
    b.coffee(1.8, 3.9)
    # Laundry room
    b.ground(-10, -4.6, 4, 0, '#B9D3DE', .012)
    for x in (-4.6, -3.9, -3.2):
        b.prop('washer', x, -4.2)
    for z in (-1.5, -2.2):
        b.prop('washer', 3.6, z, -90)
    b.block(-4.6, -1.2, 2.4, .5, .7, '#B98050')
    b.loot('laptop', -4.2, -1.2, 45, .5)
    b.item(15, -9.4, -3.9, 45)
    b.cash(3.2, -.6)
    # Bicycle cellar and store
    b.prop('bicycle', -9.4, -7.6)
    b.prop('bicycle', -8.6, -7.8, 8)
    b.prop('crates', -3.6, -8.2, 20)
    b.item(22, -6.4, -8.4)
    b.loot('trophy', -4.9, -8.5)
    b.item(16, -.6, -8.1)
    b.prop('barrel', 3.4, -8.4)
    b.prop('shelves', 1.6, -8.6)
    b.loot('briefcase', 3.3, -5.6, -60)
    b.item(29, -2.2, -6.4, 0)
    b.look('old')
    b.guard((-3.0, 1.5), (-8.4, 1.5), (-8.4, -2.4), (-.2, -2.4), (-.2, -6.6))
    b.goal('garden gnomes', 2, False, 56)


def penthouse(b):
    """Two floors and a fish that costs more than the van."""
    shell(b, -10, -8, 4, 5)
    b.wall(-1, -8, -1, 5, 1.1, None, (1.4, 3.2), (-5.4, -3.6))
    b.wall(-1, -1.2, 4, -1.2, 1.1)
    b.stairs(-8.9, -2.2)
    # Living room
    rug(b, -8.2, .2, -3.2, 3.4, '#F4F0E4')
    b.item(9, -5.8, .4)
    b.item(8, -5.8, 2.1)
    b.loot('laptop', -5.8, 2.1, 45, .49)
    b.item(9, -8.9, 2.4, 90)
    b.loot('aquarium', -4.4, -7.5)
    b.prop('plant', -9.4, 4.4)
    b.prop('plant', -1.6, -7.4)
    b.item(24, -1.5, -.6, -90)
    b.item(23, -1.5, .7, -90)
    b.item(30, -6.6, -7.8, 0, .1)
    b.cash(-2.0, 4.3)
    b.coffee(-6.4, -5.0)
    # Kitchen
    b.ground(-1, -1.2, 4, 5, '#D8D2C2', .012)
    b.prop('kitchen', 1.2, -.75)
    b.item(2, 1.15, -.75, 0, .87)
    b.item(12, 3.4, -.6)
    b.item(3, 3.5, 2.0, -90)
    b.item(7, 1.6, 2.8)
    b.item(1, .4, 4.2)
    b.item(1, 1.4, 4.2)
    # Bathroom
    b.ground(-1, -8, 4, -1.2, '#9CCFD8', .012)
    b.prop('bathtub', 3.4, -6.8)
    b.prop('toilet', 1.6, -7.5)
    b.prop('washer', 3.5, -4.6, -90)
    b.loot('vase', -.4, -7.3)
    b.cash(3.4, -2.0)
    b.guard_as('old', (-3.0, 4.0), (-3.0, -4.5), (1.4, -4.5))
    b.sensor(-9.85, 1.17, 45, 135)
    # Upstairs: bedroom and gallery
    upper(b, 1, '#9B6B45', -10, -8, 4, 0, (-8.9, -2.2))
    b.wall(-3.4, -8, -3.4, 0, 1.0, None, (-5.0, -3.4))
    rug(b, -7.4, -6.2, -4.4, -2.6, '#4C8F88')
    b.prop('royal_bed', -5.4, -6.9)
    b.item(29, -7.6, -.5, 90)
    b.item(18, -6.9, -7.4)
    b.loot('money_bag', -4.0, -7.4)
    necklace(b, -4.0, -.7)
    b.cash(-5.8, -.8)
    for x in (-1.8, .2, 2.2):
        b.item(4, x, -7.8, 0, .15)
    b.prop('pedestal', -.6, -3.6)
    b.loot('vase', -.6, -3.6, 0, .83)
    b.prop('globe', 3.3, -7.2)
    b.loot('trophy', 3.4, -.8)
    b.item(22, 3.3, -4.2, -90)
    b.coffee(1.2, -1.0)
    b.camera(-2.03, -7.85, -45, 45)
    b.escape(18)
    b.goal('aquarium', 1, False, 57)
    b.goal('vase', 1, False, 39)


# --- Market Street ------------------------------------------------------------------------

def grocery(b):
    shell(b, -10, -9, 4, 5)
    b.wall(-10, -4.8, 4, -4.8, 1.3, None, (-3.8, -2.2))
    # Tills
    for x in (-8.4, -1.6):
        b.block(x, 2.9, .7, .85, 1.7, '#3E9B5C')
        b.item(14, x, 2.6, 0, .86)
    b.prop('fruit_stand', 1.6, 4.0)
    b.prop('fruit_stand', 1.6, 1.6)
    b.prop('vending', 3.45, -.4, -90)
    b.prop('neon_star', -5.0, -4.6, 0, .75)
    rug(b, -6, 3, -4, 5, '#C9393B')
    # Aisles
    for x in (-7.8, -5.0, -.4):
        b.prop('shop_shelf', x, .2)
        b.prop('shop_shelf', x, -2.4)
    b.prop('freezer', 2.6, -4.2)
    b.item(12, -9.5, -4.2)
    b.item(12, -8.7, -4.2)
    b.loot('cheese', -9.4, 1.0)
    b.cash(3.4, 2.8)
    b.cash(-9.3, 4.3)
    b.coffee(1.4, -.8)
    # Store room and office
    b.wall(-.6, -9, -.6, -4.8, 1.2, None, (-7.6, -6.2))
    b.prop('crates', -9.0, -8.1, 10)
    b.prop('crates', -6.6, -8.2, -15)
    b.prop('barrel', -5.2, -8.4)
    b.loot('cheese', -8.9, -5.8)
    b.loot('cheese', -4.0, -8.3)
    b.item(13, -6.4, -5.5)
    desk(b, 1.8, -7.4, 0)
    b.item(22, 3.4, -8.4)
    b.loot('money_bag', .2, -8.4)
    b.item(2, 3.4, -5.5, -90)
    b.cash(.2, -5.5)
    b.camera(-9.85, 2.57, 20, 110)
    b.goal('cheese wheels', 2, False, 55)
    b.goal('cash register', 1, False, 14)


def music_shop(b):
    """Guitars in front, an arcade behind the curtain."""
    shell(b, -10, -9, 3, 5)
    b.wall(-10, -2.6, 3, -2.6, 1.3, None, (-3.4, -1.6))
    b.prop('neon_note', -7.4, -2.4, 0, .75)
    rug(b, -9.4, -1.6, -6.4, 1.6, '#C9393B')
    b.prop('drum_kit', -8.0, -.6)
    for z in (2.2, 3.2, 4.2):
        b.loot('guitar', -9.5, z, 90)
    b.prop('record_rack', -2.6, 2.6)
    b.prop('record_rack', -2.6, .6)
    b.item(23, -5.6, -2.0)
    b.item(23, -4.6, -2.0)
    b.item(24, 2.4, 3.6, -90)
    b.block(1.2, .4, .6, .9, 2.0, '#6B4226')
    b.item(14, 1.2, .8, 90, .91)
    b.item(1, 2.3, .5)
    b.item(18, 2.4, -1.9)
    b.cash(2.2, 2.0)
    b.coffee(-6.6, 3.4)
    # Arcade
    b.ground(-10, -9, 3, -2.6, '#2E2A55', .012)
    b.prop('dance_floor', -4.6, -5.8)
    for x in (-9.2, -8.1, -7.0):
        b.loot('arcade', x, -8.4)
    b.prop('neon_star', -4.6, -8.8, 0, .7)
    b.prop('slot_machine', -2.4, -8.5)
    b.prop('slot_machine', -1.6, -8.5)
    b.prop('vending', 2.5, -4.0, -90)
    b.prop('pool_table', 1.2, -6.4)
    b.item(26, 2.4, -8.5)
    b.cash(-9.3, -3.4)
    b.loot('trophy', -.4, -8.5)
    b.look('uniform')
    b.guard((-2.5, -4.2), (-2.5, -1.2), (-.6, -1.2), (-.6, 3.8), (-6.8, 3.8))
    b.camera(-6.83, -9.15, 135, 225)
    b.goal('guitars', 2, False, 44)
    b.goal('arcade machine', 1, False, 46)


def jewellery_store(b):
    shell(b, -10, -9, 4, 5)
    b.wall(-10, -3.8, 4, -3.8, 1.4, None, (-9.0, -7.4), (1.2, 2.8))
    b.wall(-4, -9, -4, -3.8, 1.4)
    rug(b, -6, -2.6, -4, 5, '#6A2F86')
    b.prop('neon_gem', -5.0, -3.6, 0, .8)
    b.prop('column', -7.2, 4.2)
    b.prop('column', -2.8, 4.2)
    for x in (-8.2, -1.8):
        for z in (2.2, -.4):
            b.prop('glass_case', x, z)
    b.prop('glass_case', 1.6, 2.2)
    for x, z in ((-8.6, 1.4), (-7.8, -1.2), (-2.2, 1.4), (-1.4, -1.2), (1.6, 1.4)):
        necklace(b, x, z)
    b.block(-5.0, -2.9, 2.0, .9, .5, '#4B3A78')
    b.item(14, -5.0, -2.9, 0, .91)
    b.prop('plant', 3.4, 4.4)
    b.item(11, 3.2, .2, -90)
    b.prop('rope_stand', -6.2, 0, 90)
    b.prop('rope_stand', -3.8, 0, 90)
    b.cash(3.3, -2.8)
    b.coffee(-9.4, 4.2)
    # Workshop
    desk(b, .6, -7.6, 0, 'laptop')
    b.item(22, 3.3, -8.3)
    b.item(19, -3.2, -8.3)
    b.loot('briefcase', -2.6, -4.6)
    b.prop('deposit_boxes', -1.4, -8.7)
    b.cash(3.3, -4.6)
    # The diamond room
    b.ground(-10, -9, -4, -3.8, '#3A3560', .012)
    b.prop('pedestal', -7.0, -7.0)
    b.loot('diamond', -7.0, -7.0, 0, .83)
    for x, z in ((-8.4, -7.0), (-5.6, -7.0)):
        b.prop('rope_stand', x, z, 90)
    b.loot('gold_stack', -9.2, -8.3)
    b.loot('vase', -4.7, -8.4)
    necklace(b, -4.7, -4.6)
    b.camera(-9.6, -8.6, 30, 80)
    b.camera(-9.85, 2.57, 45, 135)
    b.guard((-9.4, .9), (-3.0, .9), (.2, .9), (.2, -2.4), (2.0, -2.4), (2.0, -6.0))
    b.escape(14)
    b.goal('diamond', 1, True, 45)
    b.goal('necklaces', 3, False, 17)


# --- Downtown -----------------------------------------------------------------------------

def startup(b):
    """An open office where everybody has a title and nobody has a door."""
    shell(b, -10, -10, 5, 5)
    b.wall(-10, -5.4, 5, -5.4, 1.2, None, (-8.6, -7.0), (-1.4, .4))
    b.wall(-3.4, -10, -3.4, -5.4, 1.2)
    rug(b, -7, 2.6, -3, 5, '#2FA39A')
    b.prop('reception', -5.0, 1.6)
    b.prop('plant', -9.4, 4.4)
    b.prop('plant', -1.0, 4.4)
    for x in (-8.4, -4.6, -.8):
        b.prop('cubicle', x, -1.2)
        b.prop('cubicle', x, -4.0)
    b.loot('laptop', -8.0, -1.15, 0, .75)
    b.loot('laptop', -.4, -3.95, 0, .75)
    b.prop('water_cooler', 4.5, -4.8)
    b.prop('pool_table', 2.4, 2.6)
    b.loot('arcade', 4.3, -.6, -90)
    b.item(6, 2.2, -4.7)
    b.item(9, -9.4, 1.8, 90)
    b.item(15, 4.3, 1.0, -90)
    b.cash(1.0, 4.4)
    b.coffee(4.2, -3.6)
    # Meeting room and server room
    b.ground(-10, -10, -3.4, -5.4, '#4F6D8A', .012)
    b.prop('meeting_table', -6.6, -8.0)
    b.item(26, -9.6, -9.0, 90)
    b.loot('laptop', -8.0, -8.0, -90, .75)
    b.loot('briefcase', -4.1, -6.1, 30)
    b.ground(-3.4, -10, 5, -5.4, '#3A4150', .012)
    for x in (-2.6, -1.6, 1.6, 2.6, 3.6):
        b.loot('server', x, -9.4)
    b.item(16, 4.6, -7.0)
    b.cash(-2.8, -6.2)
    b.look('uniform')
    b.guard((2.0, -2.6), (-6.5, -2.6), (-6.5, .1), (2.0, .1))
    b.camera(-1.43, -10.15, 135, 225)
    b.goal('servers', 2, False, 47)
    b.goal('laptop', 1, False, 48)


def law_firm(b):
    """Two floors of people who read the small print."""
    shell(b, -10, -9, 4, 5)
    b.wall(-10, -1, 4, -1, 1.2, None, (-5.8, -4.2), (.4, 1.9))
    b.wall(-1.6, -9, -1.6, -1, 1.2)
    b.stairs(-9.1, -2.6)
    rug(b, -6, -.4, -4, 5, '#8E2F3C')
    b.prop('reception', -7.8, 1.4)
    b.prop('column', -6.9, 4.3)
    b.prop('column', -3.1, 4.3)
    b.item(9, -1.2, 4.4, 180)
    b.item(8, -1.2, 2.6)
    b.loot('vase', -1.2, 2.6, 0, .49)
    b.prop('plant', 3.4, 4.4)
    b.item(9, 3.4, 2.0, -90)
    b.prop('water_cooler', -2.6, -.6)
    b.cash(2.6, .0)
    # Library
    for x in (-7.4, -5.9, -4.4, -2.6):
        b.prop('bookshelf', x, -8.7)
    b.prop('bookshelf', -6.6, -4.9)
    b.prop('bookshelf', -4.6, -4.9)
    b.loot('briefcase', -5.6, -6.6)
    b.item(9, -2.1, -4.4, -90)
    b.prop('globe', -2.4, -1.8)
    b.coffee(-7.6, -7.2)
    # Copy room
    b.item(6, 3.3, -8.4)
    b.item(6, 2.3, -8.4)
    b.loot('evidence', -1.0, -8.4)
    b.loot('evidence', -.4, -8.4)
    desk(b, 1.0, -5.2, 0)
    b.item(2, 3.5, -2.0, -90)
    b.cash(3.4, -4.4)
    b.look('uniform')
    b.guard((-3.4, 1.6), (-3.4, .1), (1.2, .1), (1.2, -3.4))
    b.sensor(-9.85, 1.37, 45, 135)
    # Upstairs: the partners
    upper(b, 1, '#7A4B33', -10, -9, 4, -.5, (-9.1, -2.6))
    b.wall(-4.6, -9, -4.6, -.5, 1.1, None, (-7.8, -6.2))
    b.wall(-.2, -9, -.2, -.5, 1.1, None, (-3.4, -1.8))
    rug(b, -7.6, -4.6, -5.4, -1.4, '#2F5B4A')
    desk(b, -6.4, -3.0, 0, 'laptop')
    b.prop('bookshelf', -7.6, -8.7)
    b.loot('briefcase', -5.2, -1.0)
    b.item(22, -5.3, -8.4)
    b.item(18, -8.0, -.9)
    b.item(7, -2.4, -5.6)
    b.loot('briefcase', -2.4, -5.6, 0, .7)
    b.prop('whiteboard', -2.4, -8.6)
    b.prop('plant', -.8, -8.4)
    b.cash(-3.9, -1.2)
    b.item(9, 1.8, -8.4)
    b.loot('gold_stack', 3.4, -8.3)
    desk(b, 2.0, -5.0, 0, 27)
    b.loot('trophy', 3.4, -1.1)
    b.coffee(.5, -8.2)
    b.camera(-4.75, -4.1, 200, 290)
    b.guard((-3.8, -7.0), (-3.8, -2.6), (3.2, -2.6))
    b.escape(18)
    b.goal('briefcases', 3, False, 50)


def headquarters(b):
    """Three floors of glass and carpet. The boss keeps the good stuff on top."""
    shell(b, -10, -9, 5, 5, 1.8, 1.1)
    b.wall(-.4, -9, -.4, 5, 1.1, None, (1.2, 3.0), (-6.6, -5.0))
    rug(b, -7.4, 0, -2.6, 5, '#3D4A63')
    b.prop('reception', -5.0, .8)
    b.prop('elevator', -7.6, -8.7)
    b.prop('elevator', -5.6, -8.7)
    b.stairs(-9.0, -2.4)
    b.prop('column', -8.0, 3.6)
    b.prop('column', -2.0, 3.6)
    b.prop('plant', -9.4, 4.4)
    b.prop('plant', -1.0, -8.4)
    b.loot('gold_statue', -2.4, -3.4, 45)
    b.item(9, -9.4, 1.6, 90)
    b.item(9, -5.4, -4.4)
    b.item(8, -5.4, -2.9)
    b.cash(-1.0, 4.4)
    # Canteen
    b.ground(-.4, -9, 5, 5, '#D8D2C2', .012)
    b.prop('kitchen', 2.8, -8.55)
    b.item(12, .3, -8.3)
    b.item(7, 1.8, 2.4)
    b.item(7, 1.8, -.4)
    b.item(7, 1.8, -3.4)
    b.prop('vending', 4.5, -5.4, -90)
    b.item(2, 4.4, 4.3, 180)
    b.coffee(4.4, .8)
    b.guard((-3.4, 2.4), (-3.4, -5.8), (3.5, -5.8), (3.5, 3.6))
    b.sensor(-9.85, 1.37, 45, 135)
    # First floor: cubicles and servers
    upper(b, 1, '#5D7390', -10, -9, 5, 0, (-9.0, -2.4), h=1.6, front=1.0)
    b.wall(.2, -9, .2, 0, 1.1, None, (-7.6, -6.0))
    for x in (-6.4, -3.6):
        b.prop('cubicle', x, -1.6)
        b.prop('cubicle', x, -4.6)
    b.loot('laptop', -6.0, -1.55, 0, .75)
    b.loot('laptop', -3.2, -4.55, 0, .75)
    b.prop('water_cooler', -.4, -.6)
    b.item(6, -4.8, -8.4)
    b.item(6, -3.6, -8.4)
    b.cash(-1.0, -8.2)
    b.loot('server', 1.0, -8.4)
    b.loot('server', 1.9, -8.4)
    b.loot('evidence', 4.3, -8.4)
    b.stairs(3.9, -2.4)
    b.coffee(1.0, -.7)
    b.guard((-8.6, -6.9), (-1.0, -6.9), (-1.0, -3.0))
    b.camera(-9.6, -8.6, 55, 105)
    # Second floor: the corner office
    upper(b, 2, '#6B4226', -5, -9, 5, 0, (3.9, -2.4), h=1.5, front=.9)
    b.wall(-5, -3.4, 1.4, -3.4, 1.0, None, (-1.0, .6))
    rug(b, -4.0, -8.2, .4, -4.4, '#8E2F3C')
    desk(b, -2.2, -6.6, 0)
    b.loot('gold_statue', -4.3, -8.2, 45)
    b.loot('gold_stack', -4.3, -4.2)
    b.prop('globe', .6, -8.3)
    b.item(22, 2.0, -8.3)
    b.loot('trophy', -.6, -8.4)
    b.item(9, -4.4, -1.7, 90)
    b.item(18, -4.4, -.5)
    b.loot('briefcase', -2.0, -.6)
    b.cash(1.4, -.7)
    b.prop('plant', 4.4, -8.4)
    b.camera(-.03, -8.85, -20, 70)
    b.escape(24)
    b.goal('gold statues', 2, False, 49)


# --- The gangs ----------------------------------------------------------------------------

def biker_garage(b):
    """Iron Mabel's place. The bikes are clean, the bikers are not."""
    shell(b, -10, -9, 4, 5)
    b.wall(-10, -3.4, 4, -3.4, 1.2, None, (-6.4, -4.2), (1.0, 2.6))
    b.wall(-1.2, -9, -1.2, -3.4, 1.2)
    b.stairs(-9.1, 1.6)
    b.ground(-10, -3.4, 4, 5, '#5A5F66', .012)
    b.ground(-3.6, -2.6, -.6, 2.6, '#3F444B', .02)
    b.loot('motorbike', -7.4, -1.9, 20)
    b.loot('motorbike', -2.0, .6, 20)
    b.prop('workbench', -2.6, -2.9)
    b.prop('tyres', 3.3, 4.2)
    b.prop('tyres', 3.3, 2.8, 40)
    b.prop('barrel', 3.4, -2.7)
    b.prop('barrel', 2.7, -2.8)
    b.prop('neon_star', -8.4, -3.2, 0, .7)
    b.item(23, 3.4, .6, -90)
    b.cash(-.6, 4.3)
    b.coffee(2.0, 1.4)
    # Bar
    b.ground(-10, -9, -1.2, -3.4, '#6B4226', .012)
    b.prop('bar_counter', -8.0, -7.6)
    for x in (-8.8, -8.0, -7.2):
        b.item(1, x, -6.8)
    b.prop('pool_table', -4.0, -6.8)
    b.item(24, -1.8, -8.4)
    b.item(13, -9.4, -4.4, 90)
    b.loot('money_bag', -9.4, -8.4)
    # Store
    b.prop('crates', 3.0, -8.2, 12)
    b.loot('evidence', -.4, -8.4)
    b.item(22, 1.0, -8.4)
    b.loot('trophy', 3.4, -4.3)
    b.cash(-.5, -4.4)
    b.look('gang')
    b.guard((-5.3, 2.7), (-5.3, -5.2), (-2.0, -5.2))
    b.guard((1.8, 3.4), (1.8, -6.4))
    b.sensor(-9.85, 2.57, 45, 135)
    # Upstairs: Mabel
    upper(b, 1, '#7A5A48', -10, -7, 0, 3, (-9.1, 1.6))
    b.wall(-5.2, -7, -5.2, 3, 1.0, None, (-3.2, -1.6))
    b.prop('sofa', -6.4, 2.3, 180)
    b.item(26, -6.4, -6.5)
    b.prop('spool_table', -6.6, .4)
    b.loot('vase', -9.4, -6.4)
    b.loot('gnome', -5.8, -6.4)
    rug(b, -4.2, -4.6, -1.2, -1.0, '#C9393B')
    b.prop('royal_bed', -2.6, -5.8)
    b.loot('money_bag', -.7, -6.4)
    b.loot('money_bag', -4.6, -6.4)
    b.item(29, -.5, -2.6, 0)
    b.item(18, -4.6, 2.4)
    b.loot('trophy', -3.4, 2.4)
    b.item(9, -1.4, 2.3, 180)
    b.cash(-2.4, .6)
    b.guard((-7.6, -5.0), (-7.6, -2.4), (-1.6, -2.4), (-1.6, .8))
    b.escape(18)
    b.goal('motorbike', 1, False, 51)
    b.goal('money bags', 2, False, 33)


def casino(b):
    """Lucky Lou has never lost, because he owns the table."""
    shell(b, -10, -10, 5, 5, 1.7)
    b.ground(-10, -4, 5, 5, '#8E2F3C', .012)
    b.wall(-10, -4, 5, -4, 1.2, None, (-9.2, -7.4), (2.0, 3.8))
    b.wall(-3.2, -10, -3.2, -4, 1.2, None, (-7.4, -5.8))
    b.prop('column', -7.0, 4.2)
    b.prop('column', -3.0, 4.2)
    rug(b, -5.9, 0, -4.1, 5, GOLD_RUG)
    b.loot('roulette', -6.4, -1.0)
    b.loot('roulette', -2.2, 1.4)
    for x in (-1.6, -.8, 0, .8):
        b.prop('slot_machine', x, -3.5)
    for z in (4.2, 3.4, 2.6):
        b.prop('slot_machine', 4.5, z, -90)
    b.prop('bar_counter', -9.4, 1.2, 90)
    b.item(1, -8.6, .6)
    b.item(1, -8.6, 1.6)
    b.prop('neon_star', -5.0, -3.8, 0, .7)
    b.prop('dance_floor', 2.2, .2)
    b.item(13, .8, 4.4, 180)
    b.cash(-9.3, 4.3)
    b.coffee(-9.3, -3.2)
    # Counting room
    b.loot('money_bag', -9.2, -9.2)
    b.loot('money_bag', -8.3, -9.3)
    b.loot('money_bag', -4.0, -9.2)
    b.item(7, -6.4, -8.0)
    b.loot('gold_stack', -6.4, -8.0, 0, .7)
    b.item(22, -3.9, -4.8, -90)
    b.cash(-9.3, -5.2)
    # Lou's office
    desk(b, 1.0, -8.2, 0)
    b.prop('shark', 1.0, -9.8, 0, .7)
    b.item(9, 4.4, -7.4, -90)
    b.loot('gold_statue', 4.3, -9.2, 0)
    b.loot('trophy', -2.4, -9.3)
    b.loot('briefcase', -2.4, -4.8, 40)
    b.item(18, 4.4, -4.8)
    b.coffee(-.6, -5.0)
    b.look('gang')
    b.guard((3.0, -2.6), (3.0, -6.4), (-7.8, -6.4))
    b.guard((-8.0, -2.4), (-4.4, -2.4), (-4.4, 2.8), (.2, 2.8))
    b.camera(-9.85, -2.63, 45, 135)
    b.escape(14)
    b.goal('roulette table', 1, False, 58)
    b.goal('money bags', 2, False, 33)


def big_tuna(b):
    """Big Tuna runs the harbour, collects fish and trusts nobody."""
    shell(b, -10, -9, 5, 5, 1.8, 1.1)
    b.ground(-10, -9, 5, 5, '#3F7C8C', .012)
    b.wall(-2.6, -9, -2.6, 5, 1.1, None, (.4, 2.2), (-7.6, -5.8))
    b.wall(-10, -3.6, -2.6, -3.6, 1.1, None, (-6.4, -4.6))
    b.wall(-2.6, -2.6, 5, -2.6, 1.1, None, (2.8, 4.4))
    b.stairs(-9.1, 1.4)
    b.prop('shark', -8.2, -3.42, 0, .6)
    rug(b, -6.2, -.6, -3.8, 5, '#D8B25C')
    b.loot('aquarium', -3.2, -2.2, -90)
    b.item(9, -7.2, -2.7)
    b.loot('vase', -3.2, 4.4)
    b.loot('armour', -6.8, 4.3, 180)
    b.cash(-8.0, 4.3)
    # Cold store
    b.ground(-10, -9, -2.6, -3.6, '#BFE4F2', .02)
    b.prop('freezer', -8.8, -8.2)
    b.prop('freezer', -6.6, -8.2)
    b.prop('crates', -3.8, -8.1, 8)
    b.loot('cheese', -9.4, -4.4)
    b.loot('briefcase', -7.4, -4.3)
    b.coffee(-9.3, -6.0)
    # Office of the harbour
    desk(b, 1.0, -7.2, 0)
    b.item(22, 4.3, -8.4)
    b.prop('barrel', -2.0, -3.2)
    b.loot('money_bag', 4.3, -6.6)
    b.loot('evidence', -1.8, -8.4)
    b.loot('evidence', -1.2, -8.4)
    # Dining room
    b.item(7, 1.6, .6)
    b.item(11, 1.6, 1.5, 180)
    b.item(11, 1.6, -.3)
    b.loot('candelabra', .9, .6, 0, .7)
    b.prop('fireplace', 1.0, -2.2)
    b.prop('bar_counter', 1.2, 4.3, 180)
    b.item(25, 4.2, 4.2)
    b.cash(4.3, -1.8)
    b.look('gang')
    b.guard((-5.4, 3.4), (-5.4, -6.4), (3.4, -6.4))
    b.guard((-1.4, 2.8), (3.6, 2.8), (3.6, -1.2))
    # Upstairs
    upper(b, 1, '#8A5A36', -10, -7, 3, 3, (-9.1, 1.4))
    b.wall(-5.4, -7, -5.4, 3, 1.0, None, (-5.6, -4.0))
    b.wall(-1.0, -7, -1.0, 3, 1.0, None, (.2, 1.8))
    b.item(24, -6.0, 2.4, -90)
    b.item(9, -7.6, -6.4)
    b.item(18, -9.4, -6.4)
    b.loot('candelabra', -6.0, -1.2)
    b.coffee(-6.2, -2.4)
    rug(b, -4.6, -4.6, -1.8, -.6, '#3D76C2')
    b.prop('royal_bed', -2.0, -5.9)
    b.loot('chest', -4.6, 2.2)
    b.item(28, -4.4, -6.5)
    b.cash(-1.6, 2.4)
    b.prop('shark', 1.0, -6.84, 0, .7)
    b.loot('gold_statue', 1.0, -4.2, 45)
    b.loot('money_bag', 2.3, -6.4)
    b.loot('money_bag', -.4, -6.4)
    b.loot('gold_stack', 2.3, -.2)
    b.item(22, 2.4, 2.4, -90)
    b.guard((-7.4, -.2), (-7.4, -4.8), (-3.4, -4.8), (-3.4, 1.0), (1.6, 1.0))
    b.camera(-1.15, -.82, 225, 315)
    b.escape(20)
    b.goal('gold statue', 1, False, 49)
    b.goal('aquarium', 1, False, 57)


# --- Jobs for Fingers ---------------------------------------------------------------------

def power_plant(b):
    """Fingers wants the glowing rod. For his night light."""
    shell(b, -11, -10, 5, 5, 1.8)
    b.wall(-11, -.6, 5, -.6, 1.2, None, (-10.2, -8.6), (-1.4, .2))
    b.wall(-3.2, -10, -3.2, -.6, 1.3, None, (-9.2, -7.6))
    b.ground(-11, -.35, 5, -.1, '#F2C230', .012)
    # Gate and changing room
    b.prop('lockers', -8.4, -.25)
    b.prop('lockers', -6.8, -.25)
    b.prop('museum_sign', -3.4, 4.0, 45)
    b.item(9, -10.4, 2.6, 90)
    b.prop('vending', -2.6, .0)
    b.prop('hazard_barrel', -6.8, 4.4)
    b.prop('control_panel', 2.4, .1)
    b.item(11, 2.4, 1.1, 180)
    b.item(6, 4.4, 2.0, -90)
    b.loot('evidence', 4.4, 4.3)
    b.item(26, 4.4, 3.2, -90)
    b.cash(.4, 4.3)
    b.coffee(-9.8, 4.2)
    # Turbine hall
    b.ground(-3.2, -10, 5, -.6, '#4D565F', .012)
    b.prop('turbine', 2.4, -3.2)
    b.prop('turbine', 2.4, -5.8)
    b.prop('pipes', 2.6, -9.5)
    b.prop('hazard_barrel', -2.7, -1.2)
    b.prop('hazard_barrel', -2.7, -1.9)
    b.item(16, 4.6, -7.8)
    b.item(15, .2, -9.3)
    b.cash(4.4, -1.4)
    # Reactor hall
    b.ground(-11, -10, -3.2, -.6, '#5E7468', .012)
    b.prop('reactor', -7.2, -5.4)
    b.prop('pipes', -9.4, -9.6)
    b.prop('control_panel', -5.2, -9.6)
    b.prop('hazard_barrel', -10.5, -7.6)
    b.prop('hazard_barrel', -10.5, -6.9)
    b.prop('pedestal', -7.2, -8.4)
    b.loot('glow_rod', -7.2, -8.4, 0, .83)
    b.item(22, -3.8, -1.3)
    b.loot('trophy', -10.4, -4.0)
    b.look('worker')
    b.guard((-9.4, 1.6), (-9.4, -3.0), (-4.8, -3.0), (-4.8, -7.4), (-9.2, -7.4))
    b.guard((-.6, 2.4), (-.6, -8.2), (-2.4, -8.2))
    b.camera(-7.1, -.45, -45, 45)
    b.sensor(-10.85, -3.83, 45, 135)
    b.escape(16)
    b.goal('glowing rod', 1, False, 52)


def museum(b):
    """Fingers met a dinosaur once. He says it owes him money."""
    cream = '#E8E2D0'
    shell(b, -11, -11, 5, 5, 1.9, 1.1)
    b.wall(-11, -5.6, 5, -5.6, 1.4, None, (-9.8, -8.0), (-1.0, .8))
    b.wall(-.6, -5.6, -.6, 5, 1.2, None, (1.2, 3.0), (-4.4, -2.8))
    b.wall(-4.4, -11, -4.4, -5.6, 1.4)
    for x in (-7.0, -3.0):
        for z in (4.2, -3.0):
            b.prop('column', x, z)
    rug(b, -6, -5, -4, 5, '#8E2F3C')
    b.prop('dino', -7.8, .2)
    b.prop('museum_sign', -5.7, 1.6, 45)
    b.item(14, -1.4, 4.3, 180)
    b.prop('rope_stand', -8.6, 1.3)
    b.prop('rope_stand', -7.0, 1.3)
    b.item(4, -7.6, -5.4, 0, .2)
    b.item(4, -6.4, -5.4, 0, .2)
    b.loot('vase', -1.2, -5.0)
    b.cash(-10.3, 4.3)
    b.coffee(-1.3, .0)
    # Egypt
    b.ground(-.6, -5.6, 5, 5, '#D9B26A', .012)
    b.prop('sarcophagus', 1.0, -5.1)
    b.prop('sarcophagus', 2.4, -5.1)
    b.prop('museum_sign', 3.4, -4.6, 0)
    b.prop('pedestal', 2.2, .4)
    b.loot('vase', 2.2, .4, 0, .83)
    b.loot('chest', 4.2, 2.6, -90)
    b.loot('candelabra', 4.3, -2.6)
    b.loot('vase', .2, 4.3)
    b.cash(4.3, 4.3)
    # The skull
    b.ground(-11, -11, -4.4, -5.6, '#3A3560', .012)
    b.prop('pedestal', -7.4, -8.8)
    b.loot('dino_skull', -7.4, -8.8, 0, .83)
    for x in (-8.4, -6.4):
        b.prop('rope_stand', x, -8.8, 90)
    b.prop('globe', -5.2, -10.3)
    b.loot('armour', -10.4, -10.3)
    b.loot('armour', -9.4, -10.3)
    # Office
    desk(b, 1.0, -9.2, 0, 'laptop')
    b.item(22, 4.3, -10.4)
    b.loot('crown', -3.2, -10.2)
    b.item(9, 4.4, -7.4, -90)
    b.cash(-3.8, -6.4)
    b.look('uniform')
    b.guard((-2.0, 2.8), (-2.0, -4.2), (-8.9, -4.2), (-8.9, -7.2), (-5.4, -7.2))
    b.guard((3.2, 4.0), (3.2, -1.4), (.2, -1.4))
    b.camera(-7.1, -5.45, -45, 45)
    b.sensor(-6.63, 4.85, 135, 225)
    b.escape(16)
    b.goal('dinosaur skull', 1, False, 53)


def police_station(b):
    """His lucky hat has been evidence since 1987. Walk in, look innocent."""
    shell(b, -10, -10, 5, 5)
    b.wall(-10, -.4, 5, -.4, 1.2, None, (-9.4, -7.8), (.6, 2.2))
    b.wall(-3.4, -10, -3.4, -.4, 1.2, None, (-6.6, -5.0))
    rug(b, -6, 2.4, -4, 5, '#2C3E66')
    b.prop('reception', -5.0, .9)
    b.prop('wanted_board', -1.6, -.2)
    b.item(9, -9.4, 3.0, 90)
    b.item(9, .2, 4.4, 180)
    b.prop('vending', 4.4, 3.9, -90)
    b.prop('plant', -9.4, .3)
    b.item(6, 4.4, 1.2, -90)
    b.cash(2.6, 4.2)
    b.coffee(3.6, .4)
    # Desks
    for x, z in ((-1.2, -3.0), (2.8, -3.0), (-1.2, -7.6), (2.8, -7.6)):
        desk(b, x, z, 0, 19 if x > 0 else 'laptop')
    b.prop('water_cooler', 4.5, -5.4)
    b.item(2, 4.4, -9.4)
    b.loot('trophy', -2.8, -9.4)
    b.prop('whiteboard', .8, -9.5)
    # Evidence room and lock-up
    b.ground(-10, -10, -3.4, -.4, '#59616E', .012)
    b.prop('lockers', -9.6, -2.6, 90)
    b.prop('lockers', -9.6, -4.4, 90)
    for x in (-9.4, -8.6, -7.8):
        b.loot('evidence', x, -9.4)
    b.prop('shelves', -6.4, -9.5)
    b.prop('pedestal', -5.0, -8.2)
    b.loot('lucky_hat', -5.0, -8.2, 0, .83)
    b.loot('money_bag', -4.1, -9.4)
    b.loot('briefcase', -4.2, -1.2)
    b.item(22, -9.3, -6.6, 90)
    b.cash(-6.4, -1.2)
    b.look('uniform')
    b.guard((-8.6, 2.0), (-8.6, -2.4), (-6.4, -2.4), (-6.4, -7.4))
    b.guard((1.4, 2.6), (1.0, -5.6), (-2.4, -5.6))
    b.camera(-6.3, -.55, 160, 250)
    b.sensor(-9.85, -5.63, 45, 135)
    b.escape(12)
    b.goal('lucky hat', 1, True, 54)


GOLD_RUG = '#D8B25C'

# name: (furnish, wall, floor)
CITY = dict(
    Flat2B=(flat_2b, '#E8A87C', '#A9764C'), Laundry=(laundry, '#7FB7A3', '#8A8F98'), Penthouse=(penthouse, '#B7A4D6', '#7D5C46'),
    Grocery=(grocery, '#F2D16B', '#DAD5C5'), MusicShop=(music_shop, '#E0735C', '#8C6A54'), JewelleryStore=(jewellery_store, '#9C8BDC', '#544A86'),
    Startup=(startup, '#8FD0E6', '#7E8B99'), LawFirm=(law_firm, '#B98A63', '#6E4A36'), Headquarters=(headquarters, '#A9BCD0', '#76869A'),
    BikerGarage=(biker_garage, '#8C5A4A', '#4A4440'), Casino=(casino, '#C8424E', '#3E2A3A'), BigTuna=(big_tuna, '#5FA8B8', '#3F7C8C'),
    PowerPlant=(power_plant, '#93A69B', '#6B757D'), Museum=(museum, '#D9C9A3', '#A58F70'), PoliceStation=(police_station, '#7F9CC9', '#6D7684'))
