using MFM.Content.Systems;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent.ObjectInteractions;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ObjectData;

namespace MFM.Content.Tiles
{
    public class SwitchTile : BasicDevice // выключатель
    {
        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
            TileID.Sets.DisableSmartCursor[Type] = false;
            TileID.Sets.HasOutlines[Type] = true;
            Main.tileFrameImportant[Type] = true;
            Main.tileNoAttach[Type] = true;
            Main.tileLavaDeath[Type] = true;

            TileObjectData.newTile.CopyFrom(TileObjectData.Style1x1);
            TileObjectData.newTile.StyleHorizontal = true;
            TileObjectData.addTile(Type);

            AddMapEntry(new Color(150, 150, 150));
        }

        public override bool HasSmartInteract(int i, int j, SmartInteractScanSettings settings)
        {
            return true;
        }

        public override bool RightClick(int i, int j)
        {
            var elSys = ModContent.GetInstance<ElSys>();
            Point16 pos = new Point16(i, j);

            if (elSys.devices.TryGetValue(pos, out Device dev) && dev is SwitchDevice sw)
            {
                sw.Toggle();

                Tile tile = Main.tile[i, j];
                tile.TileFrameX = (short)(sw.Enabled ? 18 : 0);

                if (Main.netMode != NetmodeID.SinglePlayer)
                    NetMessage.SendTileSquare(-1, i, j, 1);
            }
            return true;
        }

        public override void PlaceInWorld(int i, int j, Item item)
        {
            Point16 pos = new Point16(i, j);
            var elSys = ModContent.GetInstance<ElSys>();

            elSys.devices.Remove(pos);
            elSys.devices.Add(pos, new SwitchDevice(pos));
        }

        public override void KillTile(int i, int j, ref bool fail, ref bool effectOnly, ref bool noItem)
        {
            if (!fail)
            {
                Point16 pos = new Point16(i, j);
                ModContent.GetInstance<ElSys>().devices.Remove(pos);
            }
        }

        public override void ModifyLight(int i, int j, ref float r, ref float g, ref float b)
        {
            Tile tile = Main.tile[i, j];
            if (tile.TileFrameX == 0)
            {
                r = 0.0f; g = 0.2f; b = 0.0f;
            }
            else
            {
                r = 0.2f; g = 0.0f; b = 0.0f;
            }
        }
    }
}