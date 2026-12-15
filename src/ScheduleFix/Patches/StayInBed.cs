using System;
using System.Runtime.CompilerServices;
using HarmonyLib;
using Model;

namespace ScheduleFix.Patches
{
    /// <summary>
    /// Settings.StayInBedUntilSleepEnds (on by default). The game ends sleep the moment
    /// rest reaches 100%, even mid-way through the Sleeping hours. This postfix on
    /// SleepBehavior.Process turns that "completed" back into "still sleeping" until the hours end,
    /// unless the player has queued an order for the mage.
    /// </summary>
    [HarmonyPatch(typeof(SleepBehavior), nameof(SleepBehavior.Process))]
    internal static class StayInBed
    {
        private static void Postfix(SleepBehavior __instance, ref BehaviorStatus __result)
        {
            if (!__result.IsCompleted() || !Settings.Enabled.Value
                || !Settings.StayInBedUntilSleepEnds.Value || !Settings.BlockDuringSleeping.Value)
                return;
            try
            {
                if (ShouldKeepSleeping(__instance))
                    __result = BehaviorStatus.Processing;
            }
            catch (Exception e)
            {
                Plugin.ReportErrorOnce(nameof(StayInBed), e);
            }
        }

        // Kept out of line so that a missing game member fails here, inside the try above (see README).
        [MethodImpl(MethodImplOptions.NoInlining)]
        private static bool ShouldKeepSleeping(SleepBehavior sleep)
        {
            var mage = sleep.AssignedWorker;
            if (sleep.BedEntity == null || !ScheduleRules.IsMage(mage))
                return false;
            if (mage.TryGetComponent<PlayerErrandComponent>(out var orders) && orders.Count() > 0)
                return false;
            // Same cached answer the other patches use (the game's own IsActiveForWorker re-walks every schedule).
            return ScheduleRules.CurrentBlock(mage) == ScheduleType.Sleeping && ScheduleRules.ShouldStayOffWork(mage);
        }
    }
}
