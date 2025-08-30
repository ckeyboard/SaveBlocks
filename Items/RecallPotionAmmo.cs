using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

public class RecallPotionAmmo : GlobalItem
{
    public override void SetDefaults(Item item)
    {
        // Make Recall Potion usable as ammo
        if (item.type == Terraria.ID.ItemID.RecallPotion)
        {
            item.ammo = item.type; // now it's valid ammo
        }
    }
}
