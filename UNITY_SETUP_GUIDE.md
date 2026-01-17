# ShootAndLoot - Unity Setup Guide

This guide will help you set up the ShootAndLoot project in Unity.

## Prerequisites

1. **Download Unity Hub** from https://unity.com/download
2. **Install Unity Editor** (recommended: Unity 2022.3 LTS or newer)
   - In Unity Hub, go to "Installs" > "Install Editor"
   - Make sure to include these modules:
     - Windows Build Support
     - TextMeshPro (usually included by default)

## Step 1: Create New Unity Project

1. Open Unity Hub
2. Click "New Project"
3. Select "3D (Built-in Render Pipeline)" template
4. Set the project location to: `C:\repos\ShootAndLoot`
5. Click "Create project"

**Important:** Unity will add its own files to this folder. The Assets folder already contains your scripts.

## Step 2: Import TextMeshPro

When you first open the project, Unity may prompt you to import TextMeshPro essentials:
1. Click "Import TMP Essentials"
2. Wait for the import to complete

If not prompted, go to: Window > TextMeshPro > Import TMP Essential Resources

## Step 3: Create Your First Scene

### 3.1 Create the Player

1. In the Hierarchy, right-click > Create Empty, name it "Player"
2. Add Component: CharacterController
3. Add Component: PlayerController (from Scripts/Player)
4. Add Component: PlayerHealth (from Scripts/Player)
5. Add Component: WeaponManager (from Scripts/Weapons)
6. Add Component: ItemManager (from Scripts/Items)
7. Set the Player's tag to "Player" (top of Inspector)

### 3.2 Set Up the Camera

1. Create a child empty object under Player, name it "CameraHolder"
2. Position it at (0, 1.6, 0) - eye height
3. Move the Main Camera to be a child of CameraHolder
4. Position the camera at (0, 0, 0) relative to CameraHolder
5. In PlayerController, drag CameraHolder to the "Camera Holder" field

### 3.3 Create Ground Check

1. Create an empty child under Player, name it "GroundCheck"
2. Position it at (0, -1, 0) - at player's feet
3. In PlayerController, drag GroundCheck to the "Ground Check" field
4. Create a new Layer called "Ground" and set Ground Mask to that layer

### 3.4 Create the Ground

1. Right-click in Hierarchy > 3D Object > Plane
2. Scale it to (10, 1, 10) for a large arena
3. Set its layer to "Ground"
4. Add a Material with a distinct color (optional)

### 3.5 Create the Game Systems

1. Create an empty GameObject called "GameManager"
2. Add Component: GameManager (from Scripts/Systems)
3. Add Component: XPSystem (from Scripts/Systems)
4. Add Component: UpgradeManager (from Scripts/Systems)

### 3.6 Create Enemy Spawner

1. Create an empty GameObject called "EnemySpawner"
2. Add Component: EnemySpawner (from Scripts/Enemies)

## Step 4: Create Basic Prefabs

### 4.1 Basic Enemy Prefab

1. Right-click in Hierarchy > 3D Object > Capsule
2. Name it "BasicEnemy"
3. Add Component: NavMeshAgent
4. Add Component: Enemy (from Scripts/Enemies)
5. Create an EnemyData asset:
   - Right-click in Assets/ScriptableObjects/Enemies
   - Create > ShootAndLoot > Enemy Data
   - Configure stats (health, speed, damage, XP value)
6. Assign the EnemyData to the Enemy component
7. Drag the enemy to Assets/Prefabs/Enemies to create a prefab
8. Delete the enemy from the scene

### 4.2 XP Pickup Prefab

1. Right-click > 3D Object > Sphere
2. Scale to (0.3, 0.3, 0.3)
3. Add Component: XPPickup (from Scripts/Items)
4. Add a green Material
5. Remove the Collider, add a SphereCollider with "Is Trigger" checked
6. Drag to Assets/Prefabs/Items
7. Assign this prefab to your EnemyData's xpPrefab field

### 4.3 Basic Weapon Prefab

1. Create an empty GameObject with your weapon model (or a cube placeholder)
2. Add Component: Weapon (from Scripts/Weapons)
3. Create a child empty called "FirePoint" positioned at the barrel
4. Create a WeaponData asset:
   - Right-click in Assets/ScriptableObjects/Weapons
   - Create > ShootAndLoot > Weapon Data
   - Configure stats (damage, fire rate, magazine size, etc.)
5. Assign WeaponData to the Weapon component
6. Add weapon as child of Player, under CameraHolder
7. Position it to look like FPS weapon view

## Step 5: Bake NavMesh

For enemies to navigate:
1. Select your ground plane
2. In Inspector, make it "Navigation Static" (if using older Unity) or:
3. Window > AI > Navigation
4. Bake the NavMesh

## Step 6: Set Up UI

### Create the Canvas

1. Right-click in Hierarchy > UI > Canvas
2. Set Canvas Scaler to "Scale With Screen Size"
3. Set Reference Resolution to 1920x1080

### Create HUD Elements

Add these UI elements as children of the Canvas:
- Health Bar (Slider)
- XP Bar (Slider)
- Level Text (TextMeshPro)
- Timer Text (TextMeshPro)
- Ammo Text (TextMeshPro)
- Crosshair (Image at center)

### Add HUD Manager

1. Add HUDManager component to the Canvas
2. Drag your UI elements to the corresponding fields

### Create Upgrade Selection Panel

1. Create a Panel under Canvas, name it "UpgradePanel"
2. Add UpgradeSelectionUI component
3. Create a horizontal layout group for cards
4. Create an UpgradeCard prefab with UpgradeCardUI component

## Step 7: Create Scenes

1. Save current scene as "Game" in Assets/Scenes
2. Create a new scene called "MainMenu"
3. Add MainMenuUI with Play/Quit buttons
4. Add both scenes to Build Settings (File > Build Settings)

## Step 8: Test Your Game

1. Enter Play Mode
2. Use WASD to move, mouse to look
3. Left-click to shoot
4. Verify enemies spawn and can be killed
5. Verify XP is collected and leveling works

## Common Issues

### "Missing Reference" Errors
- Make sure all references in Inspector are assigned
- Check that prefabs have their ScriptableObject data assigned

### Player Falls Through Ground
- Make sure ground has a Collider
- Check that GroundCheck position is correct
- Verify Ground layer is set on the ground object

### Enemies Don't Move
- Bake the NavMesh (Window > AI > Navigation > Bake)
- Make sure enemies have NavMeshAgent component
- Check that ground is included in the NavMesh

### UI Not Showing
- Make sure Canvas is in the scene
- Check that panels are active/inactive as expected
- Verify TextMeshPro is imported

## Next Steps

Once the basics work:
1. Create more enemy types with different EnemyData
2. Create upgrade ScriptableObjects for variety
3. Add visual effects and sounds
4. Balance the gameplay
5. Add meta-progression system

Good luck with your game!
