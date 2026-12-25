# AstroVerse – Interactive Space Adventure

## Project Links

- [Play Online – WebGL](https://sulenr26.github.io/cg-unity-astroverse/)
- [Download Windows Release v1.0](https://github.com/sulenr26/cg-unity-astroverse/releases/tag/v1.0)
- [GitHub Repository](https://github.com/sulenr26/cg-unity-astroverse)

## Course Information

- University: International Balkan University
- Department: Computer Engineering
- Course: Computer Graphics
- Instructor: Asst. Amra Abazi
- Semester: Winter 2026/2027

## Team Members

| Student Name | Student ID |
|---|---|
| Şulenur Özyürek | 1007598 |
| Ayça Doğan | 1006903 |

## Project Description

AstroVerse is a 3D educational adventure game that combines planetary exploration with interactive learning. Players explore an alien landscape inspired by the eight planets of the Solar System. Each planetary region provides scientific information and an exploration mission. Players interact with planets, discover their physical characteristics and collect energy crystals to complete missions.

The environment includes animated planetary objects, alien vegetation, rocky landscapes, flowing water, lava and futuristic structures. The game combines computer graphics techniques with interactive gameplay. Players complete the adventure by collecting all eight energy crystals.

## Game Controls

| Input | Action |
|---|---|
| W, A, S, D | Character movement |
| Mouse | Camera control |
| E | Interact with planets |
| P | Switch camera projection |
| Tab | Planet discovery log |
| Esc | Pause menu |

## Main Features

- Eight planetary exploration regions
- Interactive scientific information panels
- Mission and energy crystal collection system
- Planet discovery tracking
- Animated planets and characters
- Earth and Moon orbital system
- Perspective and orthographic camera modes
- Main menu, loading screen, pause menu and victory screen
- Background music and sound effects
- Windows and WebGL builds

## Computer Graphics Techniques

### 1. Transformations and Camera

- Translation, rotation and scaling
- Parent-child-grandchild transformation hierarchy
- Quaternion-based planetary rotation
- Frame-independent animation using Time.deltaTime
- Perspective and orthographic projection switching

The Earth_System, Moon_Orbit and Moon_Planet hierarchy demonstrates local and world transformations.

Related scripts:

- PlanetRotation.cs
- MoonOrbit.cs
- EnergyCrystalAnimation.cs
- CameraProjectionSwitcher.cs

The Model-View-Projection pipeline transforms object coordinates into world space, camera space and finally clip space. Quaternions are used for rotation to avoid problems associated with Euler-angle representations, such as gimbal lock.

### 2. Modeling and Geometry

- Custom Blender platform model
- Procedural mesh generation
- Procedural orbital ring
- Bézier curves
- Planetary landscapes and environmental geometry

Related components:

- ProceduralOrbitRing.cs
- BezierEnergyPath.cs
- Astroverse_Platform.blend

Procedural meshes demonstrate the use of vertices, triangles, normals and UV coordinates.

### 3. Textures and Materials

- Planet surface textures
- Physically based rendering materials
- Normal mapping
- Metallic and smoothness properties
- Procedural texture generation
- Animated UV coordinates
- Space-themed skybox

Related scripts:

- ProceduralSciFiTexture.cs
- AnimatedUV.cs

Animated UV offsets create moving surface effects for environmental elements such as water and lava. Mipmaps and texture filtering help reduce texture aliasing when objects are viewed from different distances.

### 4. Shaders and Lighting

The project includes two custom shaders:

- AstroVerse_CustomLighting.shader
- AstroVerse_Hologram.shader

The custom lighting shader implements ambient, diffuse and Blinn-Phong specular lighting calculations.

The hologram shader uses transparency, Fresnel effects, animated scanlines and emission.

The environment also includes directional, point and spot lighting, reflection probes and URP post-processing.

### 5. Animation and Physics

- Character animation and Animator controllers
- Planet rotation and Moon orbit
- Floating, rotating and scaling energy crystals
- Particle effects
- Colliders and trigger-based interactions
- Raycast-based planetary interaction

Related scripts:

- EnergyCrystalAnimation.cs
- EnergyCrystalCollect.cs
- PlanetInteraction.cs
- PlanetRotation.cs
- MoonOrbit.cs

### 6. User Interaction and Interface

- Keyboard and mouse controls
- Unity Input System
- Interactive planet information panels
- Mission management
- Crystal collection tracking
- Camera projection switching
- Main menu and pause menu
- Audio controls
- Victory screen and restart functionality

Related scripts:

- PlanetInteraction.cs
- PlanetData.cs
- MissionManager.cs
- HUDController.cs
- CameraProjectionSwitcher.cs

## Technologies Used

- Unity 6 – 6000.6.7f1
- Universal Render Pipeline (URP)
- C#
- HLSL
- Blender
- TextMeshPro
- Unity Input System
- Git and GitHub
- WebGL

## Project Scenes

| Scene | Purpose |
|---|---|
| MainMenu | Main game menu |
| LoadingScreen | Game loading |
| Museum | Planetary exploration and gameplay |
| VictoryScreen | Mission completion screen |

## How to Run

### Browser Version

Open the WebGL link at the top of this README and wait for the game to load.

### Windows Version

1. Download AstroVerse_v1.0_Windows.zip from GitHub Releases.
2. Extract all files into a folder.
3. Open AstroVerse.exe.
4. Start the game from the main menu.

### Unity Editor

1. Clone or download the repository.
2. Open the AstroVerse project folder using Unity Hub.
3. Use Unity 6000.6.7f1.
4. Open the MainMenu scene.
5. Press Play.

## Team Contributions

### Şulenur Özyürek

- Planetary exploration environment
- Planet information and interaction system
- Mission and energy crystal systems
- Gameplay HUD and discovery tracking
- Procedural geometry and texture effects
- Custom shaders and planetary animations
- WebGL deployment and final release preparation

### Ayça Doğan

- Main menu and interface development
- Character modeling and animation integration
- Custom Blender platform model
- Spaceship and alien models
- Audio and pause menu functionality
- Victory screen and gameplay integration

## Credits and AI Disclosure

The project was developed collaboratively by both team members using Unity and Blender.

AI-assisted tools, including ChatGPT, were used during development for programming assistance, debugging, design suggestions and documentation support.

Third-party textures, audio and other external assets remain subject to their respective licenses.

## Screenshots and Gameplay Demo

### Main Menu
![Main Menu](Screenshots/Screenshot1.png)

### Gameplay and Exploration
![Gameplay](Screenshots/Screenshot2.png)

### Planet Information Panel
![Planet Information](Screenshots/Screenshot4.png)

### Mission Complete
![Victory Screen](Screenshots/Screenshot3.png)

## Final Release

Version: v1.0

Release date: December 25, 2026

Platforms: Windows and WebGL

## Animated Gameplay Preview

![AstroVerse Gameplay](Screenshots/AstroVerse_Gameplay.gif)


## Final Demonstration Video

[Watch AstroVerse Final Gameplay Demo on Google Drive](https://drive.google.com/file/d/1Rt6VUPZCQhKEIRVzQgWts9iMy1JzAnBu/view?usp=sharing)

