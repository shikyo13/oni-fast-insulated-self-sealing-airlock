using System.Collections.Generic;
using System;
using Newtonsoft.Json;
using PeterHan.PLib.Options;

namespace FastInsulatedSelfSealingAirLock
{
    // Retain the mod-local config.json path used by existing Workshop installations.
    [JsonObject(MemberSerialization.OptIn)]
    public sealed class Options : SingletonOptions<Options>, IOptions
    {
        private float thermalConductivity;
        private int reedFiberCost;
        private int plasticCost;
        private int multiplier = 5;

        [RestartRequired]
        [Option("ModStrings.Options.MULTIPLIER_TITLE", "ModStrings.Options.MULTIPLIER_TOOLTIPS", null)]
        [Limit(1.0, 20.0)]
        [JsonProperty]
        public int Multiplier
        {
            get => multiplier;
            set => multiplier = Math.Max(1, Math.Min(20, value));
        }

        [RestartRequired]
        [Option("ModStrings.Options.CONDUCTIVITY_TITLE", "ModStrings.Options.CONDUCTIVITY_TOOLTIPS", null)]
        [Limit(0.0, 1.0)]
        [JsonProperty]
        public float ThermalConductivity
        {
            get => thermalConductivity;
            set => thermalConductivity = float.IsNaN(value) ? 0f : Math.Max(0f, Math.Min(1f, value));
        }

        [RestartRequired]
        [Option("ModStrings.Options.REED_FIBER_TITLE", "ModStrings.Options.REED_FIBER_TOOLTIPS", null)]
        [Limit(0, 200)]
        [JsonProperty]
        public int ReedFiberCost
        {
            get => reedFiberCost;
            set => reedFiberCost = Math.Max(0, Math.Min(200, value));
        }

        [RestartRequired]
        [Option("ModStrings.Options.PLASTIC_TITLE", "ModStrings.Options.PLASTIC_TOOLTIPS", null)]
        [Limit(0, 200)]
        [JsonProperty]
        public int PlasticCost
        {
            get => plasticCost;
            set => plasticCost = Math.Max(0, Math.Min(200, value));
        }

        [RestartRequired]
        [Option("ModStrings.Options.AUTOMATION_TITLE", "ModStrings.Options.AUTOMATION_TOOLTIPS", null)]
        [JsonProperty]
        public bool EnableAutomation { get; set; } = true;

        [Option("ModStrings.Options.DEBUG_LOGGING_TITLE", "ModStrings.Options.DEBUG_LOGGING_TOOLTIPS", null)]
        [JsonProperty]
        public bool DebugLogging { get; set; }

        public Options()
        {
            Multiplier = 5;
            DebugLogging = false;
        }

        public void OnOptionsChanged()
        {
            instance = POptions.ReadSettings<Options>() ?? new Options();
            FISSACLog.OnOptionsChanged();
        }

        public IEnumerable<IOptionsEntry> CreateOptions()
        {
            return null;
        }
    }
}
