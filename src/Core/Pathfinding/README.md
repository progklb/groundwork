# Pathfinding

Finds ways across grids and any other kind of map.

```csharp
var level = GridTerrain.Parse(
    "S..#...",
    ".#.#.#.",
    ".#...#G");

var path = new GridPathfinder(level.Width, level.Height).Find(level, new GridPoint(0, 0), new GridPoint(6, 2));
if (path.ReachesGoal) Walk(path.Steps);
```

| You want | Use |
| --- | --- |
| One agent to cross a grid | `GridPathfinder` |
| Many agents to reach the same place, or the distance to the nearest one | `DistanceField` |
| A way through towns, rooms, hexes or anything else | `GraphPathfinder<TNode>` |

- **Your own map** only has to implement `IGridTerrain`. Make one for each kind of traveller, such as walkers and boats.
- **`NodeBudget`** limits the work of one search. When it runs out, you get the way to the nearest tile found.
- **Roads that cost less than 1** need `CheapestMove` set to their cost, to be sure of the cheapest way.
