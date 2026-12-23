"""Renders the panels of the comic that plays after loading, with the models of the game.

    python3 trailer.py shots [panel ...] [--every N] [--draft]    frames into /tmp/trailer/<panel>/
    python3 trailer.py pack [panel ...]                 film strips, words and loading picture into the WebGL template
    python3 trailer.py faces                            heads for the talks in the hideout

The scenes of the story are in story_panels.py. The page itself, with its layout and timing,
is Assets/WebGLTemplates/EpicHeist/comic.js.
Positions are as in kit.py: y up, people look towards +z.
"""
import math
import os
import re
import sys

import numpy as np
from PIL import Image, ImageDraw, ImageFont

import kit
import props
from kit import ball, box, cyl, lathe, ring, rod, slab

FRAMES = '/tmp/trailer'
OUT = os.path.join(kit.ROOT, 'Assets', 'WebGLTemplates', 'EpicHeist', 'comic')
SKIN, INK, NAVY, BLUE, GOLD = '#F7A41C', '#16161D', '#2A3F73', '#2C86C9', '#F2B632'
IRON, RED = '#66727F', '#E0353B'
VAN_PAINT = os.path.join(kit.ROOT, 'Assets', 'Textures', 'Models', 'Van1.png')
NIGHT, ROAD, STONE = '#25306B', '#3B4157', '#C9BFA6'

THIEF = dict(wear=['Beannie', 'Glasses', 'Mustach', 'Outfit4_Suit', 'Outfit4_Pants', 'Shoes_4'])
FINGERS = dict(wear=['Beard1', 'Outfit3_Suit', 'Outfit3_Pants', 'Shoes_3'], eyes=True, recolor={'03 - Default': '#7A4FA0'})
CONVICT = dict(wear=['Beard1', 'Outfit5_Suit', 'Outfit5_Pants', 'Shoes_2'], eyes=True)
COP = dict(wear=['Hat_01', 'Mustach', 'Outfit2_Suit', 'Outfit2_Pants', 'Shoes_2'], eyes=True, recolor={'02 - Defaultss': NAVY}, angry=True)
CLOTH = {'01 - Default': SKIN, '01 - Defaults': '#6B3A22', '02 - Defaultss': '#23252C', '03 - Default': '#7C8C7C', '04 - Default': GOLD,
         'Ceramic': NAVY, 'Solid Glass': '#F26B1D', 'Wall Paints': '#FFFFFF'}


# --- stage --------------------------------------------------------------------------------

class Stage:
    """A scene that is moved by hand from frame to frame."""

    def __init__(self, sky, light=1.0, sun=2.6):
        import render
        self.r = render
        self.bpy = render.bpy
        render.reset(strength=light)
        self.scene = self.bpy.context.scene
        self.bpy.data.lights['sun'].energy = sun
        back = self.scene.world.node_tree.nodes['Background']
        back.inputs[0].default_value = (*render.linear(sky), 1)
        self.actors = []

    def group(self, objects):
        e = self.bpy.data.objects.new('group', None)
        self.scene.collection.objects.link(e)
        for o in objects:
            if o.parent is None:
                o.parent = e
        return e

    def add(self, parts, at=(0, 0, 0), ry=0, outline=.014):
        before = set(self.bpy.data.objects)
        self.r.add(parts)
        new = set(self.bpy.data.objects) - before
        for o in new:
            self.outline(o, outline)
        e = self.group(new)
        self.move(e, at, ry)
        return e

    def outline(self, o, thickness):
        """The black line around everything: a slightly larger shell, seen from the inside only."""
        if not thickness:
            return
        m = self.bpy.data.materials.get('outline')
        if m is None:
            m = self.bpy.data.materials.new('outline')
            m.use_nodes = True
            t = m.node_tree
            t.nodes.clear()
            out, mix, clear, black, geo = [t.nodes.new(n) for n in ('ShaderNodeOutputMaterial', 'ShaderNodeMixShader', 'ShaderNodeBsdfTransparent', 'ShaderNodeEmission', 'ShaderNodeNewGeometry')]
            path = t.nodes.new('ShaderNodeLightPath')
            hide = t.nodes.new('ShaderNodeMath')
            hide.operation = 'MULTIPLY'
            flip = t.nodes.new('ShaderNodeMath')
            flip.operation = 'SUBTRACT'
            flip.inputs[0].default_value = 1
            black.inputs[0].default_value = (.008, .008, .012, 1)
            t.links.new(geo.outputs['Backfacing'], flip.inputs[1])
            t.links.new(flip.outputs[0], hide.inputs[0])
            t.links.new(path.outputs['Is Camera Ray'], hide.inputs[1])
            t.links.new(hide.outputs[0], mix.inputs[0])
            t.links.new(clear.outputs[0], mix.inputs[1])
            t.links.new(black.outputs[0], mix.inputs[2])
            t.links.new(mix.outputs[0], out.inputs[0])
        self.bpy.context.view_layer.update()
        o.data.materials.append(m)
        s = o.modifiers.new('outline', 'SOLIDIFY')
        s.thickness = thickness / max(o.matrix_world.to_scale())
        s.offset = 1
        s.use_flip_normals = True
        s.use_rim = False
        s.material_offset = len(o.data.materials)

    def move(self, e, at=None, ry=None, scale=None, tilt=0, roll=0):
        if at is not None:
            e.location = (-at[0], -at[2], at[1])
        if ry is not None:
            e.rotation_euler = (math.radians(tilt), math.radians(roll), -math.radians(ry))
        if scale is not None:
            e.scale = (scale, ) * 3

    def actor(self, look, clip, start=1, speed=1.0, at=(0, 0, 0), ry=0):
        a = Actor(self, look, clip, start, speed)
        a.place(at, ry)
        self.actors.append(a)
        return a

    def lamp(self, at, color, power, size=.6):
        light = self.bpy.data.lights.new('lamp', 'POINT')
        light.energy, light.color, light.shadow_soft_size = power, self.r.linear(color), size
        o = self.bpy.data.objects.new('lamp', light)
        self.scene.collection.objects.link(o)
        o.location = (-at[0], -at[2], at[1])
        return light

    def shoot(self, path, res, eye, target, fov, roll=0, samples=10):
        from mathutils import Vector
        sc = self.scene
        cam = self.bpy.data.objects.get('eye')
        if cam is None:
            cam = self.bpy.data.objects.new('eye', self.bpy.data.cameras.new('eye'))
            sc.collection.objects.link(cam)
        cam.data.sensor_fit = 'HORIZONTAL'
        cam.data.angle = math.radians(fov)
        a, b = [Vector((-p[0], -p[2], p[1])) for p in (eye, target)]
        cam.location = a
        q = (b - a).to_track_quat('-Z', 'Y')
        cam.rotation_euler = q.to_euler()
        cam.rotation_euler.rotate_axis('Z', math.radians(roll))
        sc.camera = cam
        sc.render.resolution_x, sc.render.resolution_y = res
        sc.cycles.samples = samples
        sc.cycles.max_bounces = 3
        sc.cycles.transparent_max_bounces = 12
        sc.cycles.use_denoising = True
        sc.render.use_persistent_data = False
        sc.render.image_settings.file_format = 'PNG'
        sc.render.filepath = path
        self.bpy.ops.render.render(write_still=True)


