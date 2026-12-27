# Unity Setup Guide

## Create the Unity project

1. Install a recent Unity 6 editor through Unity Hub.
2. Create a **3D (URP)** project.
3. Name it `SkateJordan`.
4. Add Android Build Support (SDK, NDK, OpenJDK) in Unity Hub. iOS builds require macOS and Xcode.
5. Copy this repository's `Assets/Scripts` folder into the new Unity project's `Assets` folder.

## Create the first scene

1. Create a scene named `PetraRun`.
2. Add a Plane as a temporary ground.
3. Create an empty object named `Player`; add a CharacterController.
4. Add a capsule or placeholder character as a child of Player.
5. Attach `RunnerController` to Player.
6. Add a camera behind and above the player, aimed toward the track.
7. Add an empty object named `GameSystems`; attach `RunManager`.
8. Add a Canvas with TextMeshPro labels for distance, score, and coins. Attach `RunHUD` to a suitable UI object and assign the labels.
9. Create obstacle prefabs with colliders and the `Obstacle` component. Create coin prefabs with trigger colliders and the `CoinPickup` component.
10. Add `ObstacleSpawner` and `CoinLineSpawner` to scene objects and assign their prefabs.

## Input

The starter controller supports keyboard input in the Unity Editor and basic touch swipes on device. For a release build, migrate the input layer to Unity's Input System and add configurable sensitivity and accessibility options.

## Notes

This repository is source scaffolding, not a complete Unity project. It does not include Unity-generated ProjectSettings, Packages, scenes, models, textures, animation clips, or audio. These must be created and tested in Unity.
