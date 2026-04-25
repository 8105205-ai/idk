using Terraria;
using Terraria.ModLoader;

namespace MFM.Content.Buffs
{
    // бафф для щита, который дает определенный бонус к защите
    public class ShieldBuffTier1 : ModBuff
    {
        public override void SetStaticDefaults()
        {
            Main.buffNoSave[Type] = true; 
            Main.buffNoTimeDisplay[Type] = false; 
        }

        public override void Update(Player player, ref int buffIndex)
        {
            player.statDefense += 5;
        }
    }
    public class ShieldBuffTier2 : ModBuff
    {
        public override void SetStaticDefaults()
        {
            Main.buffNoSave[Type] = true;
            Main.buffNoTimeDisplay[Type] = false;
        }

        public override void Update(Player player, ref int buffIndex)
        {
            player.statDefense += 12;
        }
    }

    public class ShieldBuffTier3 : ModBuff
    {
        public override void SetStaticDefaults()
        {
            Main.buffNoSave[Type] = true;
            Main.buffNoTimeDisplay[Type] = false;
        }

        public override void Update(Player player, ref int buffIndex)
        {
            player.statDefense += 25;
        }
    }
}