using System;
using System.Collections.Generic;
using System.Text;
using Terraria.ObjectData;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using MFM.Content.Systems;
using Terraria.DataStructures;

namespace MFM.Content.Tiles
{
    public abstract class BasicDevice : ModTile // базовый класс для всех устройств, которые могут быть размещены в мире
    {
        public float power = 0;
        public String name = "Dev";

        public virtual Device CreateDevice(Point16 pos)
        {
            return new Device(power, pos, name);
        }

        public override void PlaceInWorld(int i, int j, Item item)
        {
            Tile tile = Main.tile[i, j];
            TileObjectData data = TileObjectData.GetTileData(tile.TileType, 0);

            if (data == null) return;

            int left = i - (tile.TileFrameX / 18) % data.Width;
            int top = j - (tile.TileFrameY / 18) % data.Height;

            Point16 pos = new Point16(left, top);

            Device device = CreateDevice(pos);

            var elSys = ModContent.GetInstance<ElSys>();
            elSys.devices[pos] = device;
        }

        public override void KillMultiTile(int i, int j, int frameX, int frameY)
        {
            Point16 pos = new Point16(i, j);
            var elSys = ModContent.GetInstance<ElSys>();

            if (elSys.devices.TryGetValue(pos, out Device device))
            {
                int myWireType = ModContent.ItemType<Items.Wire>();

                foreach (Device neighbor in device.connected)
                {
                    Item.NewItem(new EntitySource_TileBreak(i, j), i * 16, j * 16, 16, 16, myWireType, 1);
                    neighbor.connected.Remove(device);
                }

                device.connected.Clear();
                elSys.devices.Remove(pos);
            }
        }

        public Point16 GetOrigin(int i, int j)
        {
            Tile tile = Main.tile[i, j];
            TileObjectData data = TileObjectData.GetTileData(tile);

            if (data == null) return new Point16(i, j);

            int xOffset = tile.TileFrameX % (data.CoordinateWidth + data.CoordinatePadding);
            int yOffset = tile.TileFrameY % (data.CoordinateHeights[0] + data.CoordinatePadding);

            int left = i - xOffset / data.CoordinateWidth;
            int top = j - yOffset / data.CoordinateHeights[0];

            return new Point16(left, top);
        }
    }
}