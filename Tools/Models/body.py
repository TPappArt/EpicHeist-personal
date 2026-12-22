"""Reads the game character out of its FBX, in the pose the prefab uses, into body.pkl."""
import os, sys; sys.path.insert(0, os.environ.get('BPY_PATH', '/tmp/tools/bpy'))
import bpy, numpy as np, pickle
HERE = os.path.dirname(os.path.abspath(__file__))
bpy.ops.wm.read_factory_settings(use_empty=True)
bpy.ops.import_scene.fbx(filepath=os.path.join(HERE, '..', '..', 'Assets', 'Models', 'Burglar', 'Standing W_Briefcase Idle.fbx'))
dg=bpy.context.evaluated_depsgraph_get(); out={}
for o in bpy.data.objects:
    if o.type!='MESH': continue
    me=o.evaluated_get(dg).to_mesh(); M=np.array(o.matrix_world)
    v=np.array([x.co for x in me.vertices]); v=v@M[:3,:3].T+M[:3,3]; u=np.stack([-v[:,0]*4,v[:,2]*4,-v[:,1]*4],1)
    gn={g.index:g.name for g in o.vertex_groups}
    w=[{gn[g.group]:g.weight for g in x.groups if g.weight>.01} for x in o.data.vertices]
    out[o.name]=dict(v=u,f=[tuple(reversed(p.vertices)) for p in me.polygons],w=w,m=[p.material_index for p in me.polygons])
b=bpy.data.objects['Armature'].pose.bones; A=np.array(bpy.data.objects['Armature'].matrix_world)
bones={x.name:(lambda p:(-p[0]*4,p[2]*4,-p[1]*4))((A@np.array([*x.head,1]))[:3]) for x in b}
pickle.dump((out,bones),open(os.path.join(HERE, 'body.pkl'),'wb'))
