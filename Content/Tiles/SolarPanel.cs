using MFM.Content.Systems;
using Terraria;
using Terraria.DataStructures;
using Terraria.ObjectData;
using Terraria.ModLoader;

namespace MFM.Content.Tiles
{
    public class SolarPanel : BasicDevice // солнечная панель
    {
        public override void SetStaticDefaults()
        {
            Main.tileFrameImportant[Type] = true;
            Main.tileNoAttach[Type] = true;
            Main.tileLavaDeath[Type] = true;

            TileObjectData.newTile.CopyFrom(TileObjectData.Style3x3);

            TileObjectData.newTile.Origin = new Point16(1, 1);

            TileObjectData.newTile.CoordinateHeights = new int[] { 16, 16, 16 };

            TileObjectData.addTile(Type);
        }

        public override Device CreateDevice(Point16 pos) => new SolarDevice(pos);
    }
}