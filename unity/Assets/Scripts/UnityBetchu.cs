using System.Collections.Generic;
using UnityEngine;
using Bounds2D = UnityEngine.Rect;

namespace Betchu
{
    public sealed class UnityBetchu : MonoBehaviour
    {
        const int Width = 420, Height = 800;
        const string HeadingFont = "Fonts/Cafe24Ssurround";
        const string NameFont = "Fonts/Stars-Regular";
        Play play;
        CanvasSurface surface;
        Vector2? released;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void StartGame()
        {
#if !UNITY_EDITOR
            if (System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-betchu-check") >= 0)
            {
                try
                {
                    new PlayerCheck().Run();
                    Debug.Log("BETCHU_PLAYER_OK title, resources, JSON, hatch");
                    Application.Quit(0);
                }
                catch (System.Exception error)
                {
                    Debug.LogException(error);
                    Application.Quit(1);
                }
                return;
            }
#endif
            if (Object.FindAnyObjectByType<UnityBetchu>() == null)
                new GameObject("BETCHU").AddComponent<UnityBetchu>();
        }

#if !UNITY_EDITOR
        // An explicit batch-player check. No GUI calls or access to the user's save directory.
        sealed class PlayerCheck : Surface
        {
            readonly HashSet<string> art = new HashSet<string>();
            readonly string[] saves = new string[2];
            bool titleSeen;

            public void Run()
            {
                var play = new Play(this);
                play.Frame(0);
                if (play.screen != "title" || !titleSeen || art.Contains("logo"))
                    throw new System.Exception("Title initialization failed");
                if (Resources.Load<Font>(HeadingFont) == null || Resources.Load<Font>(NameFont) == null)
                    throw new System.Exception("Missing display font");
                foreach (string pet in new[] {"starlight", "wave", "sunset", "forest"})
                    foreach (string look in new[] {"egg", "baby_idle", "intermediate_idle", "final_idle", "badge", "aura",
                                                   "egg_back", "baby_back", "intermediate_back", "final_back"})
                        CheckArt(pet + "_" + look);
                for (int i=0; i<Gear.Items.Length; i++) CheckArt("gear" + i);
                foreach (string icon in new[] {"back", "bag", "cloud", "coin", "glint", "heart", "home", "meadow",
                                               "nut", "pet", "quests", "shadow", "switch"}) CheckArt(icon);
                var game = Rules.New(true, Play.Species[0], 0, Play.Species[1], 1);
                if (Rules.Tutorial(game) != null) throw new System.Exception("Tutorial creation failed");
                game.turn = 1;
                Save(game);
                game = Load(true);
                Quest q = game.quests[0];
                if (game.players[0].name != "Starlight" || !q.tutorial || Rules.Approve(game, q, true) != null ||
                    Rules.Finish(game, q) != null || Rules.Result(game, q, true) != null ||
                    Rules.Confirm(game, q) != null || !game.players[0].hatched || game.players[0].coins != 1100)
                    throw new System.Exception("JSON or hatch check failed");
                Debug.Log("BETCHU artwork loaded: " + art.Count);
            }

            void CheckArt(string id)
            {
                if (!art.Add(id)) return;
                var texture = Resources.Load<Texture2D>("Art/" + id);
                if (texture == null) throw new System.Exception("Missing art: " + id);
                if (HasTranslucentAccents(id))
                {
                    if (!texture.isReadable) throw new System.Exception("Unreadable portrait: " + id);
                    var pixels = texture.GetPixels32();
                    int shaded = ShadeAccents(pixels, texture.width, texture.height, id.StartsWith("forest_"));
                    if (id.EndsWith("_final_idle") && shaded == 0)
                        throw new System.Exception("No translucent accents: " + id);
                }
            }
            public override void Image(string id, int x, int y, int w, int h) => CheckArt(id);
            public override Game Load(bool practice)
            {
                string json = saves[practice ? 1 : 0];
                return json == null ? null : JsonUtility.FromJson<Game>(json);
            }
            public override void Save(Game game) => saves[game.practice ? 1 : 0] = JsonUtility.ToJson(game);
            public override void Rect(int x, int y, int w, int h, int radius, int rgb, int alpha) { }
            public override void Text(string value, int x, int y, int w, int h, int size, int color, int align, bool bold)
            {
                if (value == "BETCHU" && color == 0x126650) titleSeen = true;
            }
            public override string Field(string text, int limit, int x, int y, int w, int h) => text;
            public override void Chime() { }
            public override void Exit() { }
        }
#endif

        void Awake()
        {
            Application.targetFrameRate = 60;
            // Use a single release stream for both taps and mouse clicks.
            Input.simulateMouseWithTouches = true;
            if (Object.FindAnyObjectByType<AudioListener>() == null)
                gameObject.AddComponent<AudioListener>();
            surface = new CanvasSurface();
            play = new Play(surface);
        }

        void Update()
        {
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                released = null;
                play.Back();
            }
            else if (Input.GetMouseButtonUp(0))
            {
                Vector3 mouse = Input.mousePosition;
                released = new Vector2(mouse.x, Screen.height - mouse.y);
            }
        }

