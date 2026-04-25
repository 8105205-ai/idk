using MFM.Content.Buffs;
using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace MFM.Content.Systems
{
    // логика всех устройств
    public class WindDevice : Device //ветряной генератор
    {
        public WindDevice(Point16 pos) : base(0, pos, "Wind Turbine") { }

        public override void Update()
        {
            if (pos.Y <= Main.worldSurface)
            {
                float windPower = Math.Abs(Main.windSpeedCurrent);
                power = (windPower * 40f);
            }
            else
            {
                power = 0; 
            }
        }
    }

    
    public class SolarDevice : Device //солнечная панель
    {
        public SolarDevice(Point16 pos) : base(0, pos, "Solar Panel") { }

        public override void Update()
        {
            if (Main.dayTime && pos.Y <= Main.worldSurface)
            {
                float maxIntensity = 15f;

                double timePercent = Main.time / 54000.0;
                float timeMultiplier = (float)Math.Sin(timePercent * Math.PI);

                float currentPower = maxIntensity * timeMultiplier;

                if (Main.raining) currentPower *= 0.4f;

                if (Main.eclipse) currentPower *= 0.1f;

                power = currentPower;
            }
            else
            {
                power = 0; 
            }
        }
    }

    public class BatteryDevice : Device //аккумулятор
    {
        public float storedEnergy = 0f;
        public float maxCapacity;

        public BatteryDevice(Point16 pos, float capacity, string name) : base(0, pos, name)
        {
            maxCapacity = capacity;
        }

        public override void Update()
        {
            float net = GetPureConstantBalance(); 
            var batteries = GetConnectedBatteries();

            float maxCharge = 100f;
            float maxDischarge = 100f;

            if (net > 0) 
            {
                float totalWantToTake = net;
                float myShare = totalWantToTake / batteries.Count;
                float canTake = Math.Min(myShare, maxCharge);

                float space = (maxCapacity - storedEnergy) * 60f;
                float actualTake = Math.Min(canTake, space / 60f);

                storedEnergy += actualTake / 60f; 
                power = -actualTake; 
            }
            else if (net < 0)
            {
                float totalNeeded = Math.Abs(net);
                float myShare = totalNeeded / batteries.Count;
                float canGive = Math.Min(myShare, maxDischarge);
                float actualGive = Math.Min(canGive, storedEnergy * 60f);

                storedEnergy -= actualGive / 60f; 
                power = actualGive; 
            }
            else
            {
                power = 0;
            }
        }

        private List<BatteryDevice> GetConnectedBatteries()
        {
            List<BatteryDevice> found = new List<BatteryDevice>();
            HashSet<Device> visited = new HashSet<Device>();
            Queue<Device> queue = new Queue<Device>();

            queue.Enqueue(this);
            visited.Add(this);

            while (queue.Count > 0)
            {
                Device current = queue.Dequeue();
                if (current is BatteryDevice bat) found.Add(bat);

                foreach (var neighbor in current.connected)
                {
                    if (!visited.Contains(neighbor))
                    {
                        visited.Add(neighbor);
                        queue.Enqueue(neighbor);
                    }
                }
            }
            return found;
        }
    }

    public abstract class ShieldDevice : Device // базовый класс для всех щитов
    {
        public float Consumption; 
        public int Tier;   
        public float Range;        

        public ShieldDevice(Point16 pos, string name, float consumption, int tier, float range)
            : base(0, pos, name)
        {
            Consumption = consumption;
            Tier = tier;
            Range = range;
        }

        public override void Update()
        {
            
            power = -Consumption;

            if (IsPowered())
            {
                ApplyBuff();
            }
        }

        private bool IsPowered()
        {
            if (netPower() >= 0) return true;

            var visited = new HashSet<Device>();
            var queue = new Queue<Device>();
            queue.Enqueue(this);
            visited.Add(this);

            while (queue.Count > 0)
            {
                Device current = queue.Dequeue();
                if (current is BatteryDevice bat && bat.storedEnergy > 0) return true;

                foreach (var neighbor in current.connected)
                {
                    if (!visited.Contains(neighbor))
                    {
                        visited.Add(neighbor);
                        queue.Enqueue(neighbor);
                    }
                }
            }
            return false;
        }

        private void ApplyBuff()
        {
            Vector2 center = pos.ToVector2() * 16;
            int buffType = 0;
            if (Tier == 1) buffType = ModContent.BuffType<ShieldBuffTier1>();
            if (Tier == 2) buffType = ModContent.BuffType<ShieldBuffTier2>();
            if (Tier == 3) buffType = ModContent.BuffType<ShieldBuffTier3>();

            for (int i = 0; i < Main.maxPlayers; i++)
            {
                Player player = Main.player[i];
                if (player.active && !player.dead && Vector2.Distance(player.Center, center) < Range)
                {
                    if (Tier == 1 && (player.HasBuff(ModContent.BuffType<ShieldBuffTier2>()) || player.HasBuff(ModContent.BuffType<ShieldBuffTier3>()))) return;
                    if (Tier == 2 && player.HasBuff(ModContent.BuffType<ShieldBuffTier3>())) return;
                    player.AddBuff(buffType, 2);
                    
                }
            }
        }
    }

    
    public class Tier1Shield : ShieldDevice // медный щит 
    {
        public Tier1Shield(Point16 pos) : base(pos, "Copper Shield", 8f, 1, 400f) { }
    }

    
    public class Tier2Shield : ShieldDevice // железный щит
    {
        public Tier2Shield(Point16 pos) : base(pos, "Iron Shield", 25f, 2, 800f) { }
    }

    public class Tier3Shield : ShieldDevice // адамантитовый щит
    {
        public Tier3Shield(Point16 pos) : base(pos, "Adamantite Shield", 60f, 3, 1600f) { }
    }


    public class ScreenDevice : Device // монитор для отображения статистики сети
    {
        public ScreenDevice(Point16 pos) : base(-5, pos, "Energy Monitor") { }

        public override void Update()
        {
            Lighting.AddLight(new Vector2(pos.X * 16 + 32, pos.Y * 16 + 24), 0.15f, 0.35f, 0.6f);
        }

        public void ShowStats()
        {
            float totalGen = 0;
            float totalCons = 0;
            float currentStored = 0;
            float maxStored = 0;

            var connectedDevices = allConected();

            foreach (var device in connectedDevices)
            {
                if (device.power > 0)
                    totalGen += device.power;
                else if (device.power < 0)
                    totalCons += Math.Abs(device.power);

                if (device is BatteryDevice bat)
                {
                    currentStored += bat.storedEnergy;
                    maxStored += bat.maxCapacity;
                }
            }

            float net = totalGen - totalCons;
            float percent = maxStored > 0 ? (currentStored / maxStored) * 100f : 0;
            string sign = net > 0 ? "+" : "";
            Vector2 basePos = new Vector2(pos.X * 16 + 32, pos.Y * 16 + 8);
            Color statusColor = net >= 0 ? Color.LimeGreen : Color.OrangeRed;
            CombatText.NewText(new Rectangle((int)basePos.X, (int)basePos.Y - 20, 1, 1), Color.Cyan, $"GEN: +{totalGen:F1} | CONS: -{totalCons:F1}", false, false);
            CombatText.NewText(new Rectangle((int)basePos.X, (int)basePos.Y, 1, 1), statusColor, $"NET: {sign}{net:F1} E/s", false, false);
            CombatText.NewText(new Rectangle((int)basePos.X, (int)basePos.Y + 20, 1, 1), Color.Yellow, $"STORE: {currentStored:F0}/{maxStored:F0} ({percent:F1}%)", false, false);
        }

        
    }

    public class PoleDevice : Device // электрический столб для передачи энергии на дальние расстояния
    {
        public PoleDevice(Point16 pos) : base(0, pos, "Электрический столб") { }

        
    }


    public class SwitchDevice : Device // выключатель для отключения устройств от сети
    {
        public bool Enabled = true;

        public SwitchDevice(Point16 pos) : base(0, pos, "Выключатель") { }

        public void Toggle()
        {
            Enabled = !Enabled;

            Terraria.Audio.SoundEngine.PlaySound(Enabled ? SoundID.Mech : SoundID.Mech, pos.ToVector2() * 16);
        }
    }


    public class VacuumDevice : Device // устройство для всасывания предметов в сундук
    {
        public VacuumDevice(Point16 pos) : base(-10, pos, "Vacuum") { }

        public override void Update()
        {
            Tile tile = Main.tile[pos.X, pos.Y];
            if (tile == null || !tile.HasTile || tile.TileFrameY >= 36 || netPower() < 0) return;

            bool isRight = (tile.TileFrameX / 36) == 1;
            Vector2 center = pos.ToVector2() * 16 + new Vector2(16, 16);

            for (int i = 0; i < Main.maxItems; i++)
            {
                Item item = Main.item[i];
                if (!item.active || item.noGrabDelay > 0) continue;

                if (Vector2.Distance(item.Center, center) < 400f)
                {
                    item.velocity = (center - item.Center).SafeNormalize(Vector2.Zero) * 15f;

                    if (Vector2.Distance(item.Center, center) < 16f)
                    {
                        int targetX = isRight ? pos.X + 2 : pos.X - 2;
                        int chestIndex = Chest.FindChest(targetX, pos.Y);
                        if (chestIndex == -1) chestIndex = Chest.FindChest(targetX, pos.Y + 1);

                        if (chestIndex != -1 && TryPutInChest(Main.chest[chestIndex], item))
                        {
                            for (int d = 0; d < 5; d++)
                                Dust.NewDust(item.position, item.width, item.height, DustID.Electric);

                            item.active = false;
                            if (Main.netMode != NetmodeID.SinglePlayer)
                                NetMessage.SendData(MessageID.SyncItem, -1, -1, null, i);
                            return;
                        }
                    }
                }
            }
        }

        private bool TryPutInChest(Chest chest, Item item)
        {
            for (int i = 0; i < 40; i++)
            {
                if (chest.item[i].type == item.type && chest.item[i].stack < chest.item[i].maxStack)
                {
                    int space = chest.item[i].maxStack - chest.item[i].stack;
                    int transfer = Math.Min(space, item.stack);
                    chest.item[i].stack += transfer;
                    item.stack -= transfer;
                    if (item.stack <= 0) return true;
                }
            }
            for (int i = 0; i < 40; i++)
            {
                if (chest.item[i].type == ItemID.None)
                {
                    chest.item[i] = item.Clone();
                    item.stack = 0;
                    return true;
                }
            }
            return false;
        }
    }





    public abstract class TurretDevice : Device // базовый класс для всех турелей
    {
        public abstract float Range { get; } // даьлность
        public abstract int FireRate { get; } // время между выстрелами в тиках (60 тик = 1 секунда)
        public abstract int Damage { get; } // урон
        public abstract int ProjectileType { get; } 

        public virtual int BeamDustType => DustID.Torch; // тип частиц для луча
        public virtual Color BeamColor => Color.White; // цвет луча
        public virtual float BeamWidth => 1f;        // Ширина луча 
        public virtual float BeamDensity => 3f;     // плотность частиц в луче
        public virtual bool HasCore => true;         // Рисовать ли светлое ядро внутри луча

        public virtual bool SpawnSparks => false;    // есть ли искры вдоль луча
        public virtual int SparkDustType => DustID.GemRuby; // тип частиц для искр вдоль луча

        public virtual int HitDustCount => 8; // количество частиц при попадании в цель
        public virtual SoundStyle ShootSound => SoundID.Item91; // звук выстрела

        public virtual bool SpawnMuzzleSparks => true;  // Искры из дула
        public virtual int MuzzleSparkDustType => DustID.Smoke; // тип частиц для искр из дула
        public virtual int MuzzleSparkCount => 5;      // Количество искр из дула
        public virtual float MuzzleSparkSpeed => 3f;   // Скорость искр из дула

        private int shootTimer = 0;
        public TurretDevice(Point16 pos, string name) : base(-5, pos, name) { }

        public override void Update()
        {
            if (netPower() < 0) return;

            Tile tile = Main.tile[pos.X, pos.Y];
            if (tile == null || !tile.HasTile || tile.TileFrameX >= 36) return;

            shootTimer++;
            if (shootTimer >= FireRate)
            {
                NPC target = FindTarget();
                if (target != null)
                {
                    Vector2 origin = pos.ToVector2() * 16 + new Vector2(16, 8);
                    if (Collision.CanHitLine(origin, 1, 1, target.position, target.width, target.height))
                    {
                        PerformAdvancedBeam(origin, target);
                        shootTimer = 0;
                    }
                }
            }
        }

        private void PerformAdvancedBeam(Vector2 start, NPC target)
        {
            Vector2 end = target.Center;
            Vector2 diff = end - start;
            float dist = diff.Length();
            diff.Normalize();

            if (SpawnMuzzleSparks)
            {
                for (int i = 0; i < MuzzleSparkCount; i++)
                {
                    Vector2 sparkVel = diff.RotatedByRandom(0.5f) * Main.rand.NextFloat(MuzzleSparkSpeed * 0.5f, MuzzleSparkSpeed);

                    Dust spark = Dust.NewDustPerfect(start, MuzzleSparkDustType, sparkVel);
                    spark.noGravity = false; 
                    spark.scale = Main.rand.NextFloat(0.6f, 1f);
                    spark.velocity *= 1.2f; 
                }
            }

            NPC.HitInfo hit = target.CalculateHitInfo(Damage, 1, false, 0);
            target.StrikeNPC(hit);
            if (Main.netMode != NetmodeID.SinglePlayer) NetMessage.SendStrikeNPC(target, hit);

            for (float i = 0; i < dist; i += BeamDensity)
            {
                Vector2 spawnPos = start + diff * i;
                Vector2 finalPos = spawnPos + Main.rand.NextVector2Circular(BeamWidth, BeamWidth);

                Dust d = Dust.NewDustPerfect(finalPos, BeamDustType, Vector2.Zero, 100, BeamColor, 1.2f);
                d.noGravity = true;

                if (HasCore && Main.rand.NextBool(2))
                {
                    Dust core = Dust.NewDustPerfect(spawnPos, DustID.SilverCoin, Vector2.Zero, 100, Color.White, 0.5f);
                    core.noGravity = true;
                }

                if (SpawnSparks && Main.rand.NextBool(12))
                {
                    Dust spark = Dust.NewDustPerfect(spawnPos, SparkDustType, new Vector2(Main.rand.NextFloat(-1f, 1f), Main.rand.NextFloat(-2f, 0)));
                    spark.noGravity = false;
                }
            }

            for (int k = 0; k < HitDustCount; k++)
            {
                Dust d = Dust.NewDustPerfect(end, BeamDustType, Main.rand.NextVector2Circular(4, 4), 100, BeamColor, 1.3f);
                d.noGravity = Main.rand.NextBool();
            }

            SoundEngine.PlaySound(ShootSound, start);
        }

        private NPC FindTarget()
        {
            NPC closest = null;
            float closestDist = Range;

            foreach (NPC npc in Main.npc)
            {
                if (npc.active && !npc.friendly && npc.lifeMax > 5 && !npc.dontTakeDamage && !npc.boss)
                {
                    float dist = Vector2.Distance(npc.Center, pos.ToVector2() * 16);
                    if (dist < closestDist)
                    {
                        closestDist = dist;
                        closest = npc;
                    }
                }
            }
            return closest;
        }
    }

    public class TurretTier1 : TurretDevice 
    {
        public TurretTier1(Point16 pos) : base(pos, "Tesla Turret") { }
        public override float Range => 700f;
        public override int FireRate => 60;
        public override int Damage => 23;
        public override int ProjectileType => 466; 

        public override int BeamDustType => DustID.Torch;
        public override float BeamWidth => 2f;        
        public override float BeamDensity => 2f;      
        public override bool HasCore => false;
        public override bool SpawnSparks => true;     
        public override int SparkDustType => DustID.Torch;
        public override int HitDustCount => 10;
        public override bool SpawnMuzzleSparks => true;   
        public override int MuzzleSparkDustType => DustID.Smoke;
        public override int MuzzleSparkCount => 50;
        public override float MuzzleSparkSpeed => 2f;
        public override SoundStyle ShootSound => SoundID.Item11;
    }

    public class TurretTier2 : TurretDevice
    {
        public TurretTier2(Point16 pos) : base(pos, "Tesla Turret") { }
        public override float Range => 800f;
        public override int FireRate => 30;
        public override int Damage => 31;
        public override int ProjectileType => 466; 

        public override int BeamDustType => DustID.JungleTorch;
        public override float BeamWidth => 4f;      
        public override float BeamDensity => 2f;  
        public override bool HasCore => false;
        public override bool SpawnSparks => true;    
        public override int SparkDustType => DustID.Poisoned;
        public override int HitDustCount => base.HitDustCount;
        public override bool SpawnMuzzleSparks => true;   
        public override int MuzzleSparkDustType => DustID.JungleTorch;
        public override int MuzzleSparkCount => 10;
        public override float MuzzleSparkSpeed => 5f;
        public override SoundStyle ShootSound => SoundID.Item38;
    }

    
    public class TurretTier3 : TurretDevice
    {
        public TurretTier3(Point16 pos) : base(pos, "Tesla Turret") { }
        public override float Range => 250f;
        public override int FireRate => 50;
        public override int Damage => 97;
        public override int ProjectileType => 466;

        public override int BeamDustType => DustID.Electric;
        public override float BeamWidth => 2f;       
        public override float BeamDensity => 1f;     
        public override bool HasCore => true;
        public override bool SpawnSparks => true;    
        public override int SparkDustType => DustID.Electric;
        public override int HitDustCount => 20;
        public override bool SpawnMuzzleSparks => true; 
        public override int MuzzleSparkDustType => DustID.LastPrism;
        public override int MuzzleSparkCount => 100;
        public override float MuzzleSparkSpeed => 5f;
        public override SoundStyle ShootSound => SoundID.Item122;
    }

    public class TurretTier4 : TurretDevice
    {
        public TurretTier4(Point16 pos) : base(pos, "Tesla Turret") { }
        public override float Range => 1200f;
        public override int FireRate => 60;
        public override int Damage => 211;
        public override int ProjectileType => 466; 

        public override int BeamDustType => DustID.LifeDrain;
        public override float BeamWidth => 1f;        
        public override float BeamDensity => 1f;      
        public override bool HasCore => false;
        public override bool SpawnSparks => false;     
        public override int SparkDustType => DustID.LifeCrystal;
        public override int HitDustCount => 100;
        public override bool SpawnMuzzleSparks => true;   
        public override int MuzzleSparkDustType => DustID.LifeDrain;
        public override int MuzzleSparkCount => 100;
        public override float MuzzleSparkSpeed => 5f;
        public override SoundStyle ShootSound => SoundID.Item5;
    }


}