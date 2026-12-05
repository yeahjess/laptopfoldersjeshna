// Pocket Folders: a small, original Windows desktop app for smartphone-style app folders.
// Built with the .NET Framework compiler included with Windows.
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;

sealed class FolderData
{
    public string Id, Name, Picture;
    public List<ShortcutData> Items = new List<ShortcutData>();
    public static readonly string Root = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "Pocket Folders");
    static string Enc(string s) { return Convert.ToBase64String(Encoding.UTF8.GetBytes(s ?? "")); }
    static string Dec(string s) { return Encoding.UTF8.GetString(Convert.FromBase64String(s)); }
    public string FilePath { get { return Path.Combine(Root, Id + ".pfolder"); } }
    public void Save()
    {
        Directory.CreateDirectory(Root);
        var lines = new List<string> { Enc(Name), Enc(Picture ?? "") };
        foreach (var item in Items) lines.Add(Enc(item.Path) + "\t" + Enc(item.Name));
        File.WriteAllLines(FilePath, lines, new UTF8Encoding(false));
        DesktopLink.Refresh(this);
    }
    public static FolderData Load(string path)
    {
        try
        {
            var l = File.ReadAllLines(path, Encoding.UTF8);
            if (l.Length < 2) return null;
            var f = new FolderData { Id = Path.GetFileNameWithoutExtension(path), Name = Dec(l[0]), Picture = Dec(l[1]) };
            foreach (var line in l.Skip(2))
            {
                var p = line.Split('\t');
                if (p.Length == 2) f.Items.Add(new ShortcutData { Path = Dec(p[0]), Name = Dec(p[1]) });
            }
            return f;
        }
        catch { return null; }
    }
    public static List<FolderData> All()
    {
        Directory.CreateDirectory(Root);
        return Directory.GetFiles(Root, "*.pfolder").Select(Load).Where(x => x != null).OrderBy(x => x.Name).ToList();
    }
}

sealed class ShortcutData { public string Path, Name; }

static class DesktopLink
{
    static string Desktop { get { return Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory); } }
    public static void Refresh(FolderData f)
    {
        try
        {
            Directory.CreateDirectory(Desktop);
            using (var icon = IconMaker.Create(f)) using (var output = File.Create(IconMaker.IconPath(f))) icon.Save(output);
            var type = Type.GetTypeFromProgID("WScript.Shell");
            dynamic shell = Activator.CreateInstance(type);
            string safe = string.Join("_", f.Name.Split(Path.GetInvalidFileNameChars()));
            dynamic link = shell.CreateShortcut(Path.Combine(Desktop, safe + ".lnk"));
            link.TargetPath = Application.ExecutablePath;
            link.Arguments = "--open " + f.Id;
            link.WorkingDirectory = Path.GetDirectoryName(Application.ExecutablePath);
            link.Description = "Open " + f.Name;
            link.IconLocation = IconMaker.IconPath(f) + ",0";
            link.Save();
            System.Runtime.InteropServices.Marshal.FinalReleaseComObject(link);
            System.Runtime.InteropServices.Marshal.FinalReleaseComObject(shell);
        }
        catch (Exception ex) { MessageBox.Show("Couldn't update the desktop shortcut.\n" + ex.Message, "Pocket Folders"); }
    }
}

