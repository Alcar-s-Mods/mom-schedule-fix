using System;
using System.Runtime.CompilerServices;
using HarmonyLib;
using Model;

namespace ScheduleFix.Patches
{
    /// <summary>
    /// The core fix. The game offers ordinary work errands at any hour; only classes, lectures and
    /// dining check the schedule. This postfix on BaseErrandComponent.BaseIsAvailable reports an
    /// ordinary work errand as unavailable to a mage whose current hour is Sleeping, Eating or
    /// Recreation (each can be switched off in the settings), so they fall back to the game's idle.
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

        // Kept out of line so that a missing game member fails here, inside the try above (see README).
        [MethodImpl(MethodImplOptions.NoInlining)]
        private static bool ShouldBlock(BaseErrandComponent errand, Entity worker, JobTypePriority jobTypePriority)
        {
            // Cheapest test first: outside blocked hours (most of the day) this is one cached lookup.
            if (!ScheduleRules.ShouldStayOffWork(worker))
                return false;
            if (!IsOrdinaryWork(errand) || worker.HasComponent<DraftedComponent>())
                return false;
            if (IsEmergencyForThisMage(errand, jobTypePriority))
                return false;

            if (Settings.DebugLogging.Value) // build the string only when it will be logged
                Plugin.Log.LogDebug($"Blocked {errand.GetType().Name} for entity {worker.EntityId} during {ScheduleRules.CurrentBlock(worker)}.");
            return true;
        }

        /// <summary>
        /// A plain job: default priority, scheduled as "Tasks", satisfies no need, not a system
        /// emergency and not combat. Sleeping, eating, recreation, classes, breaks and emergencies all fail this.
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
        /// The two ways the player marks work as an emergency. The game ranks both above a scheduled
        /// need (ErrandUtils sort keys 4 and 5), so they wake a sleeping mage in vanilla and must here too:
        /// the mage's own priority for this job type set to Emergency, or the job's target (or its
        /// placemarker) given the emergency priority, as on a Fog Incarnation hunt.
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
