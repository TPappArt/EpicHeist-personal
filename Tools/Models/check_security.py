"""Does every camera and motion sensor watch the way to the loot, and can a careful player still
get past? python3 check_security.py [name ...]

Walks from the van to every goal and back with the loot in hand, on a grid, while cameras,
sensors and guards move as they do in the game. Prints for each camera and sensor whether the
shortest way leads through what it watches, and how long a careful player needs."""
import math
import sys

import numpy as np

import buildings as B
import check_buildings as C

STEP = .1                 # seconds per step
WALK, CARRY = 3.0, 1.35   # metres per second, with big loot in hand
BODY = .3
SPOT, REACH = 1.145, 2.37        # the light of a camera: its radius, and how far from the camera
FAN, FAN_ANGLE = 3.4, 23          # the fan of a sensor and of a guard: length, half its width in degrees
TURN = {'camera': 10.0, 'sensor': 6.7}  # seconds for one sweep
LONGEST = 90


def read(b):
    """Floors as in check_buildings, with the things that watch them."""
    floors, now = [], None
    goals = [int(i) for l in b.lines if l.startswith('goal') for i in l.split()[3].split(',')]
    for line in ['floor 0'] + b.lines:
        a = line.split()
        f = lambda i: float(a[i])
        if a[0] == 'floor':
            now = dict(solid=[], loot=[], ground=[], watch=[], guards=[], goals=[], up=None)
            floors.append(now)
        y = (len(floors) - 1) * B.STOREY
        if a[0] == 'box' and a[8] != '0':
            r = C.rect(f(1), f(3), f(4), f(6))
            if f(2) < y - .1:
                now['ground'].append(r)
            elif f(2) - y < 1.2 or a[8] == '2':
                now['solid'].append(r)
        elif a[0] == 'prop' and len(a) > 6 and f(6) and f(3) - y < 1:
            now['solid'].append(C.rect(f(2), f(4), f(6), f(8), f(5)))
        elif a[0] in ('loot', 'item'):
            k = 1 if a[0] == 'loot' else 0
            index = int(a[k + 1])
            if k:
                r = C.rect(f(3), f(5), f(7), f(9), f(6))
            else:
                w, _, d = B.ITEMS.get(index, (.3, .3, .3))
                r = C.rect(f(2), f(4), w, d, f(5))
            now['solid'].append(r)
            if index in goals:
                now['goals'].append(('%s %d' % (a[1], index), r))
        elif a[0] == 'prisoner':
            now['goals'].append(('prisoner', C.rect(f(1), f(3), .4, .4)))
        elif a[0] == 'guard':
            now['guards'].append([(f(i), f(i + 2)) for i in range(1, len(a), 3)])
        elif a[0] in TURN:
            now['watch'].append((a[0], f(1), f(3), f(4), f(5)))
        elif a[0] == 'stairs':
            now['solid'].append(C.rect(f(1), f(3) - 1.5, 1.2, 3))
            now['up'] = (f(1), f(3))
    return floors


GX, GZ = np.meshgrid(C.X0 + np.arange(C.NX) * C.CELL, C.Z0 + np.arange(C.NZ) * C.CELL, indexing='ij')


def free_floor(fl, number):
    free = np.ones(GX.shape, bool)
    if number:
        free[:] = False
        for g in fl['ground']:
            free |= C.distance(g, GX, GZ) == 0
    for r in fl['solid']:
        free &= C.distance(r, GX, GZ) > C.BODY
    return free


def spot(x, z, angle):
    a = math.radians(angle)
    return np.hypot(GX - x - REACH * math.sin(a), GZ - z - REACH * math.cos(a)) < SPOT + BODY


def fan(x, z, angle):
    dx, dz = GX - x, GZ - z
    turn = np.abs((np.degrees(np.arctan2(dx, dz)) - angle + 180) % 360 - 180)
    return (np.hypot(dx, dz) < FAN + BODY * .5) & (turn < FAN_ANGLE + 4)


def swing(low, high, seconds, t):
    p = (t / seconds) % 2
    return low + (high - low) * (p if p < 1 else 2 - p)


def seen_by(w, t):
    kind, x, z, low, high = w
    return (spot if kind == 'camera' else fan)(x, z, swing(low, high, TURN[kind], t))


def swept(w):
    return np.any([seen_by(w, t) for t in np.linspace(0, TURN[w[0]], 25)], axis=0)


