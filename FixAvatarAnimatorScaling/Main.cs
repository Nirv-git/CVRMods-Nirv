using ABI_RC.Core;
using MelonLoader;
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Threading;
using UnityEngine;
using UnityEngine.Networking;
using ABI_RC.Systems.AvatarScaling;



[assembly: MelonGame(null, "ChilloutVR")]
[assembly: MelonInfo(typeof(FixAvatarAnimatorScaling.Main), "FixAvatarAnimatorScaling", FixAvatarAnimatorScaling.Main.versionStr, "Nirvash")]
[assembly: AssemblyVersion(FixAvatarAnimatorScaling.Main.versionStr)]
[assembly: AssemblyFileVersion(FixAvatarAnimatorScaling.Main.versionStr)]
[assembly: MelonColor(ConsoleColor.Cyan)]

namespace FixAvatarAnimatorScaling
{
    public class Main : MelonMod
    {
        public static MelonLogger.Instance Logger;
        public const string versionStr = "0.0.5";

        public static MelonPreferences_Category cat;
        private const string catagory = "FixAvatarAnimatorScaling";
        public static MelonPreferences_Entry<bool> blockDetection;
        public static MelonPreferences_Entry<bool> bypassRestrictions;
        public static MelonPreferences_Entry<bool> extendGestureScaling;
        public static MelonPreferences_Entry<float> gestureMin, gestureMax;



        public override void OnApplicationStart()
        {
            Logger = new MelonLogger.Instance("FixAvatarAnimatorScaling", ConsoleColor.Blue);

            cat = MelonPreferences.CreateCategory(catagory, "Fix Avatar Animator Scaling");

            blockDetection = MelonPreferences.CreateEntry(catagory, nameof(blockDetection), true, "Suppress BlockScalingDetection() on avatar load to allow animator to set scale");
            bypassRestrictions = MelonPreferences.CreateEntry(catagory, nameof(bypassRestrictions), true, "Bypass 0.2-5m limits and use 0.01-10000m or world limits if exist");
            extendGestureScaling = MelonPreferences.CreateEntry(catagory, nameof(extendGestureScaling), false, "Extend gesture scaling range");
            gestureMin = MelonPreferences.CreateEntry(catagory, nameof(gestureMin), 0.05f, "Gesture Scaling Min");
            gestureMax = MelonPreferences.CreateEntry(catagory, nameof(gestureMax), 10f, "Gesture Scaling Max");
        }
    }
}

