using MFM.Content.Systems;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent.ObjectInteractions;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ObjectData;

namespace MFM.Content.Tiles
{
    public class VacuumTile : BasicDevice // магнит предметов
    {
        public override void SetStaticDefaults()
        {
            Main.tileFrameImportant[Type] = true;
            Main.tileNoAttach[Type] = true;
            Main.tileLavaDeath[Type] = true;

            TileID.Sets.HasOutlines[Type] = true;
            TileID.Sets.DisableSmartCursor[Type] = false;

            TileObjectData.newTile.CopyFrom(TileObjectData.Style2x2);
            TileObjectData.newTile.Origin = new Point16(0, 0);
            TileObjectData.newTile.CoordinateHeights = new int[] { 16, 16 };
            TileObjectData.newTile.CoordinateWidth = 16;
            TileObjectData.newTile.CoordinatePadding = 2;
            TileObjectData.newTile.StyleHorizontal = true;

            TileObjectData.addTile(Type);

            AddMapEntry(new Color(120, 80, 200));
        }

        public override bool HasSmartInteract(int i, int j, SmartInteractScanSettings settings)
        {
            return true;
        }

        private Point16 GetOrigin(int i, int j)
        {
            Tile tile = Main.tile[i, j];
            int left = i - (tile.TileFrameX % 36) / 18;
            int top = j - (tile.TileFrameY % 36) / 18;
            return new Point16(left, top);
        }

        public override bool RightClick(int i, int j)
        {
            Point16 origin = GetOrigin(i, j);
            int currentStyle = Main.tile[origin.X, origin.Y].TileFrameX / 36;
            int nextStyle = (currentStyle == 0) ? 1 : 0;
            bool isOff = Main.tile[origin.X, origin.Y].TileFrameY >= 36;

            UpdateSectors(origin, nextStyle, isOff);
            SoundEngine.PlaySound(SoundID.Mech, new Vector2(i * 16, j * 16));
            return true;
        }

        public override void HitWire(int i, int j)
        {
            Point16 origin = GetOrigin(i, j);
            int currentStyle = Main.tile[origin.X, origin.Y].TileFrameX / 36;
            bool nextOffState = !(Main.tile[origin.X, origin.Y].TileFrameY >= 36);

            UpdateSectors(origin, currentStyle, nextOffState);
        }

        private void UpdateSectors(Point16 origin, int style, bool off)
        {
            short baseFrameX = (short)(style * 36);
            short baseFrameY = (short)(off ? 36 : 0);

            for (int x = 0; x < 2; x++)
            {
                for (int y = 0; y < 2; y++)
                {
                    Tile tile = Main.tile[origin.X + x, origin.Y + y];
                    tile.TileFrameX = (short)(baseFrameX + (x * 18));
                    tile.TileFrameY = (short)(baseFrameY + (y * 18));
                }
            }

            if (Main.netMode != NetmodeID.SinglePlayer)
                NetMessage.SendTileSquare(-1, origin.X, origin.Y, 2);
        }

        public override void PlaceInWorld(int i, int j, Item item)
        {
            Point16 pos = new Point16(i, j);
            var elSys = ModContent.GetInstance<ElSys>();
            elSys.devices.Remove(pos);
            elSys.devices.Add(pos, CreateDevice(pos));

            bool chestRight = Chest.FindChest(i + 2, j) != -1 || Chest.FindChest(i + 2, j + 1) != -1;
            UpdateSectors(pos, chestRight ? 1 : 0, false);
        }

        public override Device CreateDevice(Point16 pos) => new VacuumDevice(pos);
    }
}