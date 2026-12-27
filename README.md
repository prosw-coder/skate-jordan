# SKATE JORDAN

A Jordan-inspired 3D endless skateboarding game for Android and iOS, built with Unity and C#.

## Current status

This repository contains the initial gameplay architecture and implementation notes. It is **not yet a complete Unity project or a playable mobile build**. Open the project in Unity after creating a Unity 6 project with the Universal Render Pipeline (URP), then copy the `Assets/Scripts` folder into it.

## Game direction

- Third-person endless runner with three lanes.
- Automatic forward movement on a skateboard.
- Swipe / touch lane changes, jump, and slide.
- Collectible coins, obstacles, distance scoring, and restart loop.
- First themed environment: Petra, Jordan.
- Single-player, portrait/landscape decision to be finalized during device prototyping; initial control design assumes landscape.

## Tech stack

- Unity 6 (or a compatible recent LTS release)
- Universal Render Pipeline (URP)
- C#
- Unity Input System (recommended for production input)
- Cinemachine (recommended for production camera)

## Repository layout

```
Assets/
  Scripts/
    Core/
    Player/
    World/
    Collectibles/
    UI/
Documentation/
```

## Getting started

1. Install Unity Hub and a Unity 6 editor with Android Build Support. Add iOS Build Support if building on macOS.
2. Create a 3D URP project named `SkateJordan`.
3. Copy this repository's `Assets/Scripts` directory into the Unity project's `Assets` directory.
4. Read [the setup guide](Documentation/UNITY_SETUP.md).
5. Follow the scene checklist in [the game design](Documentation/GAME_DESIGN.md).

## Important

The scripts are a starter gameplay foundation. Character models, skateboard model, Petra environment, animation clips, sound, mobile device testing, save data, store/economy, and final UI still need production assets and integration. Do not treat this repository as a finished game.
