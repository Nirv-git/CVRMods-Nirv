using ABI.CCK.Components;
using ABI_RC.Core;
using ABI_RC.Core.InteractionSystem;
using ABI_RC.Core.Player;
using ABI_RC.Systems.AvatarScaling;
using ABI_RC.Systems.GestureRecognition;
using HarmonyLib;
using MelonLoader;
using Mono.Cecil;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using System.Threading;
using System.Threading.Tasks;
using UnityEngine;

namespace FixAvatarAnimatorScaling
{
    [HarmonyPatch]
    class HarmonyPatches
    {



        [HarmonyPrefix]
        [HarmonyPatch(typeof(PlayerSetup), nameof(PlayerSetup.BlockScalingDetection))]
        internal static bool OnBlockScalingDetection()
        {
            try
            {
                if (Main.blockDetection.Value)
                {
                    PlayerSetup.Instance._scalingDetectionBlockedUntil = 0f;
                    return false;
                }      
            }
            catch (Exception ex)
            {
                MelonLogger.Warning("Error in OnBlockScalingDetection \n" + ex.ToString());
            }
            return true;
        }


        [HarmonyPrefix]
        [HarmonyPatch(typeof(UniversalScaling), nameof(ABI_RC.Systems.AvatarScaling.UniversalScaling.TrySetHeight))]
        internal static bool OnTrySetHeight(float meters, HeightSource source, ref bool __result)
        {
            try
            {
                var heightMax = UniversalScaling._worldMaximum ?? 10000f;
                var heightMin = UniversalScaling._worldMinimum ?? 0.0001f;

                if (Main.bypassRestrictions.Value)
                {
                    //if (!float.IsFinite(meters))
                    //{
                    //    __result = false;
                    //}
                    if (source != HeightSource.World && !UniversalScaling.ManualScalingAllowed)
                    {
                        __result = false;
                    }
                    ValueTuple<float, float> valueTuple;
                    if (source != HeightSource.User)
                    {
                        if (source != HeightSource.External)
                        {
                            valueTuple = new ValueTuple<float, float>(0.01f, 10000f);
                        }
                        else
                        {
                            valueTuple = new ValueTuple<float, float>(UniversalScaling._worldMinimum ?? 0.01f, UniversalScaling._worldMaximum ?? 10000f);
                        }
                    }
                    else
                    {
                        valueTuple = new ValueTuple<float, float>(heightMin, heightMax);
                    }
                    ValueTuple<float, float> valueTuple2 = valueTuple;
                    float item = valueTuple2.Item1;
                    float item2 = valueTuple2.Item2;
                    float num = Mathf.Clamp(meters, item, Mathf.Max(item, item2));
                    if (source == HeightSource.User)
                    {
                        UniversalScaling._lastUserHeight = num;
                    }
                    if (source == HeightSource.World)
                    {
                        UniversalScaling._worldDroveHeight = true;
                    }
                    PlayerSetup.Instance.SetUniversalScaling(num, source == HeightSource.User);
                    __result = true;

                    return false;
                }
            }
            catch (Exception ex)
            {
                MelonLogger.Warning("Error in OnClampHeightToRange \n" + ex.ToString());
            }
            return true;
        }


        [HarmonyPrefix]
        [HarmonyPatch(typeof(UniversalScaling), nameof(ABI_RC.Systems.AvatarScaling.UniversalScaling.OnGestureStay))]
        internal static bool OnOnGestureStay(float distance, Transform leftHand, Transform rightHand)
        {
            try
            {
                if (Main.extendGestureScaling.Value)
                {
                    if (UniversalScaling._gestureMode == 0 || !UniversalScaling.ManualScalingAllowed)
                    {
                        return false;
                    }
                    if (!UniversalScaling.IsGripping() || (UniversalScaling._gestureMode == 2 && !UniversalScaling.AreTriggersDown()))
                    {
                        UniversalScaling._gestureHolding = false;
                        return false;
                    }
                    if (!UniversalScaling._gestureHolding)
                    {
                        UniversalScaling._gestureHolding = true;
                        UniversalScaling.BeginHold(distance);
                        return false;
                    }
                    //OnTrySetHeight enforces world limits, so just using Melonpref values here
                    var heightMax = Main.gestureMax.Value;
                    var heightMin = Main.gestureMin.Value;

                    float num = UniversalScaling._gestureStartDistance / Mathf.Max(distance, 0.01f);
                    float num2 = Mathf.Pow(UniversalScaling._gestureInvert ? (1f / num) : num, 0.35f);
                    float num3 = Mathf.Clamp(UniversalScaling._gestureStartHeight * num2, heightMin, Mathf.Max(heightMin, heightMax));
                    float num4;

                    bool flag = UniversalScaling.TryGetSnapHeight(distance, out num4);
                    if (flag)
                    {
                        num3 = num4;
                    }
                    UniversalScaling._smoothedHeight = Mathf.Lerp(UniversalScaling._smoothedHeight, num3, 1f - Mathf.Exp(-12f * Time.deltaTime));
                    float num5 = Mathf.Round(UniversalScaling._smoothedHeight * 100f) / 100f;
                    UniversalScaling.TrySetHeight(num5, HeightSource.User);
                    CVRGestureRecognizer.Instance.Indicator.ShowHeight(leftHand.position, rightHand.position, num5, flag);
                    return false;
                }
            }
            catch (Exception ex)
            {
                MelonLogger.Warning("Error in OnOnGestureStay \n" + ex.ToString());
            }
            return true;
        }

    }
}
