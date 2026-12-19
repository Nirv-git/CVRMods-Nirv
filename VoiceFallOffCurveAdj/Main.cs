using ABI.CCK.Components;
using ABI_RC.Core;
using ABI_RC.Core.Player;
using ABI_RC.Core.Savior;
using ABI_RC.Systems.Audio;
using ABI_RC.Systems.Audio;
using ABI_RC.Systems.Audio.Attenuation;
using ABI_RC.Systems.Communications;
using ABI_RC.Systems.Communications.Audio;
using ABI_RC.Systems.Communications.Audio.Components;
using ABI_RC.Systems.Communications.Settings;
using HarmonyLib;
using MelonLoader;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
using UIExpansionKit.API;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UIElements;


[assembly: MelonGame(null, "ChilloutVR")]
[assembly: MelonInfo(typeof(VoiceFallOffCurveAdj.Main), "VoiceFallOffCurveAdj", VoiceFallOffCurveAdj.Main.versionStr, "Nirvash")]
[assembly: AssemblyVersion(VoiceFallOffCurveAdj.Main.versionStr)]
[assembly: AssemblyFileVersion(VoiceFallOffCurveAdj.Main.versionStr)]
[assembly: MelonColor(ConsoleColor.DarkCyan)]

namespace VoiceFallOffCurveAdj
{
    public class Main : MelonMod
    {
        public static MelonLogger.Instance Logger;
        public const string versionStr = "0.1.5";

        public static MelonPreferences_Category cat;
        private const string catagory = "VoiceFallOffCurveAdj";

        public static MelonPreferences_Entry<bool> changeVolumeCurve, useNirvMiscPage;
        public static MelonPreferences_Entry<float> rolloffExponent, fadeStartRatio, nearDistance;
        //public static MelonPreferences_Entry<bool> info;

        public static bool _changeVolumeCurve = true;
        public static float _exponent = 0.75f;
        public static float _fadeStart = 0.75f;
        public static float _nearDist = 1.0f;

        public static bool firstRun = true;

        public override void OnApplicationStart()
        {
            Logger = new MelonLogger.Instance("VoiceFallOffCurveAdj", ConsoleColor.DarkCyan);

            cat = MelonPreferences.CreateCategory(catagory, "VoiceFallOffCurveAdj");

            changeVolumeCurve = MelonPreferences.CreateEntry(catagory, nameof(changeVolumeCurve), true, "Change Voice Rolloff");
            rolloffExponent = MelonPreferences.CreateEntry(catagory, nameof(rolloffExponent), .75f, "Rolloff Exponent (Default:0.75) [Primary Curve]");
            fadeStartRatio = MelonPreferences.CreateEntry(catagory, nameof(fadeStartRatio), .75f, "Fade Start Ratio (Default:0.75) [Fade to 0 at the end]");
            nearDistance = MelonPreferences.CreateEntry(catagory, nameof(nearDistance), 1f, "Near Distance (Default:1) [Below this volume is 100%]");

            useNirvMiscPage = MelonPreferences.CreateEntry(catagory, nameof(useNirvMiscPage), true, "BTKUI - Use 'NirvMisc' page instead of custom page. (Restart req)");

            changeVolumeCurve.OnEntryValueChanged.Subscribe((oldValue, newValue) => RefreshCache());
            rolloffExponent.OnEntryValueChanged.Subscribe((oldValue, newValue) => RefreshCache());
            fadeStartRatio.OnEntryValueChanged.Subscribe((oldValue, newValue) => RefreshCache());
            nearDistance.OnEntryValueChanged.Subscribe((oldValue, newValue) => RefreshCache());

            RefreshCache();
            CustomUI.InitUi();
        }

        public override void OnSceneWasLoaded(int buildIndex, string sceneName)
        {
            switch (buildIndex)//Without switch this would run 3 times at world load
            {
                case 0: break;
                case 1: break;
                case 2: break;
                default:
                    if (firstRun)
                    {
                        firstRun = false;
                    }
                    break;
            }
        }

        public static void RefreshCache()
        {
            _changeVolumeCurve = changeVolumeCurve.Value;
            _exponent = Mathf.Clamp(rolloffExponent.Value, 0.05f, 5.0f);
            _fadeStart = Mathf.Clamp(fadeStartRatio.Value, 0.05f, 0.99f);
            _nearDist = Mathf.Clamp(nearDistance.Value, 0.1f, 5.0f);
        }



        public static void CompareCurves()
        {
            Main.Logger.Msg(ConsoleColor.Blue, $"===============================================================");

            _changeVolumeCurve = false;
            Main.Logger.Msg(ConsoleColor.Cyan, $"Stock Curve:");
            DrawCurveInConsole(ConsoleColor.DarkCyan);

            _changeVolumeCurve = true;
            Main.Logger.Msg(ConsoleColor.Cyan, $"Custom Curve:");
            DrawCurveInConsole(ConsoleColor.DarkCyan);
            RefreshCache();
        }

