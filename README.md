# 🛡️ 3D Unity Tower Defense
A feature-complete, strategic 3D Tower Defense game built in **Unity** using **C#**. Defend your base against scaling waves of hostile enemies by tactically placing defense turrets, managing your economy, and adapting to diverse enemy classes across an evolving battlefield.
---
## 📸 Key Features
- 🏗️ **Interactive Placement System**: Build defenses on interactive grid nodes with real-time visual status cues (hover, buildable, insufficient funds).
- 🔫 **Diverse Turret Arsenal**:
  - **Standard Turret**: High-rate-of-fire single-target ballistic projectile tower.
  - **Missile Launcher**: Long-range explosive artillery dealing heavy Area-of-Effect (AoE) splash damage.
  - **Laser Beamer**: Continuous energy beam dealing Damage-Over-Time (DoT) and applying a 50% slow effect.
- 👾 **5 Enemy Classes**:
  - **Standard Enemy**: Base balanced unit.
  - **Scout**: Fast-moving recon unit designed to outrun slow tower targeting.
  - **Tank**: Heavy armor unit with high health pool to absorb heavy damage.
  - **MiniBoss & Boss**: High-durability boss units requiring targeted beam focus and concentrated fire.
- 🌊 **Procedural & Wave-Based Scaling**:
  - Dynamic difficulty curve scaling enemy counts and introducing specialized units at round milestones.
  - Hardcoded challenge waves at **Wave 23** and **Wave 50**.
- 🎥 **RTS Camera Controls**: Full 3D camera pan (WASD / Mouse Screen Edge), zoom, and view toggle controls.
- 💡 **Dynamic Atmospheric Lighting**: Moving spotlight system navigating map waypoints while continuously focusing on the center of the battlefield.
- 📊 **End-Game Analytics & Tips**: Post-game recap displaying total kills, turret spending, unit breakdowns, and tactical advice (`StatPad`).
- 🎵 **Adaptive Audio Engine**: Multi-track music system featuring procedural theme selection and sound effects.
---
## 🗂️ Project Structure
```
Tower-Defense-main/
├── Assets/
│   ├── Enemies/           # Enemy prefabs (Boss, MiniBoss, Scout, Tank, Standard)
│   ├── Fonts/             # UI fonts
│   ├── Imports/           # 3D 3D Blender models (.blend) & raw textures
│   ├── Materials/         # Custom PBR materials (Enemies, Map, Lasers, Effects)
│   ├── Scenes/            # Unity Scene files
│   │   ├── MainMenu.unity # Title screen scene
│   │   └── MainLevel.unity# Main gameplay scene
│   ├── Scripts/           # Core C# game logic scripts
│   ├── Sounds/            # Audio clips & background music tracks (.mp3)
│   └── Towers/            # Turret prefabs, icons, and explosion/laser particle FX
├── Packages/              # Unity package manifest & dependencies
└── ProjectSettings/       # Unity engine settings (Input, Quality, Tags, Physics)
```
---
## 🧠 Script Architecture & Component Breakdown
The game logic is modularized into core functional categories located in `Assets/Scripts/`:
### 🏰 Turrets & Defense Management
|
 Script 
|
 Description 
|
|
:---
|
:---
|
|
[
`BuildManager.cs`
](
Assets/Scripts/BuildManager.cs
)
|
 Singleton managing player funds deduction, turret instantiation, and node assignment. 
|
|
[
`Turret.cs`
](
Assets/Scripts/Turret.cs
)
|
 Controls turret targeting, smooth rotation (
`Quaternion.Lerp`
), firing mechanics, bullet spawning, and laser DoT/Slow logic. 
|
|
[
`TurretBlueprint.cs`
](
Assets/Scripts/TurretBlueprint.cs
)
|
 Data structure linking turret prefabs with their purchase costs. 
|
|
[
`Shop.cs`
](
Assets/Scripts/Shop.cs
)
|
 UI shop interface allowing players to select turrets to build. 
|
|
[
`Node.cs`
](
Assets/Scripts/Node.cs
)
|
 Placements nodes supporting mouse hover events (
`OnMouseEnter`
, 
`OnMouseExit`
), color indication, and click-to-build actions. 
|
### 👾 Enemy & Wave Management
|
 Script 
|
 Description 
|
|
:---
|
:---
|
|
[
`Enemy.cs`
](
Assets/Scripts/Enemy.cs
)
|
 Tracks enemy stats (health, speed, reward value, life damage), handles damage taking, slow effects, death FX, and player stat tracking. 
|
|
[
`EnemyMovement.cs`
](
Assets/Scripts/EnemyMovement.cs
)
|
 Handles pathfinding navigation along waypoints. Triggers base life deduction if an enemy reaches the end. 
|
|
[
`WaveSpawner.cs`
](
Assets/Scripts/WaveSpawner.cs
)
|
 Manages wave timers, calculates dynamic enemy spawn counts, and schedules specialized unit spawns. 
|
|
[
`Waypoints.cs`
](
Assets/Scripts/Waypoints.cs
)
|
 Array container storing path transforms for enemy navigation. 
