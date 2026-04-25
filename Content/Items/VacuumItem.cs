using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace MFM.Content.Items
{
    public class VacuumItem : ModItem // магнит предмет
    {
        public override void SetDefaults()
        {
            Item.width = 32;
            Item.height = 32;
            Item.maxStack = 99;
            Item.useTurn = true;
            Item.autoReuse = true;
            Item.useAnimation = 15;
            Item.useTime = 10;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.consumable = true;
            Item.value = Item.sellPrice(0, 2, 0, 0);
            Item.rare = ItemRarityID.LightPurple;

            Item.createTile = ModContent.TileType<Tiles.VacuumTile>();
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.IronBar, 10)
                .AddIngredient(ItemID.SoulofLight, 5) 
                .AddTile(TileID.Anvils)
                .Register();
        }
    }
}