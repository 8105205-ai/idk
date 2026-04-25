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
    public class LargeBatteryTile : BasicDevice // большая батарея
    {
        public override void SetStaticDefaults()
        {
            Main.tileFrameImportant[Type] = true;
            TileObjectData.newTile.CopyFrom(TileObjectData.Style3x3);
            TileObjectData.newTile.Origin = new Point16(1, 1);
            TileObjectData.newTile.CoordinateHeights = new int[] { 16, 16, 16 };
            TileID.Sets.HasOutlines[Type] = false;
            TileObjectData.addTile(Type);
        }
        // Емкость: 25000
        public override Device CreateDevice(Point16 pos) => new BatteryDevice(pos, 25000f, "Large Battery Bank");
    }
}
