# Rigged character integration

The browser build now supports an optional animated glTF/GLB character through Three.js `GLTFLoader` and `AnimationMixer`.

## Install the character asset

1. Obtain a game-ready GLB character that you have permission to use.
2. Place it at `Assets/Models/skate-jordan-character.glb` in the repository.
3. The loader will scale the model to approximately 2.15 world units tall, center its feet on the ground, enable mesh shadows, and read its embedded animation clips.
4. The loader tries to select clips whose names contain skate, ride, push, run, loop, walk, or idle. During play it switches to clips with slide/crouch or jump/air in their names when available.
5. If the file is missing or fails to load, the existing procedural Jordanian prototype remains visible.

## Important

- The repository does not currently include the GLB file. The loader support is implemented, but a rigged model is not active until the asset is added.
- The current procedural fallback still provides the red-and-white Jordanian keffiyeh styling.
- A model with a compatible humanoid rig and clearly named clips is preferred. A static mesh or a rig with no useful animation clips will not produce Subway Surfers-style movement.
- Before shipping, verify the asset license, test its orientation/scale, and create or retarget dedicated skating, jump, slide, and stumble animations. The generic clips are only a prototype.
