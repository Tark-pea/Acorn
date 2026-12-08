MEDIEVAL VILLAGE 2.5D - FREE STARTER - UNITY - v1.3.0
Sidiq Pratomo / RetroForge

A top-down 3/4 medieval village and small farm sprite kit, ready to use in Unity:
60 sprite families in four facings, five villagers and seven animals,
crops in four growth stages, farm actions with effects, chimney smoke, item icons,
terrain tiles (including tilled soil), ground decals and nine demo scenes.

QUICK START
This README is the documentation for the pack.
1. Open Scenes/Demo_07_SmallFarm (or any demo scene) and press Play.
2. Drag a prefab from Prefabs/ into your scene. Its position is its ground
   point; choose the facing on its VillageFacing component.
3. Paint the Tiles/ assets on a Tilemap whose Grid has Cell Size (2, 2, 0),
   as in Demo_TilemapVillage.

CONTENTS (Assets/MedievalVillage25D_Starter)
Prefabs/      One prefab per sprite family: cottages, barn, chicken coop,
              well, market stall, fences, carts, farm props, trees, bushes,
              flowers, crops (Crops/), 5 villagers and 7 animals.
              Prefabs/Effects/: 7 effect prefabs (5 one-shot, 2 looping).
Sprites/      The PNG art, already imported with its ground pivot.
Animations/   Clips and Animator Controllers for every villager and animal.
              States are named motion_facing, e.g. walk_left or hoe_right.
              Animations/Effects/: effect clips.
Tiles/        76 Tile assets: grass, dirt and cobble bases, every dirt and
              cobble road connection, and tilled soil (dry and watered) with
              every field connection.
Decals/       Tuft, clover, tiny flowers, bare ground, tall grass patch,
              a soft green tone patch and "seeded" (a freshly sown square).
Icons/        12 item icons: seeds, wheat, carrot, strawberry, apple, egg,
              milk, wool, coin, hoe, watering can, sickle.
Scenes/       Demo_01 to Demo_06: six finished village scenes.
              Demo_07_SmallFarm: the farm with crops in every stage.
              Demo_TilemapVillage: a Tilemap village with Y-sorted prefabs.
              Demo_Gallery: every sprite family in its four facings.
Scripts/      VillageFacing.cs, the only script (runtime, no dependencies).

SCALE AND IMPORT
64 pixels = 1 Unity unit = 1 metre. Terrain tiles are 2 x 2 units: use a
Grid with Cell Size (2, 2, 0). Sprites use Point filtering, no compression
and no mipmaps, so the art stays sharp at native size. Keep these settings
when you move files. Use an orthographic camera; at 1080 px height an
orthographic size of 8.4375 shows the art pixel for pixel.

PLACING SPRITES
Each prefab's position is its ground point (the feet of a character, the
base of a building, the first post of a fence). The child "Contact" is a
soft shadow drawn under the sprite.

VillageFacing (on every prefab)
- facing: Down, Right, Up or Left (screen directions).
- motion: idle or walk; the animals also have eat.
- sortByGroundY: on by default. Lower on screen draws in front. Ground
  and tilemaps belong at sorting order -32768, contacts use -32000.
  Turn it off to set sorting orders yourself (the six layout demos do).
- From code: SetFacing(Facing.Left), SetMotion("walk"), and
  VillageFacing.FacingFor(moveDirection) to pick a facing from movement.
  Turning keeps the step of a walk cycle.

ANIMATION
Farmer: idle 8/4 fps, walk 12/15, hoe, chop, sickle and sow 8/8, water and
harvest 8/6. Woman, merchant, child, elder: idle 8/4, walk 12/15.
Sheep: idle 12/5, walk 12/15, eat 14/5. Hen: idle 15/3.75, walk 7/10,
eat 12/5. Woolly sheep and brown cow: idle 15/3, walk 11/10, eat 16/4.
Cow, dog and cat: idle, walk and eat.
Villager and animal clips loop. Move the GameObject yourself; walk clips
walk in place. Call SetMotion("hoe") etc. for the farmer's actions.

FARM ACTIONS AND EFFECTS
Hoe, chop and sickle hit on frame 3 (of 0-7); sow releases on frame 5.
Spawn the matching effect prefab at the impact point on that frame:
FX_Soil_Burst (hoe), FX_Wood_Chips (chop, at SM_Tree_Stump_Chop),
FX_Grass_Cut (sickle), FX_Seed_Scatter (sow). These effects play once.
Harvest is empty-handed: remove the ripe crop on frame 3 and show the
matching icon; spawn FX_Harvest_Pop (one-shot) at the plant's ground point.
Crops are one prefab per 1 m square, four per tilled tile.
FX_Water_Splash loops: show it at the end of the water stream while the
farmer's water clip pours (frames 2-6 of 0-7) and remove it afterwards.

CHIMNEY SMOKE
FX_Chimney_Smoke loops. Add it as a child of a cottage at the chimney top,
offset (x, y) in units from the cottage's ground point, per facing:
  SM_Cottage_FrontGable_Clay and _Slate: down (1.50, 5.20), right (-0.56,
  6.14), up (-1.52, 4.08), left (0.55, 3.12).
  SM_Cottage_Thatch_Stylized: down (-3.25, 5.42), right (-0.47, 1.72),
  up (3.23, 4.52), left (0.45, 8.22).
Give it a higher sorting order than the cottage so it draws over the roof.

TERRAIN
Road and field tile names end in a hexadecimal NESW mask: north 1, east 2, south 4,
west 8. Add the bits of the neighbouring road cells, e.g. a north-south
road is 5 (path_05) and a crossing is 15 (path_0f). Mask 0 is an isolated
patch. Base tiles have no mask. Dirt and cobble roads can meet each other.
The six layout demos use a ready-made ground image (Scenes/Ground) with
terrain, decals and canopy shade already painted in.

RENDER PIPELINES
Tested in Unity 6000.6.5f1 with the Built-in Render Pipeline and URP (2D
renderer). Sprites use Unity's default sprite material, so they are unlit
in every pipeline. To light them in URP 2D, switch the renderers to
Sprite-Lit-Default.

TROUBLESHOOTING
- Sprites look blurry: keep Point filtering, no compression and no mipmaps
  on the PNGs, and use an orthographic camera (size 8.4375 at 1080 px
  shows the art pixel for pixel).
- A character draws behind a building it stands in front of: leave
  sortByGroundY on and keep ground and tilemaps at sorting order -32768.
- Tiles leave gaps or overlap: set the Grid Cell Size to (2, 2, 0).
- A villager walks on the spot: walk clips walk in place; move the
  GameObject from your own script while its motion is "walk".
- Chimney smoke is hidden by the roof: give FX_Chimney_Smoke a higher
  sorting order than the cottage.

LICENSE
Licensed under the Unity Asset Store End User License Agreement (EULA)
for this product. Credit is optional and appreciated:
"Medieval Village 2.5D by Sidiq Pratomo / RetroForge".
Original art by Sidiq Pratomo / RetroForge.
AI-generated content: the hen, the woolly sheep and the brown cow are
rendered from 3D animals that started from AI-generated reference images
and AI image-to-3D base meshes (Microsoft TRELLIS, MIT License, see Third-Party Notices.txt); the author
rebuilt them as game meshes, then textured, rigged, animated and rendered
them in this pack's style. No generative image or 3D model was used for the
other sprites. No third-party model packs, photos, scans, stock images,
fonts or audio are included.
