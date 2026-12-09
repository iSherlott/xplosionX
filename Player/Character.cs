using xplosionX.Map;

namespace xplosionX.Player
{
    public class Character
    {
        public int PlayerTileX { get; set; }
        public int PlayerTileY { get; set; }

        public World World { get; private set; }

        public Character(World world) 
        {
            World = world;
            PlayerTileX = 0;
            PlayerTileY = 0;
        }

        public void Move(int x, int y)
        {
            int moveX = this.PlayerTileX + x;
            int moveY = this.PlayerTileY + y;
            
            if (World.ValidTile(moveX, moveY))
            {
                this.PlayerTileX = moveX;
                this.PlayerTileY = moveY;
            }
        }
    }
}
