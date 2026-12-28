"""Blender background conversion of two Poly Haven HDR panoramas for Android."""
from pathlib import Path
import bpy
scene=bpy.context.scene
scene.render.image_settings.file_format='JPEG'
scene.render.image_settings.quality=92
scene.view_settings.view_transform='AgX'
dest=Path(__file__).resolve().parents[1]/'Assets/_OceanRush/Runtime/Resources'
for src,label in [('salt_rock_beach_cloudy','CloudBay'),('the_sky_is_on_fire','AmberBay')]:
    image=bpy.data.images.load(str(Path.home()/'Downloads'/(src+'_2k.hdr')))
    image.scale(1024,512)
    image.save_render(str(dest/(label+'.jpg')),scene=scene)