def guard_at(path, t):
    legs = [math.dist(a, b) for a, b in zip(path, path[1:])]
    total = sum(legs)
    s = t % (2 * total)
    back = s > total
    s = 2 * total - s if back else s
    for (a, b), l in zip(zip(path, path[1:]), legs):
        if s <= l:
            break
        s -= l
    s = min(1, s / l)
    way = math.degrees(math.atan2(b[0] - a[0], b[1] - a[1])) + (180 if back else 0)
    return a[0] + (b[0] - a[0]) * s, a[1] + (b[1] - a[1]) * s, way


def seen_by_guard(path, t):
    x, z, way = guard_at(path, t)
    return (np.hypot(GX - x, GZ - z) < SPOT + BODY) | fan(x, z, way)


def grow(m):
    n = m.copy()
    n[1:] |= m[:-1]
    n[:-1] |= m[1:]
    n[:, 1:] |= m[:, :-1]
    n[:, :-1] |= m[:, 1:]
    return n


def distances(free, start):
    """Steps from the start, straight and diagonal moves in turn."""
    d = np.full(free.shape, -1)
    m = start & free
    d[m] = 0
    n = 0
    while True:
        n += 1
        g = grow(m)
        if n % 2 == 0:
            g = grow(m) | (np.roll(m, (1, 1), (0, 1)) | np.roll(m, (-1, 1), (0, 1)) | np.roll(m, (1, -1), (0, 1)) | np.roll(m, (-1, -1), (0, 1)))
        g &= free
        if (g == m).all():
            return d
        d[g & (d < 0)] = n
        m = g


def way_back(d, end):
    """Cells on one shortest way to a cell of end."""
    cells = np.argwhere(end & (d >= 0))
    if not len(cells):
        return None
    i, j = min(cells, key=lambda c: d[tuple(c)])
    way = [(i, j)]
    while d[i, j] > 0:
        i, j = min(((i + a, j + b) for a in (-1, 0, 1) for b in (-1, 0, 1) if d[i + a, j + b] >= 0), key=lambda c: d[c])
        way.append((i, j))
    return way


def careful(free, start, end, dangers, speed, t0):
    """Seconds until a player who waits and hurries at the right moments is there, or None."""
    m = start & free
    left = 0.0
    for n in range(int(LONGEST / STEP)):
        danger = np.zeros(free.shape, bool)
        for f in dangers:
            danger |= f(t0 + n * STEP)
        left += speed * STEP / C.CELL
        while left >= 1:
            m = grow(m) & free
            left -= 1
        m = m & ~danger
        if (m & end).any():
            return n * STEP
        if not m.any():
            return None
    return None


def around(x, z, r):
    return np.hypot(GX - x, GZ - z) < r


def check(b):
    out = []
    start = around(-4.9, 7.1, .6)
    floors = read(b)
    last = max([n for n, fl in enumerate(floors) if fl['goals']], default=0)
    for n, fl in enumerate(floors[:last + 1]):
        free = free_floor(fl, n)
        d = distances(free, start)
        ends = [(name, C.distance(r, GX, GZ) < .75) for name, r in fl['goals']]
        if fl['up'] and n < last:
            ends.append(('stairs', around(fl['up'][0], fl['up'][1] + .6, .4)))
        ways = {}
        for name, end in ends:
            way = way_back(d, end)
            if way:
                ways.setdefault(name, []).append((way, end))
        for w in fl['watch']:
            area = swept(w)
            hit = ['%s %d%%' % (name, 100 * sum(any(area[c] for c in way) for way, _ in l) / len(l)) for name, l in ways.items()]
            floor_seen = (area & free & (d >= 0)).sum() / max(1, (d >= 0).sum())
            out.append('%s floor %d %s: on the way to %s; sees %d%% of the floor' % (b.name, n, w[0], ', '.join(hit), 100 * floor_seen))
        dangers = [lambda t, w=w: seen_by(w, t) for w in fl['watch'] if w[0] == 'camera'] + [lambda t, p=p: seen_by_guard(p, t) for p in fl['guards']]
        for name, l in ways.items():
            way, end = min(l, key=lambda q: len(q[0]))
            times = []
            for t0 in (0, 7, 15):
                there = careful(free, start, end, dangers, WALK, t0)
                back = there is not None and careful(free, end, start, dangers, CARRY, t0 + there + 1)
                times.append('%.0f+%.0f s' % (there, back) if back else 'NO WAY')
            out.append('%s floor %d %s: %d m, careful %s' % (b.name, n, name, len(way) * .1 + .5, ', '.join(times)))
        if fl['up']:
            start = around(fl['up'][0], fl['up'][1] - 3.6, .5)
    return out


if __name__ == '__main__':
    for name, make in B.BUILDINGS.items():
        if name != 'hideout' and (len(sys.argv) < 2 or name in sys.argv[1:]):
            print('\n'.join(check(make())))
