using MFM.Content.Tiles;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace MFM.Content.Items
{
    public class MediumBatteryItem : ModItem // средняя батарея 
    {
        public override void SetDefaults()
        {
            Item.DefaultToPlaceableTile(ModContent.TileType<MediumBatteryTile>());
            Item.width = 24;
            Item.height = 24;
            Item.value = 5000;
            Item.rare = ItemRarityID.Green; 
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.GoldBar, 8)   
                .AddIngredient(ItemID.Glass, 10)   
                .AddTile(TileID.Anvils)
                .Register();
        }
    }
}