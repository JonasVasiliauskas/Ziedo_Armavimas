// =====================================================================
//  STRUCTUS komponentų dialogų bazė (Windows Forms) – bendra abiem Monolito_Armavimas komponentams
//
//  v1.11 (2026-12-03): kiekvienas laukas su Teklos filtro varnele (kairėje) – Modify keičia tik pažymėtus; ☑ / ☐ – visas.
//  v1.10 (2026-12-03): kiekvienam strypų tipui – „Pradinis numeris“ (<p>Start, numatytoji 1).
//  v1.9 (2026-12-01): „Plieno markė“ → „Armatūros klasė“, „Klasė“ → „Teklos klasė“ (numatytoji – parametras);
//                    ActiveWhen – nenaudojamos armatūros laukai pilki ir neredaguojami (ReadOnly), reikšmės lieka.
//  v1.8 (2026-12-01): numatytosios įrašomos ir perjungus skirtuką (neaktyvaus skirtuko laukus Tekla užpildo tik jį atidarius).
//  v1.5 (2026-12-01): PATAISA – susieti valdikliai laikomi protected laukuose b00…b79 (Tekla juos ieško tik tarp klasės
//                    laukų – anksčiau Modify / Get reikšmių neperduodavo); nebekuriamas naujas structuresExtender (Modify / Get
//                    neperduodavo reikšmių); teksto laukai susieti per „Text“ (kaip etalone).
//  v1.4 (2026-12-01): tuščių laukų numatytosios (Tag + FillDefaults).
//  v1.3 (2026-12-01): išvaizda pagal „STRUCTUS_Komponentu_stilius“ (2026-12-01): 900 × 640, kiekviename skirtuke –
//                    laukai kairėje (430), schema dešinėje (Schemes.cs, gyvos reikšmės), pilka pastaba po laukais;
//                    mygtukai OK (oranžinis) · Apply · Modify · Get · ☑ / ☐ · Cancel. Išdėstymas lieka Dock + TableLayoutPanel
//                    (fiksuotos koordinatės griūna esant 125 %), AutoScaleMode.Dpi. [StructuresField] vardai nepakeisti.
//  v1.2 (2026-12-01): ištrintas privatus structuresExtender (CS0108) – naudojamas paveldėtas FormBase laukas,
//                    kad Tekla matytų laukų susiejimą (Save/Load, Apply/Modify).
//  v1.1 (2026-12-01): išskirta iš Uzpildymo_Betono_Armavimas_Forma.cs (v1.0), elgsena nepakeista.
// =====================================================================
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using Tekla.Structures.Dialog;
using Tekla.Structures.Dialog.UIControls;

namespace MonolitoArmavimas
{
    public abstract class StructusForma : PluginFormBase
    {
        protected static readonly Color ORANGE = ColorTranslator.FromHtml("#FF8200");
        protected static readonly Color DARK   = ColorTranslator.FromHtml("#4B5058");
        protected static readonly Color NOTE   = ColorTranslator.FromHtml("#787C82");
        protected static readonly Color BORDER = ColorTranslator.FromHtml("#C8CBD0");

        private const int LEFT_W = 440;   // laukų stulpelis (430 + tarpas)

        private SaveLoad saveLoad;
        private TableLayoutPanel grid;   // šiuo metu pildoma lentelė
        // „Select“ mygtukai dedami į lentelę tik po visų eilučių (kitaip grupės aukštis apskaičiuojamas per mažas)
        private readonly List<KeyValuePairCat> pendingCats = new List<KeyValuePairCat>();
        private class KeyValuePairCat { public ReinforcementCatalog Cat; public int Row; }

        // Grupių ir pastabų aukštis skaičiuojamas pačiam (ne AutoSize): neaktyvaus skirtuko grupės kitaip lieka per žemos
        private readonly List<GroupBox> boxes = new List<GroupBox>();
        private readonly List<TableLayoutPanel> grids = new List<TableLayoutPanel>();
        private readonly List<Label> notes = new List<Label>();

        // Schemoms: susieti laukai pagal atributo vardą ir schemų skydeliai
        private readonly Dictionary<string, Control> fields = new Dictionary<string, Control>();
        private readonly List<Panel> schemes = new List<Panel>();

