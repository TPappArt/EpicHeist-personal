"""Pictures of the modelled clothes and loot, on the same kind of card as the original icons."""
import os
import sys
import uuid

import numpy as np
from PIL import Image, ImageDraw

import clothes
import kit
import props
import props_city
import render

RES = os.path.join(kit.ROOT, 'Assets', 'Resources')
META = open(os.path.join(kit.ROOT, 'Assets/Resources/WardrobeIcons/hat_captain.png.meta')).read()
LOOT = ['gold_stack', 'money_bag', 'trophy', 'evidence', 'armour', 'throne', 'chest', 'vase', 'grandma', 'crown', 'candelabra', *props_city.LOOT]


def shop():
    """Pictures for the shop that have no loot of their own: gear, and things for the hideout."""
    from kit import ball, box, cyl, lathe, ring, rod
    red, cream, dark, steel, gold = '#E0353B', '#F1EAD6', '#23252C', '#AEB9C5', '#F2B632'

    def sock(x, z):
        leg = [cyl(.13, .12, red if i % 2 else cream, (x, .12 + i * .11, z), sides=16) for i in range(6)]
        return leg + [ball(.14, red, (x, .13, z), sides=16), rod((x, .12, z), (x, .1, z + .3), .125, cream, sides=16), ball(.13, red, (x, .1, z + .32), sides=16)]

    def glove(x, turn):
        parts = [box(.36, .4, .16, '#57B86F', (0, .3, 0), .06), cyl(.16, .3, '#3F9654', (0, 0, 0), top=.19, sides=16), rod((.16, .42, 0), (.34, .56, 0), .06, '#57B86F')]
        parts += [rod((-.13 + i * .087, .66, 0), (-.16 + i * .105, .9 + .05 * (i in (1, 2)), 0), .05, '#57B86F') for i in range(4)]
        return [p.turn(ry=turn).move(x, 0, 0) for p in parts]

    def shoe(x):
        return [box(.3, .08, .78, cream, (x, 0, .06), .03), box(.27, .2, .7, red, (x, .08, .04), .08), box(.25, .3, .32, red, (x, .12, -.16), .08), *[box(.2, .03, .05, cream, (x, .29 - i * .02, .06 + i * .09), .01) for i in range(3)], box(.29, .06, .3, '#FFD21F', (x, .15, -.02), .01)]

    pan = lambda x, y: [cyl(.26, .05, gold, (x, y, 0), top=.3, sides=20), *[rod((x + .24 * s, y + .05, 0), (x, y + .5, 0), .012, dark) for s in (-1, 1)]]
    return dict(
        socks=sock(-.2, 0) + sock(.2, -.12), gloves=glove(-.27, 8) + glove(.32, 172),
        thermos=[cyl(.24, .9, '#1D6B57', sides=20), cyl(.25, .07, steel, (0, .12, 0), sides=20), cyl(.25, .07, steel, (0, .84, 0), sides=20), cyl(.2, .26, red, (0, .92, 0), sides=20), cyl(.16, .2, cream, (.46, 0, .2), sides=16), ring(.09, .025, cream, (.64, .1, .2)).turn(rx=0), cyl(.13, .02, '#5A3420', (.46, .19, .2), sides=16)],
        sneakers=shoe(-.19) + [p.move(.19 * 2, 0, -.1) for p in shoe(-.19)],
        scales=[cyl(.3, .08, dark, sides=20), rod((0, .05, 0), (0, 1.0, 0), .045, gold), ball(.08, gold, (0, 1.04, 0)), rod((-.5, .9, 0), (.5, 1.0, 0), .03, gold), *pan(-.5, .4), *pan(.5, .5), box(.2, .1, .1, '#58C76B', (-.5, .45, 0), .01)],
        **{n: props.PROPS[n]() for n in ('plant', 'neon_star', 'neon_note', 'shark', 'dance_floor')})


