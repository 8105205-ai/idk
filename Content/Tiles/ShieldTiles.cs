using MFM.Content.Systems;
using Terraria;
using Terraria.DataStructures;
using Terraria.ObjectData;
using Microsoft.Xna.Framework;

namespace MFM.Content.Tiles
{
    // щиты
    public class Tier1ShieldTile : BasicDevice
    {
        public override void SetStaticDefaults()
        {
            Main.tileFrameImportant[Type] = true;
            Main.tileNoAttach[Type] = true;
            TileObjectData.newTile.CopyFrom(TileObjectData.Style3x3);
            TileObjectData.newTile.Origin = new Point16(0, 0);
            TileObjectData.newTile.CoordinateHeights = new int[] { 16, 16, 16 };
            TileObjectData.addTile(Type);

            AddMapEntry(new Color(184, 123, 72), CreateMapEntryName());
        }

        public override Device CreateDevice(Point16 pos) => new Tier1Shield(pos);
    }

    public class Tier2ShieldTile : BasicDevice
    {
        public override void SetStaticDefaults()
        {
            Main.tileFrameImportant[Type] = true;
            Main.tileNoAttach[Type] = true;
            TileObjectData.newTile.CopyFrom(TileObjectData.Style3x3);
            TileObjectData.newTile.Origin = new Point16(0, 0);
            TileObjectData.newTile.CoordinateHeights = new int[] { 16, 16, 16 };
            TileObjectData.addTile(Type);

            AddMapEntry(new Color(147, 167, 172), CreateMapEntryName());
        }

        public override Device CreateDevice(Point16 pos) => new Tier2Shield(pos);
    }

    public class Tier3ShieldTile : BasicDevice
    {
        public override void SetStaticDefaults()
        {
            Main.tileFrameImportant[Type] = true;
            Main.tileNoAttach[Type] = true;
            TileObjectData.newTile.CopyFrom(TileObjectData.Style3x3);
            TileObjectData.newTile.Origin = new Point16(0, 0);
            TileObjectData.newTile.CoordinateHeights = new int[] { 16, 16 , 16 };
            TileObjectData.addTile(Type);

            AddMapEntry(new Color(171, 59, 101), CreateMapEntryName());
        }

        public override Device CreateDevice(Point16 pos) => new Tier3Shield(pos);
    }
}