        // v1.5: Tekla (FormBase.ScanTaggedControls) susietus valdiklius ieško TIK tarp formos klasės laukų
        // (GetType().GetFields(NonPublic | Instance)) – vietiniai kintamieji ir žodynas jai nematomi.
        // Todėl kiekvienas susietas valdiklis įrašomas į laisvą protected lauką (paveldėti protected laukai matomi).
        protected Control b00, b01, b02, b03, b04, b05, b06, b07, b08, b09, b10, b11, b12, b13, b14, b15,
                          b16, b17, b18, b19, b20, b21, b22, b23, b24, b25, b26, b27, b28, b29, b30, b31,
                          b32, b33, b34, b35, b36, b37, b38, b39, b40, b41, b42, b43, b44, b45, b46, b47,
                          b48, b49, b50, b51, b52, b53, b54, b55, b56, b57, b58, b59, b60, b61, b62, b63,
                          b64, b65, b66, b67, b68, b69, b70, b71, b72, b73, b74, b75, b76, b77, b78, b79;
        private int boundCount;

        // v1.11: filtro varnelės (Teklos „IsFilter“) – Modify keičia tik pažymėtus laukus; ☑ / ☐ jas perjungia.
        // Kaip ir susieti laukai – turi būti klasės laukuose (ScanTaggedControls kitaip nemato).
        protected Control f00, f01, f02, f03, f04, f05, f06, f07, f08, f09, f10, f11, f12, f13, f14, f15,
                          f16, f17, f18, f19, f20, f21, f22, f23, f24, f25, f26, f27, f28, f29, f30, f31,
                          f32, f33, f34, f35, f36, f37, f38, f39, f40, f41, f42, f43, f44, f45, f46, f47,
                          f48, f49, f50, f51, f52, f53, f54, f55, f56, f57, f58, f59, f60, f61, f62, f63,
                          f64, f65, f66, f67, f68, f69, f70, f71, f72, f73, f74, f75, f76, f77, f78, f79;
        private int filterCount;

