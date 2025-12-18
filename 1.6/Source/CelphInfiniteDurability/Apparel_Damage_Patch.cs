using HarmonyLib;
using RimWorld;
using Verse;

namespace CelphInfiniteDurability
{
    /// <summary>
    /// Patches Thing.PostApplyDamage to restore HP for player-controlled pawns' apparel.
    /// This ensures apparel never loses durability when worn, regardless of damage source.
    /// </summary>
    [HarmonyPatch(typeof(Thing), "PostApplyDamage")]
    public static class Apparel_Damage_Patch
    {
        public static void Postfix(Thing __instance, DamageInfo dinfo, float totalDamageDealt)
        {
            // Only process if this is apparel
            if (!(__instance is Apparel apparel))
                return;
            
            // Only restore for worn apparel
            if (apparel.Wearer == null)
                return;
            
            Pawn pawn = apparel.Wearer;
            
            // Only restore for player-controlled pawns
            if (!pawn.IsColonist && !pawn.IsColonyMechPlayerControlled && 
                !pawn.IsColonySubhumanPlayerControlled)
                return;
            
            // Only restore if apparel uses hitpoints and took damage
            if (apparel.def.useHitPoints && totalDamageDealt > 0)
            {
                // Restore HP to max
                apparel.HitPoints = apparel.MaxHitPoints;
            }
        }
    }
}