static class IconMaker
{
    public static string IconPath(FolderData f) { Directory.CreateDirectory(FolderData.Root); return Path.Combine(FolderData.Root, f.Id + ".ico"); }
    static GraphicsPath Round(RectangleF r, float radius)
    {
        var p = new GraphicsPath(); float d = radius * 2;
        p.AddArc(r.X, r.Y, d, d, 180, 90); p.AddArc(r.Right - d, r.Y, d, d, 270, 90);
        p.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90); p.AddArc(r.X, r.Bottom - d, d, d, 90, 90); p.CloseFigure(); return p;
    }
    public static Icon Create(FolderData f)
    {
        using (var b = new Bitmap(256, 256))
        using (var g = Graphics.FromImage(b))
        {
            g.SmoothingMode = SmoothingMode.AntiAlias; g.InterpolationMode = InterpolationMode.HighQualityBicubic; g.Clear(Color.Transparent);
            var box = new RectangleF(10, 10, 236, 236);
            if (!string.IsNullOrEmpty(f.Picture) && File.Exists(f.Picture))
            {
                using (var image = Image.FromFile(f.Picture))
                using (var clip = Round(box, 42))
                {
                    g.SetClip(clip); float scale = Math.Max(box.Width / image.Width, box.Height / image.Height);
                    float w = image.Width * scale, h = image.Height * scale;
                    g.DrawImage(image, box.X + (box.Width - w) / 2, box.Y + (box.Height - h) / 2, w, h);
                    g.ResetClip(); using (var pen = new Pen(Color.FromArgb(100, 45, 45, 52), 4)) g.DrawPath(pen, clip);
                }
            }
            else
            {
                using (var path = Round(box, 46))
                using (var brush = new LinearGradientBrush(box, Color.FromArgb(242, 230, 226, 247), Color.FromArgb(242, 206, 218, 241), 45f)) g.FillPath(brush, path);
                int count = Math.Min(f.Items.Count, 4); int cell = 82;
                for (int i = 0; i < count; i++)
                {
                    int x = 38 + (i % 2) * 91, y = 38 + (i / 2) * 91;
                    using (var tile = Round(new RectangleF(x, y, cell, cell), 18))
                    using (var fill = new SolidBrush(Color.FromArgb(220, 255, 255, 255))) g.FillPath(fill, tile);
                    using (var ic = ShortcutIcon.Get(f.Items[i].Path))
                    {
                        if (ic != null) g.DrawImage(ic, new Rectangle(x + 12, y + 12, 58, 58));
                        else { using (var font = new Font("Segoe UI", 23, FontStyle.Bold)) using (var brush = new SolidBrush(Color.FromArgb(80, 72, 110))) g.DrawString(Initial(f.Items[i].Name), font, brush, x + 20, y + 19); }
                    }
                }
            }
            using (var ms = new MemoryStream())
            {
                b.Save(ms, System.Drawing.Imaging.ImageFormat.Png); byte[] png = ms.ToArray();
                using (var outp = new MemoryStream()) using (var w = new BinaryWriter(outp))
                {
                    w.Write((short)0); w.Write((short)1); w.Write((short)1); w.Write((byte)0); w.Write((byte)0); w.Write((byte)0); w.Write((byte)0); w.Write((short)1); w.Write((short)32); w.Write(png.Length); w.Write(22); w.Write(png); w.Flush(); outp.Position = 0; return new Icon(outp);
                }
            }
        }
    }
    static string Initial(string s) { return string.IsNullOrEmpty(s) ? "?" : s.Substring(0, 1).ToUpperInvariant(); }
}

static class ShortcutIcon
{
    public static Image Get(string path)
    {
        try
        {
            if (Directory.Exists(path)) return SystemIcons.WinLogo.ToBitmap();
            if (File.Exists(path)) { using (var i = Icon.ExtractAssociatedIcon(path)) if (i != null) return i.ToBitmap(); }
            return SystemIcons.Application.ToBitmap();
        }
        catch { return SystemIcons.Application.ToBitmap(); }
    }
}

static class Ask
{
    public static string Text(string title, string prompt, string initial)
    {
        using (var form = new Form { Text = title, Width = 390, Height = 155, StartPosition = FormStartPosition.CenterParent, FormBorderStyle = FormBorderStyle.FixedDialog, MaximizeBox = false, MinimizeBox = false })
        using (var label = new Label { Text = prompt, Left = 14, Top = 14, Width = 345 })
        using (var box = new TextBox { Text = initial, Left = 14, Top = 40, Width = 345 })
        using (var ok = new Button { Text = "Save", DialogResult = DialogResult.OK, Left = 270, Top = 78, Width = 88 })
        using (var cancel = new Button { Text = "Cancel", DialogResult = DialogResult.Cancel, Left = 174, Top = 78, Width = 88 })
        {
            form.Controls.AddRange(new Control[] { label, box, ok, cancel }); form.AcceptButton = ok; form.CancelButton = cancel;
            return form.ShowDialog() == DialogResult.OK ? box.Text.Trim() : null;
        }
    }
}

