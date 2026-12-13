namespace FastInsulatedSelfSealingAirLock
{
    public static class ModStrings
    {
        public static class Options
        {
            public static LocString MULTIPLIER_TITLE = "Door Speed Multiplier";
            public static LocString MULTIPLIER_TOOLTIPS = "The multiplier base is the speed of the game's native Manual Airlock.";
            public static LocString CONDUCTIVITY_TITLE = "Thermal Conductivity Multiplier";
            public static LocString CONDUCTIVITY_TOOLTIPS = "Heat transfer in AUTO or LOCKED mode: 0 = perfect insulation (default), 0.02 = 2% of the material's normal conductivity, 1 = normal conductivity. Gas and liquid stay sealed. Restart required.";
            public static LocString REED_FIBER_TITLE = "Additional Reed Fiber (kg)";
            public static LocString REED_FIBER_TOOLTIPS = "Add 0-200 kg of Reed Fiber to the normal metal construction cost. 0 disables this extra cost (default). Applies to new construction after restarting; existing doors remain usable.";
            public static LocString PLASTIC_TITLE = "Additional Plastic (kg)";
            public static LocString PLASTIC_TOOLTIPS = "Add 0-200 kg of Plastic to the normal metal construction cost. 0 disables this extra cost (default). Applies to new construction after restarting; existing doors remain usable.";
            public static LocString AUTOMATION_TITLE = "Enable Automation Input";
            public static LocString AUTOMATION_TOOLTIPS = "On by default. Green opens the door and red locks it. Existing through-wires are ignored until you select Use Wire on the door. Restart required.";
            public static LocString USE_WIRE = "Use Wire";
            public static LocString USE_WIRE_TOOLTIP = "Let this wire control the door. Green opens it and red locks it.";
            public static LocString IGNORE_WIRE = "Ignore Wire";
            public static LocString IGNORE_WIRE_TOOLTIP = "Keep the current door mode and ignore signals from this wire. Select Auto to restore self-sealing.";
            public static LocString DEBUG_LOGGING_TITLE = "Debug Logging";
            public static LocString DEBUG_LOGGING_TOOLTIPS = "Write detailed diagnostics to FISSAC.log next to Player.log. Enable only when troubleshooting.";
        }

        public static class Building
        {
            public static LocString NAME = "Fast Insulated Self-Sealing Airlock";
            public static LocString EFFECT = "When set to AUTO or LOCKED, the airlock blocks gas and liquid exchange. Heat transfer is configurable in Mod Options; the default is perfect insulation.";
            public static LocString DESC = "Nothing special, just SUPER FAST!";
        }
    }
}
