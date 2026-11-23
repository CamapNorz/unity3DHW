# NIGHTFALL - 3D survivor prototype

Project: hw1005 (Unity 6000.6.2f1 / URP)
Scene: Assets/Nightfall/Generated/Nightfall_v02.unity
Menu: Nightfall > Open playable scene

Press Play in Unity, focus the Game view, then Enter or click ENTER THE NIGHT.
WASD / arrow keys: move. Gamepad left stick also supported.
Spells target nearby enemies automatically.
Collect violet souls to level up. Click an upgrade or press 1 / 2 / 3.
Esc: pause/resume. R or TRY AGAIN: restart after death/victory.

Survive five minutes, then defeat the Night Lord to win.
The wave gets faster and adds enemy archetypes over time.
Relic chests spawn every 35 seconds after the first one at 30 seconds;
collect them for healing and experience.

Seven upgrades: damage, cast speed, projectile count, movement,
pickup radius, orbiting blades, max health and healing.

Source assets copied from the workspace: Medea player, Warrok, Vampire,
Mutant and Chest. The original assets folder and SampleScene are preserved.
Models use URP materials and looping imported Legacy animation clips.
Soul pickups, spells, arena and orbiting blades are generated geometry.

Code modules:
- SurvivorGame: run state, waves, weapons, upgrades and pickups
- SurvivorActor: player input, movement and health
- SurvivorEnemy: swarm movement, contact damage and death
- SurvivorProjectile: swept hit detection
- SurvivorPickup: collection, attraction and chest rewards
- SurvivorCamera: follow camera
- SurvivorHUD: scalable immediate-mode interface
- Editor/NightfallBuilder: generated scene and asset setup
- NightfallVerification: editor-only Play Mode regression checks

Validation evidence is saved under NightfallVerification.
This is an editable gameplay prototype; audio and polished hit/death
animation transitions are not included.