        void OnGUI()
        {
            Bounds2D safe = Screen.safeArea;
            float scale = Mathf.Min(safe.width / Width, safe.height / Height);
            if (scale <= 0f) return;
            var view = new Bounds2D(safe.center.x - Width * scale / 2f,
                Screen.height - safe.center.y - Height * scale / 2f, Width * scale, Height * scale);

            // Layout, input and repaint can all run in one frame. Consume each tap only once.
            int x = -1, y = -1;
            if (released.HasValue && view.Contains(released.Value))
            {
                x = Mathf.FloorToInt((released.Value.x - view.x) / scale);
                y = Mathf.FloorToInt((released.Value.y - view.y) / scale);
            }
            released = null;

            if (Event.current.type == EventType.Repaint)
                GUI.DrawTexture(new Bounds2D(0, 0, Screen.width, Screen.height), Texture2D.whiteTexture,
                    ScaleMode.StretchToFill, true, 0, new Color32(226, 239, 231, 255), 0, 0);

            GUI.BeginGroup(view);
            try
            {
                surface.Begin(scale);
                play.Frame(Time.realtimeSinceStartup, x, y);
                surface.End();
            }
            finally { GUI.EndGroup(); }
        }

        void OnApplicationPause(bool paused)
        {
            if (paused) play?.Save();
        }

        void OnApplicationQuit() => play?.Save();

        public static bool HasTranslucentAccents(string id)
        {
            return (id.StartsWith("starlight_") || id.StartsWith("forest_")) &&
                   (id.Contains("_baby_") || id.Contains("_intermediate_") || id.Contains("_final_")) &&
                   (id.EndsWith("_idle") || id.EndsWith("_back"));
        }

        // Keep white bodies, black eyes, the brown beak and the translucent silhouette fringe intact.
        static float AccentWeight(Color32 p, bool forest, bool crown)
        {
            if (p.a < 160) return 0f;
            int top = System.Math.Max(p.r, System.Math.Max(p.g, p.b));
            int chroma = top - System.Math.Min(p.r, System.Math.Min(p.g, p.b));
            if (top < 112 || chroma < 28) return 0f;
            if (forest)
            {
                bool green = p.g >= p.r - 14 && p.g > p.b + 25;
                bool amber = crown && p.r > 139 && p.g > 76 && p.r > p.g && p.g > p.b + 22;
                if (!green && !amber) return 0f;
            }
            else
            {
                bool lilac = p.r > 101 && p.b > p.g + 20 && p.r >= p.g - 9 && p.b >= p.r - 14;
                bool yellow = p.r > 166 && p.g > 104 && p.g >= p.r - 120 && p.g > p.b + 40;
                if (!lilac && !yellow) return 0f;
            }
            return Mathf.Clamp01((chroma - 28) / 34f) * Mathf.Clamp01((p.a - 160) / 70f);
        }

        static int ShadeAccents(Color32[] pixels, int width, int height, bool forest)
        {
            // Unity pixel rows start at the bottom. Sample untouched rows towards the upper left
            // to add a narrow reflection just inside each colored shape.
            int inset = System.Math.Max(1, width / 145);
            int crown = height * 65 / 100;
            int changed = 0;
            for (int y = 0; y < height; y++)
            for (int x = 0; x < width; x++)
            {
                int index = y * width + x;
                Color32 p = pixels[index];
                float mask = AccentWeight(p, forest, y >= crown);
                if (mask <= 0) continue;
                float rim = 0;
                for (int d = inset; d <= 2 * inset; d += inset)
                {
                    float neighbor = x < d || y + d >= height ? 0f :
                        AccentWeight(pixels[index + d * (width - 1)], forest, y + d >= crown);
                    rim += (1 - neighbor) * (d == inset ? .19f : .09f);
                }
                float shine = mask * (.025f + rim);
                pixels[index] = new Color32(
                    (byte)Mathf.Lerp(p.r, 255, shine), (byte)Mathf.Lerp(p.g, 255, shine),
                    (byte)Mathf.Lerp(p.b, 255, shine), (byte)(p.a * (1f - .18f * mask)));
                changed++;
            }
            return changed;
        }

        static Texture2D PortraitTexture(Texture2D source, string id)
        {
            if (!HasTranslucentAccents(id) || !source.isReadable) return source;
            var pixels = source.GetPixels32();
            ShadeAccents(pixels, source.width, source.height, id.StartsWith("forest_"));
            var portrait = new Texture2D(source.width, source.height, TextureFormat.RGBA32, true)
            {
                name = id, wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Trilinear
            };
            portrait.SetPixels32(pixels);
            portrait.Apply(true, true);
            return portrait;
        }

