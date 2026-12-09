using xplosionX.Map;
using xplosionX.Enums;
using xplosionX.Player;

World world = new World();

//Character character = new Character(world);

world.SetTile(2, 1, TileType.Wall);

Console.WriteLine(world.IsWalkable(1, 1));
Console.WriteLine(world.IsWalkable(2, 1));
Console.WriteLine(world.IsWalkable(3, 1));

Console.WriteLine(world.IsWalkable(-1, 0));
Console.WriteLine(world.IsWalkable(10, 10));