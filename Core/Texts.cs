using TaleWorlds.Localization;

namespace MixedGearVisualFix.Core;

internal static class Texts
{
    #region Settings
    public static readonly TextObject ModName = new(Ids.ModName);
    #endregion

    internal static class Ids
    {
        #region Settings
        public const string ModName = "{=MGVF_pT8wKz3}Mixed Gear Visual Fix";
        public const string GroupTechnical = "{=MGVF_Vq2nXe7}Technical settings";
        public const string LoggingEnabled = "{=MGVF_h6RbYs4}Logging for debugging";
        public const string LoggingEnabledHint = "{=MGVF_Lc9mJd5}Logging for debugging (English only). [Default: disabled]";
        #endregion
    }
}
