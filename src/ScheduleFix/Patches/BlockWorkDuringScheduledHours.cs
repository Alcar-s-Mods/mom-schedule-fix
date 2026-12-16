using System;
using System.Runtime.CompilerServices;
using HarmonyLib;
using Model;

namespace ScheduleFix.Patches
{
    /// <summary>
    /// Postfix on BaseErrandComponent.BaseIsAvailable: reports an ordinary work errand as unavailable
    /// to a mage whose current hour is a blocked one (Sleeping, Eating or Recreation, per the settings).
    /// </summary>
    [HarmonyPatch(typeof(BaseErrandComponent), nameof(BaseErrandComponent.BaseIsAvailable))]
    internal static class BlockWorkDuringScheduledHours
    {
        private static void Postfix(BaseErrandComponent __instance, Entity worker, JobTypePriority jobTypePriority, bool playerOrder, ref bool __result)
        {
            if (!__result || playerOrder || worker == null)
                return;
            try
            {
                if (ShouldBlock(__instance, worker, jobTypePriority))
                    __result = false;
            }
            catch (Exception e)
            {
                Plugin.ReportErrorOnce(nameof(BlockWorkDuringScheduledHours), e);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private static bool ShouldBlock(BaseErrandComponent errand, Entity worker, JobTypePriority jobTypePriority)
        {
            if (!ScheduleRules.ShouldStayOffWork(worker))
                return false;
            if (!IsOrdinaryWork(errand) || worker.HasComponent<DraftedComponent>())
                return false;
            if (IsEmergencyForThisMage(errand, jobTypePriority))
                return false;

            if (Settings.DebugLogging.Value)
                Plugin.Log.LogDebug($"Blocked {errand.GetType().Name} for entity {worker.EntityId} during {ScheduleRules.CurrentBlock(worker)}.");
            return true;
        }

        /// <summary>
        /// A plain job: default priority, scheduled as "Tasks", satisfies no need, not a system
        /// emergency and not combat.
        /// </summary>
        private static bool IsOrdinaryWork(BaseErrandComponent errand)
        {
            if (errand.Emergency || errand.ErrandScheduleType != ScheduleType.Work)
                return false;
            if (errand.Priority() != ErrandPriority.Default || errand.GetJobType() == JobType.Combat)
                return false;
            var properties = errand.GetBaseProperties();
            return properties == null || properties.SatisfiesNeed == NeedsType.None;
        }

        /// <summary>
        /// True when the player marked this work as an emergency: the mage's priority for the job type
        /// is Emergency, or the job's target (or its placemarker) has the emergency priority.
        /// </summary>
        private static bool IsEmergencyForThisMage(BaseErrandComponent errand, JobTypePriority jobTypePriority)
        {
            if (jobTypePriority == JobTypePriority.Emergency)
                return true;
            if (jobTypePriority == JobTypePriority.Never || errand.IgnoresPlayerPriority())
                return false;
            var target = errand.Entity;
            if (errand is IPlacemarkerCreator creator && creator.Placemarker?.Entity != null)
                target = creator.Placemarker.Entity;
            return target != null
                && target.TryGetComponent<PriorityComponent>(out var priority)
                && priority.Priority == PriorityComponent.EmergencyPriority;
        }
    }
}
