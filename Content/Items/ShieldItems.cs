using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using MFM.Content.Tiles;

namespace MFM.Content.Items
{
    // щиты
    public class Tier1ShieldItem : ModItem
    {
        public override void SetDefaults()
        {
            Item.DefaultToPlaceableTile(ModContent.TileType<Tier1ShieldTile>());
            Item.width = 24;
            Item.height = 24;
            Item.value = Item.buyPrice(0, 1, 0, 0); 
            Item.rare = ItemRarityID.Blue;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.CopperBar, 10) 
                .AddIngredient(ItemID.Chain, 5)      
                .AddTile(TileID.Anvils)
                .Register();
        }
    }

    public class Tier2ShieldItem : ModItem
    {
        public override void SetDefaults()
        {
            Item.DefaultToPlaceableTile(ModContent.TileType<Tier2ShieldTile>());
            Item.width = 28;
            Item.height = 28;
            Item.value = Item.buyPrice(0, 5, 0, 0); 
            Item.rare = ItemRarityID.Green;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.IronBar, 15)   
                .AddIngredient(ItemID.GoldBar, 5)    
                .AddIngredient(ItemID.Wire, 10)      
                .AddTile(TileID.Anvils)
                .Register();
        }
    }

    public class Tier3ShieldItem : ModItem
    {
        public override void SetDefaults()
        {
            Item.DefaultToPlaceableTile(ModContent.TileType<Tier3ShieldTile>());
            Item.width = 32;
            Item.height = 32;
            Item.value = Item.buyPrice(0, 20, 0, 0); 
            Item.rare = ItemRarityID.LightRed;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.AdamantiteBar, 12) 
                .AddIngredient(ItemID.SoulofLight, 5)    
                .AddIngredient(ItemID.Wire, 30)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}