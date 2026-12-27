# SKATE JORDAN — Mobile Web Prototype

This repository now includes a browser-playable 3D prototype at the repository root.

## Run it
Because the game loads Three.js as an ES module, serve the repository over HTTP(S). Do not open `index.html` as a local file.

### Publish with GitHub Pages
1. Open **Settings → Pages** in this repository.
2. Under **Build and deployment**, choose **Deploy from a branch**.
3. Select branch **main** and folder **/(root)**, then Save.
4. Wait for the Pages deployment. The public URL will be:
   `https://prosw-coder.github.io/skate-jordan/`

### Controls
- Swipe left/right: change lanes.
- Swipe up: jump.
- Swipe down: slide.
- On-screen arrows and action buttons are also available.
- Keyboard: arrow keys or WASD; Space jumps.

## Prototype scope
The current web build includes a Three.js scene, three-lane runner movement, a stylized Jordanian skater placeholder, Petra-inspired sandstone canyon scenery, collectible coins, obstacles, score, distance, and mobile touch controls.

This is an early playable prototype, not a finished commercial game. It uses procedural placeholder geometry and a CDN-hosted Three.js module. It has not yet been tested across a device/browser matrix. The Unity C# scripts remain in `Assets/Scripts` as a separate native-game foundation; the browser build is in `index.html`.

## Next production steps
- Replace placeholder skater geometry with an original optimized character and skateboard model.
- Build modular Petra-inspired track sections and obstacle/coin patterns.
- Add animation states, audio, pause/settings, progression, accessibility, and performance tuning.
- Add automated browser checks and test on target Android devices.
