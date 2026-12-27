using ExpandedContent.Utilities;
using HarmonyLib;
using Kingmaker.Blueprints;
using Kingmaker.Blueprints.Root;
using Kingmaker.Modding;
using Kingmaker.View;
using Kingmaker.Visual.Mounts;
using Owlcat.Runtime.Core.Utils;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace ExpandedContent.Tweaks.Miscellaneous.MountPatches {

    [HarmonyPatch(typeof(OwlcatModificationsManager), nameof(OwlcatModificationsManager.OnResourceLoaded))]
    public static class PatchWebSpiderOnLoad {

        [HarmonyPrefix]
        public static void Prefix(object resource, string guid) {
            if (guid != "54e0335882f2dea4188214ea3c8c93de") //giant spider
                return;
            if (resource is UnitEntityView view) {
                Main.Log("Starting Web Spider Mount Patch - by Onmi");
                PatchWebSpiderAsset(view);
                Main.Log("Finished Web Spider Mount Patch - by Onmi");
            }
        }

        public static void PatchWebSpiderAsset(UnitEntityView view) {
            var offsets = view.gameObject.AddComponent<MountOffsets>();
            var body = view.gameObject.transform.FindChildRecursive("LowerTorso");
            offsets.Root = MountTools.CreateMountBone(body,
                "Root",
                new Vector3(0f, 0f, 0f),
                new Vector3(0f, 0f, 0f));
            offsets.RootBattle = MountTools.CreateMountBone(body,
                "RootBattle",
                new Vector3(0f, 0f, 0f),
                new Vector3(0f, 0f, 0f));
            offsets.PelvisIkTarget = MountTools.CreateMountBone(body,
                "Pelvis",
                new Vector3(0f, 0f, 0f),
                new Vector3(0f, 0f, 0f));
            offsets.LeftFootIkTarget = MountTools.CreateMountBone(body,
                "LeftFoot",
                new Vector3(0f, 0f, 0f),
                new Vector3(0f, 0f, 0f));
            offsets.RightFootIkTarget = MountTools.CreateMountBone(body,
                "RightFoot",
                new Vector3(0f, 0f, 0f),
                new Vector3(0f, 0f, 0f));
            offsets.LeftKneeIkTarget = MountTools.CreateMountBone(body,
                "LeftKnee",
                new Vector3(0f, 0f, 0f),
                new Vector3(0f, 0f, 0f));
            offsets.RightKneeIkTarget = MountTools.CreateMountBone(body,
                "RightKnee",
                new Vector3(0f, 0f, 0f),
                new Vector3(0f, 0f, 0f));

            offsets.Hands = MountTools.CreateMountBone(body,
                "Hands",
                new Vector3(0f, 0f, 0f),
                new Vector3(0f, 0f, 0f));

            var offsetConfig = ScriptableObject.CreateInstance<RaceMountOffsetsConfig>();
            offsetConfig.name = "WebSpider_MountConfig";

            offsetConfig.offsets = new RaceMountOffsetsConfig.MountOffsetData[] {
                //Normal 
                new RaceMountOffsetsConfig.MountOffsetData() {
                    Races = new List<BlueprintRaceReference>() {
                        MountTools.RaceOptions.Aasimar,
                        MountTools.RaceOptions.Dhampir,
                        MountTools.RaceOptions.HalfElf,
                        MountTools.RaceOptions.Human,
                        MountTools.RaceOptions.Kitsune,
                        MountTools.RaceOptions.Mongrelman,
                        MountTools.RaceOptions.Tiefling,
                        MountTools.RaceOptions.AscendingSuccubus,
                        MountTools.RaceOptions.Android
                    },
                    RootPosition = new Vector3(0f, -0.0943f, -0.4127f),
                    RootBattlePosition = new Vector3(0f, -0.0943f, -0.0127f),

                    SaddleRootPosition = Vector3.zero,
                    SaddleRootScale = Vector3.one,
                    SaddleRootRotation = new Vector4(0, 0, 0, 1),

                    PelvisPosition = new Vector3(0.0128f, 0.1918f, -0.2663f),
                    PelvisRotation = new Vector4(-0.76158f, 0.04744f, 0.64517f, -0.0388f),

                    LeftFootPosition = new Vector3(-0.3223f, -0.1824f, -0.1466f),
                    LeftFootRotation = new Vector4(-0.10453f, 0.74843f, 0.4597f, -0.46647f),

                    RightFootPosition = new Vector3(0.3143f, -0.1811f, -0.1331f),
                    RightFootRotation = new Vector4(-0.52292f, -0.50306f, 0.68789f, 0.01711f),

                    LeftKneePosition = new Vector3(-0.2272f, 0.4394f, 0.2893f),

                    RightKneePosition = new Vector3(0.2528f, 0.3992f, 0.2638f),

                    HandsPosition = new Vector3(0.0128f, 0.2618f, 0.0337f),

                    PelvisPositionWeight = 0.9f,
                    PelvisRotationWeight = 1f,
                    FootsPositionWeight = 1f,
                    FootsRotationWeight = 1f,
                    KneesBendWeight = 1f,
                    HandsPositionWeight = 1f,
                    HandsMappingWeight = 0.7f,
                },
                //Dwarf
                new RaceMountOffsetsConfig.MountOffsetData() {
                    Races = new List<BlueprintRaceReference>() {
                        MountTools.RaceOptions.Dwarf
                    },
                    RootPosition = new Vector3(0f, 0.1867f, -0.4817f),
                    RootBattlePosition = new Vector3(0f, 0.1867f, -0.0817f),

                    SaddleRootPosition = Vector3.zero,
                    SaddleRootScale = Vector3.one,
                    SaddleRootRotation = new Vector4(0, 0, 0, 1),

                    PelvisPosition = new Vector3(0.0133f, 0.2918f, -0.2323f),
                    PelvisRotation = new Vector4(-0.76158f, 0.04744f, 0.64517f, -0.0388f),

                    LeftFootPosition = new Vector3(-0.2298f, 0.106f, -0.0944f),
                    LeftFootRotation = new Vector4(0.08144f, 0.73631f, 0.47642f, -0.47354f),

                    RightFootPosition = new Vector3(0.2453f, 0.1134f, -0.112f),
                    RightFootRotation = new Vector4(0.48474f, 0.41335f, -0.76761f, 0.07036f),

                    LeftKneePosition = new Vector3(-0.2267f, 0.4849f, -0.0335f),

                    RightKneePosition = new Vector3(0.2533f, 0.4973f, -0.0547f),

                    HandsPosition = new Vector3(0.0133f, 0.3618f, 0.0677f),

                    PelvisPositionWeight = 0.9f,
                    PelvisRotationWeight = 1f,
                    FootsPositionWeight = 1f,
                    FootsRotationWeight = 1f,
                    KneesBendWeight = 1f,
                    HandsPositionWeight = 1f,
                    HandsMappingWeight = 0.7f,
                },
                //Elf
                new RaceMountOffsetsConfig.MountOffsetData() {
                    Races = new List<BlueprintRaceReference>() {
                        MountTools.RaceOptions.Elf
                    },
                    RootPosition = new Vector3(0f, -0.3333f, -0.3837f),
                    RootBattlePosition = new Vector3(0f, -0.3333f, 0.0163f),

                    SaddleRootPosition = Vector3.zero,
                    SaddleRootScale = Vector3.one,
                    SaddleRootRotation = new Vector4(0, 0, 0, 1),

                    PelvisPosition = new Vector3(0.0137f, 0.2788f, -0.1904f),
                    PelvisRotation = new Vector4(-0.76158f, 0.04744f, 0.64517f, -0.0388f),

                    LeftFootPosition = new Vector3(-0.3326f, -0.2445f, -0.1164f),
                    LeftFootRotation = new Vector4(-0.12542f, 0.72634f, 0.45445f, -0.50018f),

                    RightFootPosition = new Vector3(0.326f, -0.3253f, -0.0619f),
                    RightFootRotation = new Vector4(0.51813f, 0.51593f, -0.67735f, -0.08097f),

                    LeftKneePosition = new Vector3(-0.2263f, 0.3829f, 0.1409f),

                    RightKneePosition = new Vector3(0.2537f, 0.4033f, 0.1976f),

                    HandsPosition = new Vector3(0.0137f, 0.3488f, 0.1096f),

                    PelvisPositionWeight = 0.9f,
                    PelvisRotationWeight = 1f,
                    FootsPositionWeight = 1f,
                    FootsRotationWeight = 1f,
                    KneesBendWeight = 1f,
                    HandsPositionWeight = 1f,
                    HandsMappingWeight = 0.7f,
                },
                //Gnome
                new RaceMountOffsetsConfig.MountOffsetData() {
                    Races = new List<BlueprintRaceReference>() {
                        MountTools.RaceOptions.Gnome
                    },
                    RootPosition = new Vector3(0f, 0.1667f, -0.6487f),
                    RootBattlePosition = new Vector3(0f, -0.1063f, 0.0213f),

                    SaddleRootPosition = Vector3.zero,
                    SaddleRootScale = Vector3.one,
                    SaddleRootRotation = new Vector4(0, 0, 0, 1),

                    PelvisPosition = new Vector3(0.0137f, 0.2203f, -0.1741f),
                    PelvisRotation = new Vector4(-0.76274f, 0.055f, 0.64374f, -0.02834f),

                    LeftFootPosition = new Vector3(-0.2774f, -0.0686f, -0.0585f),
                    LeftFootRotation = new Vector4(0.09073f, -0.67362f, -0.52297f, 0.51431f),

                    RightFootPosition = new Vector3(0.3054f, -0.0703f, -0.0658f),
                    RightFootRotation = new Vector4(-0.50913f, -0.52102f, 0.67817f, 0.09701f),

                    LeftKneePosition = new Vector3(-0.2263f, 0.4342f, 0.242f),

                    RightKneePosition = new Vector3(0.2537f, 0.433f, 0.2405f),

                    HandsPosition = new Vector3(0.0137f, 0.2903f, 0.1259f),

                    PelvisPositionWeight = 0.9f,
                    PelvisRotationWeight = 1f,
                    FootsPositionWeight = 1f,
                    FootsRotationWeight = 1f,
                    KneesBendWeight = 1f,
                    HandsPositionWeight = 1f,
                    HandsMappingWeight = 0.7f,
                },
                //Halfling
                new RaceMountOffsetsConfig.MountOffsetData() {
                    Races = new List<BlueprintRaceReference>() {
                        MountTools.RaceOptions.Halfling
                    },
                    RootPosition = new Vector3(0f, 0.3147f, -0.3907f),
                    RootBattlePosition = new Vector3(0f, 0.0987f, 0.0053f),

                    SaddleRootPosition = Vector3.zero,
                    SaddleRootScale = Vector3.one,
                    SaddleRootRotation = new Vector4(0, 0, 0, 1),

                    PelvisPosition = new Vector3(0.0134f, 0.2161f, -0.2088f),
                    PelvisRotation = new Vector4(-0.76158f, 0.04744f, 0.64517f, -0.0388f),

                    LeftFootPosition = new Vector3(-0.2493f, 0.0338f, -0.091f),
                    LeftFootRotation = new Vector4(0.01767f, -0.7625f, -0.42917f, 0.48382f),

                    RightFootPosition = new Vector3(0.2112f, 0.1037f, -0.0989f),
                    RightFootRotation = new Vector4(0.47763f, 0.42797f, -0.76692f, -0.02327f),

                    LeftKneePosition = new Vector3(-0.2266f, 0.3591f, 0.0677f),

                    RightKneePosition = new Vector3(0.2534f, 0.3997f, 0.0282f),

                    HandsPosition = new Vector3(0.0134f, 0.2861f, 0.0912f),

                    PelvisPositionWeight = 0.9f,
                    PelvisRotationWeight = 1f,
                    FootsPositionWeight = 1f,
                    FootsRotationWeight = 1f,
                    KneesBendWeight = 1f,
                    HandsPositionWeight = 1f,
                    HandsMappingWeight = 0.7f,
                },
                //Half Orc
                new RaceMountOffsetsConfig.MountOffsetData() {
                    Races = new List<BlueprintRaceReference>() {
                        MountTools.RaceOptions.HalfOrc
                    },
                    RootPosition = new Vector3(0f, -0.1093f, -0.3607f),
                    RootBattlePosition = new Vector3(0f, -0.1093f, 0.0393f),

                    SaddleRootPosition = Vector3.zero,
                    SaddleRootScale = Vector3.one,
                    SaddleRootRotation = new Vector4(0, 0, 0, 1),

                    PelvisPosition = new Vector3(-0.0272f, 0.2424f, -0.1644f),
                    PelvisRotation = new Vector4(0.08681f, 0.11612f, 0.00514f, -0.98942f),

                    LeftFootPosition = new Vector3(-0.3386f, -0.1261f, -0.1347f),
                    LeftFootRotation = new Vector4(0.11201f, -0.56503f, -0.58342f, 0.57255f),

                    RightFootPosition = new Vector3(0.2939f, -0.1235f, -0.056f),
                    RightFootRotation = new Vector4(-0.62366f, -0.45927f, 0.62626f, 0.08902f),

                    LeftKneePosition = new Vector3(-0.2672f, 0.3778f, 0.3518f),

                    RightKneePosition = new Vector3(0.3128f, 0.3662f, 0.3917f),

                    HandsPosition = new Vector3(-0.0272f, 0.3124f, 0.1356f),

                    PelvisPositionWeight = 0.9f,
                    PelvisRotationWeight = 1f,
                    FootsPositionWeight = 1f,
                    FootsRotationWeight = 1f,
                    KneesBendWeight = 1f,
                    HandsPositionWeight = 1f,
                    HandsMappingWeight = 0.7f,
                },
                //Oread
                new RaceMountOffsetsConfig.MountOffsetData() {
                    Races = new List<BlueprintRaceReference>() {
                        MountTools.RaceOptions.Oread
                    },
                    RootPosition = new Vector3(0f, -0.1493f, -0.3607f),
                    RootBattlePosition = new Vector3(0f, -0.1493f, 0.0393f),

                    SaddleRootPosition = Vector3.zero,
                    SaddleRootScale = Vector3.one,
                    SaddleRootRotation = new Vector4(0, 0, 0, 1),

                    PelvisPosition = new Vector3(-0.0272f, 0.2024f, -0.1644f),
                    PelvisRotation = new Vector4(0.08681f, 0.11612f, 0.00514f, -0.98942f),

                    LeftFootPosition = new Vector3(-0.3386f, -0.1661f, -0.1347f),
                    LeftFootRotation = new Vector4(0.11201f, -0.56503f, -0.58342f, 0.57255f),

                    RightFootPosition = new Vector3(0.2939f, -0.1635f, -0.056f),
                    RightFootRotation = new Vector4(-0.62366f, -0.45927f, 0.62626f, 0.08902f),

                    LeftKneePosition = new Vector3(-0.2672f, 0.3378f, 0.3518f),

                    RightKneePosition = new Vector3(0.3128f, 0.3262f, 0.3917f),

                    HandsPosition = new Vector3(-0.0272f, 0.2724f, 0.1356f),

                    PelvisPositionWeight = 0.9f,
                    PelvisRotationWeight = 1f,
                    FootsPositionWeight = 1f,
                    FootsRotationWeight = 1f,
                    KneesBendWeight = 1f,
                    HandsPositionWeight = 1f,
                    HandsMappingWeight = 0.7f,
                },
            };
            offsets.OffsetsConfig = offsetConfig;
        }


    }
}
