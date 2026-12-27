# SKATE JORDAN

A Jordan-inspired 3D endless skateboarding game for Android and iOS, built with Unity and C#.

## Current status

This repository contains a starter gameplay codebase and production-oriented design/setup notes. It is **not yet a complete Unity project or a playable mobile build**. Create a Unity 3D URP project, then copy this repository's `Assets` folder into it.

## Gameplay foundation included

- Third-person automatic forward runner controller.
- Three-lane movement, keyboard fallback, touch swipe, jump, and slide.
- Run manager for distance, score, coins, and game-over state.
- Coin pickup and obstacle collision components.
- Prototype obstacle/coin pattern spawner with cleanup behind the player.
- Smooth third-person camera follow.
- Endless track-tile recycling.
- Optional Animator parameter bridge.

## Game direction

- Stylized, colorful 3D art with an original Jordanian identity.
- Original young Jordanian skater character with contemporary streetwear and subtle red-and-white shemagh details.
- First themed environment: a fictional visitor-side skate route inspired by Petra.
- Single-player endless runner with future unlockable characters, boards, cosmetics, missions, and destinations.

## Tech stack

- Unity 6 or compatible recent Unity LTS
- Universal Render Pipeline (URP)
- C#
- Unity Input System recommended for production input
- Cinemachine recommended for production camera work

## Repository layout

```
Assets/
  Scripts/
    Camera/
    Collectibles/
    Core/
    Player/
    UI/
    World/
Documentation/
```

## Getting started

1. Install Unity Hub and a recent Unity editor with Android Build Support. iOS builds require macOS and Xcode.
2. Create a 3D URP project named `SkateJordan`.
3. Copy this repository's `Assets` folder into the Unity project's `Assets` folder.
4. Follow [the setup guide](Documentation/UNITY_SETUP.md).
5. Review [the game design brief](Documentation/GAME_DESIGN.md).

## Important production status

The code is an early gameplay foundation and has not yet been compiled or device-tested in Unity. The repository does not yet contain Unity ProjectSettings, Packages manifest, configured scenes, 3D character/board models, Petra environment art, animation clips, audio, final UI, save system, or store. Object pooling, difficulty balancing, accessibility settings, analytics, and device performance optimization remain future work. Do not treat this repository as a finished game.
