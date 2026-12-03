// Tekla pakaitalai dialogo nuotraukoms be Teklos. Tik tai, ką naudoja StructusForma ir dialogų failai.
using System;
using System.Drawing;
using System.Windows.Forms;

namespace Tekla.Structures.Dialog
{
    public class StructuresExtender
    {
        public void SetAttributeName(Control c, string n) { }
        public void SetAttributeTypeName(Control c, string n) { }
        public void SetBindPropertyName(Control c, string n) { }
        public void SetIsFilter(Control c, bool v) { }
    }

    public class PluginFormBase : Form
    {
        protected StructuresExtender structuresExtender = new StructuresExtender();   // kaip Tekloje – sukuria bazė
        public event EventHandler AttributesLoadedFromModel;
        protected void Apply() { }
        protected void Modify() { }
        protected void Get() { }
        protected void ToggleSelection() { }
        protected void SetAttributeValue(Control c, object v) { }
        protected void Touch() { if (AttributesLoadedFromModel != null) AttributesLoadedFromModel(this, EventArgs.Empty); }
    }
}

namespace Tekla.Structures.Dialog.UIControls
{
    /// <summary>Teklos presetų eilutė: Save · Load · [sąrašas] · Save as · [vardas] (išvaizda – kaip Tekloje).</summary>
    public class SaveLoad : UserControl
    {
        public SaveLoad()
        {
            Height = 34;
            BackColor = Color.White;
            Button s = new Button { Text = "Save", Bounds = new Rectangle(0, 5, 70, 25) };
            Button l = new Button { Text = "Load", Bounds = new Rectangle(76, 5, 64, 25) };
            ComboBox c = new ComboBox { Bounds = new Rectangle(146, 6, 250, 24), DropDownStyle = ComboBoxStyle.DropDownList };
            c.Items.Add("standard"); c.SelectedIndex = 0;
            Button sa = new Button { Text = "Save as", Bounds = new Rectangle(404, 5, 96, 25) };
            TextBox t = new TextBox { Text = "standard", Bounds = new Rectangle(506, 6, 250, 24) };
            Controls.AddRange(new Control[] { s, l, c, sa, t });
        }
    }

    /// <summary>Rebar katalogo „Select“ mygtukas.</summary>
    public class ReinforcementCatalog : UserControl
    {
        public string SelectedRebarGrade { get; set; }
        public string SelectedRebarSize { get; set; }
        public event EventHandler SelectClicked;
        public event EventHandler SelectionDone;
        public ReinforcementCatalog()
        {
            Size = new Size(66, 25);
            Button b = new Button { Text = "Select...", Dock = DockStyle.Fill };
            b.Click += delegate
            {
                if (SelectClicked != null) SelectClicked(this, EventArgs.Empty);
                if (SelectionDone != null) SelectionDone(this, EventArgs.Empty);
            };
            Controls.Add(b);
        }
    }
}
