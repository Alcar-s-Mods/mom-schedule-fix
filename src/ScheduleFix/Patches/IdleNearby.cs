using System;
using System.Runtime.CompilerServices;
using HarmonyLib;
using Model;

namespace ScheduleFix.Patches
{
    /// <summary>
    /// Keeps idle mages close during a blocked hour. The game's idle wandering can pick a spot
    /// anywhere on the map; this prefix on the private IdleBehavior.Move picks a spot inside the
    /// current room (IdleMode.SameArea) or inside the room with the mage's own bed (IdleMode.Bedroom).
    /// When there is no such room or no free spot, the game's own movement runs.
    /// </summary>
    [HarmonyPatch(typeof(IdleBehavior), "Move", typeof(Simulation), typeof(BehaviorStackComponent), typeof(Cell))]
    internal static class IdleNearby
    {
        // The game's own idle code looks at heights 0..7 within a room.
        private const int RoomHeightCells = 8;

        /// <returns>true to run the game's own Move, false when this patch already chose a spot.</returns>
        private static bool Prefix(IdleBehavior __instance, Simulation simulation, BehaviorStackComponent behaviorComponent,
            Cell workerCell, ref BehaviorStatus __result)
        {
            if (Settings.Idle.Value == IdleMode.GameDefault || simulation == null || workerCell == null)
                return true;
            try
            {
                return !TryMoveNearby(__instance, simulation, behaviorComponent, workerCell, ref __result);
            }
            catch (Exception e)
            {
                Plugin.ReportErrorOnce(nameof(IdleNearby), e);
                return true;
            }
        }

        // Kept out of line so that a missing game member fails here, inside the try above (see README).
        [MethodImpl(MethodImplOptions.NoInlining)]
        private static bool TryMoveNearby(IdleBehavior idle, Simulation simulation, BehaviorStackComponent behaviorComponent,
            Cell workerCell, ref BehaviorStatus result)
        {
            var mage = idle.AssignedWorker;
            if (mage == null || mage.HasComponent<CapturedComponent>() || !ScheduleRules.ShouldStayOffWork(mage))
                return false;

            Room currentRoom = RoomUtils.FindRoom(workerCell);
            Room targetRoom = ChooseRoom(mage, currentRoom);
            if (targetRoom == null)
                return false;

            Cell spot = FindFreeSpot(simulation, mage, targetRoom, workerCell);
            if (spot == null)
                return false;

            // Walking to another room is a real trip; the game also waits for those to finish.
            bool walkingElsewhere = !ReferenceEquals(targetRoom, currentRoom);
            var flags = PathToBehavior.Flags.SetFacingAfterMove;
            if (walkingElsewhere)
                flags |= PathToBehavior.Flags.WaitForCompletion;

            result = behaviorComponent.AddSubBehavior(new PathToBehavior(new Voxel(spot.IntPosition), flags, idle));
            if (Settings.DebugLogging.Value)
                Plugin.Log.LogDebug($"Idle spot for entity {mage.EntityId}: {(walkingElsewhere ? "walking to bedroom" : "same room")}.");
            return true;
        }

        private static Room ChooseRoom(Entity mage, Room currentRoom)
        {
            if (Settings.Idle.Value == IdleMode.Bedroom
                && SleepUtils.TryGetBedAssignedToWorker(mage, out var bed)
                && bed?.Entity != null)
            {
                var bedroom = RoomUtils.FindRoom(bed.Entity);
                if (bedroom != null)
                    return bedroom;
            }
            return currentRoom;
        }

        /// <summary>A random walkable, unclaimed cell in the room that the mage can reach.</summary>
        private static Cell FindFreeSpot(Simulation simulation, Entity mage, Room room, Cell workerCell)
        {
            if (room.XYCoords == null || room.XYCoords.Count == 0 || VoxelGrid.Instance == null)
                return null;

            var pathingKey = simulation.PathingManager.GetPathingLookupKey(mage);
            int[] heights = simulation.Random.NextShuffledIndices(RoomHeightCells);
            foreach (int i in simulation.Random.NextShuffledIndices(room.XYCoords.Count))
            {
                var xy = room.XYCoords[i];
                foreach (int z in heights)
                {
                    var cell = VoxelGrid.Instance.GetCell(xy.X, xy.Y, z);
                    if (cell != null && cell != workerCell
                        && cell.HasPathing && !cell.HasExtraPathing && cell.IsAvailable
                        && simulation.PathingManager.CanPathBetweenCells(pathingKey, workerCell, cell))
                        return cell;
                }
            }
            return null;
        }
    }
}
