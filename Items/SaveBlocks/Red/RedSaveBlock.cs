using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ObjectData;

namespace SaveBlocks.Items.SaveBlocks.Red
{
    public class RedSaveBlock : ModTile
    {
        public override void SetStaticDefaults()
        {
            Main.tileSolid[Type] = false;
            Main.tileMergeDirt[Type] = false;
            Main.tileBlockLight[Type] = false;
            Main.tileLighted[Type] = true;
            //AddMapEntry(new Color(200, 200, 200));
            Main.tileLavaDeath[Type] = true;
            Main.tileWaterDeath[Type] = true;
            TileObjectData.newTile.FullCopyFrom(TileObjectData.Style1x1);
            TileObjectData.newTile.Width = 1;
            TileObjectData.newTile.Height = 1;
            TileObjectData.addTile(Type);
        }
    }

    internal class RedSaveBlockItem: ModItem
    {
        public override void SetDefaults()
        {
            Item.CloneDefaults(ItemID.DirtBlock);
            Item.createTile = ModContent.TileType<RedSaveBlock>();
        }

        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe();
            recipe.AddIngredient(ItemID.DirtBlock, 1);
            recipe.Register();
        }
    }
}
