# SpriteFlight — Space Evader

A fast-paced 2D arcade space-dodger game built with **Unity 6 (`6000.0.82f1`)** and **C#** (inspired by Unity Learn's *Sprite Flight*). Navigate deep space, dodge incoming obstacles, freeze time in tight spots, and chase your high score with momentum-based flight physics, a custom fullscreen URP time-stop shader, and a responsive UI Toolkit interface.

**Play on Unity Play:** [Space Evader (WebGL)](https://play.unity.com/en/games/b535a6bf-d8d5-43fd-ab62-16a7af08f563/space-evader)

---

## Controls

| Action | Input | Behavior |
| :--- | :--- | :--- |
| **Steer & Thrust** | `WASD` / `Right Mouse Button` (Hold) | Steers the ship and applies forward thrust |
| **Boost Forward** | `Left Shift` (Hold) | Accelerates along the ship's forward axis (`transform.up`) with thruster flame VFX |
| **Brake** | `Space` (Hold) | Applies counter-thrust deceleration and suppresses drift inertia |
| **Ultimate Skill** *(listed as `?????` in How to Play)* | `E` | Triggers the fullscreen time-stop effect (`ZaWarudoShader`) |
| **Pause / Resume** | `Esc` | Toggles the in-game pause menu |

---

## Key Features

- **Momentum-Based 2D Flight Physics:** Combines `WASD` / directional mouse thrust, forward boost, subtle drift inertia (`glideForce`), speed clamping, and counter-thrust braking via `Rigidbody2D`.
- **Time-Stop Ultimate Ability:** Dedicated `TimeStopController` paired with a custom fullscreen URP shader (`ZaWarudoShader` / `Mat_ZaWarudo`) and audio cues to freeze incoming threats and escape tight spots.
- **Responsive Multi-Aspect Viewport (`ViewPortFrameSync`):** Dynamically aligns the four invisible `BoxCollider2D` arena walls and scales the nebula background (`object-fit: cover` style) across `16:10`, `16:9`, `21:9` ultrawide, and future mobile aspect ratios—replacing the legacy sprite-based border setup.
- **UI Toolkit Neon Frame & Menu System:** Layered concentric rounded neon frame built in UXML/USS (`.neon-frame-outer`, `.neon-frame-mid`, `.neon-frame-core`, `Picking Mode: Ignore`) using `url()` image paths for WebGL compatibility, alongside `MainMenu`, `How to Play`, `Pause`, `Settings` (`Fullscreen`, `Bordered`, `Resolution`, `SliderInt` audio bars), and `Game Over` panels.
- **Custom URP Shaders & Particle VFX:** Includes `ZaWarudoShader`, star/explosion glow materials (`Mat_StarGlow`, `Mat_PlayerExplode`), multi-layered explosion prefabs, booster flame effects, and starfield particle systems.
- **Persistent State (`PlayerPrefs`):** Automatically saves and synchronizes high scores and BGM/SFX volume levels across sessions and scenes.
- **Dynamic Audio Management:** Looping engine and boost audio states, 2D one-shot explosion SFX, UI button click audio (`UIButtonAudio`), and Unity Audio Mixer routing.
- **WebGL Deployment (Unity Play):** Built with Brotli compression (~18.7 MB) using the *Runtime Speed* build profile (without LTO).

---

## Tech Stack

- **Engine:** Unity 6 (`6000.0.82f1`) — 2D Universal Render Pipeline (URP)
- **Language:** C#
- **UI Framework:** Unity UI Toolkit (`UXML` / `USS`, `Scale With Screen Size`)
- **Input:** Unity New Input System (`Mouse` & `Keyboard`)
- **Shaders & VFX:** Unity Shader Graph (`ZaWarudoShader`) & Particle System
- **Platform / Hosting:** WebGL on Unity Play (`Brotli` compressed)

---

## Project Structure

```text
Assets/
├── Animation/       # Sprite and thruster animations
├── Audio/           # BGM tracks, engine/boost loops, explosion SFX, and UI audio
├── Fonts/           # Custom arcade pixel fonts (CozySpacePixel)
├── GUI/             # UI icons, buttons, HUD bars, panels, and cursor pack
├── Ico/             # App icon (SpaceEvaderIco)
├── Materials/       # URP shaders and materials (ZaWarudoShader, glow/explosion/physics materials)
├── Prefabs/         # Obstacles, border triggers, and explosion VFX prefabs
├── Resources/       # Runtime assets
├── Scenes/          # MainMenu.unity and Game.unity
├── Scripts/         # Core gameplay, physics, UI, viewport sync, and audio controllers
│   ├── MainMenu.cs
│   ├── Obstacle.cs
│   ├── PauseMenu.cs
│   ├── PlayerController.cs
│   ├── Scroller.cs
│   ├── SettingsMenu.cs
│   ├── TimeStopController.cs
│   ├── UIButtonAudio.cs
│   └── ViewPortFrameSync.cs
├── Settings/        # URP pipeline assets, input actions, and Build Profiles/
├── Sprites/         # Ship, enemy/obstacle, nebula background, FX, and particle sprites
├── UI/              # MainMenuLayout.uxml, UILayout.uxml, UIStyle.uss
└── UI Toolkit/      # PanelSettings.asset
```

---

## Roadmap

- Android porting (mobile touch controls & safe-area layout tuning)
