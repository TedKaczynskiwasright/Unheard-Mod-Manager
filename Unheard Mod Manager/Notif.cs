using System;
using System.Net;
using System.Threading;
using MelonLoader;
using UnityEngine;

namespace Unheard_Mod_Manager
{
    internal static class Notif
    {
        private const string Url = "https://raw.githubusercontent.com/TedKaczynskiwasright/Unheard-Mod-Manager/master/Ver";

        private static string current;
        private static string latest;
        private static bool available;
        private static bool closed;
        private static float startTime = -1f;
        private static Texture2D tex;
        private static GUIStyle text;
        private static GUIStyle center;

        public static void Start(string version)
        {
            current = version;
            ThreadPool.QueueUserWorkItem(_ => Check());
        }

        private static void Check()
        {
            try
            {
                ServicePointManager.SecurityProtocol = (SecurityProtocolType)3072;
                string raw;
                using (WebClient client = new WebClient())
                {
                    raw = client.DownloadString(Url).Trim();
                }

                Version newest, installed;
                if (Version.TryParse(raw.TrimStart('v', 'V'), out newest) && Version.TryParse(current, out installed) && newest > installed)
                {
                    latest = raw;
                    available = true;
                }
            }
            catch (Exception e)
            {
                MelonLogger.Warning("Update check failed: " + e.Message);
            }
        }

        public static void Draw()
        {
            if (!available || closed) return;
            if (tex == null) Setup();
            if (startTime < 0f) startTime = Time.unscaledTime;

            float t = Time.unscaledTime - startTime;
            if (t > 10.5f)
            {
                closed = true;
                return;
            }

            float p = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(Mathf.Min(t, 10.5f - t) / 0.4f));
            Rect box = new Rect((Screen.width - 380f) / 2f, Mathf.Lerp(-60f, 14f, p), 380f, 40f);

            GUI.depth = -1000;
            Fill(new Rect(box.x - 1f, box.y - 1f, box.width + 2f, box.height + 2f), new Color(0.3f, 0.3f, 0.3f));
            Fill(box, new Color(0.05f, 0.05f, 0.05f));
            Fill(new Rect(box.x, box.y, 4f, box.height), Color.white);
            GUI.Label(new Rect(box.x + 16f, box.y, 300f, box.height), "Update available: " + latest, text);

            Rect close = new Rect(box.xMax - 36f, box.y + 6f, 28f, 28f);
            GUI.Label(close, "X", center);
            if (GUI.Button(close, GUIContent.none, GUIStyle.none)) closed = true;
        }

        private static void Setup()
        {
            tex = new Texture2D(1, 1);
            tex.hideFlags = HideFlags.DontUnloadUnusedAsset;
            tex.SetPixel(0, 0, Color.white);
            tex.Apply();

            text = new GUIStyle(GUI.skin.label);
            text.fontSize = 13;
            text.fontStyle = FontStyle.Bold;
            text.alignment = TextAnchor.MiddleLeft;
            text.normal.textColor = Color.white;

            center = new GUIStyle(text);
            center.alignment = TextAnchor.MiddleCenter;
        }

        private static void Fill(Rect rect, Color color)
        {
            Color old = GUI.color;
            GUI.color = color;
            GUI.DrawTexture(rect, tex);
            GUI.color = old;
        }
    }
}