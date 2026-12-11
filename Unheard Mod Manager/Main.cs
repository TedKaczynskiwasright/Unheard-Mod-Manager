using MelonLoader;
using MelonLoader.Utils;
using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using static System.Runtime.CompilerServices.RuntimeHelpers;
using System.Linq;

[assembly: MelonInfo(typeof(Unheard_Mod_Manager.UnmodMod), "Unmod", "1.2.1", "Lunar")]

namespace Unheard_Mod_Manager
{
   
    public class UnmodMod : MelonMod
    {
        
            public override void OnInitializeMelon()
            {
                Notif.Start(Info.Version);
            }
            private const KeyCode Hotkey = KeyCode.F8;
            private const float W = 600f, H = 540f, RowH = 48f;



            private readonly List<Row> _rows = new List<Row>();
            private readonly Dictionary<string, float> _hover = new Dictionary<string, float>();

            private Rect _win = new Rect(80f, 60f, W, H);
            private Vector2 _scroll;
            private bool _show;
            private float _alpha;
            private string _status = "F8";
            private const string Off = ".disabled";
            private class Row { public string Path, Name; public long Kb; public bool On, Self; }d
            private Row _toggle;
            private bool _styles;
            private Texture2D _white;
            private GUIStyle _title, _name, _sub, _chip, _btn, _foot;

            public override void OnUpdate()
            {
                if (Input.GetKeyDown(Hotkey))
                {
                    _show = !_show;
                    if (_show) LoadRows();
                    Cursor.visible = _show;
                    Cursor.lockState = _show ? CursorLockMode.None : CursorLockMode.Locked;
                }
                if (_show && (!Cursor.visible || Cursor.lockState != CursorLockMode.None))
                {
                    Cursor.visible = true;
                    Cursor.lockState = CursorLockMode.None;
                }
                if (_toggle != null)
                {
                    ToggleRow(_toggle);
                    _toggle = null;
                    LoadRows();
                }
                _alpha = Mathf.MoveTowards(_alpha, _show ? 1f : 0f, Time.unscaledDeltaTime * 8f);
            }

            private void LoadRows()
            {
                _rows.Clear();
                string dir = MelonEnvironment.ModsDirectory;
                if (!Directory.Exists(dir)) return;

                string self = MelonAssembly != null && !string.IsNullOrEmpty(MelonAssembly.Location) ? Path.GetFileName(MelonAssembly.Location) : "";
                foreach (string f in Directory.GetFiles(dir, "*.dll").Concat(Directory.GetFiles(dir, "*.dll" + Off)))
                {
                    bool on = !f.EndsWith(Off, StringComparison.OrdinalIgnoreCase);
                    string file = Path.GetFileName(f);
                    string name = on ? file : file.Substring(0, file.Length - Off.Length);
                    _rows.Add(new Row
                    {
                        Path = f,
                        Name = name,
                        Kb = new FileInfo(f).Length / 1024,
                        On = on,
                        Self = string.Equals(name, self, StringComparison.OrdinalIgnoreCase)
                    });
                }
                _rows.Sort((a, b) => string.Compare(a.Name, b.Name, StringComparison.OrdinalIgnoreCase));
            }

            private void ToggleRow(Row row)
            {
                try
                {
                    string target = row.On ? row.Path + Off : row.Path.Substring(0, row.Path.Length - Off.Length);
                    if (File.Exists(target))
                    {
                        _status = "that file already exists";
                        return;
                    }
                    File.Move(row.Path, target);
                    _status = "restart the game to apply changes";
                }
                catch (Exception e)
                {
                    _status = "could not disable the file";
                    MelonLogger.Error("Failed to toggle mod: " + e.Message);
                }
            }

            public override void OnGUI()
            {
                Notif.Draw();
                if (_alpha <= 0.01f) return;
                InitStyles();
                float ease = 1f - Mathf.Pow(1f - _alpha, 3f);
                GUI.color = new Color(1f, 1f, 1f, _alpha);
                Rect anim = new Rect(_win.x, _win.y - (1f - ease) * 26f, W, H);
                Rect moved = GUI.Window(8101, anim, Drawwindow, GUIContent.none, GUIStyle.none);
                _win.x = moved.x;
                _win.y = moved.y + (1f - ease) * 26f;
                GUI.color = Color.white;
            }

            private void InitStyles()
            {
                if (_styles && _white != null) return;
                _white = new Texture2D(1, 1);
                _white.hideFlags = HideFlags.DontUnloadUnusedAsset;
                _white.SetPixel(0, 0, Color.white);
                _white.Apply();
                var lab = GUI.skin.label;
                _title = new GUIStyle(lab) { fontSize = 22, fontStyle = FontStyle.Bold, normal = { textColor = Color.white } };
                _name = new GUIStyle(lab) { fontSize = 13, fontStyle = FontStyle.Bold, clipping = TextClipping.Clip, wordWrap = false, normal = { textColor = Color.white } };
                _sub = new GUIStyle(lab) { fontSize = 11, clipping = TextClipping.Clip, wordWrap = false, normal = { textColor = new Color(0.55f, 0.55f, 0.55f, 1f) } };
                _chip = new GUIStyle(lab) { fontSize = 10, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter, normal = { textColor = Color.white } };
                _btn = new GUIStyle(lab) { fontSize = 11, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter, normal = { textColor = Color.white } };
                _foot = new GUIStyle(lab) { fontSize = 11, alignment = TextAnchor.MiddleLeft, normal = { textColor = new Color(0.5f, 0.5f, 0.5f, 1f) } };
                _styles = true;
            }

