using xplosionX.Enums;

namespace xplosionX.Map
{
    public class World
    {
        public int Tile_Size { get; set; } = 32;
        public int Map_Width { get; set; } = 10;
        public int Map_Height { get; set; } = 10;

        TileType[,] map;

        public World()
        {
            map = new TileType[Map_Width, Map_Height];
        }

        public bool ValidTile(int x, int y)
        {
            if (x < 0 || x >= Map_Width || y < 0 || y >= Map_Height) 
                return false;

            return true;

        }

        public TileType GetTile(int x, int y)
        {
            return map[x, y];
        }

        public void SetTile(int x, int y, TileType value)
        {
            if (ValidTile(x, y)) map[x, y] = value;
        }

        public bool IsWalkable(int x, int y)
        {
            if (!ValidTile(x, y)) 
                return false;

            return map[x, y] == TileType.Empty;
        }
    }
}
