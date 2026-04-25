using MFM.Content.Tiles;
using System;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ObjectData;
using MFM.Content.Systems;
using Terraria.DataStructures;
using Microsoft.Xna.Framework;

namespace MFM.Content.Items
{
    public class Connector : ModItem // инструмент для соединения устройств в сеть 
    {
        private bool debugging = false; // Временная переменная для включения отладочных сообщений


        public Device choosenDevice = null;

        public override void SetDefaults()
        {
            Item.width = 16;
            Item.height = 16;
            Item.maxStack = 1;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.useTime = 20;
            Item.useAnimation = 20;
            Item.consumable = false;
            Item.autoReuse = false;
            Item.useAmmo = ModContent.ItemType<Wire>();
        }

        public override bool AltFunctionUse(Player player) => true;

        public override bool? UseItem(Player player)
        {
            if (Main.netMode == NetmodeID.MultiplayerClient || player.whoAmI != Main.myPlayer)
                return false;

            if (debugging)
            {
                Main.NewText("--- Список устройств в словаре ---", Color.Yellow);
                foreach (var kvp in ModContent.GetInstance<ElSys>().devices)
                {
                    Main.NewText($"[{kvp.Value.name}] Координаты: {kvp.Key.X}, {kvp.Key.Y}", Color.Gray);
                }
            }

            Device device = DevUnderCursor();

            if (player.altFunctionUse != 2) 
            {
                if (device == null)
                {
                    Main.NewText("Устройство не найдено", Color.Red);
                    return false;
                }

                if (choosenDevice == null)
                {
                    choosenDevice = device;
                    Main.NewText($"Выбрано для связи: {device.name}", Color.Cyan);
                }
                else if (device != choosenDevice)
                {
                    bool alreadyConnected = device.connected.Contains(choosenDevice);
                    int wire  = ModContent.ItemType<Wire>();

                    if (alreadyConnected)
                    {
                        device.Connect(choosenDevice);

                        Item.NewItem(player.GetSource_ItemUse(Item), player.Center, wire, 1);

                        Main.NewText("Связь разорвана, провод возвращен", Color.LightGray);
                        choosenDevice = null;
                    }
                    else
                    {
                        if (player.HasItem(wire))
                        {
                            float dist = Vector2.Distance(choosenDevice.pos.ToVector2(), device.pos.ToVector2());
                            float maxDist = 40f;

                            if (dist <= maxDist)
                            {
                                player.ConsumeItem(wire);

                                device.Connect(choosenDevice);
                                Main.NewText($"Соединено! Потрачен 1 провод.", Color.Green);
                                choosenDevice = null;
                            }
                            else
                            {
                                Main.NewText($"Слишком далеко!", Color.Orange);
                            }
                        }
                        else
                        {
                            Main.NewText("У вас нет проводов для создания связи!", Color.Red);
                        }
                    }
                    return true;
                }
                else
                {
                    choosenDevice = null;
                    Main.NewText("Выбор отменен", Color.LightGray);
                }
                return true;
            }

            if (device == null)
            {
                Main.NewText($"Устройство не найдено.", Color.Orange);
                return false;
            }

            if (debugging)
            {
                float sumpow = device.netPower();
                Main.NewText($"--- {device.name} ---", Color.Lime);
                Main.NewText($"Текущая выработка: {device.power} ЕД", Color.White);
                Main.NewText($"Общая мощность сети: {sumpow} ЕД", Color.LightSkyBlue);

                if (device is BatteryDevice battery)
                {
                    float percent = (battery.storedEnergy / battery.maxCapacity) * 100f;

                    Main.NewText($"Заряд: {Math.Round(battery.storedEnergy)} / {battery.maxCapacity} ЕД ({Math.Round(percent)}%)", Color.Yellow);

                    if (percent >= 100f) Main.NewText("Статус: Полностью заряжен", Color.Green);
                    else if (percent <= 0f) Main.NewText("Статус: Разряжен", Color.Red);
                    else Main.NewText("Статус: Работает", Color.White);
                }
            }

            return true;
        }

        

        private Device DevUnderCursor()
        {
            int i = Player.tileTargetX;
            int j = Player.tileTargetY;
            Tile tile = Main.tile[i, j];

            
            if (tile.HasTile && debugging)
            {
                Main.NewText($"Клик по: {i},{j} | FrameX: {tile.TileFrameX} | Type: {tile.TileType}");
            }

            if (!tile.HasTile || !(TileLoader.GetTile(tile.TileType) is BasicDevice)) return null;

            TileObjectData data = TileObjectData.GetTileData(tile.TileType, 0);

            Point16 targetPos = new Point16(i, j);

            var elSys = ModContent.GetInstance<ElSys>();

            if (elSys.devices.TryGetValue(targetPos, out Device device))
            {
                return device;
            }

            if (data != null && (data.Width > 1 || data.Height > 1))
            {
                int left = i - (tile.TileFrameX % (data.Width * 18) / 18);
                int top = j - (tile.TileFrameY % (data.Height * 18) / 18);
                targetPos = new Point16(left, top);
                Main.NewText($"Мультитайл! Ищу голову в: {left},{top}");

                if (elSys.devices.TryGetValue(targetPos, out device)) return device;
            }

            return null;
        }
    }
}