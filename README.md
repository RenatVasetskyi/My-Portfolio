# Renat Vasetskyi

Senior Unity Developer / Team Lead, mobile F2P

I have been making mobile games in Unity for more than six years, from gameplay and UI on Mighty DOOM to a puzzle with 1M+ downloads and an idle tycoon built from scratch. At Boosta I hired and led a team of four Unity developers and kept writing code.

[LinkedIn](https://www.linkedin.com/in/renat-vasetskyi-398034248) · [renat.zayika@gmail.com](mailto:renat.zayika@gmail.com)

## Code

### [Sling Ring](https://github.com/RenatVasetskyi/Sling-Ring)

A 3D arena brawler where the weapon is a rope. It shows how I structure a whole game: five assemblies with one-way dependencies, separate app and match scopes in Zenject, enemies built from state classes, and 237 automated tests.

Start with [LassoOrbit.cs](https://github.com/RenatVasetskyi/Sling-Ring/blob/main/Sling%20Ring/Assets/Scripts/Game/Combat/LassoOrbit.cs): the main mechanic as plain C#, under unit tests.

### [Bridge Race](BridgeRace)

My version of the core mechanic of the mobile game Bridge Race, with a bot opponent. It shows asynchronous scene loading that can be cancelled and releases every Addressables handle it takes.

Start with [LoadSceneState.cs](BridgeRace/Assets/Scripts/Architecture/States/LoadSceneState.cs).

### [A* pathfinding](AStarPathfinding)

Grid search with a binary heap, based on Sebastian Lague's tutorial. It shows how I test an algorithm: on 200 random maps the path must cost the same as the one from an exhaustive search.

Start with [PathFinderTests.cs](AStarPathfinding/Assets/Tests/EditMode/PathFinderTests.cs).

## Commercial work

The code of these games belongs to the studios.

### Train Tycoon, Factura

An idle tycoon for iOS and Android: ships bring passengers to a port, and trains carry them to 11 European cities that the player builds. Not released yet. I worked on it from the first day, owned the Unity development and wrote almost all of the game code. The rail module (track graph, pathfinding and traffic) came from a colleague; the depots, stops and boarding around it are mine.

- 300+ passengers active at once at a stable 60 FPS, measured in a release build on a Samsung Galaxy A16 with 4 GB of RAM (99th percentile frame time 16.8 ms).
- A route planner that lets ships share the port without stopping. It cut ship overlap by about 90%.
- A save system that uses server time and stays compatible when the data changes.

### [Super Dispatcher: Traffic Jam](https://play.google.com/store/apps/details?id=com.puzzle.cargame.busjam.trafficjam), Boosta

A colour-sort puzzle with 1M+ downloads on Google Play, published by Shoyo Mobi Tech. I was the only Unity developer and wrote all of the code.

- Vehicles that drive out along their arrow and block each other.
- Passengers matched to vehicles by colour, parking slots and rewarded extras.
- About six months of support after the release.

### Online billiards, Braza

A released 1v1 billiards game with real physics, on Photon.

- Rooms with friend invites, coin stakes, a turn timer and reconnection to a running match.
- Ball physics simulated on one client and synced to the other with interpolation.

### Mighty DOOM, Alpha Dog Games

A mobile DOOM roguelite, shut down in 2024. I was a gameplay and UI developer in a team of about 25.

- Pickups and temporary upgrades inside a run: how they are granted, stack and expire.
- Damage calculation, auto-aim and target selection for one-thumb controls.
- The combat HUD, the store, crates and reward screens.

### Airport Travel Sim

A casual simulation: pack the suitcase, check the documents and pass airport security. I did all of the Unity development, in a team with a 3D artist, a UI designer, QA and a project manager.

<img src="media/airport-sim/1.png" width="200" alt="Airport Travel Sim, screenshot 1"> <img src="media/airport-sim/2.png" width="200" alt="Airport Travel Sim, screenshot 2"> <img src="media/airport-sim/3.png" width="200" alt="Airport Travel Sim, screenshot 3">

## Team lead

At Boosta (2025 to 2026) I hired and led four Unity developers: technical interviews, onboarding, one-on-ones, code reviews, estimation and planning. About 70% of my time was still hands-on development. I also maintained CI/CD and unit tests, wrote the technical documentation we used for onboarding, and introduced AI-assisted development and trained the team to use it.

## Stack

Unity 6, C#, URP, VContainer, Zenject, UniTask, Addressables, Photon, Spine, DOTween, NUnit, NSubstitute, Firebase, AppLovin MAX, Unity IAP, Adjust.
