using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using MFM.Content.Tiles;

namespace MFM.Content.Items
{
    public class SolarPanel : ModItem // солнечная панель
    {
        public override void SetDefaults()
        {
            Item.width = 24;
            Item.height = 24;
            Item.maxStack = 99;
            Item.useTurn = true;
            Item.autoReuse = true;
            Item.useAnimation = 15;
            Item.useTime = 10;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.consumable = true;
            Item.value = Item.sellPrice(0, 2, 0, 0);
            Item.rare = ItemRarityID.Orange;

            Item.createTile = ModContent.TileType<Content.Tiles.SolarPanel>();
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.Glass, 15)
                .AddIngredient(ItemID.CopperBar, 5)
                .AddTile(TileID.Anvils)
                .Register();
        }
    }
}