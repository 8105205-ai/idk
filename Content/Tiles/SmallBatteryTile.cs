using MFM.Content.Systems;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.DataStructures;
using Terraria.ObjectData;

namespace MFM.Content.Tiles
{
    public class SmallBatteryTile : BasicDevice
    {
        public override void SetStaticDefaults()
        {
            Main.tileFrameImportant[Type] = true;
            TileObjectData.newTile.CopyFrom(TileObjectData.Style1x1);
            TileObjectData.addTile(Type);
        }
        public override Device CreateDevice(Point16 pos) => new BatteryDevice(pos, 1000f, "Small Battery");
    }
}
