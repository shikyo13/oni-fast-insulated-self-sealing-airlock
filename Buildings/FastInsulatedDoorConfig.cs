using System.Collections.Generic;
using PeterHan.PLib.Options;
using TUNING;
using UnityEngine;

namespace FastInsulatedSelfSealingAirLock
{
    internal sealed class FastInsulatedDoorConfig : IBuildingConfig
    {
        private readonly Options options = SingletonOptions<Options>.Instance;

        public override BuildingDef CreateBuildingDef()
        {
            GetConstructionRecipe(options, out float[] masses, out string[] materials);
            string animation = Assets.TryGetAnim("Insulated_door_manual_kanim", out var customAnimation)
                && customAnimation != null ? "Insulated_door_manual_kanim" : "door_manual_kanim";
            var def = BuildingTemplates.CreateBuildingDef(
                AirlockConstants.BuildingId,
                1,
                2,
                animation,
                30,
                60f,
                masses,
                materials,
                1600f,
                BuildLocationRule.Tile,
                BUILDINGS.DECOR.PENALTY.TIER2,
                NOISE_POLLUTION.NONE,
                1f);

            def.ThermalConductivity = options.ThermalConductivity;
            def.BaseMeltingPoint = 9999f;
            def.Overheatable = false;
            def.Floodable = false;
            def.Entombable = false;
            def.IsFoundation = true;
            def.TileLayer = ObjectLayer.FoundationTile;
            def.AudioCategory = "Metal";
            def.PermittedRotations = PermittedRotations.R90;
            def.SceneLayer = Grid.SceneLayer.TileMain;
            def.ForegroundLayer = Grid.SceneLayer.InteriorWall;
            // A port would attach to any existing wire that crosses the door.
            if (options.EnableAutomation)
                def.LogicInputPorts = DoorConfig.CreateSingleInputPortList(new CellOffset(0, 0));

            SoundEventVolumeCache.instance.AddVolume("door_manual_kanim", "ManualPressureDoor_gear_LP", NOISE_POLLUTION.NOISY.TIER1);
            SoundEventVolumeCache.instance.AddVolume("door_manual_kanim", "ManualPressureDoor_open", NOISE_POLLUTION.NOISY.TIER2);
            SoundEventVolumeCache.instance.AddVolume("door_manual_kanim", "ManualPressureDoor_close", NOISE_POLLUTION.NOISY.TIER2);
            return def;
        }

        internal static void GetConstructionRecipe(Options options, out float[] recipeMasses, out string[] recipeMaterials)
        {
            // Keep metal first: ONI uses the first ingredient for the door's element.
            // Copy the tuning arrays so optional costs cannot change other recipes.
            var masses = new List<float>(BUILDINGS.CONSTRUCTION_MASS_KG.TIER3);
            var materials = new List<string>(MATERIALS.ALL_METALS);
            if (options.ReedFiberCost > 0)
            {
                masses.Add(options.ReedFiberCost);
                // The build menu resolves non-element items through material categories,
                // not prefab IDs. Use the same fiber category as vanilla carpet tiles.
                materials.Add(GameTags.BuildingFiber.ToString());
            }
            if (options.PlasticCost > 0)
            {
                masses.Add(options.PlasticCost);
                materials.AddRange(MATERIALS.PLASTICS);
            }

            recipeMasses = masses.ToArray();
            recipeMaterials = materials.ToArray();
        }

        public override void ConfigureBuildingTemplate(GameObject go, Tag prefabTag)
        {
            var door = go.AddOrGet<Door>();
            door.hasComplexUserControls = true;
            door.poweredAnimSpeed = options.Multiplier;
            door.unpoweredAnimSpeed = options.Multiplier;
            // Use the same multiplier in the native door lifecycle, including cleanup
            // of both occupied cells when this door is removed or rotated.
            door.insulationModifier = options.ThermalConductivity;
            door.doorType = Door.DoorType.ManualPressure;

            // Door handles both occupied cells. The generic Insulator handles only
            // the anchor and can overwrite an explicitly opened door's spawn state.
            go.AddOrGet<ZoneTile>();
            go.AddOrGet<AccessControl>();
            go.AddOrGet<KBoxCollider2D>();
            Prioritizable.AddRef(go);
            go.AddOrGet<CopyBuildingSettings>().copyGroupTag = GameTags.Door;
            go.AddOrGet<Workable>().workTime = 5f;
            Object.DestroyImmediate(go.GetComponent<BuildingEnabledButton>());
        }

        public override void DoPostConfigureComplete(GameObject go)
        {
            go.AddOrGet<AirlockConstructionCosts>();
            go.AddOrGet<AirlockTemperature>();
            go.GetComponent<AccessControl>().controlEnabled = true;
            go.GetComponent<KBatchedAnimController>().initialAnim = "closed";
        }
    }
}
