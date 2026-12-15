using System;
using System.Collections.Generic;
using BepInEx;
using BepInEx.Logging;
using HarmonyLib;
using ScheduleFix.Patches;

namespace ScheduleFix
{
    [BepInPlugin(Guid, Name, Version)]
    public class Plugin : BaseUnityPlugin
    {
        public const string Guid = "com.alcar.mom.schedulefix";
        public const string Name = "Schedule Fix";
        public const string Version = BuildInfo.Version; // generated from <Version> in the csproj

        /// <summary>
        /// Game versions (Unity Application.version) the patches have been checked against.
        /// Add a version here after testing it, then release a new build of the mod.
        /// </summary>
        private static readonly string[] TestedGameVersions = { "v1.0.546-1462-fnf-steam" };

        private static readonly Type[] PatchClasses =
        {
            typeof(BlockWorkDuringScheduledHours),
            typeof(IdleNearby),
            typeof(StayInBed),
        };

        internal static ManualLogSource Log;
        private static readonly HashSet<string> ReportedErrors = new HashSet<string>();
        private Harmony _harmony;

        private void Awake()
        {
            Log = Logger;
            Settings.Bind(Config);
            if (!GameVersionAllowed())
                return;

            _harmony = new Harmony(Guid);
            int applied = 0;
            foreach (var patchClass in PatchClasses)
            {
                if (TryApply(patchClass))
                    applied++;
            }
            Log.LogInfo($"{Name} {Version}: {applied} of {PatchClasses.Length} patches applied.");
        }

        private void OnDestroy()
        {
            _harmony?.UnpatchSelf();
        }

        /// <summary>
        /// Applies one patch class on its own, so a game update that renames one method only
        /// disables that patch instead of the whole mod.
        /// </summary>
        private bool TryApply(Type patchClass)
        {
            try
            {
                _harmony.CreateClassProcessor(patchClass).Patch();
                Log.LogInfo($"Patch applied: {patchClass.Name}");
                return true;
            }
            catch (Exception e)
            {
                Log.LogError($"Patch {patchClass.Name} could not be applied and is disabled. " +
                             $"The game has probably changed. {e.GetBaseException().Message}");
                return false;
            }
        }

        /// <summary>
        /// The mod stays off on a game version it has not been tested on, unless the player opts in
        /// with Settings.RunOnUntestedGameVersion.
        /// </summary>
        private static bool GameVersionAllowed()
        {
            string version = UnityEngine.Application.version;
            if (Array.IndexOf(TestedGameVersions, version) >= 0)
            {
                Log.LogInfo($"Game version {version} (tested).");
                return true;
            }

            string tested = string.Join(", ", TestedGameVersions);
            if (Settings.RunOnUntestedGameVersion.Value)
            {
                Log.LogWarning($"Game version {version} has not been tested (tested: {tested}). " +
                               "Running anyway because RunOnUntestedGameVersion is true.");
                VersionNotice.ShowIfNeeded(version,
                    $"<b>{Name} {Version}</b> has not been tested on game version {version} (tested: {tested}). " +
                    "It is running anyway because RunOnUntestedGameVersion is on. " +
                    "If mages behave oddly, turn that setting off and check for a mod update.");
                return true;
            }

            Log.LogWarning($"{Name} is OFF: game version {version} has not been tested (tested: {tested}). " +
                           "Wait for an updated mod, or set RunOnUntestedGameVersion = true in the config to try it anyway.");
            VersionNotice.ShowIfNeeded(version,
                $"<b>{Name} is OFF.</b> It hasn't been updated for game version {version} yet (tested: {tested}). " +
                "The game is running normally without it. Check for a mod update.");
            return false;
        }

        /// <summary>
        /// Logs an error the first time it happens in a given place, then stays quiet. Patches run on
        /// both the simulation thread and the main thread, hence the lock (this path is rare).
        /// </summary>
        internal static void ReportErrorOnce(string where, Exception e)
        {
            bool first;
            lock (ReportedErrors)
                first = ReportedErrors.Add(where);
            if (first)
                Log.LogError($"{where} failed; the game's own behaviour is used instead. {e}");
        }
    }
}
