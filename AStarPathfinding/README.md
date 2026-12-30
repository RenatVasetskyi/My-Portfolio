# A* pathfinding

A* on a square grid with eight directions and a binary heap, kept separate from Unity and tested against an exhaustive search.

![A path around obstacles in the demo scene](docs/path.png)

The demo scene: a 100 x 100 grid, with the path drawn in yellow.

## Where to look first

- [PathFinder.cs](Assets/Scripts/Pathfinding/PathFinder.cs): the search. When it finds a cheaper way to a cell that is already open, it updates that cell's place in the heap.
- [Heap.cs](Assets/Scripts/Pathfinding/Heap.cs): the binary heap behind the open set.
- [PathFinderTests.cs](Assets/Tests/EditMode/PathFinderTests.cs): 200 random maps where the path cost must equal the cost found by an exhaustive search.

## Structure

`AStar.Pathfinding` is an assembly without references to the Unity engine: the grid, the heap and the search. `AStar.Demo` scans the scene's colliders into a grid and draws the result with gizmos.

A straight step costs 10 and a diagonal one 14. The heuristic is the octile distance in the same units. It never overestimates, so the path found is a cheapest one. A `PathFinder` reuses its buffers between searches and is not thread-safe.

Diagonal steps between two blocked cells are allowed, and all walkable cells cost the same.

## Run it

Open this folder in Unity 6000.4.0f1, open `Assets/Scenes/Game.unity`, turn Gizmos on and press Play. Move the start or the end in the Scene view and the path is searched again.

The 275 EditMode tests run from `Window > General > Test Runner`.

## Credits

Based on [Sebastian Lague's pathfinding tutorial](https://github.com/SebLague/Pathfinding) ([MIT](LICENSE-pathfinding-tutorial.txt)). The separate assembly, the reusable buffers and the tests are additions to it. This version was reworked with AI assistance (Claude Code).
