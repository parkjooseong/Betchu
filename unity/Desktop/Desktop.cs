using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using System.Xml;
using System.Xml.Serialization;

namespace Betchu
{
    public sealed class DesktopSurface : Surface, IDisposable
    {
        readonly Dictionary<string, Bitmap> art = new Dictionary<string, Bitmap>();
        readonly Dictionary<int, Font> fonts = new Dictionary<int, Font>();
        readonly Dictionary<int, Font> systemFonts = new Dictionary<int, Font>();
        readonly PrivateFontCollection faces = new PrivateFontCollection();
        readonly List<GCHandle> fontData = new List<GCHandle>();
        readonly FontFamily korean, stars;
        static readonly Regex SpeciesName = new Regex(@"(?<!\S)(" + String.Join("|", Play.Species) + @")(?=\s|의|$)");
        readonly string directory;
        Graphics graphics;
        internal TextBox input;
        internal bool inputUsed;
        static readonly XmlSerializer Codec = new XmlSerializer(typeof(Game));

        public DesktopSurface() : this(Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "BetchuLocal")) { }

        public DesktopSurface(string directory)
        {
            this.directory = directory;
            IncludeFace("Cafe24Ssurround.ttf");
            IncludeFace("Stars-Regular.ttf");
            foreach (var family in faces.Families)
                if (family.Name == "Stars") stars = family;
                else korean = family;
            if (stars == null || korean == null) throw new InvalidDataException("Missing BETCHU typefaces");
        }

        void IncludeFace(string name)
        {
            using (var stream = typeof(DesktopSurface).Assembly.GetManifestResourceStream(name))
            using (var reader = new BinaryReader(stream))
            {
                // GDI+ keeps this pointer until the private font collection is disposed.
                var data = reader.ReadBytes((int)stream.Length);
                var handle = GCHandle.Alloc(data, GCHandleType.Pinned);
                fontData.Add(handle);
                faces.AddMemoryFont(handle.AddrOfPinnedObject(), data.Length);
            }
        }

        public void Bind(Graphics graphics)
        {
            this.graphics = graphics;
            inputUsed = false;
            graphics.SmoothingMode = SmoothingMode.AntiAlias;
            graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
            graphics.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;
        }

        public override void Rect(int x, int y, int w, int h, int radius, int rgb, int alpha)
        {
            if (w <= 0 || h <= 0 || alpha <= 0) return;
            int d = Math.Min(2 * radius, Math.Min(w, h));
            using (var brush = new SolidBrush(Color.FromArgb(alpha, Color.FromArgb(rgb))))
            {
                if (d <= 1) { graphics.FillRectangle(brush, x, y, w, h); return; }
                using (var path = new GraphicsPath())
                {
                    path.AddArc(x, y, d, d, 180, 90);
                    path.AddArc(x+w-d, y, d, d, 270, 90);
                    path.AddArc(x+w-d, y+h-d, d, d, 0, 90);
                    path.AddArc(x, y+h-d, d, d, 90, 90);
                    path.CloseFigure();
                    graphics.FillPath(brush, path);
                }
            }
        }

        public override void Image(string id, int x, int y, int w, int h)
        {
            Bitmap bitmap;
            if (!art.TryGetValue(id, out bitmap))
            {
                using (var file = typeof(DesktopSurface).Assembly.GetManifestResourceStream(id + ".png"))
                {
                    if (file == null) throw new FileNotFoundException("Missing artwork", id + ".png");
                    using (var source = new Bitmap(file)) bitmap = new Bitmap(source);
                }
                art.Add(id, bitmap);
            }
            graphics.DrawImage(bitmap, new Rectangle(x,y,w,h));
        }

        // Native edit controls and missing symbols need a Windows-installed font.
        Font SystemFace(int size)
        {
            Font font;
            if (!systemFonts.TryGetValue(size, out font))
                systemFonts[size] = font = new Font("Malgun Gothic", size, FontStyle.Regular, GraphicsUnit.Pixel);
            return font;
        }

        Font Face(int size, bool name)
        {
            Font font;
            int key = name ? size : -size;
            if (!fonts.TryGetValue(key, out font))
            {
                var family = name ? stars : korean;
                font = new Font(family, size, family.IsStyleAvailable(FontStyle.Regular)
                    ? FontStyle.Regular : FontStyle.Bold, GraphicsUnit.Pixel);
                fonts.Add(key, font);
            }
            return font;
        }