        sealed class CanvasSurface : Surface
        {
            const string EditorName = "BetchuInput";
            readonly Dictionary<string, Texture2D> art = new Dictionary<string, Texture2D>();
            readonly AudioClip chime = Resources.Load<AudioClip>("Audio/chime");
            readonly GUIContent content = new GUIContent();
            readonly GUIStyle label, field;
            readonly Font heading = Resources.Load<Font>(HeadingFont);
            readonly Font names = Resources.Load<Font>(NameFont);
            readonly List<string> parts = new List<string>(5);
            readonly List<float> widths = new List<float>(5);
            readonly Font regular;
            bool fieldOpen, fieldDrawn, paint;
            float scale;

            public CanvasSurface()
            {
                regular = Font.CreateDynamicFontFromOSFont(new[] {
                    "Malgun Gothic", "맑은 고딕", "Apple SD Gothic Neo", "Noto Sans CJK KR",
                    "Noto Sans KR", "NanumGothic", "Droid Sans Fallback", "Arial"
                }, 32);
                label = new GUIStyle {
                    font = regular, clipping = TextClipping.Clip, richText = false, wordWrap = false
                };
                field = new GUIStyle(label) { alignment = TextAnchor.MiddleLeft };
                field.normal.textColor = field.active.textColor = field.focused.textColor =
                    field.hover.textColor = Tint(0x223d40);
            }

            public void Begin(float pixelsPerUnit)
            {
                scale = pixelsPerUnit;
                paint = Event.current.type == EventType.Repaint;
                fieldDrawn = false;
            }

            public void End()
            {
                if (fieldOpen && !fieldDrawn)
                {
                    GUI.FocusControl(null);
                    fieldOpen = false;
                }
            }

            static Color32 Tint(int rgb, int alpha = 255) =>
                new Color32((byte)(rgb >> 16), (byte)(rgb >> 8), (byte)rgb, (byte)alpha);

            // Scale bounds directly so IME candidates, the caret and glyphs use native screen pixels.
            Bounds2D Pixels(int x, int y, int w, int h) =>
                Bounds2D.MinMaxRect(Mathf.Round(x * scale), Mathf.Round(y * scale),
                    Mathf.Round((x + w) * scale), Mathf.Round((y + h) * scale));

            public override void Rect(int x, int y, int w, int h, int radius, int rgb, int alpha)
            {
                if (!paint || w <= 0 || h <= 0) return;
                GUI.DrawTexture(Pixels(x, y, w, h), Texture2D.whiteTexture,
                    ScaleMode.StretchToFill, true, 0, Tint(rgb, alpha), 0, radius * scale);
            }

            public override void Image(string id, int x, int y, int w, int h)
            {
                if (!paint) return;
                if (!art.TryGetValue(id, out Texture2D texture))
                {
                    texture = Resources.Load<Texture2D>("Art/" + id);
                    if (texture != null) texture = PortraitTexture(texture, id);
                    art.Add(id, texture);
                    if (texture == null) Debug.LogWarning("Missing artwork in Resources/Art/" + id);
                }
                if (texture != null) GUI.DrawTexture(Pixels(x, y, w, h), texture, ScaleMode.StretchToFill);
            }

            bool SupportsCafe24(string text)
            {
                if (heading == null) return false;
                foreach (char c in text)
                    if (c != ' ' && !heading.HasCharacter(c)) return false;
                return true;
            }

            public override void Text(string value, int x, int y, int w, int h, int size, int color, int align, bool bold)
            {
                if (!paint || string.IsNullOrEmpty(value)) return;
                var box = Pixels(x, y, w, h);
                bool title = SupportsCafe24(value);
                // A name can share a line with a Korean stage, a player number or the second name.
                // Measure the entire line first so mixing fonts keeps the original alignment.
                parts.Clear();
                widths.Clear();
                int at = 0;
                while (at < value.Length)
                {
                    int next = value.Length;
                    string found = null;
                    foreach (var name in Play.Species)
                    {
                        int i = value.IndexOf(name, at, System.StringComparison.Ordinal);
                        if (i < 0 || i >= next || (i > 0 && !char.IsWhiteSpace(value[i-1]))) continue;
                        int end = i + name.Length;
                        if (end < value.Length && !char.IsWhiteSpace(value[end]) && value[end] != '의') continue;
                        next = i;
                        found = name;
                    }
                    if (next > at) parts.Add(at == 0 && next == value.Length ? value : value.Substring(at, next - at));
                    if (found == null) break;
                    parts.Add(found);
                    at = next + found.Length;
                }
                if (parts.Count == 1)
                {
                    DrawPart(value, box, size, color, align, bold, title);
                    return;
                }
                float width = 0;
                foreach (string part in parts)
                {
                    SetType(part, size, bold, title);
                    float measured = Mathf.Ceil(label.CalcSize(content).x);
                    widths.Add(measured);
                    width += measured;
                }
                float fit = Mathf.Min(1f, box.width / Mathf.Max(1f, width));
                float left = box.x + (box.width - width * fit) * (align < 0 ? 0f : align > 0 ? 1f : .5f);
                for (int i = 0; i < parts.Count; i++)
                {
                    float right = left + widths[i] * fit;
                    var cell = Bounds2D.MinMaxRect(Mathf.Round(left), box.yMin, Mathf.Round(right), box.yMax);
                    DrawPart(parts[i], cell, size, color, 0, bold, title);
                    left = right;
                }
            }