class Actor:
    """A character from the game's own files, playing one of its animations."""

    def __init__(self, stage, look, clip, start, speed):
        self.stage, self.start, self.speed = stage, start, speed
        bpy = stage.bpy
        before = set(bpy.data.objects)
        bpy.ops.import_scene.fbx(filepath=os.path.join(kit.ROOT, 'Assets', 'Models', 'Burglar', clip + '.fbx'))
        new = set(bpy.data.objects) - before
        self.root = stage.group(new)
        self.arm = next(o for o in new if o.type == 'ARMATURE')
        self.action = self.arm.animation_data.action
        self.last = self.action.frame_range[1]
        stage.move(self.root, scale=4)
        colors = dict(CLOTH, **look.get('recolor', {}))
        for o in new:
            if o.type != 'MESH':
                continue
            name = o.name.split('.')[0]
            if name not in look['wear'] + ['Stickman']:
                bpy.data.objects.remove(o)
                continue
            for i, m in enumerate(o.data.materials):
                key = m.name.split('.')[0]
                color = colors[key]
                if name == 'Stickman':
                    color = SKIN
                elif name in ('Beard1', 'Mustach', 'Shoes_2') and key == '02 - Defaultss':
                    color = '#5A3420' if name != 'Shoes_2' else '#23252C'
                o.data.materials[i] = stage.r.material(color)
            stage.outline(o, .016)
        self.held = []
        if look.get('eyes'):
            self.hold(eyes(look.get('angry')), 'Head', upright=True)

    def hold(self, parts, *bones, offset=(0, 0, 0), upright=False, ry=0):
        """Something that follows a bone, or the middle between two hands."""
        e = self.stage.add(parts, outline=.01)
        self.held.append((e, bones, offset, upright, ry))
        return e

    def place(self, at, ry):
        self.at, self.ry = at, ry
        self.stage.move(self.root, at, ry)

    def play(self, seconds):
        """Sets the animation; everything is timed in seconds, the clips have 30 frames in one."""
        frame = self.start + seconds * 30 * self.speed
        span = self.last - 1
        self.arm.animation_data.action = self.action
        self.stage.scene.frame_set(int(1 + (frame - 1) % span), subframe=frame % 1)

    def follow(self):
        from mathutils import Matrix
        self.stage.bpy.context.view_layer.update()
        for e, bones, offset, upright, ry in self.held:
            places = [self.arm.matrix_world @ self.arm.pose.bones['mixamorig:' + b].matrix for b in bones]
            middle = sum((p.translation for p in places[1:]), places[0].translation.copy()) / len(places)
            turn = Matrix.Rotation(-math.radians(self.ry + ry), 4, 'Z')
            if upright:  # turns with the head, whose own z axis points to the top of it
                turn = places[0].to_quaternion().to_matrix().to_4x4()
            shift = turn @ Matrix.Translation((-offset[0], -offset[2], offset[1]))
            e.matrix_world = Matrix.Translation(middle) @ shift