def write_meta(path, border=0):
    """A sprite import setting with ids of its own, kept when it already exists."""
    if os.path.exists(path + '.meta'):
        return
    import re
    name = os.path.relpath(path, kit.ROOT)
    guid = uuid.uuid5(uuid.NAMESPACE_URL, 'epicheist/' + name).hex
    sprite = uuid.uuid5(uuid.NAMESPACE_URL, 'epicheist/sprite/' + name).hex
    text = re.sub(r'^guid: \w+', 'guid: ' + guid, META, count=1, flags=re.M)
    text = re.sub(r'spriteID: \w+', 'spriteID: ' + sprite, text)
    text = text.replace('spriteBorder: {x: 0, y: 0, z: 0, w: 0}', 'spriteBorder: {x: %d, y: %d, z: %d, w: %d}' % ((border, ) * 4))
    with open(path + '.meta', 'w') as f:
        f.write(text)


def card(wall, side, floor, rounded):
    n = 512
    im = Image.new('RGBA', (n, n), wall)
    d = ImageDraw.Draw(im)
    d.polygon([(0, 0), (150, 0), (90, 330), (0, 360)], fill=side)
    d.polygon([(0, 360), (210, 250), (n, 330), (n, n), (0, n)], fill=floor)
    if rounded:
        m = Image.new('L', (n, n), 0)
        ImageDraw.Draw(m).rounded_rectangle((0, 0, n - 1, n - 1), 74, 255)
        im.putalpha(m)
    return im.resize((256, 256), Image.LANCZOS)


CARDS = dict(red=card('#FF0A42', '#FF2F5E', '#CC0033', True), green=card('#50D656', '#66EE66', '#1BA728', True), blue=card('#47B9F0', '#5CC6F5', '#3E8FCB', False))


def picture(parts, background, path, yaw=28, pitch=18, zoom=1.2):
    v = np.concatenate([np.array(x[0]) for x in kit.bake(parts).values()])
    lo, hi = v.min(0), v.max(0)
    render.reset(strength=1.3)
    render.add(parts)
    size = max(np.hypot(hi[0] - lo[0], (hi[2] - lo[2]) * .5), hi[1] - lo[1] + (hi[2] - lo[2]) * .3) * zoom
    render.shoot('/tmp/icon.png', tuple((lo + hi) / 2), size, yaw, pitch, (256, 256), transparent=True, samples=24)
    front = Image.open('/tmp/icon.png').convert('RGBA')
    out = CARDS[background].copy()
    shade = Image.new('RGBA', out.size, (0, 0, 0, 0))
    shade.paste((0, 0, 0, 60), (12, 10), front.getchannel('A'))
    keep = out.getchannel('A')
    out = Image.alpha_composite(Image.alpha_composite(out, shade), front)
    out.putalpha(Image.fromarray(np.minimum(np.asarray(out.getchannel('A')), np.asarray(keep))))
    out.save(path)
    write_meta(path)


if __name__ == '__main__':
    only = sys.argv[1:]
    pieces = {}
    for make in clothes.OUTFITS.values():
        pieces.update(make())
    for name, parts in pieces.items():
        if not only or name in only:
            picture(parts, 'red' if name.startswith(('hat', 'face')) else 'green', os.path.join(RES, 'WardrobeIcons', name + '.png'))
    os.makedirs(os.path.join(RES, 'LootIcons'), exist_ok=True)
    for name in LOOT:
        if not only or name in only:
            picture(props.PROPS[name](), 'blue', os.path.join(RES, 'LootIcons', name + '.png'))
    os.makedirs(os.path.join(RES, 'ShopIcons'), exist_ok=True)
    for name, parts in shop().items():
        if not only or name in only:
            picture(parts, 'blue', os.path.join(RES, 'ShopIcons', name + '.png'))
    for name in ('city_map', 'star', 'star_empty'):
        write_meta(os.path.join(RES, 'Hideout', name + '.png'))
    for name in ('you', 'fingers', 'vinnie', 'sal', 'grandma'):
        write_meta(os.path.join(RES, 'Faces', name + '.png'))
