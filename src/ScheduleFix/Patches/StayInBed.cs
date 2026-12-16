using System;
using System.Runtime.CompilerServices;
using HarmonyLib;
using Model;

namespace ScheduleFix.Patches
{
    /// <summary>
    /// Postfix on SleepBehavior.Process (Settings.StayInBedUntilSleepEnds): while the Sleeping hours
    /// last, a completed sleep stays in progress, unless the player has queued an order for the mage.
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

        [MethodImpl(MethodImplOptions.NoInlining)]
        private static bool ShouldKeepSleeping(SleepBehavior sleep)
        {
            var mage = sleep.AssignedWorker;
            if (sleep.BedEntity == null || !ScheduleRules.IsMage(mage))
                return false;
            if (mage.TryGetComponent<PlayerErrandComponent>(out var orders) && orders.Count() > 0)
                return false;
            // Cached answer shared with the other patches.
            return ScheduleRules.CurrentBlock(mage) == ScheduleType.Sleeping && ScheduleRules.ShouldStayOffWork(mage);
        }
    }
}