def eyes(angry=False):
    out = []
    for s in (-1, 1):
        out += [ball(.075, '#FFFFFF', (s * .105, .27, .235), sides=12), ball(.04, INK, (s * .095, .265, .3), sides=10)]
        a, b = ((s * .04, .33, .32), (s * .2, .4, .27)) if angry else ((s * .05, .385, .3), (s * .18, .395, .27))
        out.append(rod(a, b, .02, '#5A3420'))
    return out


# --- props of the comic only --------------------------------------------------------------

def van(stage):
    """The game's van. It is a text FBX, which Blender cannot read, so take the shapes out of it."""
    s = open(os.path.join(kit.ROOT, 'Assets/Models/Vans/Van_01Closed.FBX'), encoding='utf-8', errors='ignore').read()

    def numbers(key, text):
        return np.array([float(x) for x in re.search(key + r': \*\d+ \{\s*a: ([^}]*)\}', text)[1].replace('\n', '').split(',')])

    bpy = stage.bpy
    paint = bpy.data.materials.new('van')
    paint.use_nodes = True
    picture = paint.node_tree.nodes.new('ShaderNodeTexImage')
    picture.image = bpy.data.images.load(VAN_PAINT)
    paint.node_tree.links.new(picture.outputs[0], paint.node_tree.nodes['Principled BSDF'].inputs['Base Color'])
    paint.node_tree.nodes['Principled BSDF'].inputs['Roughness'].default_value = .6

    shapes = re.split(r'\n\tGeometry: ', s)[1:]
    wheels = [(x, .4, z) for x, z in ((1.13, 1.55), (-1.13, 1.55), (1.2, -1.62), (-1.2, -1.62))]
    parts = [(shapes[0], (0, 0, 0))] + [(shapes[1], w) for w in wheels]
    out = []
    for text, at in parts:
        v = numbers('Vertices', text).reshape(-1, 3) + at
        uv = numbers('UV', text).reshape(-1, 2)[numbers('UVIndex', text).astype(int)]
        faces, face = [], []
        for i in numbers('PolygonVertexIndex', text).astype(int):
            face.append(i if i >= 0 else ~i)
            if i < 0:
                faces.append(face)
                face = []
        me = bpy.data.meshes.new('van')
        me.from_pydata([(-x, -z, y) for x, y, z in v], [], faces)
        me.uv_layers.new().data.foreach_set('uv', uv.ravel())
        me.materials.append(paint)
        o = bpy.data.objects.new('van', me)
        stage.scene.collection.objects.link(o)
        stage.outline(o, .02)
        out.append(o)
    return stage.group(out)


def safe_body():
    c, d = BLUE, '#1D5C8E'
    out = [box(1.7, .12, 1.0, d, (0, 0, 0)), box(1.7, .12, 1.0, c, (0, 1.88, 0)), box(.12, 1.8, 1.0, c, (-.79, .1, 0)), box(.12, 1.8, 1.0, c, (.79, .1, 0)), box(1.5, 1.8, .08, '#4A2F63', (0, .1, -.44)), box(1.5, .05, .8, '#6B4A86', (0, 1.0, 0)), *[box(.03, 1.78, .84, '#5A3A75', (s * .72, .11, 0)) for s in (-1, 1)], box(1.44, .03, .84, '#5A3A75', (0, .12, 0)), box(1.44, .03, .84, '#5A3A75', (0, 1.85, 0))]
    return out + [box(.1, .3, .1, IRON, (.86, y, .5), .02) for y in (.35, 1.35)]


def safe_door():
    """Hinged on the right, at the origin."""
    return [box(1.62, 1.84, .16, BLUE, (-.81, 0, .08), .03), box(1.36, 1.56, .05, '#3F9BE0', (-.81, .14, .17), .02), *[cyl(.045, .05, GOLD, sides=8).turn(rx=90).move(-.81 + sx * .58, .92 + sy * .68, .2) for sx in (-1, 1) for sy in (-1, 1)]]


def safe_wheel():
    return [ring(.27, .035, '#D9DEE6', (0, 0, 0), sides=20).turn(rx=90), *[rod((0, 0, 0), (.27 * math.cos(a), .27 * math.sin(a), 0), .026, '#D9DEE6') for a in np.linspace(0, 2 * math.pi, 3, False) + .3], ball(.075, RED, (0, 0, .02))]


def police_car():
    out = [box(1.7, .5, 3.9, '#F4F6FA', (0, .32, 0), .14), box(1.74, .3, 1.5, NAVY, (0, .42, .0), .03), box(1.45, .55, 1.9, '#F4F6FA', (0, .8, -.2), .16), box(1.35, .36, 1.96, '#22304F', (0, .86, -.2), .05), box(1.5, .3, 1.2, '#22304F', (0, .88, -.2), .04)]
    out += [cyl(.36, .22, INK, sides=16).turn(rz=90).move(s * .95 + .1, .36, z) for s in (-1, 1) for z in (-1.2, 1.2)] + [cyl(.18, .24, '#C9D0DA', sides=12).turn(rz=90).move(s * .96 + .11, .36, z) for s in (-1, 1) for z in (-1.2, 1.2)]
    out += [ball(.13, '#FFF6C9', (s * .6, .62, 1.9), sides=10, glow=True) for s in (-1, 1)] + [box(1.2, .1, .2, INK, (0, .45, 1.93), .02), box(1.0, .06, .3, INK, (0, 1.34, -.2))]
    return out


