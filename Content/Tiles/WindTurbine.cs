using MFM.Content.Systems;
using Terraria;
using Terraria.DataStructures;
using Terraria.ObjectData;

namespace MFM.Content.Tiles
{
    public class WindTurbine : BasicDevice
    {
        public override void SetStaticDefaults()
        {
            Main.tileFrameImportant[Type] = true;
            Main.tileNoAttach[Type] = true;
            TileObjectData.newTile.CopyFrom(TileObjectData.Style2x2);
            TileObjectData.newTile.Origin = new Point16(0, 0); 
            TileObjectData.newTile.CoordinateHeights = new int[] { 16, 16 };
            TileObjectData.addTile(Type);
        }

        public override Device CreateDevice(Point16 pos) => new WindDevice(pos);
    }
}
