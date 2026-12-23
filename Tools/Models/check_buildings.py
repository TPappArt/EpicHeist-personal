"""Walks through every building on paper: can everything be reached, do guards walk through
furniture, does anything stand in a wall? python3 check_buildings.py [name ...]"""
import math
import sys

import numpy as np

import buildings as B

CELL, BODY, ARM = .1, .28, .85
X0, Z0, NX, NZ = -13, -13, 200, 230


def rect(x, z, w, d, ry=0):
    return x, z, w / 2, d / 2, math.radians(ry)


def distance(r, x, z):
    """From points to a turned rectangle, 0 inside."""
    cx, cz, hw, hd, a = r
    dx, dz = x - cx, z - cz
    u, v = dx * math.cos(a) - dz * math.sin(a), dx * math.sin(a) + dz * math.cos(a)
    return np.hypot(np.maximum(np.abs(u) - hw, 0), np.maximum(np.abs(v) - hd, 0))


def corners(r, inset=.02):
    cx, cz, hw, hd, a = r
    for su in (-1, 0, 1):
        for sv in (-1, 0, 1):
            u, v = su * (hw - inset), sv * (hd - inset)
            yield cx + u * math.cos(a) + v * math.sin(a), cz - u * math.sin(a) + v * math.cos(a)


def check(b):
    problems, floors, now = [], [], None
    for line in ['floor 0'] + b.lines:
        a = line.split()
        f = lambda i: float(a[i])
        if a[0] == 'floor':
            now = dict(solid=[], loot=[], find=[], guards=[], up=None, down=[], ground=[])
            floors.append(now)
        y = (len(floors) - 1) * B.STOREY
        if a[0] == 'box' and a[8] != '0':
            if f(2) < y - .1:
                now['ground'].append(rect(f(1), f(3), f(4), f(6)))
            elif f(2) - y < 1.2 or a[8] == '2':
                now['solid'].append(('wall', rect(f(1), f(3), f(4), f(6))))
        elif a[0] == 'prop' and len(a) > 6 and f(6) and f(3) - y < 1:
            now['solid'].append((a[1], rect(f(2), f(4), f(6), f(8), f(5))))
        elif a[0] == 'loot':
            now['loot'].append((a[1], rect(f(3), f(5), f(7), f(9), f(6)), f(4) - y))
        elif a[0] == 'item':
            w, _, d = B.ITEMS[int(a[1])] if int(a[1]) in B.ITEMS else (.3, .3, .3)
            now['loot'].append(('item %s' % a[1], rect(f(2), f(4), w, d, f(5)), f(3) - y))
        elif a[0] in ('cash', 'coffee', 'key', 'prisoner'):
            now['find'].append((a[0], f(1), f(3)))
        elif a[0] == 'guard':
            now['guards'].append([(f(i), f(i + 2)) for i in range(1, len(a), 3)])
        elif a[0] == 'stairs':
            now['solid'].append(('stairs', rect(f(1), f(3) - 1.5, 1.2, 3)))
            now['up'] = (f(1), f(3))
    gx, gz = np.meshgrid(X0 + np.arange(NX) * CELL, Z0 + np.arange(NZ) * CELL, indexing='ij')
    start = (-4.9, 7.1)
    for n, fl in enumerate(floors):
        say = lambda *t: problems.append('%s floor %d: %s' % (b.name, n, ' '.join(str(x) for x in t)))
        free = np.ones(gx.shape, bool)
        if n:
            free[:] = False
            for g in fl['ground']:
                free |= distance(g, gx, gz) == 0
        for _, r in fl['solid']:
            free &= distance(r, gx, gz) > BODY
        for _, r, lift in fl['loot']:
            free &= distance(r, gx, gz) > BODY
        seen = np.zeros(gx.shape, bool)
        i, j = int(round((start[0] - X0) / CELL)), int(round((start[1] - Z0) / CELL))
        if not free[i, j]:
            say('the way in is blocked')
        todo = [(i, j)]
        seen[i, j] = True
        while todo:
            i, j = todo.pop()
            for q, w in ((i + 1, j), (i - 1, j), (i, j + 1), (i, j - 1)):
                if 0 <= q < NX and 0 <= w < NZ and free[q, w] and not seen[q, w]:
                    seen[q, w] = True
                    todo.append((q, w))
        rx, rz = gx[seen], gz[seen]
        for name, r, lift in fl['loot']:
            if distance(r, rx, rz).min() > (.75 if lift > .3 else .5):
                say(name, r[:2], 'is out of reach')
        for name, x, z in fl['find']:
            if np.hypot(rx - x, rz - z).min() > .45:
                say(name, (x, z), 'is out of reach')
        if fl['up'] and np.hypot(rx - fl['up'][0], rz - fl['up'][1] - .6).min() > .3:
            say('the stairs are blocked')
        # Things that share a spot
        things = [(k, r, 0) for k, r in fl['solid']] + [(k, r, h) for k, r, h in fl['loot']]
        for p in range(len(things)):
            for q in range(p):
                (k, r, h), (k2, r2, h2) = things[p], things[q]
                if k == k2 == 'wall' or h > .1 or h2 > .1:
                    continue
                if any(distance(r2, *c) == 0 for c in corners(r, .06)) or any(distance(r, *c) == 0 for c in corners(r2, .06)):
                    say(k, r[:2], 'stands in', k2, r2[:2])
        for path in fl['guards']:
            for (ax, az), (bx, bz) in zip(path, path[1:]):
                t = np.linspace(0, 1, 60)
                x, z = ax + (bx - ax) * t, az + (bz - az) * t
                for k, r, h in things:
                    if distance(r, x, z).min() < .22:
                        say('guard', (ax, az), (bx, bz), 'walks into', k, r[:2])
        if fl['up']:
            start = (fl['up'][0], fl['up'][1] - 3.6)
    return problems


if __name__ == '__main__':
    for name, make in B.BUILDINGS.items():
        if name != 'hideout' and (len(sys.argv) < 2 or name in sys.argv[1:]):
            print('\n'.join(check(make())) or name + ': fine')
