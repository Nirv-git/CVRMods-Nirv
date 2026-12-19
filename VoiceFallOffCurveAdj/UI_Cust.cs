using ABI_RC.Core.InteractionSystem;
using ABI_RC.Core.Savior;
using ABI_RC.Systems.ChatBox;
using ABI_RC.Systems.UI.UILib;
using ABI_RC.Systems.UI.UILib.UIObjects;
using ABI_RC.Systems.UI.UILib.UIObjects.Components;
using MelonLoader;
using Mono.CSharp;
using Mono.WebBrowser.DOM;
using Semver;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using UnityEngine;

namespace VoiceFallOffCurveAdj
{
    public class CustomUI
    {
        public static void loadAssets()
        {
            QuickMenuAPI.PrepareIcon(ModName, "NirvMisc", Assembly.GetExecutingAssembly().GetManifestResourceStream("VoiceFallOffCurveAdj.Icons.NirvMisc.png"));
        }

        public static string ModName = "NirvBTKUI";

        public static Category mainCat;
        public static Page pageVoiceCurveRoot;

        public static void InitUi()
        {
            if (!Main.useNirvMiscPage.Value)
            {
                ModName = "voiceFallOffCurveAdjMod";
            }

            loadAssets();

            var page = pageVoiceCurveRoot;
            if (Main.useNirvMiscPage.Value)
            {
                Page pageNirv = Page.GetOrCreatePage(ModName, "Nirv Misc Page", true, "NirvMisc");
                pageNirv.MenuTitle = "Nirv Misc Page";
                pageNirv.MenuSubtitle = "Misc page for mods by Nirv, can disable this in MelonPrefs for the individual mods";

                var catNirv = pageNirv.AddCategory("Voice FallOff Curve Adj");
                page = new Page(ModName, "Voice FallOff Curve Adj", false);
                QuickMenuAPI.AddRootPage(page);
                catNirv.AddButton("Open Voice FallOff Curve Adj Settings", "null", "Opens the page for Voice FallOff Curve Adj").OnPress += () =>
                {
                    page.OpenPage();
                };
            }
            else
            {
                var cat = QuickMenuAPI.MiscTabPage.AddCategory("Voice FallOff Curve Adj", ModName);
                page = new Page(ModName, "Voice FallOff Curve Adj", false);
                QuickMenuAPI.AddRootPage(page);
                cat.AddButton("Open Voice FallOff Curve Adj Settings", "null", "Opens the page for Voice FallOff Curve Adj").OnPress += () =>
                {
                    page.OpenPage();
                };
            }
            
            pageVoiceCurveRoot = page;
            GeneratePage();
            //QuickMenuAPI.OnOpenedPage += OnPageChange;
            //QuickMenuAPI.OnBackAction += OnPageChange;
        }

        private static void GeneratePage()
        {
            
            var page = pageVoiceCurveRoot;

            var cat = page.AddCategory("", false);
            cat.AddToggle("Change Voice Rolloff", "Enable/disables custom rolloff", Main.changeVolumeCurve.Value).OnValueUpdated += action =>
            {
                Main.changeVolumeCurve.Value = action;
            };


            cat.AddSlider("Rolloff Exponent", "Higher numbers cause a sharper rolloff (Default:0.75)", Main.rolloffExponent.Value, 0f, 5f).OnValueUpdated += action =>
            {
                Main.rolloffExponent.Value = action;
            };

            cat.AddSlider("Fade Start Ratio", "Fraction of Max Falloff Distance where the curve smoothly drops to 0 (Default:0.75)",
                Main.fadeStartRatio.Value, 0f, 1f).OnValueUpdated += action =>
            {
                Main.fadeStartRatio.Value = action;
            };

            cat.AddSlider("Near Distance", "Radius in meters around the speaker where voice stays at 100% volume before rolloff begins. (Default:1)",
                Main.nearDistance.Value, 0f, 5f).OnValueUpdated += action =>
            {
                Main.nearDistance.Value = action;
            };

            cat.AddButton("Print to Console", "null", "Prints a graph to console").OnPress += () =>
            {
                Main.CompareCurves();
            };

        }

       

    }
}