            private void Fill(Rect r, Color c)
            {
                Color prev = GUI.color;
                GUI.color = new Color(c.r, c.g, c.b, c.a * prev.a);
                GUI.DrawTexture(r, _white);
                GUI.color = prev;
            }

            private float Hover(string key, bool hov)
            {
                float h;
                _hover.TryGetValue(key, out h);
                if (Event.current.type == EventType.Repaint) h = Mathf.MoveTowards(h, hov ? 1f : 0f, Time.unscaledDeltaTime * 9f);
                _hover[key] = h;
                return h;
            }


            private bool Button(Rect r, string text, string key)
            {
                float h = Hover(key, r.Contains(Event.current.mousePosition));
                Fill(r, Color.Lerp(new Color(0.12f, 0.12f, 0.12f, 1f), Color.white, h));
                Color prev = GUI.color;
                float t = Mathf.Lerp(1f, 0.04f, h);
                GUI.color = new Color(t, t, t, prev.a);
                GUI.Label(r, text, _btn);
                GUI.color = prev;
                return GUI.Button(r, GUIContent.none, GUIStyle.none);
            }

            private void Drawwindow(int id)
            {
                Fill(new Rect(0f, 0f, W, H), new Color(0.2f, 0.2f, 0.2f, 1f));
                Fill(new Rect(1f, 1f, W - 2f, H - 2f), new Color(0.04f, 0.04f, 0.04f, 0.98f));

                GUI.Label(new Rect(20f, 14f, 300f, 30f), "UNMOD", _title);
                GUI.Label(new Rect(22f, 42f, 400f, 18f), "mod manager for Unheard", _sub);
              

                GUILayout.BeginArea(new Rect(14f, 76f, W - 28f, H - 76f - 70f));
                _scroll = GUILayout.BeginScrollView(_scroll, false, false, GUIStyle.none, GUIStyle.none);
                foreach (Row r in _rows) DrawRow(r);
                GUILayout.EndScrollView();
                GUILayout.EndArea();

                Fill(new Rect(0f, H - 64f, W, 1f), new Color(0.2f, 0.2f, 0.2f, 1f));
                if (Button(new Rect(14f, H - 54f, 110f, 30f), "RESCAN", "rescan")) { LoadRows(); }
                if (Button(new Rect(132f, H - 54f, 150f, 30f), "OPEN MODS FOLDER", "open")) { openModsFolder(); }
                if (Button(new Rect(W - 164f, H - 54f, 150f, 30f), "QUIT GAME", "quit")) { Application.Quit(); }
                GUI.Label(new Rect(16f, H - 22f, W - 32f, 18f), _status, _foot);

                GUI.DragWindow(new Rect(0f, 0f, W, 66f));
            }

            private void openModsFolder()
            {
                string dir = MelonEnvironment.ModsDirectory;
                if (!Directory.Exists(dir)) return;
                try
                {
                    System.Diagnostics.Process.Start(dir);
                }
                catch (Exception e)
                {
                    MelonLogger.Error("Failed to open mods folder: " + e.Message);
                }
            }


            private void DrawRow(Row r)
            {
                Rect row = GUILayoutUtility.GetRect(1f, RowH, GUILayout.ExpandWidth(true));
                GUILayout.Space(4f);
                float h = Hover("row" + r.Name, row.Contains(Event.current.mousePosition));
                Fill(row, new Color(1f, 1f, 1f, 0.03f + 0.04f * h));
                Fill(new Rect(row.x, row.y + 6f, 3f, row.height - 12f), r.On ? Color.white : new Color(0.3f, 0.3f, 0.3f, 1f));
                GUI.Label(new Rect(row.x + 14f, row.y + 6f, row.width - 300f, 20f), r.Name, _name);
                GUI.Label(new Rect(row.x + 14f, row.y + 25f, row.width - 300f, 18f), r.Kb + " kb", _sub);
                Rect chip = new Rect(row.xMax - 262f, row.y + 12f, 140f, 22f);
                Fill(chip, new Color(1f, 1f, 1f, 0.07f));
                GUI.Label(chip, r.Self ? "THIS MANAGER" : r.On ? "ENABLED" : "DISABLED", _chip);
                if (r.Self) return;
                Rect b = new Rect(row.xMax - 112f, row.y + 9f, 100f, 28f);
                if (Button(b, r.On ? "DISABLE" : "ENABLE", "tg" + r.Name)) _toggle = r;
            }


        }
    }


}
}