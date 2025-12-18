using HarmonyLib;
using RimWorld;
using Verse;

namespace CelphInfiniteDurability
{
    [StaticConstructorOnStartup]
    internal static class HarmonyInit
    {
        public static bool hasRestoredOnLoad = false;
        
        static HarmonyInit()
        {
            new Harmony("celph.infinitedurability").PatchAll();
        }
    }
    
    /// <summary>
    /// Patches GameComponentUtility.GameComponentTick to restore apparel once after game loads
    /// </summary>
    [HarmonyPatch(typeof(GameComponentUtility), "GameComponentTick")]
    public static class GameComponentUtility_Tick_Patch
    {
        public static void Postfix()
        {
            // Only run once after game loads
            if (HarmonyInit.hasRestoredOnLoad)
                return;
                
            if (Current.Game == null || Current.Game.Maps == null)
                return;
            
            // Check if we have any maps loaded (game is ready)
            bool hasMaps = false;
            foreach (var map in Current.Game.Maps)
            {
                if (map != null && map.mapPawns != null)
                {
                    hasMaps = true;
                    break;
                }
            }
            
            if (!hasMaps)
                return;
            
            // Mark as done and restore
            HarmonyInit.hasRestoredOnLoad = true;
            RestoreAllApparel();
        }
        
        private static void RestoreAllApparel()
        {
            if (Current.Game == null || Current.Game.Maps == null)
                return;
            
            foreach (var map in Current.Game.Maps)
            {
                if (map == null || map.mapPawns == null)
                    continue;
                    
                // Check all pawns on the map
                foreach (var pawn in map.mapPawns.AllPawnsSpawned)
                {
                    if (pawn == null || pawn.apparel == null)
                        continue;
                    
                    // Only restore for player-controlled pawns
                    if (!pawn.IsColonist && !pawn.IsColonyMechPlayerControlled && 
                        !pawn.IsColonySubhumanPlayerControlled)
                        continue;
                    
                    // Restore all worn apparel
                    if (pawn.apparel.WornApparel != null)
                    {
                        foreach (var apparel in pawn.apparel.WornApparel)
                        {
                            if (apparel != null && apparel.def.useHitPoints && 
                                apparel.HitPoints < apparel.MaxHitPoints)
                            {
                                apparel.HitPoints = apparel.MaxHitPoints;
                            }
                        }
                    }
                }
            }
        }
    }
}