            bool SetType(string value, int size, bool bold, bool title)
            {
                bool logo = value == "BETCHU" && size > 60;
                bool name = names != null && (logo || System.Array.IndexOf(Play.Species, value) >= 0);
                content.text = value;
                label.font = name ? names : title ? heading : regular;
                label.fontStyle = bold && !title && !name ? FontStyle.Bold : FontStyle.Normal;
                float typeScale = name && !logo ? (size < 20 ? 1.42f : 1.3f) : 1f;
                label.fontSize = Mathf.Max(1, Mathf.RoundToInt(size * scale * typeScale));
                return name;
            }

            void DrawPart(string value, Bounds2D box, int size, int color, int align, bool bold, bool title)
            {
                bool name = SetType(value, size, bold, title);
                label.alignment = align < 0 ? TextAnchor.MiddleLeft :
                    align > 0 ? TextAnchor.MiddleRight : TextAnchor.MiddleCenter;
                label.normal.textColor = Tint(color);
                while (label.fontSize > 1)
                {
                    Vector2 measured = label.CalcSize(content);
                    if (measured.x <= box.width && measured.y <= box.height) break;
                    float fit = Mathf.Min(box.width / measured.x, box.height / measured.y);
                    label.fontSize = Mathf.Clamp(Mathf.FloorToInt(label.fontSize * fit), 1, label.fontSize - 1);
                }
                if (value == "BETCHU" && size > 60)
                {
                    // A light outline keeps the single green wordmark legible over the meadow.
                    var outline = box;
                    outline.y += 5f * scale;
                    label.normal.textColor = new Color32(15, 69, 50, 112);
                    label.Draw(outline, content, false, false, false, false);
                    label.normal.textColor = Color.white;
                    for (int i = 0; i < 12; i++)
                    {
                        float angle = i * Mathf.PI / 6;
                        outline.x = box.x + Mathf.Cos(angle) * 3f * scale;
                        outline.y = box.y + Mathf.Sin(angle) * 3f * scale;
                        label.Draw(outline, content, false, false, false, false);
                    }
                    label.normal.textColor = Tint(color);
                }
                label.Draw(box, content, false, false, false, false);
                if ((name || (title && size >= 20)) && color != 0xFFFFFF)
                {
                    // Clip the second pass to the upper strokes, with the same baseline as the first.
                    GUI.BeginGroup(new Bounds2D(box.x, box.y, box.width, Mathf.Round(box.height * .45f)));
                    try
                    {
                        label.normal.textColor = new Color32(255, 255, 255, 38);
                        label.Draw(new Bounds2D(0, 0, box.width, box.height), content, false, false, false, false);
                    }
                    finally { GUI.EndGroup(); }
                }
            }

            public override string Field(string text, int limit, int x, int y, int w, int h)
            {
                fieldDrawn = true;
                field.font = SupportsCafe24(text ?? "") ? heading : regular;
                field.fontSize = Mathf.Max(1, Mathf.RoundToInt(17 * scale));
                GUI.SetNextControlName(EditorName);
                string result = GUI.TextField(Pixels(x, y, w, h), text ?? "", limit, field);
                if (!fieldOpen && paint)
                {
                    GUI.FocusControl(EditorName);
                    fieldOpen = true;
                }
                return result;
            }

            static string PathFor(bool practice) => Slot.PathFor(Application.persistentDataPath, practice);

            public override Game Load(bool practice) =>
                Slot.Read(PathFor(practice), JsonUtility.FromJson<Game>);

            public override void Save(Game game) =>
                Slot.Write(PathFor(game.practice), JsonUtility.ToJson(game));

            public override void Chime()
            {
                if (chime != null) AudioSource.PlayClipAtPoint(chime, Vector3.zero);
            }

            public override void Exit()
            {
#if UNITY_EDITOR
                UnityEditor.EditorApplication.isPlaying = false;
#else
                Application.Quit();
#endif
            }
        }
    }
}