def siren(color, x):
    return [box(.42, .18, .28, color, (x, 1.4, -.2), .05, glow=True)]


def sandwich():
    return [box(.3, .05, .22, '#E8B36A', (0, 0, 0), .02), box(.32, .03, .24, '#57B86F', (0, .05, 0), .01), box(.3, .03, .22, '#E0353B', (0, .08, 0), .01), box(.31, .025, .23, '#F7C948', (0, .11, 0), .008), box(.3, .07, .22, '#E8B36A', (0, .135, 0), .03)]


def bank_front():
    out = [box(9, 5.2, .5, STONE, (0, 0, -.4)), box(6.4, .3, 1.8, '#E5DCC4', (0, 0, .7)), box(6.0, .3, 1.4, '#E5DCC4', (0, .3, .5)), box(6.2, .5, 1.2, '#E5DCC4', (0, 3.6, .4)), slab([(-3.2, 0), (3.2, 0), (0, 1.1)], 1.1, '#D6CBAE', (0, 4.1, .4))]
    for x in (-2.6, -1.3, 1.3, 2.6):
        out += [cyl(.24, 3.0, '#F1EAD6', (x, .6, .7), top=.2, sides=14), box(.6, .14, .6, '#E5DCC4', (x, 3.5, .7))]
    return out + [box(1.5, 2.4, .1, '#6B4226', (0, .6, -.12)), box(.06, 2.4, .12, INK, (0, .6, -.1)), *[ball(.06, GOLD, (s * .16, 1.7, 0)) for s in (-1, 1)], *[box(.7, 1.3, .1, '#FFE28A', (x, 1.6, -.12), glow=True) for x in (-1.95, 1.95)]]


def lamp_post():
    return [cyl(.14, .2, INK, sides=8), rod((0, .1, 0), (0, 3.0, 0), .05, INK), ball(.2, '#FFE9A8', (0, 3.15, 0), sides=12, glow=True), cyl(.24, .08, INK, (0, 3.32, 0), sides=10)]


def star_field(seed, x0, x1, y0, y1, z, n=26):
    r = np.random.RandomState(seed)
    return [box(s, s, .02, '#FFF6C9', (r.uniform(x0, x1), r.uniform(y0, y1), z), glow=True) for s in r.uniform(.03, .09, n)]


def room(wall, floor, w=9, h=5, d=6):
    return [box(w, .2, d, floor, (0, -.2, 0)), box(w, h, .2, wall, (0, 0, -d / 2)), box(w, .35, .1, INK, (0, 0, -d / 2 + .12)), box(.2, h, d, wall, (-w / 2, 0, 0))]


def ease(t):
    t = min(max(t, 0), 1)
    return 1 - (1 - t) ** 3


def mix(a, b, t):
    return tuple(p + (q - p) * t for p, q in zip(a, b))


# --- panels: (size, frames, setup). setup(stage) returns what to do at t = 0 to 1 -----------

FPS = 12


def p1():
    """Midnight, a quiet job."""
    st = Stage(NIGHT, .9, 1.6)
    st.add([box(40, .2, 12, ROAD, (0, -.2, 3)), box(40, .24, 2.2, '#8088A0', (0, -.2, 1.2)), *[box(1.2, .02, .16, '#F2D16B', (x, .0, 5.6)) for x in range(-12, 13, 3)]], outline=0)
    st.add(bank_front(), (1.2, 0, -1.4))
    st.add([box(w, h, 1, c, (x, 0, -3.5)) for x, w, h, c in ((-6.2, 3.4, 4.6, '#3E4C8C'), (-9.6, 3, 6.2, '#34417E'), (7.8, 3.4, 5.4, '#3E4C8C'), (11, 3, 4, '#34417E'))])
    st.add([box(.5, .6, .06, '#FFE28A', (x, y, -2.97), glow=True) for x in (-7, -5.6, 7.2, 8.4) for y in (1.4, 2.8)], outline=0)
    st.add([ball(.7, '#FFF3C4', (-3.7, 5.5, -5), glow=True)], outline=0)
    st.add(star_field(2, -14, 14, 4.2, 9, -6, 40), outline=0)
    st.add(lamp_post(), (5.4, 0, 1.6))
    st.lamp((5.4, 2.8, 2.2), '#FFD98A', 260)
    a = st.actor(THIEF, 'Walking (1)', speed=.85, ry=90)
    b = st.actor(FINGERS, 'Walking (1)', start=12, speed=.85, ry=90)

    def frame(t):
        x = -2.4 + 2.5 * t
        a.place((x, .02, 2.9), 80)
        b.place((x - 1.35, .02, 2.5), 80)
        x = -2.7 + 1.5 * ease(t)
        return dict(eye=(x, 1.3, 7.6 - .6 * ease(t)), target=(x + .2, 1.7, 0), fov=54)
    return st, frame