        private void AddFilter(string attribute)
        {
            CheckBox cb = new CheckBox();
            cb.Checked = true;
            cb.AutoSize = true;
            cb.Text = "";
            cb.Anchor = AnchorStyles.Left;
            cb.Margin = new Padding(0, 4, 2, 4);
            structuresExtender.SetAttributeName(cb, attribute);
            structuresExtender.SetAttributeTypeName(cb, null);
            structuresExtender.SetBindPropertyName(cb, null);
            structuresExtender.SetIsFilter(cb, true);
            grid.Controls.Add(cb, 0, grid.RowCount - 1);
            System.Reflection.FieldInfo f = typeof(StructusForma).GetField("f" + filterCount.ToString("00"),
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            if (f == null) throw new InvalidOperationException("StructusForma: per daug filtro varnelių (> 80)");
            f.SetValue(this, cb);
            filterCount++;
        }

        private void Keep(string attribute, Control c)
        {
            fields[attribute] = c;
            System.Reflection.FieldInfo f = typeof(StructusForma).GetField("b" + boundCount.ToString("00"),
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            if (f == null) throw new InvalidOperationException("StructusForma: per daug susietų laukų (> 80)");
            f.SetValue(this, c);
            boundCount++;
        }

        protected abstract string FormTitle { get; }
        protected abstract string FormVersion { get; }
        // Skirtukų turinys – kiekvienam komponentui savas
        protected abstract void BuildTabs(TabControl tabs);

        protected StructusForma()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            // v1.5: structuresExtender NEKURIAMAS – naudojamas FormBase sukurtas (kaip oficialiame Teklos pavyzdyje).
            // Naujas objektas (v1.0–v1.4) atjungdavo visus laukus: Modify / Get neperduodavo reikšmių.
            saveLoad = new SaveLoad();

            SuspendLayout();

            Text = FormTitle + "  " + FormVersion;
            BackColor = Color.White;
            Font = new Font("Segoe UI", 9F);
            AutoScaleMode = AutoScaleMode.Dpi;
            AutoScaleDimensions = new SizeF(96F, 96F);
            FormBorderStyle = FormBorderStyle.Sizable;
            MaximizeBox = false;
            ClientSize = new Size(900, 640);
            MinimumSize = new Size(860, 560);
            Padding = new Padding(10, 0, 10, 0);

            // ---- Skirtukai (užpildo likusią vietą) – pridedami pirmi ----
            TabControl tabs = new TabControl();
            tabs.Dock = DockStyle.Fill;
            tabs.SelectedIndexChanged += delegate { FitBoxes(); };
            BuildTabs(tabs);
            Controls.Add(tabs);

            // ---- Mygtukai apačioje: OK · Apply · Modify · Get … ☑ / ☐ · Cancel ----
            Controls.Add(BuildButtons());

            // ---- Tekla presetai (Save · Load · sąrašas · Save as · vardas) po antrašte ----
            saveLoad.Dock = DockStyle.Top;
            saveLoad.Margin = new Padding(0);
            Controls.Add(saveLoad);

            // ---- STRUCTUS antraštė pačiame viršuje (pridedama paskutinė) ----
            Panel header = new Panel();
            header.Dock = DockStyle.Top;
            header.Height = 56;
            header.BackColor = Color.White;
            header.Paint += Header_Paint;
            header.Resize += delegate { header.Invalidate(); };
            Controls.Add(header);

            // Bet kurio lauko pakeitimas – schemos persipiešia (įrašyta reikšmė iškart matoma)
            foreach (Control c in fields.Values)
            {
                TextBox t = c as TextBox;
                if (t != null) t.TextChanged += delegate { RepaintSchemes(); };
                ComboBox cb = c as ComboBox;
                if (cb != null) cb.SelectedIndexChanged += delegate { RepaintSchemes(); };
            }

            Load += delegate { FitBoxes(); };
            Resize += delegate { FitBoxes(); };

            // v1.4: tušti laukai užpildomi numatytosiomis (Tag = ta pati reikšmė, kurią naudoja komponentas, kai laukas tuščias).
            // Tekla reikšmes įrašo vėliau nei Shown / AttributesLoadedFromModel – todėl dar po 300 ir 1000 ms (etalono 03 pamoka).
            Timer t1 = new Timer(); t1.Interval = 300;
            t1.Tick += delegate { t1.Stop(); FillDefaults(); };
            Timer t2 = new Timer(); t2.Interval = 1000;
            t2.Tick += delegate { t2.Stop(); FillDefaults(); };
            EventHandler later = delegate { FillDefaults(); t1.Stop(); t1.Start(); t2.Stop(); t2.Start(); };
            Shown += later;
            AttributesLoadedFromModel += later;
            VisibleChanged += delegate { if (Visible) later(this, EventArgs.Empty); };
            getLater = later;
            // v1.8: neaktyvaus skirtuko laukus Tekla (data binding) užpildo tik jį atidarius – dažnai tuščiais.
            // Todėl perjungus skirtuką numatytosios įrašomos dar kartą (iškart po perjungimo ir po 300 ms).
            tabs.SelectedIndexChanged += delegate
            {
                if (IsHandleCreated) BeginInvoke((MethodInvoker)FillDefaults);
                t1.Stop(); t1.Start();
            };

            ResumeLayout(false);
            PerformLayout();
        }

        private EventHandler getLater;

        /// <summary>Tuščius laukus užpildo numatytosiomis (Tag); sąrašas be pasirinkimo – numatytuoju punktu.</summary>
        protected void FillDefaults()
        {
            foreach (Control c in fields.Values)
            {
                TextBox t = c as TextBox;
                if (t != null && string.IsNullOrEmpty(t.Text) && t.Tag is string && ((string)t.Tag).Length > 0)
                    t.Text = (string)t.Tag;
                ComboBox cb = c as ComboBox;
                if (cb != null && cb.SelectedIndex < 0 && cb.Items.Count > 0)
                    cb.SelectedIndex = cb.Tag is int ? (int)cb.Tag : 0;
            }
            RepaintSchemes();
        }

        private Control BuildButtons()
        {
            TableLayoutPanel bar = new TableLayoutPanel();
            bar.Dock = DockStyle.Bottom;
            bar.Height = 52;
            bar.Padding = new Padding(0, 10, 0, 8);
            bar.ColumnCount = 7;
            bar.RowCount = 1;
            for (int i = 0; i < 4; i++) bar.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 108F));
            bar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            bar.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 108F));
            bar.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 100F));

            Button bOk = FBtn("OK", true);
            Button bApply = FBtn("Apply", false);
            Button bModify = FBtn("Modify", false);
            Button bGet = FBtn("Get", false);
            Button bToggle = FBtn("☑ / ☐", false);
            bToggle.Font = new Font("Segoe UI Symbol", 10F);
            Button bCancel = FBtn("Cancel", false);
            bar.Controls.Add(bOk, 0, 0);
            bar.Controls.Add(bApply, 1, 0);
            bar.Controls.Add(bModify, 2, 0);
            bar.Controls.Add(bGet, 3, 0);
            bar.Controls.Add(bToggle, 5, 0);
            bar.Controls.Add(bCancel, 6, 0);
            bCancel.Margin = new Padding(8, 0, 0, 0);

            ToolTip tips = new ToolTip();
            tips.SetToolTip(bOk, "Pritaikyti ir uždaryti");
            tips.SetToolTip(bModify, "Pakeisti pažymėtą komponentą šiais nustatymais");
            tips.SetToolTip(bGet, "Paimti nustatymus iš pažymėto komponento");
            tips.SetToolTip(bToggle, "Įjungti / išjungti visus laukus");

            bOk.Click += delegate { Apply(); Close(); };
            bApply.Click += delegate { Apply(); };
            bModify.Click += delegate { Modify(); };
            bGet.Click += delegate { Get(); if (getLater != null) getLater(this, EventArgs.Empty); };
            bToggle.Click += delegate { ToggleSelection(); };
            bCancel.Click += delegate { Close(); };
            CancelButton = bCancel;
            return bar;
        }

        private Button FBtn(string text, bool primary)
        {
            Button b = new Button();
            b.Text = text;
            b.UseVisualStyleBackColor = false;
            b.FlatStyle = FlatStyle.Flat;
            b.Dock = DockStyle.Fill;
            b.Margin = new Padding(0, 0, 8, 0);
            if (primary)
            {
                b.BackColor = ORANGE; b.ForeColor = Color.White; b.FlatAppearance.BorderSize = 0;
                b.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            }
            else
            {
                b.BackColor = Color.White; b.ForeColor = DARK; b.FlatAppearance.BorderColor = BORDER;
            }
            return b;
        }

        protected void FitBoxes()
        {
            for (int i = 0; i < boxes.Count; i++)
            {
                GroupBox b = boxes[i];
                int w = Math.Max(100, b.Parent != null ? b.Parent.ClientSize.Width - b.Parent.Padding.Horizontal : b.Width);
                int inner = w - b.Padding.Horizontal - 6;
                Size pref = grids[i].GetPreferredSize(new Size(inner, 0));
                int top = b.DisplayRectangle.Top > 0 ? b.DisplayRectangle.Top : 18;
                b.Height = pref.Height + top + b.Padding.Bottom + 4;
            }
            // Pastabos: plotis – laukų stulpelio (neaktyvaus skirtuko tėvo plotis dar neteisingas), atsarga – viena eilutė
            int noteW = (int)Math.Round((LEFT_W - 12) * DeviceDpi / 96.0);
            foreach (Label n in notes)
            {
                Size s = TextRenderer.MeasureText(n.Text, n.Font, new Size(noteW - n.Padding.Horizontal, 0),
                    TextFormatFlags.WordBreak | TextFormatFlags.TextBoxControl);
                n.Height = s.Height + n.Padding.Vertical + n.Font.Height;
            }
        }

        private void RepaintSchemes()
        {
            UpdateActive();
            foreach (Panel p in schemes) p.Invalidate();
        }

        // ------------------------- Skirtukai -------------------------

        /// <summary>Skirtukas su laukais kairėje ir schema dešinėje (schemePage – Schemes.* konstanta).</summary>
        protected TabPage AddTab(TabControl tabs, string title, int schemePage)
        {
            TabPage t = NewPage(tabs, title);

            TableLayoutPanel split = new TableLayoutPanel();
            split.Dock = DockStyle.Fill;
            split.ColumnCount = 2;
            split.RowCount = 1;
            split.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, LEFT_W));
            split.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            split.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            Panel left = new Panel();
            left.Dock = DockStyle.Fill;
            left.AutoScroll = true;
            left.Margin = new Padding(0);
            left.Padding = new Padding(0, 0, 8, 0);
            split.Controls.Add(left, 0, 0);

            SchemePanel scheme = new SchemePanel();
            scheme.Dock = DockStyle.Fill;
            scheme.Margin = new Padding(2, 0, 0, 0);
            scheme.Paint += delegate (object s, PaintEventArgs e)
            {
                Schemes.Paint(e.Graphics, scheme.ClientSize, schemePage, SchemeValues());
            };
            split.Controls.Add(scheme, 1, 0);
            schemes.Add(scheme);

            t.Controls.Add(split);
            t.Tag = left;   // FinishBox grupes deda čia
            return t;
        }

        /// <summary>Skirtukas be schemos (pvz. „Apie“).</summary>
        protected TabPage AddPlainTab(TabControl tabs, string title)
        {
            TabPage t = NewPage(tabs, title);
            t.Tag = t;
            return t;
        }

        private static TabPage NewPage(TabControl tabs, string title)
        {
            TabPage t = new TabPage(title);
            t.BackColor = Color.White;
            t.Padding = new Padding(10, 10, 10, 8);
            tabs.TabPages.Add(t);
            return t;
        }

        /// <summary>Teksto skirtukas „Apie“.</summary>
        protected void AddAboutTab(TabControl tabs, string text)
        {
            TabPage page = AddPlainTab(tabs, "Apie");
            Label about = new Label();
            about.Dock = DockStyle.Fill;
            about.Padding = new Padding(6);
            about.ForeColor = DARK;
            about.Text = text;
            page.Controls.Add(about);
        }

        private sealed class SchemePanel : Panel
        {
            public SchemePanel() { DoubleBuffered = true; ResizeRedraw = true; BackColor = Color.White; }
        }

        /// <summary>Laukų reikšmės schemoms: raktas – atributo vardas; sąrašas – punkto nr.</summary>
        private Dictionary<string, string> SchemeValues()
        {
            Dictionary<string, string> d = new Dictionary<string, string>();
            foreach (KeyValuePair<string, Control> kv in fields)
            {
                ComboBox cb = kv.Value as ComboBox;
                if (cb != null) { if (cb.SelectedIndex >= 0) d[kv.Key] = cb.SelectedIndex.ToString(); }
                else d[kv.Key] = kv.Value.Text;
            }
            return d;
        }

        // ------------------------- Grupės ir laukai -------------------------
        protected GroupBox NewBox(string title)
        {
            GroupBox box = new GroupBox();
            box.Text = title;
            box.ForeColor = DARK;
            box.Dock = DockStyle.Top;
            box.Height = 200;
            box.Padding = new Padding(8, 6, 8, 8);

            grid = new TableLayoutPanel();
            grid.Dock = DockStyle.Fill;
            grid.AutoSize = true;
            grid.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            grid.ColumnCount = 4;
            grid.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));        // v1.11: filtro varnelė (Modify)
            grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));   // etiketė
            grid.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 120F));  // laukas
            grid.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));        // „Select“
            box.Controls.Add(grid);
            boxes.Add(box);
            grids.Add(grid);
            return box;
        }

        // Dock=Top: valdikliai pridedami atvirkščia tvarka – todėl skirtuke grupės kuriamos nuo apačios
        protected void FinishBox(TabPage page, GroupBox box, string hint)
        {
            foreach (KeyValuePairCat pc in pendingCats)
            {
                grid.Controls.Add(pc.Cat, 3, pc.Row);
                grid.SetRowSpan(pc.Cat, 2);
            }
            pendingCats.Clear();

            Control host = page.Tag as Control ?? page;
            if (hint != null)
            {
                Label h = new Label();
                h.Text = hint;
                h.ForeColor = NOTE;
                h.Dock = DockStyle.Top;
                h.AutoSize = false;
                h.Height = 44;
                h.Padding = new Padding(2, 8, 2, 4);
                host.Controls.Add(h);
                notes.Add(h);
            }
            // tarpas tarp grupių
            Panel gap = new Panel();
            gap.Dock = DockStyle.Top;
            gap.Height = 6;
            host.Controls.Add(gap);
            host.Controls.Add(box);
        }

        // ------------------------- Neaktyvūs (pilki) laukai -------------------------
        // v1.9: nenaudojamos armatūros laukai – pilki ir neredaguojami (ReadOnly, ne Enabled = false – kad Tekla
        // susiejimas Apply / Modify / Get / Save liktų nepaliestas ir reikšmės neišsitrintų).
        private readonly Dictionary<string, Label> rowLabels = new Dictionary<string, Label>();
        private readonly Dictionary<string, ReinforcementCatalog> catalogs = new Dictionary<string, ReinforcementCatalog>();
        private readonly List<KeyValuePair<Func<bool>, string[]>> activeRules = new List<KeyValuePair<Func<bool>, string[]>>();
        private Label lastLabel;

        /// <summary>Laukai attrs aktyvūs tik kai active() == true (keli taisyklės tam pačiam laukui – visos turi tenkinti).</summary>
        protected void ActiveWhen(Func<bool> active, params string[] attrs)
        {
            activeRules.Add(new KeyValuePair<Func<bool>, string[]>(active, attrs));
        }

        /// <summary>Sąrašo pasirinkimas; nepasirinkus – numatytasis punktas (Tag).</summary>
        protected int Choice(string attribute)
        {
            Control c;
            ComboBox cb = fields.TryGetValue(attribute, out c) ? c as ComboBox : null;
            if (cb == null) return -1;
            if (cb.SelectedIndex >= 0) return cb.SelectedIndex;
            return cb.Tag is int ? (int)cb.Tag : 0;
        }

        private void UpdateActive()
        {
            if (activeRules.Count == 0) return;
            Dictionary<string, bool> on = new Dictionary<string, bool>();
            foreach (KeyValuePair<Func<bool>, string[]> r in activeRules)
            {
                bool a = r.Key();
                foreach (string attr in r.Value) on[attr] = (on.ContainsKey(attr) ? on[attr] : true) && a;
            }
            foreach (KeyValuePair<string, bool> kv in on)
            {
                Control c;
                if (fields.TryGetValue(kv.Key, out c))
                {
                    TextBox t = c as TextBox;
                    if (t != null && t.ReadOnly == kv.Value)
                    {
                        t.ReadOnly = !kv.Value;
                        t.ForeColor = kv.Value ? SystemColors.WindowText : NOTE;
                        t.TabStop = kv.Value;
                    }
                    ComboBox cb = c as ComboBox;
                    if (cb != null) cb.ForeColor = kv.Value ? SystemColors.WindowText : NOTE;
                }
                Label l;
                if (rowLabels.TryGetValue(kv.Key, out l)) l.ForeColor = kv.Value ? DARK : Color.FromArgb(170, 170, 170);
                ReinforcementCatalog cat;
                if (catalogs.TryGetValue(kv.Key, out cat)) cat.Enabled = kv.Value;
            }
        }

        protected void NewRow(string label)
        {
            int row = grid.RowCount;
            grid.RowCount = row + 1;
            grid.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            Label l = new Label();
            lastLabel = l;
            l.Text = label;
            l.ForeColor = DARK;
            l.AutoSize = true;
            l.Anchor = AnchorStyles.Left;
            l.Margin = new Padding(2, 4, 6, 4);
            grid.Controls.Add(l, 1, row);
        }

        // Etiketė + teksto laukas, susietas su komponento atributu
        // def – numatytoji (= komponento reikšmė tuščiam laukui); "" – laukas lieka tuščias (pvz. „tuščia – pagal katalogą“)
        protected TextBox AddRow(string label, string attribute, string type, string def = "")
        {
            NewRow(label);
            TextBox t = new TextBox();
            t.Tag = def;
            t.Dock = DockStyle.Fill;
            t.Margin = new Padding(0, 2, 0, 2);
            structuresExtender.SetAttributeName(t, attribute);
            structuresExtender.SetAttributeTypeName(t, type);
            structuresExtender.SetBindPropertyName(t, "Text");
            grid.Controls.Add(t, 2, grid.RowCount - 1);
            AddFilter(attribute);
            Keep(attribute, t);
            rowLabels[attribute] = lastLabel;
            return t;
        }

        // Etiketė + išskleidžiamas sąrašas (reikšmė – eilės numeris 0, 1, 2 …)
        protected ComboBox AddCombo(string label, string attribute, string[] items, int def = 0)
        {
            NewRow(label);
            ComboBox c = new ComboBox();
            c.Tag = def;
            c.DropDownStyle = ComboBoxStyle.DropDownList;
            c.Items.AddRange(items);
            c.Dock = DockStyle.Fill;
            c.Margin = new Padding(0, 2, 0, 2);
            structuresExtender.SetAttributeName(c, attribute);
            structuresExtender.SetAttributeTypeName(c, "Integer");
            structuresExtender.SetBindPropertyName(c, "SelectedIndex");
            grid.Controls.Add(c, 2, grid.RowCount - 1);
            AddFilter(attribute);
            Keep(attribute, c);
            rowLabels[attribute] = lastLabel;
            return c;
        }

        // Vieno strypų tipo laukai: markė, dydis (+ „Select“), klasė, pavadinimas, prefiksas.
        // sym – strypo žymėjimas schemoje (pvz. „Ø_C“).
        // Numatytosios: markė B500B, klasė 8 (kaip komponente); dydis, pavadinimas, prefiksas – pagal strypo rūšį.
        // v1.9: „Plieno markė“ → „Armatūros klasė“, „Klasė“ → „Teklos klasė“; Teklos klasės numatytoji – parametras.
        protected void AddBarRows(string p, string sym, string size, string name, string prefix, string cls = "8")
        {
            TextBox tbGrade = AddRow("Armatūros klasė", p + "Grade", "String", "B500B");
            int gradeRow = grid.RowCount - 1;
            TextBox tbSize = AddRow(sym + " – skersmuo (dydis)", p + "Size", "String", size);
            AddRow("Teklos klasė", p + "Class", "Integer", cls);
            AddRow("Pavadinimas", p + "Name", "String", name);
            AddRow("Numeravimo prefiksas", p + "Prefix", "String", prefix);
            AddRow("Pradinis numeris", p + "Start", "Integer", "1");   // v1.10: numeravimo pradžia

            ReinforcementCatalog cat = new ReinforcementCatalog();
            catalogs[p + "Grade"] = cat;
            cat.Anchor = AnchorStyles.Left | AnchorStyles.Top;
            cat.Margin = new Padding(6, 2, 0, 2);
            cat.SelectClicked += delegate
            {
                cat.SelectedRebarGrade = tbGrade.Text;
                cat.SelectedRebarSize = tbSize.Text;
            };
            cat.SelectionDone += delegate
            {
                string grade = cat.SelectedRebarGrade, selSize = cat.SelectedRebarSize;
                if (!string.IsNullOrEmpty(grade)) { SetAttributeValue(tbGrade, grade); tbGrade.Text = grade; }
                if (!string.IsNullOrEmpty(selSize)) { SetAttributeValue(tbSize, selSize); tbSize.Text = selSize; }
            };
            KeyValuePairCat pending = new KeyValuePairCat();
            pending.Cat = cat; pending.Row = gradeRow;
            pendingCats.Add(pending);
        }

        // STRUCTUS antraštė: oranžinis [ ] rėmelis, pavadinimas, „S T R U C T U S“, versija, oranžinė linija
        private void Header_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;
            Panel p = (Panel)sender;

            using (Pen pen = new Pen(ORANGE, 2.5F))
            {
                int x0 = 4, x1 = 30, y0 = 12, y1 = 40, h = 7;
                g.DrawLines(pen, new[] { new Point(x0, y0 + h), new Point(x0, y0), new Point(x1, y0), new Point(x1, y0 + h) });
                g.DrawLines(pen, new[] { new Point(x0, y1 - h), new Point(x0, y1), new Point(x1, y1), new Point(x1, y1 - h) });
            }

            using (Font fTitle = new Font("Segoe UI", 13F))
            using (Brush bDark = new SolidBrush(DARK))
                g.DrawString(FormTitle, fTitle, bDark, 40, 14);

            using (Font fBrand = new Font("Segoe UI", 8.5F))
            using (Font fVer = new Font("Segoe UI", 7.5F))
            using (Brush bDark = new SolidBrush(DARK))
            using (Brush bVer = new SolidBrush(Color.FromArgb(150, 150, 150)))
            {
                const string word = "STRUCTUS";
                float gap = 3.5F, width = 0;
                foreach (char c in word) width += g.MeasureString(c.ToString(), fBrand, 100, StringFormat.GenericTypographic).Width + gap;
                float x = p.Width - width - 6;
                foreach (char c in word)
                {
                    g.DrawString(c.ToString(), fBrand, bDark, x, 13, StringFormat.GenericTypographic);
                    x += g.MeasureString(c.ToString(), fBrand, 100, StringFormat.GenericTypographic).Width + gap;
                }
                SizeF sv = g.MeasureString(FormVersion, fVer);
                g.DrawString(FormVersion, fVer, bVer, p.Width - sv.Width - 4, 29);
            }

            using (Pen line = new Pen(ORANGE, 2F))
                g.DrawLine(line, 0, p.Height - 4, p.Width, p.Height - 4);
        }
    }
}
