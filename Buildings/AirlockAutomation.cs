using HarmonyLib;
using KSerialization;
using UnityEngine;

namespace FastInsulatedSelfSealingAirLock
{
    [SerializationConfig(MemberSerialization.OptIn)]
    public sealed class AirlockAutomation : KMonoBehaviour, ISidescreenButtonControl
    {
        [Serialize] private bool checkedWiring;
        [Serialize] private int ignoredWire = KPrefabID.InvalidInstanceID;

        // Only a door loaded from an older save needs migration. New construction
        // uses its native automation input, even on an existing shared circuit.
        internal void OnBuilt()
        {
            checkedWiring = true;
            ignoredWire = KPrefabID.InvalidInstanceID;
        }

        protected override void OnSpawn()
        {
            base.OnSpawn();
            // Wires can spawn after the door on load. Also check before its first
            // signal, since a circuit can send a value before the first tick.
            if (!checkedWiring)
                GameScheduler.Instance.ScheduleNextGameTick("FastAirlock.CheckWiring", CheckAfterSpawn, this);
        }

        private static void CheckAfterSpawn(object data)
        {
            var door = (AirlockAutomation)data;
            if (door != null && !door.checkedWiring)
                door.CheckExistingWire(door.Wire);
        }

        private GameObject Wire => Grid.Objects[Grid.PosToCell(gameObject), (int)ObjectLayer.LogicWire];

        private void CheckExistingWire(GameObject wire)
        {
            checkedWiring = true;
            if (wire == null) return;

            // At upgrade, a wire that continues past the input may have served
            // another building for hundreds of cycles. Preserve that exact segment.
            var tile = wire.GetComponent<KAnimGraphTileVisualizer>();
            int links = tile == null ? 0 : (int)tile.Connections;
            if ((links & (links - 1)) != 0)
                ignoredWire = wire.GetComponent<KPrefabID>().InstanceID;
        }

        private bool Ignores(GameObject wire)
        {
            if (!checkedWiring && wire != null) CheckExistingWire(wire);
            return ignoredWire != KPrefabID.InvalidInstanceID && wire != null
                && wire.GetComponent<KPrefabID>().InstanceID == ignoredWire;
        }

        internal bool AcceptsSignal()
        {
            if (checkedWiring && ignoredWire == KPrefabID.InvalidInstanceID) return true;
            return !Ignores(Wire);
        }

        public string SidescreenTitle => null;
        public string SidescreenButtonText => Ignores(Wire)
            ? ModStrings.Options.USE_WIRE : ModStrings.Options.IGNORE_WIRE;
        public string SidescreenButtonTooltip => Ignores(Wire)
            ? ModStrings.Options.USE_WIRE_TOOLTIP : ModStrings.Options.IGNORE_WIRE_TOOLTIP;

        public bool SidescreenEnabled() => Wire != null;
        public bool SidescreenButtonInteractable() => Wire != null;
        public int HorizontalGroupID() => -1;
        public int ButtonSideScreenSortOrder() => 20;
        public void SetButtonTextOverride(ButtonMenuTextOverride textOverride) { }

        public void OnSidescreenButtonPressed()
        {
            var wire = Wire;
            if (wire == null) return;
            bool connect = Ignores(wire);
            checkedWiring = true;
            ignoredWire = connect ? KPrefabID.InvalidInstanceID : wire.GetComponent<KPrefabID>().InstanceID;
            if (!connect) return;

            // Honor a steady signal immediately instead of waiting for its next edge.
            var port = Door.OPEN_CLOSE_PORT_ID;
            GetComponent<Door>().OnLogicValueChanged(new LogicValueChanged {
                portID = port, newValue = GetComponent<LogicPorts>().GetInputValue(port)
            });
        }
    }

    [HarmonyPatch(typeof(Door), nameof(Door.OnLogicValueChanged))]
    internal static class AirlockLogicPatch
    {
        private static bool Prefix(Door __instance, object data)
        {
            if (!(data is LogicValueChanged signal) || signal.portID != Door.OPEN_CLOSE_PORT_ID)
                return true;
            var automation = __instance.GetComponent<AirlockAutomation>();
            return automation == null || automation.AcceptsSignal();
        }
    }
}