def p2():
    """Click, click."""
    st = Stage('#3B3F78', .8, 2.2)
    st.add(room('#5C4C9C', '#3E3570'), outline=0)
    st.add(safe_body(), (.5, 0, -1.6))
    st.add(safe_door(), (1.3, .08, -1.1))
    wheel = st.add(safe_wheel(), (.45, 1.05, -.8))
    a = st.actor(THIEF, 'Pushing (1)', start=20, speed=.35, ry=200)
    b = st.actor(FINGERS, 'Standing W_Briefcase Idle', start=60, speed=1.2, ry=40)
    st.lamp((-1.5, 3, 2.5), '#FFE0A0', 160)

    def frame(t):
        a.place((.62, 0, -.02), 180)
        b.place((-1.0, 0, -.9), 28 + 22 * math.sin(t * 6))
        turn = 160 * (t - .25 * math.sin(t * 4 * math.pi) / math.pi)
        st.move(wheel, (.45, 1.05, -.8), 0, roll=turn)
        eye = mix((-2.4, 1.7, 2.8), (-1.9, 1.6, 2.2), ease(t))
        return dict(eye=eye, target=(-.05, 1.15, -1.0), fov=40)
    return st, frame


def p3():
    """Clunk."""
    st = Stage('#3B3F78', .6, 1.6)
    st.add(room('#5C4C9C', '#3E3570'), outline=0)
    st.add(safe_body(), (0, 0, -1.4))
    door = st.add(safe_door() + [p.move(-.85, .97, .3) for p in safe_wheel()], (.8, .08, -.9))
    for x, y, z in ((-.35, .13, -1.3), (.35, .13, -1.35), (0, .46, -1.35), (-.3, 1.06, -1.3), (.32, 1.06, -1.3)):
        st.add(props.gold_stack(), (x, y, z))
    st.add(props.money_bag(), (.5, .13, -1.1))
    st.add(props.PROPS['diamond'](), (0, 1.06, -1.05))
    glow = st.lamp((0, 1.1, -.5), '#FFE3A0', 0, .3)

    def frame(t):
        k = ease((t - .12) / .7) + .05 * math.sin(max(0, t - .8) * 30) * (1 - t)
        st.move(door, (.8, .08, -.9), -122 * k)
        glow.energy = 130 * k
        eye = mix((-.9, 1.3, 4.4), (-.5, 1.2, 3.5), ease(t))
        return dict(eye=eye, target=(.12, 1.0, -1.2), fov=34)
    return st, frame


def p4():
    """We are rich."""
    st = Stage('#F2A93B', 1.0, 2.6)
    st.add([box(14, .2, 8, '#C46A2B', (0, -.2, 0)), box(14, 7, .2, '#F7B733', (0, 0, -3))], outline=0)
    a = st.actor(THIEF, 'Cheering', start=70, speed=1.3, ry=12)
    b = st.actor(FINGERS, 'Cheering', start=88, speed=1.4, ry=-14)
    for i, (x, z) in enumerate(((-2.5, .4), (-1.9, .9), (2.5, .5), (1.9, 1.0), (0, .5), (-.3, .9), (.35, .9))):
        st.add(props.gold_stack(), (x, 0, z), 17 * i)
    st.add(props.money_bag(), (-2.7, 0, 1.1), 20)
    st.add(props.money_bag(), (2.8, 0, 1.2), -20)
    r = np.random.RandomState(5)
    notes = [(st.add([box(.34, .015, .17, '#58C76B'), box(.12, .02, .09, '#BDF0C4', (0, 0, 0))], outline=.008), r.uniform(-3.4, 3.4), r.uniform(1.2, 5), r.uniform(-1.6, 1.4), r.uniform(0, 360)) for _ in range(26)]

    def frame(t):
        a.place((-.95, 0, 0), 10)
        b.place((.95, 0, 0), -10)
        for e, x, y, z, q in notes:
            st.move(e, (x + .2 * math.sin(q + t * 5), y - 1.5 * t, z), q + 160 * t, tilt=40 * math.sin(q + t * 7), roll=50 * math.cos(q + t * 6))
        return dict(eye=mix((0, .8, 5.0), (0, .85, 4.2), ease(t)), target=(0, 1.35, 0), fov=52)
    return st, frame


