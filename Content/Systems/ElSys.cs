using MFM.Content.Items;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Newtonsoft.Json;
using ReLogic.Content;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent.Creative;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace MFM.Content.Systems
{
    public class ElSys : ModSystem // глобальный класс для управления всей электрической системой, хранит все устройства и связи между ними, отвечает за сохранение/загрузку данных и отрисовку проводов
    {

        private static Asset<Texture2D> wireTexture;

        public override void Load()
        {
            if (!Main.dedServ)
            {
                wireTexture = ModContent.Request<Texture2D>("MFM/Content/Assets/WhitePixel");
            }
        }

        

        public Dictionary<Point16, Device> devices = new Dictionary<Point16, Device>(); // все устройства в мире

        public override void OnWorldLoad()
        {
            Device.usage = 0; // чтобы id нормаьлно работали
        }

        public override void OnWorldUnload()
        {
            Device.usage = 0; // тоже для id
        }

        public override void SaveWorldData(TagCompound tag) // сохранение
        {
            var devicesList = new List<TagCompound>(); // список устройств

            foreach (var device in devices)
            {
                Device dev = device.Value;
                var devTag = new TagCompound();

                devTag["x"] = dev.pos.X;
                devTag["y"] = dev.pos.Y;
                devTag["power"] = dev.power;
                devTag["name"] = dev.name;

                var connections = dev.connected.Select(n => new Vector2(n.pos.X, n.pos.Y)).ToList();
                devTag["connections"] = connections;

                devicesList.Add(devTag);
            }

            tag["devicesData"] = devicesList;
        }

        public override void LoadWorldData(TagCompound tag) // загрузка из сохранения
        {
            devices.Clear();
            if (!tag.ContainsKey("devicesData")) return;

            var devicesList = tag.GetList<TagCompound>("devicesData");

            foreach (var devTag in devicesList) // создание экземпляров Device 
            {
                Point16 pos = new Point16(devTag.GetShort("x"), devTag.GetShort("y"));
                Device dev = new Device(devTag.GetFloat("power"), pos, devTag.GetString("name"));
                devices[pos] = dev;
            }

            foreach (var devTag in devicesList) // связи между устройствами
            {
                Point16 pos = new Point16(devTag.GetShort("x"), devTag.GetShort("y"));
                if (devices.TryGetValue(pos, out Device currentDev))
                {
                    var connections = devTag.GetList<Vector2>("connections");
                    foreach (var connPosVec in connections)
                    {
                        Point16 connPos = new Point16((short)connPosVec.X, (short)connPosVec.Y);
                        if (devices.TryGetValue(connPos, out Device neighbor))
                            if (!currentDev.connected.Contains(neighbor))
                                currentDev.connected.Add(neighbor);
                    }
                }
            }
        }

                      

        public override void PostDrawTiles() // класс который выызввется после отрисовки всех тайлов, здесь мы будем рисовать провода между устройствами
        {
            if (wireTexture == null || Main.dedServ) return;

            SpriteBatch spriteBatch = Main.spriteBatch;
            spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, Main.DefaultSamplerState, DepthStencilState.None, RasterizerState.CullCounterClockwise, null, Main.GameViewMatrix.ZoomMatrix);

            var drawnConnections = new HashSet<Tuple<Device, Device>>();

            foreach (var kvp in devices)
            {
                Device deviceA = kvp.Value;
                Vector2 posA = new Vector2(deviceA.pos.X * 16 + 8, deviceA.pos.Y * 16 + 8); 

                foreach (Device deviceB in deviceA.connected)
                {
                    if (drawnConnections.Contains(new Tuple<Device, Device>(deviceA, deviceB)) ||
                        drawnConnections.Contains(new Tuple<Device, Device>(deviceB, deviceA)))
                    {
                        continue;
                    }

                    Vector2 posB = new Vector2(deviceB.pos.X * 16 + 8, deviceB.pos.Y * 16 + 8); 

                    if (Vector2.Distance(posA, posB) > 50 * 16) continue;
                    DrawHangingWire(spriteBatch, posA, posB);
                    drawnConnections.Add(new Tuple<Device, Device>(deviceA, deviceB));
                }
            }

            //DrawTerminals(spriteBatch);

            spriteBatch.End();

            if (!Main.dedServ) // отрисовка искр
            {
                UpdateSparks();
            }
        }

        private void DrawHangingWire(SpriteBatch spriteBatch, Vector2 startPos, Vector2 endPos) // метод для отрисовки провода между двумя точками, с эффектом колебания от ветра и провисания, используя кривые Безье
        {
            float dist = Vector2.Distance(startPos, endPos);

            float speed1 = 2.0f;
            float speed2 = 0.7f; // Период колебаний
            float amplitude = 4.0f;  // Амплитуда колебаний

            float phase = startPos.X * 0.1f;

            float windWait = (float)(Math.Sin(Main.GlobalTimeWrappedHourly * speed1) * 0.7f +
                         Math.Sin(Main.GlobalTimeWrappedHourly * speed2) * 0.3f) * amplitude;

            Vector2 midPoint = (startPos + endPos) / 2f;
            float sag = 12f + (dist * 0.08f);
            Vector2 controlPoint = new Vector2(midPoint.X, midPoint.Y + sag + windWait);

            int segments = 16;
            Vector2 previousPoint = startPos;


            for (int i = 1; i <= segments; i++)
            {
                float t = (float)i / segments;
                Vector2 currentPoint = GetQuadraticBezierPoint(startPos, controlPoint, endPos, t);

                DrawLine(spriteBatch, previousPoint, currentPoint, Color.Black * 0.5f, 4f);

                Color mainColor = new Color(40, 40, 45); // Темный кабель
                DrawLine(spriteBatch, previousPoint, currentPoint, mainColor, 2f);

                
                

                previousPoint = currentPoint;
            }
        }


        

        public void DrawTerminals(SpriteBatch spriteBatch) // отрисовка клеммы на устройствах, там где к ним подключаются провода
        {
            var textureAsset = ModContent.Request<Texture2D>("MFM/Content/Assets/Terminal");
            if (!textureAsset.IsLoaded) return; 

            Texture2D terminalTex = textureAsset.Value;

            foreach (var dev in devices.Values)
            {
                Vector2 attachPoint = GetAttachPoint(dev);
                Vector2 drawPos = attachPoint - Main.screenPosition;


                spriteBatch.Draw(
                    terminalTex,
                    drawPos,
                    null,
                    Color.White,
                    0f,
                    terminalTex.Size() / 2f,
                    1f, 
                    SpriteEffects.None,
                    0f
                );
            }
        }

        
        private Vector2 GetQuadraticBezierPoint(Vector2 a, Vector2 c, Vector2 b, float t) // Метод для получения точки на кривой Безье, которая используется для отрисовки провода
        {
            // Формула: (1-t)^2 * A + 2(1-t) * t * C + t^2 * B
            float u = 1 - t;
            float tt = t * t;
            float uu = u * u;
            Vector2 p = uu * a;
            p += 2 * u * t * c;
            p += tt * b;
            return p;
        }

        // Метод для рисования простой прямой линии между двумя точками
        private void DrawLine(SpriteBatch spriteBatch, Vector2 start, Vector2 end, Color color, float thickness)
        {
            Vector2 edge = end - start;
            float length = edge.Length();
            float angle = (float)Math.Atan2(edge.Y, edge.X);

            spriteBatch.Draw(wireTexture.Value,
                start - Main.screenPosition, 
                null,
                color,
                angle,
                Vector2.Zero,
                new Vector2(length / 2f, thickness / 2f), 
                SpriteEffects.None,
                0f);
        }

        public override void PostUpdateEverything()
        {
            foreach (var device in devices.Values)
            {
                device.Update();
            }

            //if (!Main.dedServ) // Искры нужны только на клиенте, не на сервере
            //{
            //    UpdateSparks();
            //}
        }


        private void UpdateSparks() // создание искр
        {
            foreach (var kvp in devices)
            {
                Device dev = kvp.Value;

                if (Main.rand.NextBool(400) && dev.GetPureConstantBalance() > 0)
                {
                    SpawnElectricSpark(GetAttachPoint(dev));
                }

                foreach (var target in dev.connected)
                {
                    if (dev.pos.X < target.pos.X || (dev.pos.X == target.pos.X && dev.pos.Y < target.pos.Y))
                    {
                        if (Main.rand.NextBool(700) && dev.GetPureConstantBalance() > 0) 
                        {
                            float t = Main.rand.NextFloat();
                            Vector2 sparkPos = GetBezierPoint(t, GetAttachPoint(dev), GetAttachPoint(target));

                            SpawnElectricSpark(sparkPos);
                        }
                    }
                }
            }
        }

        private void SpawnElectricSpark(Vector2 pos)
        {
            int dustType = DustID.Electric;

            for (int i = 0; i < 3; i++) 
            {
                Dust d = Dust.NewDustPerfect(pos, dustType, Main.rand.NextVector2Circular(2f, 2f), 100, default, 0.7f);
                d.noGravity = true;
                d.velocity *= 1.5f;
            }

            if (Main.rand.NextBool(10))
            {
                Terraria.Audio.SoundEngine.PlaySound(SoundID.Item10 with { Volume = 0.2f, Pitch = 0.5f }, pos);
            }
        }

        public Vector2 GetAttachPoint(Device dev)
        {
            Vector2 basePos = new Vector2(dev.pos.X * 16 + 8, dev.pos.Y * 16 + 8);

            if (dev is PoleDevice)
            {
                return basePos + new Vector2(0, -12);
            }

            if (dev is SolarDevice)
            {
                return basePos + new Vector2(0, -4);
            }

            return basePos;
        }

        public Vector2 GetBezierPoint(float t, Vector2 start, Vector2 end)
        {
            Vector2 control = (start + end) / 2f;
            control.Y += 24f; 
            return Vector2.Lerp(Vector2.Lerp(start, control, t), Vector2.Lerp(control, end, t), t);
        }
    }                                                                                                                                 
}

