using MFM.Content.Tiles;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace MFM.Content.Items
{
    public class ScreenItem : ModItem // экран для информации
    {
        public override void SetDefaults()
        {
            Item.DefaultToPlaceableTile(ModContent.TileType<ScreenTile>());
            Item.width = 28;
            Item.height = 14;
            Item.value = Item.buyPrice(0, 2, 0, 0);
            Item.rare = ItemRarityID.Green;
            Item.maxStack = 99;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.Glass, 5)
                .AddIngredient(ItemID.Wire, 10)
                .AddIngredient(ItemID.CopperBar, 2)
                .AddTile(TileID.Anvils)
                .Register();
        }
    }
}