def p5():
    """Wee-oo wee-oo."""
    st = Stage('#3A1F5C', .8, 1.6)
    st.add([box(60, .2, 16, ROAD, (0, -.2, 0)), *[box(1.6, .02, .2, '#F2D16B', (x, .0, 1.9)) for x in range(-14, 15, 3)]], outline=0)
    st.add([box(w, h, 1, c, (x, 0, -6)) for x, w, h, c in ((-9, 4, 5, '#4A2C73'), (-4.6, 4, 7, '#54337F'), (0, 4, 4.6, '#4A2C73'), (4.6, 4, 6.4, '#54337F'), (9, 4, 5, '#4A2C73'))], outline=.03)
    car = st.add(police_car() + siren('#FF3340', -.27) + siren('#3D8BFF', .27))
    red, blue = st.lamp((0, 2.4, 0), '#FF3340', 0, .3), st.lamp((0, 2.4, 0), '#3D8BFF', 0, .3)
    lamps = [o for o in st.bpy.data.objects if o.name.startswith('lamp')]

    def frame(t):
        k = ease(t)
        x = 7.5 - 7.6 * k
        st.move(car, (x, .06 * abs(math.sin(t * 20)) * (1 - t), 0), -90 + 48 * k, roll=0)
        for o in lamps:
            o.location = (-x, -.2, 2.3)
        on = int(t * 7) % 2
        red.energy, blue.energy = (900, 60) if on else (60, 900)
        return dict(eye=(-.4, 1.0, 6.4), target=(.2, 1.15, 0), fov=52, roll=-5)
    return st, frame


def p6():
    """Swearing in symbols."""
    st = Stage('#C9303B', .9, 2.4)
    st.add([box(14, .2, 8, '#7D1C2C', (0, -.2, 0)), box(14, 7, .2, '#E0424B', (0, 0, -3))], outline=0)
    a = st.actor(COP, 'Jogging With Box', speed=1.0, ry=0)
    b = st.actor(COP, 'Cheering', start=70, speed=1.5, ry=0)

    def frame(t):
        k = ease(t)
        a.place((-.62, 0, -1.4 + 1.9 * k), 12)
        b.place((.75, 0, -1.9 + 1.7 * k), -14)
        return dict(eye=(.0, .8, 3.7), target=(0, 1.3, 0), fov=44, roll=4)
    return st, frame


def p7():
    """My sandwich."""
    st = Stage('#3B3F78', .7, 1.5)
    st.add(room('#5C4C9C', '#3E3570'), outline=0)
    st.add(safe_body(), (2.0, 0, -2.0))
    st.add(safe_door(), (2.8, .08, -1.5), -125)
    b = st.actor(FINGERS, 'Carrying', start=1, speed=.35, ry=0)
    b.hold(sandwich(), 'RightHand', 'LeftHand', offset=(0, .02, .08))
    lamp = st.lamp((0, 3.2, 1.6), '#FFF6D8', 0, .2)
    c = st.actor(COP, 'Pushing (1)', start=30, speed=.6, ry=60)
    d = st.actor(COP, 'Pushing (1)', start=44, speed=.6, ry=-60)

    def frame(t):
        b.place((0, 0, 0), 4 * math.sin(t * 20) * (t > .45))
        k = ease((t - .35) / .5)
        c.place((-3.6 + 2.3 * k, 0, -.35), 78)
        d.place((3.6 - 2.3 * k, 0, -.35), -78)
        lamp.energy = 420 * k
        return dict(eye=mix((0, 1.45, 4.3), (0, 1.35, 3.7), ease(t)), target=(0, 1.15, 0), fov=44)
    return st, frame


def p8():
    """Vroom."""
    st = Stage('#1F6E8C', 1.0, 2.6)
    st.add([box(60, .2, 16, '#4A5168', (0, -.2, 0)), *[box(1.6, .02, .2, '#F2D16B', (x, .0, 2.6)) for x in range(-14, 15, 3)]], outline=0)
    st.add([box(w, h, 1, c, (x, 0, -6)) for x, w, h, c in ((-9, 4, 5, '#2F8FA8'), (-4.6, 4, 7, '#2A839C'), (0, 4, 4.6, '#2F8FA8'), (4.6, 4, 6.4, '#2A839C'), (9, 4, 5, '#2F8FA8'))], outline=.03)
    car = van(st)
    puffs = [st.add([ball(r, '#F4F6FA', (0, 0, 0), sides=12)], outline=.02) for r in (.55, .45, .38, .3, .5)]
    r = np.random.RandomState(8)
    notes = [(st.add([box(.34, .015, .17, '#58C76B')], outline=.008), r.uniform(.4, 4.2), r.uniform(.6, 2.4), r.uniform(-.8, .8), r.uniform(0, 360)) for _ in range(14)]

    def frame(t):
        x = 5.6 - 6.4 * ease(t * .9)
        st.move(car, (x, .07 * abs(math.sin(t * 24)), 0), -90, tilt=0, roll=0)
        for i, p in enumerate(puffs):
            st.move(p, (x + 2.7 + i * .75, .35 + .16 * (i % 3) + .3 * t, .3 * (-1) ** i), scale=.5 + .7 * t)
        for e, dx, y, z, q in notes:
            st.move(e, (x + 1.9 + dx * (.5 + t), y + .2 * math.sin(t * 8 + q), z), q + 200 * t, tilt=50 * math.sin(q), roll=40)
        return dict(eye=(0, 1.3, 7.6), target=(.2, 1.35, 0), fov=50, roll=3)
    return st, frame