sealed class ManagerForm : Form
{
    FlowLayoutPanel list;
    public ManagerForm()
    {
        Text = "Pocket Folders"; Width = 760; Height = 560; MinimumSize = new Size(620, 430); StartPosition = FormStartPosition.CenterScreen;
        BackColor = Color.FromArgb(246, 242, 234); Font = new Font("Segoe UI", 10); Build(); RefreshList();
    }
    void Build()
    {
        var top = new Panel { Dock = DockStyle.Top, Height = 118, Padding = new Padding(24, 20, 24, 12) };
        var title = new Label { Text = "Your desktop folders", Font = new Font("Segoe UI", 22, FontStyle.Bold), AutoSize = true, ForeColor = Color.FromArgb(38, 39, 44), Location = new Point(20, 12) };
        var sub = new Label { Text = "Keep apps, files and websites together.", AutoSize = true, ForeColor = Color.DimGray, Location = new Point(23, 55) };
        var add = new Button { Text = "+  New folder", Width = 130, Height = 38, Anchor = AnchorStyles.Right | AnchorStyles.Top, Left = 575, Top = 24, BackColor = Color.FromArgb(95, 83, 151), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
        add.Click += (s, e) => CreateFolder(); top.Controls.AddRange(new Control[] { title, sub, add });
        list = new FlowLayoutPanel { Dock = DockStyle.Fill, AutoScroll = true, Padding = new Padding(20, 2, 20, 18), WrapContents = true };
        Controls.Add(list); Controls.Add(top);
    }
    void CreateFolder()
    {
        string name = Ask.Text("New folder", "What do you want to call it?", "School"); if (string.IsNullOrWhiteSpace(name)) return;
        var f = new FolderData { Id = Guid.NewGuid().ToString("N"), Name = name };
        f.Save(); RefreshList(); new FolderForm(f).Show(this);
    }
    void RefreshList()
    {
        list.Controls.Clear();
        var all = FolderData.All();
        if (all.Count == 0) { list.Controls.Add(new Label { Text = "No folders yet. Choose New folder to make your first one.", AutoSize = true, ForeColor = Color.DimGray, Margin = new Padding(12, 30, 8, 8) }); return; }
        foreach (var f in all)
        {
            var card = new Panel { Width = 205, Height = 120, BackColor = Color.White, Margin = new Padding(8), Padding = new Padding(12), Cursor = Cursors.Hand };
            var icon = new PictureBox { Width = 44, Height = 44, Location = new Point(14, 14), SizeMode = PictureBoxSizeMode.Zoom };
            using (var i = IconMaker.Create(f)) icon.Image = i.ToBitmap();
            var name = new Label { Text = f.Name, Left = 68, Top = 16, Width = 120, Height = 22, Font = new Font("Segoe UI", 10, FontStyle.Bold) };
            var meta = new Label { Text = f.Items.Count + (f.Items.Count == 1 ? " item" : " items"), Left = 68, Top = 42, Width = 120, ForeColor = Color.Gray };
            var open = new Button { Text = "Open folder", Left = 12, Top = 73, Width = 178, Height = 32, FlatStyle = FlatStyle.Flat };
            var del = new Button { Text = "x", Left = 176, Top = 12, Width = 22, Height = 22, FlatStyle = FlatStyle.Flat, ForeColor = Color.Gray };
            open.Click += (s, e) => new FolderForm(f).Show(this);
            del.Click += (s, e) => { if (MessageBox.Show(this, "Delete '" + f.Name + "'? The shortcuts inside the app will be removed, but the original files stay where they are.", "Delete folder", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes) { try { File.Delete(f.FilePath); string safe = string.Join("_", f.Name.Split(Path.GetInvalidFileNameChars())); File.Delete(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory), safe + ".lnk")); } catch { } RefreshList(); } };
            card.Controls.AddRange(new Control[] { icon, name, meta, open, del }); list.Controls.Add(card);
        }
    }
}