        void Lettering(string value, Font font, RectangleF box, Color ink, bool logo)
        {
            using (var path = new GraphicsPath())
            using (var matrix = new Matrix())
            {
                path.AddString(value, stars, (int)font.Style, font.Size, PointF.Empty, StringFormat.GenericTypographic);
                var b = path.GetBounds();
                matrix.Translate(box.X + (box.Width-b.Width)/2 - b.X, box.Y + (box.Height-b.Height)/2 - b.Y);
                path.Transform(matrix);
                b = path.GetBounds();
                if (logo)
                {
                    using (var edge = new Pen(Color.White, 10f) { LineJoin = LineJoin.Round })
                        graphics.DrawPath(edge, path);
                }
                b.Inflate(4f,4f);
                Color reflection = Color.FromArgb(ink.R+(255-ink.R)/4,ink.G+(255-ink.G)/4,ink.B+(255-ink.B)/4);
                using (var fill = new LinearGradientBrush(b, reflection, ink, LinearGradientMode.Vertical))
                using (var stroke = new Pen(fill, Math.Max(1.18f, font.Size * .044f)) { LineJoin = LineJoin.Round })
                {
                    fill.InterpolationColors = new ColorBlend {
                        Colors = new[] { ink, reflection, ink, ink },
                        Positions = new[] { 0f, .32f, .46f, 1f }
                    };
                    stroke.Brush = fill;
                    graphics.FillPath(fill, path);
                    graphics.DrawPath(stroke, path);
                }
            }
        }

        public override void Text(string value, int x, int y, int w, int h, int size,
            int color, int align, bool bold)
        {
            if (String.IsNullOrEmpty(value) || w <= 0 || h <= 0) return;
            using (var style = new StringFormat(StringFormat.GenericTypographic))
            using (var brush = new SolidBrush(Color.FromArgb(255,Color.FromArgb(color))))
            {
                style.FormatFlags |= StringFormatFlags.NoWrap | StringFormatFlags.MeasureTrailingSpaces;
                style.LineAlignment = StringAlignment.Center;
                bool logo = value == "BETCHU" && size > 60;
                var parts = SpeciesName.Split(value);
                var widths = new float[parts.Length];
                var lineFonts = new Font[parts.Length];
                float width;
                do
                {
                    width = 0;
                    for (int i=0; i<parts.Length; i++)
                    {
                        if (parts[i].Length == 0) continue;
                        bool name = logo || i%2 == 1;
                        float scale = name && !logo ? (size < 20 ? 1.42f : 1.3f) : 1f;
                        var face = parts[i].IndexOfAny(new[] {'›','−','★'}) >= 0
                            ? SystemFace(size) : Face((int)Math.Round(size * scale), name);
                        lineFonts[i] = face;
                        widths[i] = graphics.MeasureString(parts[i], face, 10000, style).Width;
                        width += widths[i];
                    }
                    if (width <= w || size <= 9) break;
                    size = Math.Max(9, (int)(size * w / width));
                } while (true);
                float left = x + (w-width) * (align < 0 ? 0 : align > 0 ? 1 : .5f);
                for (int i=0; i<parts.Length; i++)
                {
                    if (parts[i].Length == 0) continue;
                    var box = new RectangleF(left,y,widths[i]+.1f,h);
                    if (logo || i%2 == 1) Lettering(parts[i],lineFonts[i],box,brush.Color,logo);
                    else graphics.DrawString(parts[i], lineFonts[i], brush, box, style);
                    left += widths[i];
                }
            }
        }

        public override string Field(string text, int limit, int x, int y, int w, int h)
        {
            inputUsed = true;
            if (input == null) { Text(text,x,y,w,h,16,0x223D40,-1,false); return text; }
            var pt = new PointF[] {new PointF(x,y), new PointF(x+w,y+h)};
            using (var transform = graphics.Transform) transform.TransformPoints(pt);
            float height = pt[1].Y - pt[0].Y;
            input.Font = SystemFace(Math.Max(11, (int)Math.Round(16f * height / h)));
            input.SetBounds((int)pt[0].X,(int)(pt[0].Y + (height-input.PreferredHeight)/2),
                (int)(pt[1].X-pt[0].X),input.PreferredHeight);
            input.MaxLength = limit;
            if (!input.Visible)
            {
                input.Text = text;
                input.Visible = true;
                input.Focus();
                input.SelectAll();
            }
            return input.Text;
        }

