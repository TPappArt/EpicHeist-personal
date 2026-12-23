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
    write_meta(os.path.join(RES, 'Hideout', 'city_map.png'))
