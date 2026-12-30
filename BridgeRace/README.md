# Bridge Race

My version of the core mechanic of the mobile game Bridge Race, made for practice: collect tiles, lay them on a bridge, and reach the finish before the bot does.

![The bot collects tiles, builds two bridges and runs to the finish](docs/race.gif)

Unity 6000.4.0f1, URP, Zenject, Addressables. The GIF is the bot playing alone.

## Where to look first

- [LoadSceneState.cs](Assets/Scripts/Architecture/States/LoadSceneState.cs): the loading sequence shared by the menu and the race.
- [AssetProvider.cs](Assets/Scripts/Architecture/Services/AssetProvider.cs): one Addressables handle per asset, so everything loaded is released once.
- [Bot.cs](Assets/Scripts/Game/Character/AI/Bot.cs) and its [states](Assets/Scripts/Game/Character/AI/States): the bot diagram below, in code.
- [RaceTests.cs](Assets/Tests/Editor/RaceTests.cs): runs the real game from the boot scene.

## Bot states

```mermaid
stateDiagram-v2
    [*] --> Collect
    Collect --> Deliver: hands are full
    Collect --> Idle: no tiles left on the platform
    Idle --> Collect: a tile appears
    Deliver --> Collect: out of tiles, or on the next platform
    Deliver --> Idle: out of tiles and none left to collect
    Deliver --> RunToFinish: past the last bridge
    RunToFinish --> Idle: finish reached
```

The bot looks for the nearest tile only when its current one is gone, and an idle bot is woken by the platform's tile collection changing.

## Loading

Each scene is a state. Entering it does the following:

1. The loading curtain comes down. There is one curtain for the whole app.
2. The new scene loads.
3. Addressables of the previous scene are released. Nothing on screen uses them any more.
4. The factories build the new scene, and the curtain goes up.

Leaving a state cancels its loading through a `CancellationToken`. A second request for an asset that is still loading waits for the same handle.

## Tests

Two tests cover the character state machine. Three more start the game from `Boot` and check that:

- a bot left alone builds both bridges and wins;
- leaving while the race is loading cancels it;
- switching between the menu and the race keeps one curtain and reloads everything else.

Open `Window > General > Test Runner` and run the EditMode tests.

## Run it

Open this folder in Unity 6000.4.0f1, open `Assets/Scenes/Boot.unity` and press Play. Move with the on-screen joystick.

I wrote the prototype by hand, without AI. Later I reworked the loading code and the bot's route to the finish and added the tests with AI assistance (Claude Code).
