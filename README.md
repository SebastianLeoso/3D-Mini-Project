# Pi3D DOOM But Worse Mini-project

## Overview of the Game
The goal of this project was to create a First Person Shooter that looks and plays like the original DOOM games. The player is spawned in a sci-fi location with small corridors leading to huge rooms filled with enemies and doors that need unlocking. You complete the level by finding the required key and escaping alive.

The main parts of the game are:
-	Player – moved with WASD
-	Camera – A first person perspective with simple UI elements.
-	Interactables – Throughout the level are different interactables such as healing kits and keys that can be picked up and used by the player.
-	Enemies – Demons that fire at the player and move unpredictably around.
-	Map – Varying rooms with different goals and ideas behind the intended play method.
-	Win/Lose – You either complete the puzzle and the level alive or die and have to start over from the beginning.

## Running It
1. Made in Unity's 6.3 LTS version.
2. Download the build folder or open the project in your own Unity editor.
3. The game requires a computer with a mouse and keyboard.

## Project Parts

### Scripts
- CameraControllerFPS – Creates the first person perspective.
- EnemyBehavior – Controls how the enemies move and attack.
- GunAnimationController – Used to determine when the aninmations for the gun needs to be played.
- PlayerMovement – Used to control the player movement and the variables that come with it.
- PlayerStats – Keeps track of player variables that can be changed such as health. 
- Shooting – Uses raycasts for shooting.

### Models & Prefabs
I used Unity's Asset Store for the models. These include:
- The sci-fi gun model: https://assetstore.unity.com/packages/3d/props/guns/50-low-poly-sci-fi-rifles-pack-328641
- The sci-fi doors: https://assetstore.unity.com/packages/3d/environments/sci-fi/sci-fi-doors-162876
- The textures for the walls, floors and roofs: https://assetstore.unity.com/packages/2d/textures-materials/sci-fi-texture-pack-1-23301
- The demon enemies: https://assetstore.unity.com/packages/3d/characters/demon-girl-107207
- The health kits: https://assetstore.unity.com/packages/3d/props/first-aid-set-160073
- And the key-card for the puzzle: https://assetstore.unity.com/packages/3d/props/retro-psx-horror-puzzle-item-pack-icon-lowpoly-250188
