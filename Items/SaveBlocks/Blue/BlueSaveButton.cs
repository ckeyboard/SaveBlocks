using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.DataStructures;
using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;

namespace SaveBlocks.Items.SaveBlocks.Blue
{
    public class BlueSaveButton : ModItem
    {
        public override void SetDefaults()
        {
            Item.width = 32;
            Item.height = 32;
            Item.useTime = 30;
            Item.useAnimation = 30;
            Item.rare = ItemRarityID.White;
            Item.useStyle = ItemUseStyleID.HoldUp;
            Item.useAmmo = ItemID.RecallPotion;
        }

        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe();
            recipe.AddIngredient(ItemID.DirtBlock, 1);
            recipe.Register();
        }

        public override bool CanUseItem(Player player)
        {
            // Check all active NPCs, vanilla or modded
            for (int i = 0; i < Main.maxNPCs; i++)
            {
                NPC npc = Main.npc[i];
                if (npc.active && npc.boss)
                {
                    if (Main.myPlayer == player.whoAmI)
                    {
                        string bossName = npc.FullName ?? "a boss";
                        Main.NewText($"You cannot use this item while {bossName} is alive!", 255, 0, 0);
                    }
                    return false; // prevent usage
                }
            }

            return true; // no bosses alive, allow usage
        }

        public override bool? UseItem(Player player) {
            Vector2? save_block_location = SearchSaveBlock();
            if (save_block_location != null && ConsumeRecallPotion(player)) {
                player.noFallDmg = true;
                player.GetModPlayer<TemporaryFallImmunePlayer>().GrantFallImmunity(60);
                player.Center = (Vector2)save_block_location;
            }
            return (player.whoAmI == Main.myPlayer); // && (Main.netMode == NetmodeID.??);
        }

        private Vector2? SearchSaveBlock() {
            for (int x = 50; x < Main.maxTilesX - 50; x++)
            {
                for (int y = 50; y < Main.maxTilesY - 50; y++)
                {
                    Tile tile = Main.tile[x, y];
                    if (tile != null && tile.HasTile && tile.TileType == ModContent.TileType<BlueSaveBlock>())
                    {
                        return new Vector2(x * 16 + 8, y * 16 + 8 - 16);
                    }
                }
            }
            return null;
        }

        private bool ConsumeRecallPotion(Player player) {
            // Try to find a Recall Potion in the inventory
            for (int i = 0; i < player.inventory.Length; i++)
            {
                Item item = player.inventory[i];
                if (item != null && item.type == ItemID.RecallPotion && item.stack > 0)
                {
                    item.stack--; // consume one potion
                    if (item.stack <= 0)
                        item.TurnToAir(); // remove item if stack reaches 0
                    // Main.NewText("Consumed a Recall Potion!");
                    return true; // successfully used
                }
            }
            return false;
        }
    }
}
