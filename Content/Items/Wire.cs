using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace MFM.Content.Items{

    public class Wire: ModItem // провод
    {
        public override void SetDefaults()
        {
            Item.height = 32;
            Item.width = 32;
            Item.rare = ItemRarityID.White;
            Item.maxStack = 9999;
            Item.consumable = true;
            Item.ammo = Item.type;
            Item.value = Item.sellPrice(silver: 1);
        }

        public override void AddRecipes()
        {
            CreateRecipe().AddIngredient(RecipeGroupID.IronBar, 10).AddIngredient(RecipeGroupID.Wood, 20).AddTile(TileID.Anvils).Register();
        }
    }
}