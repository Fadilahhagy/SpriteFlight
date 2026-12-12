# SpriteFlight — Space Evader

A 2D arcade space-dodger game built with **Unity 6 (`6000.0.82f1`)** and **C#**. Navigate deep space, dodge incoming obstacles, and survive as long as possible using momentum-based flight physics, custom URP glow shaders, and a responsive UI Toolkit interface.

---

## Controls

| Action | Input | Behavior |
| :--- | :--- | :--- |
| **Steer & Thrust** | `Right Mouse Button` (Hold) | Rotates the ship toward the cursor and applies forward thrust |
| **Boost** | `Left Shift` (Hold) | Accelerates along the ship's forward axis (`transform.up`) with thruster flame VFX |
| **Brake** | `Space` (Hold) | Applies counter-thrust deceleration and suppresses drift inertia |
| **Pause / Resume** | `Esc` | Toggles the in-game pause menu |

---

## Key Features

- **Momentum-Based 2D Flight Physics:** Combines directional mouse thrust, forward boost, subtle drift inertia (`glideForce`), speed clamping, and counter-thrust braking via `Rigidbody2D`.
- **Custom URP Shaders & Particle VFX:** Features custom Shader Graph glow materials (`BorderGlowShader`), multi-layered explosion prefabs, booster flame effects, and starfield particle systems.
- **UI Toolkit Menu & Settings System:** Built with UXML and USS across `MainMenu` and `Game` scenes, including custom `SliderInt` audio bars (`BGM Volume` and `SFX Volume`) and modal panels (`Pause`, `Settings`, `Game Over`).
- **Persistent State (`PlayerPrefs`):** Automatically saves and synchronizes high scores and BGM/SFX volume levels across sessions and scenes.
- **Dynamic Audio Management:** Supports looping engine and boost audio states, 2D one-shot explosion SFX, and Unity Audio Mixer routing.

---

## Tech Stack

- **Engine:** Unity 6 (`6000.0.82f1`) — 2D Universal Render Pipeline (URP)
- **Language:** C#
- **UI Framework:** Unity UI Toolkit (`UXML` / `USS`)
- **Input:** Unity Input System (`Mouse` & `Keyboard`)
- **Shaders & VFX:** Unity Shader Graph & Particle System

---

## Project Structure

```text
Assets/
├── Animation/       # Sprite and thruster animations
├── Audio/           # BGM tracks, engine/boost loops, and explosion SFX
├── Fonts/           # Custom arcade typography
├── GUI/             # UI icons and visual elements
├── Materials/       # Custom URP shaders and glow materials
├── Prefabs/         # Obstacles, border triggers, and explosion VFX prefabs
├── Scenes/          # MainMenu.unity and Game.unity
├── Scripts/         # Core gameplay, physics, UI, and audio controllers
│   ├── BorderController.cs
│   ├── MainMenu.cs
│   ├── Obstacle.cs
│   ├── PauseMenu.cs
│   ├── PlayerController.cs
│   ├── Scroller.cs
│   └── SettingsMenu.cs
├── Settings/        # URP pipeline and input action assets
├── Sprites/         # Ship, obstacle, background, and particle sprites
└── UI/              # MainMenuLayout.uxml, UILayout.uxml, UIStyle.uss, PanelSettings
