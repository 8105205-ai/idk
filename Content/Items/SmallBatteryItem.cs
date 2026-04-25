using Terraria.ID;
using Terraria.ModLoader;
using MFM.Content.Tiles;

namespace MFM.Content.Items
{
    public class SmallBatteryItem : ModItem
    {
        public override void SetDefaults()
        {
            // Указываем, какой тайл ставит предмет
            Item.DefaultToPlaceableTile(ModContent.TileType<SmallBatteryTile>());
            Item.width = 16;
            Item.height = 16;
            Item.value = 1000; // Цена покупки/продажи
            Item.rare = ItemRarityID.White; // Белая редкость (начало игры)
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddRecipeGroup(RecipeGroupID.IronBar, 5) // 5 любого железа
                .AddIngredient(ItemID.CopperBar, 2)       // 2 меди
                .AddTile(TileID.Anvils)                  // На наковальне
                .Register();
        }
    }
}