def p9():
    """Worth it."""
    st = Stage('#2B3350', .8, 2.0)
    st.add([box(9, .2, 6, '#59616E', (0, -.2, 0)), box(9, 6, .2, '#7F93AC', (0, 0, -2)), *[box(1.4, .02, .22, '#6A7D96', (x + (.9 if j % 2 else 0), .3 + j * .62, -1.89)) for j in range(8) for x in range(-4, 5, 2)]], outline=0)
    st.add(props.bunk(), (-1.5, 0, -1.0), 90)
    b = st.actor(CONVICT, 'Carrying', start=30, speed=.3, ry=0)
    b.hold(sandwich(), 'RightHand', 'LeftHand', offset=(0, .02, .08))
    bars = st.add([rod((x, -.2, 1.0), (x, 3.6, 1.0), .055, '#AEB9C5') for x in np.arange(-2.25, 2.3, .5)] + [box(4.6, .1, .12, '#8D99A8', (0, y, 1.0)) for y in (.25, 2.55)])
    st.lamp((0, 3.4, 2.4), '#FFF1C9', 200)

    def frame(t):
        b.place((0, 0, 0), 6 * math.sin(t * 5))
        drop = (1 - ease(t / .3)) * 4
        st.move(bars, (0, drop + (.06 * math.sin(t * 60) if .25 < t < .4 else 0), 0))
        return dict(eye=mix((.4, 1.4, 4.6), (0, 1.4, 3.9), ease(t)), target=(0, 1.25, 0), fov=40)
    return st, frame


PANELS = dict(p1=((760, 400), 20, p1), p2=((400, 520), 18, p2), p3=((400, 520), 16, p3), p4=((760, 460), 18, p4), p5=((760, 420), 14, p5),
              p6=((440, 560), 14, p6), p7=((440, 560), 18, p7), p8=((760, 480), 14, p8), p9=((560, 700), 18, p9))


def shots(names, every=1):
    for name in names or PANELS:
        size, count, setup = PANELS[name]
        os.makedirs(os.path.join(FRAMES, name), exist_ok=True)
        st, frame = setup()
        for i in range(0, count, every):
            t = i / (count - 1)
            view = frame(t)
            for a in st.actors:
                a.play(i / FPS)
            for a in st.actors:
                a.follow()
            st.shoot(os.path.join(FRAMES, name, '%02d.png' % i), size, **view)


# --- words --------------------------------------------------------------------------------

FONT = os.path.join(kit.ROOT, 'Assets', 'Fonts', 'Summer_Blaster.otf')
COMIC_RED, YELLOW = '#E8262F', '#FFD93B'

# name: (kind, text, letter size). The page puts them on the panels.
WORDS = dict(
    midnight=('caption', 'Midnight.\nA very quiet job.', 25), tiptoe=('sound', 'tip toe tip toe', 26, '#FFFFFF'),
    code=('left', 'Psst! Did you try\n1-2-3-4?', 23), click=('sound', 'CLICK CLICK', 30, YELLOW),
    clunk=('sound', 'CLUNK!', 58, YELLOW),
    rich=('left', "WE'RE RICH!", 32), boat=('right', "I'm buying\na boat!", 23),
    siren=('sound', 'WEE-OO WEE-OO!', 44, COMIC_RED),
    swear=('burst', '\u00d7@\u00a3&#!!', 44),
    run=('burst', 'FINGERS! RUN!', 27), sandwich=('left', 'One second.\nMy sandwich!', 22),
    vroom=('sound', 'VROOOOM!', 56, YELLOW), drive=('caption', 'Somebody had to drive.', 23),
    years=('caption', 'Fingers got five years.', 27), worth=('left', 'Worth it.', 34),
    out=('caption', "Time to get him out.\nAnd get Grandma's painting back!", 25))


