# SKATE JORDAN — Game Design Brief

## Product

A polished, colorful, stylized 3D endless-skateboarding game inspired by the readability and pace of the endless-runner genre, with an original Jordanian identity.

## Core loop

1. Start a run.
2. Skate forward automatically through three lanes.
3. Switch lanes, jump, and slide to avoid obstacles.
4. Collect coins and cover distance.
5. End the run on collision, review score, then retry.
6. Later progression: unlock characters, boards, cosmetic trails, missions, and destinations.

## Player

An original young Jordanian skater character: contemporary streetwear with subtle red-and-white shemagh details. The character and outfit must be original rather than copying another game's character designs.

## First destination: Petra

Build a fictional skate route inspired by Petra's rose-colored sandstone landscape. Keep the playable route on a clearly fictional path or modern visitor-side promenade; do not depict damaging or skating on protected monuments.

Visual ingredients:
- Rose sandstone cliffs and carved-rock silhouettes.
- Warm late-afternoon light and atmospheric depth.
- Jordanian geometric patterns used sparingly on signs and props.
- Market stalls and decorative props away from protected structures.
- Gold collectible tokens with a distinct Jordan-inspired motif.

## Future destinations

- Wadi Rum: desert valleys, rock formations, camp-inspired props.
- Jerash: a stylized route inspired by the surrounding historic landscape.
- Amman: downtown streets, stairways represented as safe ramps, and city viewpoints.
- Dead Sea: salt formations and resort-side paths.
- Aqaba: coastal promenade and Red Sea colors.

## Controls

- Swipe left/right: change one lane.
- Swipe up: jump.
- Swipe down: slide.
- Keyboard fallback in editor: arrows / A-D, Space to jump, S or Down to slide.

## MVP acceptance criteria

- Player moves forward automatically.
- Lane changes are limited to three lanes and feel responsive.
- Jump and slide have clear durations and cannot become stuck.
- Obstacles trigger a game-over event.
- Coins increment the run's coin counter.
- Distance and score update during play.
- Restart resets the run state.
- UI remains readable on common mobile aspect ratios.

## Production quality gates

- Stable 60 FPS target on representative mid-range devices, with scalable quality settings.
- Object pooling for repeated track pieces, obstacles, and coins.
- Touch input tested on real Android and iOS devices.
- Accessibility: readable contrast, adjustable sensitivity, optional reduced camera shake.
- No unlicensed music, logos, character likenesses, or third-party game assets.
