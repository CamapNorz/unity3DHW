# NIGHTFALL v03 - endless 3D world

Scene: Assets/Nightfall/Generated/Nightfall_v03.unity
Unity: 6000.6.2f1 / URP

Press Play, focus the Game view, and click ENTER THE NIGHT (or Enter).
WASD / arrows / gamepad left stick: move.
1 / 2 / 3: choose an upgrade. Esc: pause. R: restart after game over.

Changes from v02:
- No player movement boundary. New terrain is generated around the player.
- A fixed pool of 49 chunks, each 16 x 16 meters, moves around the player.
- Revisited coordinates use deterministic scenery; no visible tile gaps.
- Far-away enemies recycle near the player to keep the horde relevant.
- Perspective camera: FOV 56, offset (0, 11, -14), smoothed follow.
- Gravestones, columns, bare trees, shadows and distance fog add depth.
- Movement and idle clips are registered again when the prefab loads.
- Actual run animation blends to idle when movement stops.
- Horizontal animation root drift is removed; the movement controller
  owns world position. Animation cadence follows movement speed.

Code: SurvivorWorld.cs, SurvivorAnimation.cs, SurvivorCamera.cs,
SurvivorActor.cs and the existing combat modules.
Terrain props are visual scenery; this version does not add obstacle physics.
The floor remains flat and the five-minute survivor rules remain in place.

Validation: NightfallVerification/PlayMode-results-v03.txt
45 of 45 Play Mode checks passed, including actual leg bone motion,
idle/run transitions, travel beyond the old boundary, large positive and
negative coordinates, chunk reuse, distant enemy respawn, and all combat
and upgrade regressions. No runtime errors were captured during that run.
The final boss trigger is tested by advancing the timer.

Older scenes, generated models and source files are retained.