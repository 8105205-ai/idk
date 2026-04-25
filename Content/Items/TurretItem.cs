using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace MFM.Content.Items
{
    public abstract class TurretItemBase : ModItem // турели
    {
        public abstract int TileToPlace { get; }
        public abstract int Rarity { get; }
        public abstract int Value { get; }

        public override void SetDefaults()
        {
            Item.width = 28;
            Item.height = 28;
            Item.maxStack = 99;
            Item.useTurn = true;
            Item.autoReuse = true;
            Item.useAnimation = 15;
            Item.useTime = 10;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.consumable = true;
            Item.createTile = TileToPlace;
            Item.rare = Rarity;
            Item.value = Value;
        }
    }

    public class TurretItem1 : TurretItemBase
    {
        public override int TileToPlace => ModContent.TileType<Tiles.TurretTile1>();
        public override int Rarity => ItemRarityID.White;
        public override int Value => Item.buyPrice(0, 1);
    }

    public class TurretItem2 : TurretItemBase
    {
        public override int TileToPlace => ModContent.TileType<Tiles.TurretTile2>();
        public override int Rarity => ItemRarityID.Green;
        public override int Value => Item.buyPrice(0, 5);
    }

    public class TurretItem3 : TurretItemBase
    {
        public override int TileToPlace => ModContent.TileType<Tiles.TurretTile3>();
        public override int Rarity => ItemRarityID.Orange;
        public override int Value => Item.buyPrice(0, 15);
    }

    public class TurretItem4 : TurretItemBase
    {
        public override int TileToPlace => ModContent.TileType<Tiles.TurretTile4>();
        public override int Rarity => ItemRarityID.LightPurple;
        public override int Value => Item.buyPrice(0, 50);
    }
}