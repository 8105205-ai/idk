using MFM.Content.Systems;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ObjectData;

namespace MFM.Content.Tiles
{
    public abstract class TurretTileBase : BasicDevice // турели
    {
        public override void SetStaticDefaults()
        {
            Main.tileFrameImportant[Type] = true;
            Main.tileNoAttach[Type] = true;
            Main.tileLavaDeath[Type] = true;
            TileID.Sets.HasOutlines[Type] = false;

            TileObjectData.newTile.CopyFrom(TileObjectData.Style2x2);
            TileObjectData.newTile.FullCopyFrom(TileObjectData.Style2x2);
            TileObjectData.newTile.Origin = new Point16(0, 0);
            TileObjectData.newTile.CoordinateHeights = new int[] { 16, 16 };
            TileObjectData.newTile.CoordinateWidth = 16;
            TileObjectData.newTile.CoordinatePadding = 2;

            TileObjectData.newTile.StyleHorizontal = true;
            TileObjectData.addTile(Type);

            AddMapEntry(new Color(200, 100, 100));
        }

        private Point16 GetOrigin(int i, int j)
        {
            Tile tile = Main.tile[i, j];
            int left = i - (tile.TileFrameX % 36) / 18;
            int top = j - (tile.TileFrameY % 36) / 18;
            return new Point16(left, top);
        }

        public void ToggleTurret(int i, int j)
        {
            Point16 origin = GetOrigin(i, j);

            short nextFrameX = (short)(Main.tile[origin.X, origin.Y].TileFrameX < 36 ? 36 : 0);

            for (int x = 0; x < 2; x++)
            {
                for (int y = 0; y < 2; y++)
                {
                    Tile tile = Main.tile[origin.X + x, origin.Y + y];
                    tile.TileFrameX = (short)(nextFrameX + (x * 18));
                }
            }

            SoundEngine.PlaySound(SoundID.Mech, new Vector2(i * 16, j * 16));

            if (Main.netMode != NetmodeID.SinglePlayer)
                NetMessage.SendTileSquare(-1, origin.X, origin.Y, 2);
        }

        public override bool RightClick(int i, int j)
        {
            ToggleTurret(i, j);
            return true;
        }

        public override void HitWire(int i, int j)
        {
            ToggleTurret(i, j);
        }

        public override void PlaceInWorld(int i, int j, Item item)
        {
            Point16 pos = new Point16(i, j);
            var elSys = ModContent.GetInstance<ElSys>();
            elSys.devices.Remove(pos);
            elSys.devices.Add(pos, CreateDevice(pos));

            for (int x = 0; x < 2; x++)
            {
                for (int y = 0; y < 2; y++)
                {
                    Main.tile[i + x, j + y].TileFrameX = (short)(x * 18);
                }
            }
        }
    }

    public class TurretTile1 : TurretTileBase { public override Device CreateDevice(Point16 pos) => new TurretTier1(pos); }
    public class TurretTile2 : TurretTileBase { public override Device CreateDevice(Point16 pos) => new TurretTier2(pos); }
    public class TurretTile3 : TurretTileBase { public override Device CreateDevice(Point16 pos) => new TurretTier3(pos); }
    public class TurretTile4 : TurretTileBase { public override Device CreateDevice(Point16 pos) => new TurretTier4(pos); }
}