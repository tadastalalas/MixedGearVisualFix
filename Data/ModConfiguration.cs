namespace MixedGearVisualFix.Data;

// Shape of ModConfiguration.xml and the only place where defaults live (MCMSettings uses them too).
public class ModConfiguration
{
    public const bool LoggingEnabledDefault = false;

    // Always the last section.
    public TechnicalSettingsSection TechnicalSettings { get; set; } = new();

    public class TechnicalSettingsSection
    {
        // Always the last entry.
        public bool LoggingEnabled { get; set; } = LoggingEnabledDefault;
    }
}