|
### 🎮 Gameplay Loop & Controls
|
 Script 
|
 Description 
|
|
:---
|
:---
|
|
[
`PlayerStats.cs`
](
Assets/Scripts/PlayerStats.cs
)
|
 Holds static player metrics (Money, Lives, Kills by unit type, Turrets placed, Rounds survived). 
|
|
[
`GameManager.cs`
](
Assets/Scripts/GameManager.cs
)
|
 Controls win/loss conditions, game over states, and defeat UI triggers. 
|
|
[
`CameraController.cs`
](
Assets/Scripts/CameraController.cs
)
|
 Controls RTS camera movement via Keyboard (WASD), Screen Edge Panning, and Scroll Wheel Zooming. 
|
|
[
`Bullet.cs`
](
Assets/Scripts/Bullet.cs
)
|
 Manages missile/bullet movement towards targets, direct damage, and Area-of-Effect explosion splash physics (
`Physics.OverlapSphere`
). 
|
|
[
`ChangeLight.cs`
](
Assets/Scripts/ChangeLight.cs
)
|
 Animates dynamic directional lighting around 
`LightWaypoints`
. 
|
|
[
`StatPad.cs`
](
Assets/Scripts/StatPad.cs
)
|
 Generates randomized end-game performance facts or strategic gameplay tips. 
|
### 🖼️ UI & Audio
|
 Script 
|
 Description 
|
|
:---
|
:---
|
|
[
`audioManager.cs`
](
Assets/Scripts/audioManager.cs
)
|
 Audio controller for background tracks ("Theme", "Theme2", "Theme3") and SFX ("EnemyDeath", "Defeat"). 
|
|
[
`Sound.cs`
](
Assets/Scripts/Sound.cs
)
|
 Serializable data model for sound clips, pitch, volume, and looping properties. 
|
|
[
`LivesUI.cs`
](
Assets/Scripts/LivesUI.cs
)
|
 Displays remaining player lives on HUD. 
|
|
[
`MoneyUi.cs`
](
Assets/Scripts/MoneyUi.cs
)
|
 Displays current player funds on HUD. 
|
|
[
`TimeUI.cs`
](
Assets/Scripts/TimeUI.cs
)
|
 Displays wave countdown timer on HUD. 
|
|
[
`MainMenu.cs`
](
Assets/Scripts/MainMenu.cs
)
|
 Handles main menu scene navigation and application quit commands. 
|
|
[
`GameOver.cs`
](
Assets/Scripts/GameOver.cs
)
|
 Manages game-over screen retry button and active level reloading. 
|
---
## 📊 Defensive Arsenal Specifications
|
 Turret Type 
|
 Cost 
|
 Range 
|
 Special Traits 
|
|
:---
|
:---:
|
:---:
|
:---
|
|
**
Standard Turret
**
|
`$100`
|
`15.0`
|
 High single-target fire rate with kinetic bullets. Ideal for early waves. 
|
|
**
Missile Launcher
**
|
`$250`
|
`25.0`
|
 Long-range splash damage (
`ExplosionRadius`
). Devastating against grouped enemies. 
|
|
**
Laser Beamer
**
|
`$300`
|
`20.0`
|
 Continuous beam dealing 
`30 DPS`
 DoT and slowing enemy speed by 
`50%`
. 
|
---
## 🎮 How to Play & Controls
1. **Launch the Game**: Open `Assets/Scenes/MainMenu.unity` and press Play, or load `MainLevel.unity` directly.
2. **Camera Controls**:
   - **W / A / S / D** or Move mouse to screen edges to pan camera across the map.
   - **Mouse Scroll Wheel**: Zoom camera in and out (clamped height: 10 to 80).
   - **Escape**: Toggle camera movement enable/disable.
3. **Building Towers**:
   - Click a turret icon in the **Shop** at the bottom of the screen.
   - Hover over buildable grid tiles (**Nodes**).
     - 🟩 **Green / Default Hover**: Valid tile & sufficient funds.
     - 🟥 **Red Hover**: Insufficient funds.
   - Click on the node to deploy your selected turret.
4. **Economy & Survival**:
   - Start with **$400** starting money and **20 Lives**.
   - Defeating enemies awards cash to fund further tower build-outs.
   - Prevent enemies from reaching the end of the waypoint track to keep your lives intact!
---
## ⚙️ Requirements & Setup
- **Unity Version**: Unity 2020.3 LTS or newer recommended (compatible with standard 3D built-in pipeline).
- **Setup Instructions**:
  1. Clone or download the repository.
  2. Open **Unity Hub** and select **Add Project**, navigating to the project directory.
  3. Open `Assets/Scenes/MainLevel.unity` (or `MainMenu.unity`).
  4. Press the ▶️ **Play** button in the Unity Editor to start playing!
---
## 📝 License & Credits
Developed as a 3D Tower Defense template demonstrating object targeting, procedural wave management, dynamic UI, audio orchestration, and custom 3D asset integration in Unity C#.