def word(kind, text, size, color=None):
    """Draws one bubble at three times its size on the page."""
    k = 3
    font = ImageFont.truetype(FONT, size * k)
    probe = ImageDraw.Draw(Image.new('L', (8, 8)))
    x0, y0, x1, y1 = probe.multiline_textbbox((0, 0), text, font=font, align='center', spacing=6 * k)
    w, h, line = int(x1 - x0), int(y1 - y0), 4 * k
    if kind == 'sound':
        edge = max(3, size // 9) * k
        im = Image.new('RGBA', (w + 4 * edge, h + 4 * edge))
        d = ImageDraw.Draw(im)
        at = (2 * edge - x0, 2 * edge - y0)
        d.text((at[0] + edge * .6, at[1] + edge * .7), text, font=font, fill=INK, stroke_width=edge, stroke_fill=INK)
        d.text(at, text, font=font, fill=color, stroke_width=edge, stroke_fill=INK)
        d.text(at, text, font=font, fill=color)
        return im
    px, py = (16 * k, 12 * k) if kind == 'caption' else (24 * k, 17 * k)
    if kind == 'burst':
        px, py = int(w * .22) + 22 * k, int(h * .5) + 20 * k
    W, H = w + 2 * px, h + 2 * py
    tail = 26 * k if kind in ('left', 'right') else 0
    im = Image.new('RGBA', (W + 2 * k, H + tail + 2 * k))
    d = ImageDraw.Draw(im)
    if kind == 'caption':
        d.rectangle((0, 0, W, H), fill=YELLOW, outline=INK, width=line)
    elif kind == 'burst':
        n = 16
        for grow, c in ((1, INK), (.93, YELLOW), (.82, '#FFFFFF')):
            d.polygon([(W / 2 + math.cos(math.pi * i / n) * grow * (1 if i % 2 == 0 else .76) * W / 2, H / 2 + math.sin(math.pi * i / n) * grow * (1 if i % 2 == 0 else .74) * H / 2) for i in range(2 * n)], fill=c)
    else:
        a = W * (.3 if kind == 'left' else .7)
        s = -1 if kind == 'left' else 1
        tip = (a + s * 20 * k, H + tail - k)
        d.polygon([(a - 13 * k, H - 14 * k), (a + 13 * k, H - 14 * k), tip], fill=INK)
        d.rounded_rectangle((0, 0, W, H), min(W, H) * .42, fill='#FFFFFF', outline=INK, width=line)
        d.polygon([(a - 13 * k + 1.6 * line, H - 2 * line), (a + 13 * k - 1.6 * line, H - 2 * line), (tip[0] - s * 5 * k, tip[1] - 10 * k)], fill='#FFFFFF')
    d.multiline_text((px - x0, py - y0), text, font=font, fill=COMIC_RED if kind == 'burst' else INK, align='center', spacing=6 * k)
    return im


# --- files for the page -------------------------------------------------------------------

def comic_ink(im):
    """Printed look: dots in the dark parts."""
    a = np.asarray(im.convert('RGB')).copy()
    light = np.asarray(im.convert('L')).astype(np.int16)
    y, x = np.mgrid[:a.shape[0], :a.shape[1]]
    step = 6
    u, v = (x + y) % step, (x - y) % step
    dot = (u - step // 2) ** 2 + (v - step // 2) ** 2
    dark = (light < 92) & (dot <= np.clip((92 - light) // 16, 0, 5))
    a[dark] = (a[dark] * .72).astype(np.uint8)
    return Image.fromarray(a)


def loading_art():
    """The thief and the safe of the game's logo, cut out of their purple card."""
    from scipy import ndimage
    im = Image.open(os.path.join(kit.ROOT, 'Assets', 'Textures', 'StartupScreen', 'EpicHeistLogo.png')).convert('RGBA').crop((40, 30, 740, 1080))
    a = np.asarray(im).copy()
    r, g, b = [a[..., i].astype(int) for i in range(3)]
    card = (a[..., 3] > 200) & (r < 95) & (g < 32) & (b < 110) & (r > g + 14) & (b > g + 14) & (abs(b - r) < 42)
    spots, _ = ndimage.label(card)
    sizes = np.bincount(spots.ravel())
    sizes[0] = 0
    gone = (sizes > 900)[spots] | (a[..., 3] < 90)
    gone = ndimage.binary_dilation(gone, iterations=1)
    keep = ndimage.gaussian_filter((~gone).astype(float), .8)
    a[..., 3] = np.minimum(a[..., 3], (np.clip(keep * 1.6 - .5, 0, 1) * 255).astype(np.uint8))
    spots, _ = ndimage.label(a[..., 3] > 0)
    sizes = np.bincount(spots.ravel())
    a[..., 3][(sizes < 6000)[spots]] = 0
    out = Image.fromarray(a)
    return out.crop(out.getchannel('A').point(lambda v: 255 * (v > 60)).getbbox())


def pack(names):
    os.makedirs(OUT, exist_ok=True)
    for name in names or PANELS:
        size, count, _ = PANELS[name]
        across = 4
        strip = Image.new('RGB', (size[0] * across, size[1] * math.ceil(count / across)))
        for i in range(count):
            strip.paste(comic_ink(Image.open(os.path.join(FRAMES, name, '%02d.png' % i))), (i % across * size[0], i // across * size[1]))
        strip.save(os.path.join(OUT, name + '.webp'), quality=72, method=5)
    words()


def words():
    os.makedirs(OUT, exist_ok=True)
    for name, spec in WORDS.items():
        im = word(*spec)
        im.resize((im.width * 2 // 3, im.height * 2 // 3), Image.LANCZOS).save(os.path.join(OUT, name + '.webp'), quality=88)
    loading_art().save(os.path.join(OUT, 'loading.webp'), quality=86)


if __name__ == '__main__':
    import story_panels
    PANELS.update(story_panels.PANELS)
    WORDS.update(story_panels.WORDS)
    args = sys.argv[2:]
    every = 1
    if '--draft' in args:
        args.remove('--draft')
        for name, (size, count, setup) in PANELS.items():
            PANELS[name] = ((size[0] // 2, size[1] // 2), count, setup)
    if '--every' in args:
        every = int(args[args.index('--every') + 1])
        del args[args.index('--every'):args.index('--every') + 2]
    if sys.argv[1] == 'shots':
        shots(args, every)
    elif sys.argv[1] == 'words':
        words()
    elif sys.argv[1] == 'pack':
        pack(args)
    elif sys.argv[1] == 'faces':
        folder = os.path.join(kit.ROOT, 'Assets', 'Resources', 'Faces')
        os.makedirs(folder, exist_ok=True)
        story_panels.faces(folder)
