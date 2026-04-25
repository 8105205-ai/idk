using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.Enums;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ObjectData;
using MFM.Content.Systems;

namespace MFM.Content.Tiles
{
    public class PoleTile : BasicDevice // столб
    {
        public override void SetStaticDefaults()
        {
            Main.tileFrameImportant[Type] = true;
            Main.tileNoAttach[Type] = true;
            Main.tileLavaDeath[Type] = true;

            TileObjectData.newTile.CopyFrom(TileObjectData.Style1x2);
            TileObjectData.newTile.Height = 3;
            TileObjectData.newTile.CoordinateHeights = new[] { 16, 16, 16 };

            TileObjectData.newTile.Origin = new Point16(0, 2);

            TileObjectData.newTile.AnchorBottom = new AnchorData(AnchorType.SolidTile | AnchorType.SolidWithTop, TileObjectData.newTile.Width, 0);
            TileObjectData.addTile(Type);

            AddMapEntry(new Color(100, 80, 50), CreateMapEntryName());
        }

        public override void PlaceInWorld(int i, int j, Item item)
        {
            Tile tile = Main.tile[i, j];
            int left = i - (tile.TileFrameX / 18);
            int top = j - (tile.TileFrameY / 18);

            Point16 pos = new Point16(left, top);
            var elSys = ModContent.GetInstance<ElSys>();

            if (!elSys.devices.ContainsKey(pos))
            {
                elSys.devices.Add(pos, new PoleDevice(pos));
            }
        }

        public override void KillMultiTile(int i, int j, int frameX, int frameY)
        {
            Point16 pos = new Point16(i, j);
            ModContent.GetInstance<ElSys>().devices.Remove(pos);
        }
    }
}