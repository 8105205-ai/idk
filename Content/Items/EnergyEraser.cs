using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using MFM.Content.Systems;
using MFM.Content.Tiles;
using Microsoft.Xna.Framework;

namespace MFM.Content.Items
{
    public class EnergyEraser : ModItem // предмет для дебага, который удаляет все битые устройства в радиусе 50 блоков от игрока
    {
        public override void SetDefaults()
        {
            Item.width = 24;
            Item.height = 24;
            Item.useTime = 30;
            Item.useAnimation = 30;
            Item.useStyle = ItemUseStyleID.HoldUp;
            Item.rare = ItemRarityID.Red;
            Item.autoReuse = false;
        }

        public override bool? UseItem(Player player)
        {
            var elSys = ModContent.GetInstance<ElSys>();

            elSys.devices.Clear();
            Main.NewText("Список устройств полностью очищен!", Color.Red);

            int radius = 50;
            Point playerTile = player.Center.ToTileCoordinates();

            for (int x = playerTile.X - radius; x <= playerTile.X + radius; x++)
            {
                for (int y = playerTile.Y - radius; y <= playerTile.Y + radius; y++)
                {
                    if (WorldGen.InWorld(x, y))
                    {
                        Tile tile = Main.tile[x, y];
                        if (tile.HasTile && TileLoader.GetTile(tile.TileType) is BasicDevice)
                        {
                            WorldGen.KillTile(x, y, false, false, false);
                            
                        }
                    }
                }
            }

            Main.NewText("Мир очищен от битых устройств в радиусе 50 блоков.", Color.Orange);
            return true;
        }
    }
}