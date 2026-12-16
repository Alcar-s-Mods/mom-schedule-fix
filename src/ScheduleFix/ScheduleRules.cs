using System;
using System.Collections.Generic;
using Model;

namespace ScheduleFix
{
    /// <summary>
    /// Answers "should this mage stay off work right now?": true when the current block is a blocked
    /// one (Sleeping, Eating or Recreation) and, unless the player turned that option off, the next
    /// different block is not Tasks or Classes.
    ///
    /// Answers are cached per mage per sim frame, in a separate cache for each thread (the simulation
    /// thread and Unity's main thread).
    /// </summary>
    internal static class ScheduleRules
    {
        private const int HoursPerDay = 24;
        // The cache is cleared when it reaches this size.
        private const int MaxCacheEntries = 4096;

        private struct CachedAnswer
        {
            public int Frame;
            public ScheduleType Block;
            public bool StayOffWork;
        }

        [ThreadStatic] private static Dictionary<uint, CachedAnswer> t_cache;
        // The cache is cleared when the Simulation instance changes (a save was loaded).
        [ThreadStatic] private static Simulation t_cachedSimulation;

        public static bool IsMage(Entity entity)
        {
            return entity != null && (entity.HasComponent<StaffComponent>() || entity.HasComponent<StudentComponent>());
        }

        /// <summary>
        /// True when the mod is on and this mage should stay off work now (cached per frame).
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
