using MFM.Content.Systems;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ObjectData;

namespace MFM.Content.Tiles
{
    public class MediumBatteryTile : BasicDevice
    {
        public override void SetStaticDefaults()
        {
            Main.tileFrameImportant[Type] = true;
            TileObjectData.newTile.CopyFrom(TileObjectData.Style2x2);
            TileObjectData.newTile.Origin = new Point16(0, 0);
            TileObjectData.newTile.CoordinateHeights = new int[] { 16, 16 };
            TileID.Sets.HasOutlines[Type] = false;
            TileObjectData.addTile(Type);
        }
        public override Device CreateDevice(Point16 pos) => new BatteryDevice(pos, 5000f, "Medium Battery");
    }
}
