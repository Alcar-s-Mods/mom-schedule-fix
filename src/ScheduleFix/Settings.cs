using System.ComponentModel;
using BepInEx.Configuration;
using Model;

namespace ScheduleFix
{
    public enum IdleMode
    {
        /// <summary>Leave the game's own idle wandering alone.</summary>
        [Description("Wander as normal")]
        GameDefault,
        /// <summary>Idle inside the room the mage is already in.</summary>
        [Description("Stay in the same room")]
        SameArea,
        /// <summary>Walk to the room with the mage's assigned bed and idle there.</summary>
        [Description("Go to their bedroom")]
        Bedroom
    }

    /// <summary>
    /// The mod's options, stored in BepInEx\config\com.alcar.mom.schedulefix.cfg. The section and key
    /// names are the file format and must not change; what players see in a settings menu comes from
    /// the display hints (name, group, order) and the descriptions, written for players.
    /// </summary>
    internal static class Settings
    {
        private const string GroupGeneral = "General";
        private const string GroupSchedule = "Schedule";
        private const string GroupAdvanced = "Advanced";

        public static ConfigEntry<bool> Enabled;
        public static ConfigEntry<bool> RunOnUntestedGameVersion;
        public static ConfigEntry<bool> BlockDuringSleeping;
        public static ConfigEntry<bool> BlockDuringEating;
        public static ConfigEntry<bool> BlockDuringRecreation;
        public static ConfigEntry<bool> WorkIfTasksOrClassesNext;
        public static ConfigEntry<IdleMode> Idle;
        public static ConfigEntry<bool> StayInBedUntilSleepEnds;
        public static ConfigEntry<bool> DebugLogging;
        public static ConfigEntry<string> DismissedVersionWarning;

        public static void Bind(ConfigFile config)
        {
            // Order: higher numbers are listed first within a group.
            // Each visible setting has two texts: the menu text, shown as a tooltip next to a checkbox
            // or list in an in-game settings menu, and the file text, written above the setting in the
            // .cfg for players who edit it by hand.
            Enabled = config.Bind("General", "Enabled", true, Shown(
                "Enable Schedule Fix", GroupGeneral, 100,
                menu: "Untick to turn the whole mod off. Mages then behave as in the normal game.",
                file: "Set to false to turn the whole mod off (mages then behave as in the normal game), true to turn it on."));

            BlockDuringSleeping = config.Bind("Blocks", "Sleeping", true, Shown(
                "Keep mages home during Sleep", GroupSchedule, 90,
                menu: "When ticked, a mage who is fully rested before their Sleep block ends doesn't go off to do chores. " +
                      "They wait nearby until the block is over.",
                file: "true: a mage who is fully rested before their Sleep block ends waits nearby instead of doing chores. " +
                      "false: they may go off to do chores, as in the normal game."));
            BlockDuringEating = config.Bind("Blocks", "Eating", true, Shown(
                "Keep mages home during Eating", GroupSchedule, 80,
                menu: "When ticked, a mage who has finished eating before their Eating block ends doesn't go off to do chores. " +
                      "They wait nearby until the block is over.",
                file: "true: a mage who finishes eating before their Eating block ends waits nearby instead of doing chores. " +
                      "false: they may go off to do chores, as in the normal game."));
            BlockDuringRecreation = config.Bind("Blocks", "Recreation", true, Shown(
                "Keep mages home during Recreation", GroupSchedule, 70,
                menu: "When ticked, a mage who has finished relaxing before their Recreation block ends doesn't go off to do chores. " +
                      "They wait nearby until the block is over.",
                file: "true: a mage who finishes relaxing before their Recreation block ends waits nearby instead of doing chores. " +
                      "false: they may go off to do chores, as in the normal game."));
            StayInBedUntilSleepEnds = config.Bind("Sleep", "StayInBedUntilSleepEnds", true, Shown(
                "Stay in bed until Sleep ends", GroupSchedule, 60,
                menu: "When ticked, rested mages keep lying in bed until their Sleep block is over. " +
                      "Your orders and emergencies still get them up.",
                file: "true: rested mages keep lying in bed until their Sleep block is over (your orders and emergencies still get them up). " +
                      "false: they get up once rested."));
            WorkIfTasksOrClassesNext = config.Bind("Blocks", "AllowWorkIfTasksOrClassesNext", true, Shown(
                "Let mages work if Tasks or Classes come next", GroupSchedule, 50,
                menu: "When ticked, mages may start on chores early if their next block is Tasks or Classes, as in the normal game. " +
                      "Untick to keep them home until the block ends anyway.",
                file: "true: if the next block is Tasks or Classes, mages may start on chores early, as in the normal game. " +
                      "false: they stay home until the block ends anyway."));
            Idle = config.Bind("Idle", "IdleMode", IdleMode.SameArea, Shown(
                "Where idle mages wait", GroupSchedule, 40,
                menu: "Where mages wait while they have nothing to do: in the room they're already in, " +
                      "in the room with their bed, or wandering as in the normal game.",
                file: "Where mages wait while they have nothing to do. SameArea: the room they're already in. " +
                      "Bedroom: the room with their bed. GameDefault: wander as in the normal game."));

            RunOnUntestedGameVersion = config.Bind("General", "RunOnUntestedGameVersion", false, Shown(
                "Run on untested game versions", GroupAdvanced, 20,
                menu: "After a game update, Schedule Fix switches itself off until it has been updated. " +
                      "Tick to run it anyway, at your own risk. Takes effect after a restart.",
                file: "After a game update, Schedule Fix switches itself off until it has been updated. " +
                      "Set to true to run it anyway, at your own risk. Takes effect after a restart.",
                advanced: true));
            DebugLogging = config.Bind("Debug", "DebugLogging", false, Shown(
                "Debug logging", GroupAdvanced, 10,
                menu: "Tick to write extra details to the BepInEx log. Only needed when reporting a bug.",
                file: "Set to true to write extra details to the BepInEx log. Only needed when reporting a bug.",
                advanced: true));

            DismissedVersionWarning = config.Bind("Internal", "DismissedVersionWarning", "",
                new ConfigDescription(
                    "Used by the mod to remember which game version's update notice you've already seen. " +
                    "Leave it alone; clear it to see the notice again.",
                    null, new ConfigurationManagerAttributes { Browsable = false }));
        }

        /// <summary>
        /// A setting shown in settings menus. The file text goes into the .cfg; menus that follow the
        /// ConfigurationManager convention show the menu text instead (its Description field).
        /// </summary>
        private static ConfigDescription Shown(string name, string group, int order, string menu, string file, bool advanced = false)
        {
            return new ConfigDescription(file, null, new ConfigurationManagerAttributes
            {
                DispName = name,
                Category = group,
                Order = order,
                Description = menu,
                IsAdvanced = advanced ? true : (bool?)null,
            });
        }
        public static bool IsBlocked(ScheduleType hour)
        {
            switch (hour)
            {
                case ScheduleType.Sleeping: return BlockDuringSleeping.Value;
                case ScheduleType.Eating: return BlockDuringEating.Value;
                case ScheduleType.Recreation: return BlockDuringRecreation.Value;
                default: return false;
            }
        }
    }
}
