using MFM.Content.Tiles;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace MFM.Content.Items
{
    public class LargeBatteryItem : ModItem // большая батарея
    {
        public override void SetDefaults()
        {
            Item.DefaultToPlaceableTile(ModContent.TileType<LargeBatteryTile>());
            Item.width = 32;
            Item.height = 32;
            Item.value = 50000;
            Item.rare = ItemRarityID.LightRed; 
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.HallowedBar, 12) 
                .AddIngredient(ItemID.Wire, 50)        
                .AddTile(TileID.MythrilAnvil)        
                .Register();
        }
    }
}