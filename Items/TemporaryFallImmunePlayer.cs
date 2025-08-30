using Terraria;
using Terraria.ModLoader;

public class TemporaryFallImmunePlayer : ModPlayer
{
    private int fallImmuneTimer = 0;

    public void GrantFallImmunity(int ticks)
    {
        fallImmuneTimer = ticks;
    }

    public override void ResetEffects()
    {
        if (fallImmuneTimer > 0)
        {
            Player.noFallDmg = true;
            fallImmuneTimer--;
        }
    }
}
