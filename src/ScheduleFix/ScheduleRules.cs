using System;
using System.Collections.Generic;
using Model;

namespace ScheduleFix
{
    /// <summary>
    /// Answers "should this mage stay off work right now?". That is the case when the current block
    /// is a blocked one (Sleeping, Eating or Recreation) and, unless the player turned it off, the
    /// next different block is not Tasks or Classes: if work comes next anyway, there is no point
    /// keeping the mage near their bedroom.
    ///
    /// The game's schedule lookup walks every schedule and group on each call, and the errand patch
    /// runs for every errand a mage considers, so the answer is cached per mage for the current sim
    /// frame.
    ///
    /// Threads: the game runs its simulation on a background thread ("Sim Processing Thread"), while
    /// the selected-mage errand panel enumerates errands on Unity's main thread, so the patched
    /// methods can run on both at once. The cache is therefore per thread ([ThreadStatic]); that keeps
    /// the hot path lock-free.
    /// </summary>
    internal static class ScheduleRules
    {
        private const int HoursPerDay = 24;
        // Entries from destroyed or departed mages are never removed one by one; the whole cache is
        // dropped instead once it grows past any realistic school size.
        private const int MaxCacheEntries = 4096;

        private struct CachedAnswer
        {
            public int Frame;
            public ScheduleType Block;
            public bool StayOffWork;
        }

        [ThreadStatic] private static Dictionary<uint, CachedAnswer> t_cache;
        // Loading a save creates a new Simulation whose frame counter and entity ids can repeat the
        // old ones, so the cache is dropped whenever the instance changes.
        [ThreadStatic] private static Simulation t_cachedSimulation;

        public static bool IsMage(Entity entity)
        {
            return entity != null && (entity.HasComponent<StaffComponent>() || entity.HasComponent<StudentComponent>());
        }

        /// <summary>
        /// The hot-path check. Once a mage's answer for the current frame is cached this is one
        /// dictionary lookup; the mage check, dungeon-run check and schedule scan run at most once per
        /// mage per frame.
        /// </summary>
        public static bool ShouldStayOffWork(Entity entity)
        {
            return Settings.Enabled.Value && entity != null && Lookup(entity).StayOffWork;
        }

        /// <summary>The mage's scheduled block for the current hour (Tasks if unknown).</summary>
        public static ScheduleType CurrentBlock(Entity mage)
        {
            return Lookup(mage).Block;
        }

        private static CachedAnswer Lookup(Entity mage)
        {
            var simulation = Simulation.Instance;
            if (simulation == null)
                return new CachedAnswer { Block = ScheduleType.Work };

            var cache = t_cache ?? (t_cache = new Dictionary<uint, CachedAnswer>());
            if (!ReferenceEquals(simulation, t_cachedSimulation) || cache.Count >= MaxCacheEntries)
            {
                cache.Clear();
                t_cachedSimulation = simulation;
            }

            int frame = simulation.SimulationFrame;
            if (cache.TryGetValue(mage.EntityId, out var cached) && cached.Frame == frame)
                return cached;

            var answer = Evaluate(simulation, mage);
            answer.Frame = frame;
            cache[mage.EntityId] = answer;
            return answer;
        }

        private static CachedAnswer Evaluate(Simulation simulation, Entity mage)
        {
            var answer = new CachedAnswer { Block = ScheduleType.Work };
            if (!IsMage(mage) || DungeonRunUtils.IsInDungeonRun(mage))
                return answer;

            var hours = ScheduledUtils.GetCurrentSchedule(mage)?.Hours;
            if (hours == null || hours.Length != HoursPerDay)
                return answer;

            int hourOfDay = TimeUtils.HourFromSimTime(simulation.CurrentTime);
            answer.Block = hours[hourOfDay];
            answer.StayOffWork = Settings.IsBlocked(answer.Block) && !WorkComesNext(hours, hourOfDay);
            return answer;
        }

        /// <summary>
        /// True when the first block after the current one is Tasks or Classes and the player wants
        /// mages to work in that case (Settings.WorkIfTasksOrClassesNext). Wraps past midnight.
        /// </summary>
        private static bool WorkComesNext(ScheduleType[] hours, int hourOfDay)
        {
            if (!Settings.WorkIfTasksOrClassesNext.Value)
                return false;
            var current = hours[hourOfDay];
            for (int step = 1; step < HoursPerDay; step++)
            {
                var next = hours[(hourOfDay + step) % HoursPerDay];
                if (next != current)
                    return next == ScheduleType.Work || next == ScheduleType.Classes;
            }
            return false; // the whole day is one block
        }
    }
}