sealed class FolderForm : Form
{
    FolderData data; FlowLayoutPanel flow; Label heading;
    public FolderForm(FolderData folder)
    {
        data = folder; Text = folder.Name; Width = 520; Height = 470; MinimumSize = new Size(400, 360); StartPosition = FormStartPosition.CenterScreen;
        BackColor = Color.FromArgb(249, 246, 239); Font = new Font("Segoe UI", 9.5f); AllowDrop = true;
        var bar = new Panel { Dock = DockStyle.Top, Height = 85, Padding = new Padding(16) };
        heading = new Label { Text = data.Name, Font = new Font("Segoe UI", 17, FontStyle.Bold), AutoSize = true, Location = new Point(17, 12) };
        var add = new Button { Text = "+ Add", Left = 16, Top = 48, Width = 76, Height = 28 };
        var logo = new Button { Text = "Folder logo", Left = 100, Top = 48, Width = 105, Height = 28 };
        var rename = new Button { Text = "Rename", Left = 213, Top = 48, Width = 82, Height = 28 };
        add.Click += (s, e) => AddMenu(add); logo.Click += (s, e) => LogoMenu(logo); rename.Click += (s, e) => Rename();
        bar.Controls.AddRange(new Control[] { heading, add, logo, rename });
        flow = new FlowLayoutPanel { Dock = DockStyle.Fill, AutoScroll = true, Padding = new Padding(16), AllowDrop = true };
        flow.DragEnter += HandleDragEnter; flow.DragDrop += DropFiles; DragEnter += HandleDragEnter; DragDrop += DropFiles;
        Controls.Add(flow); Controls.Add(bar); RenderItems();
    }
    void LogoMenu(Control at)
    {
        var menu = new ContextMenuStrip(); menu.Items.Add("Use app-grid icon", null, (s, e) => { data.Picture = null; Save(); });
        menu.Items.Add("Upload a picture...", null, (s, e) => ChoosePicture()); menu.Show(at, new Point(0, at.Height));
    }
    void AddMenu(Control at)
    {
        var menu = new ContextMenuStrip(); menu.Items.Add("Apps or files...", null, (s, e) => AddFiles());
        menu.Items.Add("A website...", null, (s, e) => AddWebsite()); menu.Show(at, new Point(0, at.Height));
    }
    void AddWebsite()
    {
        string address = Ask.Text("Add a website", "Website address", "https://"); if (string.IsNullOrWhiteSpace(address)) return;
        if (!address.Contains("://")) address = "https://" + address;
        Uri uri; if (!Uri.TryCreate(address, UriKind.Absolute, out uri) || (uri.Scheme != "http" && uri.Scheme != "https")) { MessageBox.Show(this, "Enter a valid http or https website address.", "Pocket Folders"); return; }
        if (!data.Items.Any(x => x.Path == uri.ToString())) data.Items.Add(new ShortcutData { Path = uri.ToString(), Name = uri.Host });
        Save(); RenderItems();
    }
    void ChoosePicture()
    {
        using (var d = new OpenFileDialog { Title = "Choose a picture for this folder", Filter = "Images|*.png;*.jpg;*.jpeg;*.bmp;*.gif" })
        {
            if (d.ShowDialog(this) != DialogResult.OK) return;
            try { string dir = Path.Combine(FolderData.Root, "pictures"); Directory.CreateDirectory(dir); string ext = Path.GetExtension(d.FileName); string copy = Path.Combine(dir, data.Id + ext); File.Copy(d.FileName, copy, true); data.Picture = copy; Save(); }
            catch (Exception ex) { MessageBox.Show(this, "Couldn't use that image.\n" + ex.Message, "Pocket Folders"); }
        }
    }
    void Rename()
    {
        string n = Ask.Text("Rename folder", "Folder name", data.Name); if (string.IsNullOrWhiteSpace(n)) return;
        data.Name = n; Text = n; heading.Text = n; Save();
    }
    void AddFiles()
    {
        using (var d = new OpenFileDialog { Title = "Add apps, files or shortcuts", Filter = "All files|*.*", Multiselect = true })
            if (d.ShowDialog(this) == DialogResult.OK) AddPaths(d.FileNames);
    }
    void HandleDragEnter(object sender, DragEventArgs e) { e.Effect = e.Data.GetDataPresent(DataFormats.FileDrop) ? DragDropEffects.Copy : DragDropEffects.None; }
    void DropFiles(object sender, DragEventArgs e) { var p = e.Data.GetData(DataFormats.FileDrop) as string[]; if (p != null) AddPaths(p); }
    void AddPaths(IEnumerable<string> paths)
    {
        foreach (var p in paths) if (!data.Items.Any(x => string.Equals(x.Path, p, StringComparison.OrdinalIgnoreCase))) data.Items.Add(new ShortcutData { Path = p, Name = Path.GetFileNameWithoutExtension(p) });
        Save(); RenderItems();
    }
    void Save() { data.Save(); }
    void RenderItems()
    {
        flow.SuspendLayout(); flow.Controls.Clear();
        foreach (var item in data.Items.ToList())
        {
            var tile = new Panel { Width = 94, Height = 100, Margin = new Padding(5), BackColor = Color.White, Tag = item, Cursor = Cursors.Hand };
            var pic = new PictureBox { Width = 44, Height = 44, Left = 25, Top = 10, SizeMode = PictureBoxSizeMode.Zoom };
            pic.Image = ShortcutIcon.Get(item.Path); var text = new Label { Text = item.Name, Left = 3, Top = 60, Width = 88, Height = 30, TextAlign = ContentAlignment.TopCenter, AutoEllipsis = true };
            var remove = new Label { Text = "x", Left = 76, Top = 0, Width = 16, Height = 18, ForeColor = Color.Gray, Cursor = Cursors.Hand };
            remove.Click += (s, e) => { data.Items.Remove(item); Save(); RenderItems(); };
            tile.Controls.AddRange(new Control[] { pic, text, remove }); tile.DoubleClick += (s, e) => OpenItem(item); pic.DoubleClick += (s, e) => OpenItem(item); text.DoubleClick += (s, e) => OpenItem(item);
            tile.MouseDown += (s, e) => { if (e.Button == MouseButtons.Left) tile.DoDragDrop(item, DragDropEffects.Move); };
            tile.DragEnter += (s, e) => { if (e.Data.GetDataPresent(typeof(ShortcutData))) e.Effect = DragDropEffects.Move; };
            tile.DragDrop += (s, e) => { var moved = e.Data.GetData(typeof(ShortcutData)) as ShortcutData; if (moved == null || moved == item) return; int old = data.Items.IndexOf(moved), dest = data.Items.IndexOf(item); data.Items.Remove(moved); data.Items.Insert(dest, moved); Save(); RenderItems(); };
            flow.Controls.Add(tile);
        }
        flow.ResumeLayout();
    }
    static void OpenItem(ShortcutData item)
    {
        try { Process.Start(new ProcessStartInfo(item.Path) { UseShellExecute = true }); }
        catch (Exception ex) { MessageBox.Show("Couldn't open this item.\n" + ex.Message, "Pocket Folders"); }
    }
}

static class Program
{
    [STAThread] static void Main(string[] args)
    {
        Application.EnableVisualStyles(); Application.SetCompatibleTextRenderingDefault(false);
        if (args.Length > 1 && args[0] == "--open")
        {
            var f = FolderData.Load(Path.Combine(FolderData.Root, args[1] + ".pfolder"));
            if (f != null) { Application.Run(new FolderForm(f)); return; }
        }
        Application.Run(new ManagerForm());
    }
}

