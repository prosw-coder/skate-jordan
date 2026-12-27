# Unity Setup Guide

## 1. Create the Unity project

1. Install a recent Unity 6 editor through Unity Hub.
2. Create a **3D (URP)** project named `SkateJordan`.
3. Add Android Build Support (SDK, NDK, OpenJDK). iOS builds require macOS and Xcode.
4. In **Edit → Project Settings → Player → Other Settings → Active Input Handling**, choose **Both** for this starter's legacy keyboard/touch input. The production version should migrate to the Unity Input System.
5. Copy this repository's `Assets` folder into the new Unity project's `Assets` folder.

## 2. Build the first test scene

1. Create and save a scene named `PetraRun`.
2. Add a Plane as temporary ground. Set its collider and position so the player can run along +Z.
3. Create an empty object named `Player`; add a CharacterController.
4. Add a capsule placeholder as a child of Player, positioned around the controller center.
5. Attach `RunnerController` to Player.
6. Create a Camera and attach `RunnerCameraFollow`. Assign Player as Target (or leave it empty for auto-find).
7. Add an empty object named `GameSystems`; attach `RunManager`.
8. Add a Canvas with TextMeshPro labels for distance, score, and coins. Attach `RunHUD` to a UI object and assign the labels.
9. Create an obstacle prefab with a non-trigger collider and the `Obstacle` component.
10. Create a coin prefab with a trigger collider and the `CoinPickup` component. Ensure the player has a CharacterController so trigger callbacks are received.
11. Add `LanePatternSpawner` to an empty object and assign Player, obstacle prefabs, and coin prefab.
12. For endless ground, create at least three equal-length floor tiles arranged end-to-end on +Z. Add `TrackTileLooper` to an empty object and assign Player, all tiles, and the exact tile length.
13. Optional: add an Animator to the character and attach `RunnerAnimator`. Create Animator parameters named `Grounded` (Bool), `VerticalSpeed` (Float), and `RunSpeed` (Float).

## 3. UI wiring

- Create a Game Over panel and assign it to `RunHUD.gameOverPanel`.
- Add a Button to the panel and connect its OnClick event to `RunHUD.OnRestartPressed()`.
- Assign the TextMeshPro labels to the matching fields in RunHUD.
- Keep the Game Over panel inactive when the scene starts; RunHUD also hides it at runtime.

## 4. Temporary prototype tuning

- Player lane width: 2.5 units.
- Runner forward speed: 9 units/second.
- Track tile length: match the actual tile mesh length exactly.
- Lane spawner interval: tune to the obstacle density and player speed.
- Ensure obstacle colliders do not block the track across all three lanes.

## 5. Mobile build

1. Open **File → Build Profiles** (or Build Settings in older Unity versions).
2. Add the `PetraRun` scene to the build.
3. Select Android, switch platform, set package identifier (for example, `com.yourstudio.skatejordan`), and build an APK for internal testing.
4. Test swipe recognition, UI safe areas, frame rate, thermal behavior, and memory on real devices.
5. For iOS, use a Mac with Xcode and configure signing before building.

## Known prototype limitations

- Input currently uses Unity's legacy Input API; set Active Input Handling to Both until migrated.
- The lane spawner uses Instantiate/Destroy and is for early testing only. Replace it with object pooling and authored pattern data before production.
- The endless tile looper assumes equal-length tiles aligned on the Z axis.
- No scene, 3D art, sound, animation controller, save system, monetization, or store assets are included yet.
- Scripts have not yet been compiled or tested in a Unity editor or on mobile devices.