        public static void DrawCurveInConsole(ConsoleColor color, float resolution = 0.01f, int height = 20, int width = 96)
        {
            float maxDistance = Comms_SettingsHandler.FalloffDistance;

            float minValue = float.MaxValue;
            float maxValue = float.MinValue;
            float tStart = 0f;
            float tEnd = maxDistance;

            // Calculate scaling factors for width
            float step = (tEnd - tStart) / width;

            // Find min and max values to scale the graph properly
            for (float t = tStart; t <= tEnd; t += resolution)
            {
                float value = CVRDistanceAttenuation.Voice(t, maxDistance);
                if (value > maxValue) maxValue = value;
                if (value < minValue) minValue = value;
            }

            string outLine = "Curve:\n";
            // Generate each line of the graph
            for (int i = 0; i <= height; i++)
            {
                float graphLine = minValue + (maxValue - minValue) * (height - i) / height;
                string line = string.Format("{0:F2} |", graphLine).PadRight(8); // Pad for alignment of graph
                for (float t = tStart; t <= tEnd; t += step)
                {
                    float value = CVRDistanceAttenuation.Voice(t, maxDistance);
                    if (Mathf.Abs(value - graphLine) < (maxValue - minValue) / height * 0.5f)
                        line += "*";
                    else
                        line += " ";
                }
                outLine += line + "\n"; 
                //Main.Logger.Msg(line);
            }

            string bottomKey = new string(' ', 8); // Offset for the vertical scale

            

            string valueKey = new string(' ', 8); // Offset for the vertical scale
            for (int j = 0; j <= width; j++)
            {
                if (j % (width / 8) == 0)  // Only mark each 1/8 increment
                {
                    bottomKey += "|";
                    float timeAtPosition = tStart + (tEnd - tStart) * j / width;
                    valueKey += string.Format("{0:F2}m", timeAtPosition).PadRight((width / 8));
                }
                else
                {
                    bottomKey += " ";
                }
            }

            var maxDist = MetaPort.Instance.settings.GetSettingsInt("AudioPlayerVoiceAttenuationDistanceFalloff", 8) - 1; //STOCK CURVE CUTS OFF LAST 
            string valueKeyDist = new string(' ', 8); // Offset for the vertical scale
            for (int j = 0; j <= width; j++)
            {
                if (j % (width / 8) == 0)  // Only mark each 1/8 increment
                {
                    float timeAtPosition = tStart + (tEnd - tStart) * j / width;
                    valueKeyDist += string.Format("{0:F2}", timeAtPosition / maxDist).PadRight((width / 8));
                }
            }
            
            outLine += bottomKey + "\n";
            outLine += valueKeyDist + "\n";
            outLine += valueKey + "\n";


            outLine += new string(' ', 36) + $"Time range: {tStart:F2} to {tEnd:F2}, Value range: {minValue:F2} to {maxValue:F2}" + "\n";
            //foreach (Keyframe kf in curve.keys)
            //{
            //    outLine += $"T:{kf.time:F2}V:{kf.value:F2}In:{kf.inTangent:F2}Out:{kf.outTangent:F2}" + " | ";
            //}
            Main.Logger.Msg(color, outLine);
        }

        public static void PrintCurveValues(AnimationCurve curve, float resolution)
        {
            if (curve == null)
            {
                Main.Logger.Warning("AnimationCurve is null!");
                return;
            }
            Main.Logger.Msg(ConsoleColor.Yellow, "Curve Values:");
            for (float t = curve.keys[0].time; t <= curve.keys[curve.length - 1].time; t += resolution)
            {
                float value = curve.Evaluate(t);
                Main.Logger.Msg($"Time: {t:F2} Value {value:F2}");
            }
            // Ensure the last value is printed if the loop ends due to precision issues
            float lastTime = curve.keys[curve.length - 1].time;
            if (lastTime % resolution != 0)
            {
                float lastValue = curve.Evaluate(lastTime);
                Main.Logger.Msg($"Time: {lastTime:F2} Value {lastValue:F2}");
            }
        }
    
        public static float CustomVoice(float distance, float maxDistance)
        {
            float clampedMax = Mathf.Max(maxDistance, 1.5f);
            if (distance >= clampedMax)
            {
                return 0.0f;
            }

            //Scale fade value
            float fadeStartDist = clampedMax * Main._fadeStart;

            //Limit nearDist if maxDistance (fadeStartDist) is lower than it
            float effectiveNear = Mathf.Clamp(Main._nearDist, 0.01f, fadeStartDist);

            //Near-field plateau + power-law decay
            float gain = distance <= effectiveNear
                ? 1.0f
                : Mathf.Pow(effectiveNear / distance, Main._exponent);

            //SmoothStep fade window over [fadeStartDist, clampedMax]
            if (distance > fadeStartDist)
            {
                float t = (distance - fadeStartDist) / (clampedMax - fadeStartDist);
                gain *= 1.0f - Mathf.SmoothStep(0.0f, 1.0f, t);
            }
            return gain;
        }
    }

    [HarmonyPatch]
    internal class HarmonyPatches
    {
        [HarmonyPrefix]
        [HarmonyPatch(typeof(ABI_RC.Systems.Audio.Attenuation.CVRDistanceAttenuation), nameof(CVRDistanceAttenuation.Voice))]
        internal static bool OnVoice(ref float __result, float distance, float maxDistance)
        {
            if (!Main._changeVolumeCurve)
                return true;
            __result = Main.CustomVoice(distance, maxDistance);
            return false;
        }
    }
}








