namespace ScheduleFix
{
    /// <summary>
    /// Display hints for in-game settings menus (BepInEx ConfigurationManager convention), attached
    /// to a setting as a ConfigDescription tag. Unset (null) fields keep the menu's default.
    /// </summary>
#pragma warning disable 0649 // fields are read by menus via reflection
    internal sealed class ConfigurationManagerAttributes
    {
        /// <summary>false hides the setting from the menu .</summary>
        public bool? Browsable;

        /// <summary>true shows the setting only when the menu's "advanced settings" option is on.</summary>
        public bool? IsAdvanced;

        /// <summary>Name shown instead of the config key.</summary>
        public string DispName;

        /// <summary>Tooltip shown instead of the description written to the .cfg file.</summary>
        public string Description;

        /// <summary>Group heading shown instead of the config section.</summary>
        public string Category;

        /// <summary>Position within the group; higher numbers come first.</summary>
        public int? Order;
    }
#pragma warning restore 0649
}
