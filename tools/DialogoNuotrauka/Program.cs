// Dialogo nuotraukos be Teklos: kiekvieno komponento kiekvienas skirtukas → <UA|KA>_<n>_<skirtukas>.png.
// Argumentas – išvesties aplankas. Kai kurie laukai užpildomi pavyzdinėmis reikšmėmis, kiti palikti tušti
// (matyti, kaip schema rodo „c = 25“ ir tik žymėjimą).
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Reflection;
using System.Text.RegularExpressions;
using System.Threading;
using System.Windows.Forms;
using MonolitoArmavimas;

static class P
{
    [STAThread]
    static int Main(string[] a)
    {
        string outDir = a.Length > 0 ? a[0] : "nuotraukos";
        Directory.CreateDirectory(outDir);
        Application.EnableVisualStyles();

        int n = Shoot(new UbForma(), "UA", outDir, new Dictionary<string, string>
        {
            { "UseStrip", "1" }, { "UseC", "1" }, { "Mode", "0" }, { "Cover", "25" }, { "OMinWidth", "150" },
            { "OLGrade", "B500B" }, { "OLSize", "12" }, { "OLClass", "8" }, { "OLName", "Išilginis" }, { "OLPrefix", "I" },
            { "NTop", "2" }, { "NBot", "3" }, { "NSide", "1" },
            { "OSGrade", "B500B" }, { "OSSize", "8" }, { "OSpacing", "200" }, { "HookAngle", "135" }, { "HookFactor", "10" },
            { "KRSize", "6" }, { "KRSpacing", "300" }, { "KLSize", "12" }, { "KGap", "25" },
            { "SlabPrefix", "Gs.Pl.K" }, { "CSize", "12" }, { "LTop", "1500" }, { "LBot", "1500" }, { "MaxGap", "150" },
            { "MaxBarLen", "12000" }, { "LapFactor", "50" },
        });
        n += Shoot(new KaForma(), "KA", outDir, new Dictionary<string, string>
        {
            { "Variant", "0" }, { "Cover", "25" }, { "OffDiam", "12" }, { "Leg1", "1000" }, { "Leg2", "1000" },
            { "KGrade", "B500B" }, { "KSize", "12" }, { "KClass", "8" }, { "KName", "Kampo lankstinys" }, { "KPrefix", "KL" },
        });
        Console.WriteLine("OK " + n);
        return 0;
    }

    static int Shoot(Form f, string prefix, string outDir, Dictionary<string, string> values)
    {
        f.StartPosition = FormStartPosition.Manual;
        f.Location = new Point(-3000, -3000);
        f.ShowInTaskbar = false;
        f.Show();
        Pump();

        // Kaip Tekla FormBase.ScanTaggedControls: Control tipo laukai (GetFields NonPublic | Instance), ne null
        int scanned = 0;
        foreach (var fi in f.GetType().GetFields(BindingFlags.Instance | BindingFlags.NonPublic))
            if (typeof(Control).IsAssignableFrom(fi.FieldType) && fi.GetValue(f) != null) scanned++;
        Console.WriteLine(prefix + ": Tekla matytų susietų laukų – " + scanned);

        // pavyzdinės reikšmės – per StructusForma.fields (atributo vardas → valdiklis)
        var fields = (Dictionary<string, Control>)typeof(StructusForma)
            .GetField("fields", BindingFlags.NonPublic | BindingFlags.Instance).GetValue(f);
        foreach (var kv in values)
        {
            Control c;
            if (!fields.TryGetValue(kv.Key, out c)) { Console.WriteLine("Nėra lauko: " + kv.Key); continue; }
            var cb = c as ComboBox;
            if (cb != null) cb.SelectedIndex = int.Parse(kv.Value); else c.Text = kv.Value;
        }

        TabControl tabs = Find<TabControl>(f);
        for (int i = 0; i < tabs.TabCount; i++)
        {
            tabs.SelectedIndex = i;
            Pump();
            using (var bmp = new Bitmap(f.Width, f.Height))
            {
                f.DrawToBitmap(bmp, new Rectangle(0, 0, f.Width, f.Height));
                string name = Regex.Replace(tabs.TabPages[i].Text
                    .Replace("ž", "z").Replace("š", "s").Replace("ė", "e").Replace("ų", "u").Replace("į", "i").Replace("ą", "a")
                    .Replace("Š", "S").Replace("ū", "u"), "[^A-Za-z0-9]", "_");
                bmp.Save(Path.Combine(outDir, prefix + "_" + (i + 1) + "_" + name + ".png"), System.Drawing.Imaging.ImageFormat.Png);
            }
        }
        int count = tabs.TabCount;
        f.Close();
        return count;
    }

    static void Pump()
    {
        for (int k = 0; k < 10; k++) { Application.DoEvents(); Thread.Sleep(50); }
    }

    static T Find<T>(Control parent) where T : Control
    {
        foreach (Control c in parent.Controls)
        {
            if (c is T) return (T)c;
            T d = Find<T>(c);
            if (d != null) return d;
        }
        return null;
    }
}