        public override Game Load(bool practice)
        {
            return Slot.Read(Slot.PathFor(directory, practice), delegate(string text)
            {
                var options = new XmlReaderSettings {
                    DtdProcessing = DtdProcessing.Prohibit, XmlResolver = null,
                    MaxCharactersInDocument = 16777216
                };
                using (var stream = new StringReader(text))
                using (var xml = XmlReader.Create(stream, options))
                {
                    Game g = (Game)Codec.Deserialize(xml);
                    if (g == null || g.practice != practice || g.players == null) return null;
                    foreach (Player p in g.players)
                    {
                        if (p == null || p.species < 0 || p.species >= 4 ||
                            p.owned == null || p.owned.Length != Gear.Items.Length ||
                            p.shards == null || p.shards.Length != Gear.Items.Length ||
                            p.equipped == null || p.equipped.Length != 3 || p.draws == null ||
                            p.draws.Exists(id => id < 0 || id >= 24)) return null;
                        for (int i=0; i<3; i++)
                        {
                            int id = p.equipped[i];
                            if (id != -1 && (id < 0 || id >= Gear.Items.Length ||
                                !p.owned[id] || Gear.Items[id].slot != i)) return null;
                        }
                    }
                    return g;
                }
            });
        }

        public override void Save(Game game)
        {
            var data = new StringBuilder();
            using (var xml = XmlWriter.Create(data, new XmlWriterSettings { OmitXmlDeclaration = true }))
                Codec.Serialize(xml,game);
            Slot.Write(Slot.PathFor(directory,game.practice), data.ToString());
        }

        public override void Chime() { }
        public override void Exit() { if (input != null) input.BeginInvoke(new Action(Application.Exit)); }

        public void Dispose()
        {
            foreach (var bitmap in art.Values) bitmap.Dispose();
            foreach (var font in fonts.Values) font.Dispose();
            foreach (var font in systemFonts.Values) font.Dispose();
            korean.Dispose();
            stars.Dispose();
            faces.Dispose();
            foreach (var handle in fontData) handle.Free();
            art.Clear();
            fonts.Clear();
        }
    }

    sealed class GameWindow : Form
    {
        readonly DesktopSurface surface = new DesktopSurface();
        readonly Play play;
        readonly Stopwatch clock = Stopwatch.StartNew();
        readonly Timer timer = new Timer { Interval = 33 };
        int pendingX = -1, pendingY = -1;

        internal GameWindow()
        {
            Text = "배츄  ·  BETCHU  (단독 실행판)";
            Icon = System.Drawing.Icon.ExtractAssociatedIcon(Application.ExecutablePath);
            AutoScaleMode = AutoScaleMode.None;
            BackColor = Color.FromArgb(29,48,49);
            DoubleBuffered = true;
            ResizeRedraw = true;
            StartPosition = FormStartPosition.CenterScreen;
            MinimumSize = new Size(282,468);
            int h = Math.Min(960, Screen.PrimaryScreen.WorkingArea.Height-90);
            ClientSize = new Size((int)(h*420f/800),h);
            surface.input = new TextBox { Visible=false, BorderStyle=BorderStyle.None,
                ImeMode=ImeMode.On, ForeColor=BackColor, BackColor=Color.White, Multiline=false };
            Controls.Add(surface.input);
            play = new Play(surface);
            timer.Tick += delegate { if (WindowState!=FormWindowState.Minimized) Invalidate(); };
            timer.Start();
        }

        RectangleF Viewport()
        {
            float scale = Math.Min(ClientSize.Width/420f,ClientSize.Height/800f);
            return new RectangleF((ClientSize.Width-420*scale)/2,(ClientSize.Height-800*scale)/2,
                420*scale,800*scale);
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            base.OnMouseUp(e);
            var area = Viewport();
            if (e.Button != MouseButtons.Left || !area.Contains(e.X,e.Y)) return;
            pendingX = (int)((e.X-area.X)*420/area.Width);
            pendingY = (int)((e.Y-area.Y)*800/area.Height);
            Refresh();
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys key)
        {
            if (key == Keys.Escape) { play.Back(); Refresh(); return true; }
            return base.ProcessCmdKey(ref msg,key);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            RectangleF area = Viewport();
            if (area.Width <= 0 || play == null) return;
            var canvas = e.Graphics;
            canvas.TranslateTransform(area.X,area.Y);
            canvas.ScaleTransform(area.Width/420,area.Height/800);
            canvas.SetClip(new Rectangle(0,0,420,800));
            surface.Bind(canvas);
            int x=pendingX, y=pendingY;
            pendingX=pendingY=-1;
            play.Frame((float)clock.Elapsed.TotalSeconds,x,y);
            if (!surface.inputUsed) surface.input.Visible=false;
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            play.Save();
            base.OnFormClosing(e);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) timer.Dispose();
            base.Dispose(disposing);
            if (disposing) surface.Dispose();
        }
    }

    public static class Desktop
    {
        [STAThread]
        public static void Main()
        {
            bool first;
            using (var single = new System.Threading.Mutex(true, "Local\\BetchuLocal", out first))
            {
                if (!first) return;
                Application.EnableVisualStyles();
                Application.SetCompatibleTextRenderingDefault(false);
                using (var game = new GameWindow()) Application.Run(game);
            }
        }
    }
}
