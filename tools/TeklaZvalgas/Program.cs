// Tik skaitymas: pažymėtų komponentų atributai ir jų strypų grupės. Modelyje nieko nekeičia.
using System;
using System.IO;
using System.Reflection;
using Tekla.Structures.Model;
using Tekla.Structures.Model.UI;

class P
{
    static string[] _args = new string[0];
    static bool _pts;
    static void Main(string[] args)
    {
        string bin = @"C:\Program Files\Tekla Structures\2026.0\bin";
        AppDomain.CurrentDomain.AssemblyResolve += (s, a) =>
        {
            foreach (var d in new[] { Path.Combine(bin, "Net48Runtime"), bin })
            {
                var f = Path.Combine(d, new AssemblyName(a.Name).Name + ".dll");
                if (File.Exists(f)) return System.Reflection.Assembly.LoadFrom(f);
            }
            return null;
        };
        _args = args;
        Run();
    }

    // Rašyti leidžiama TIK į bandomuosius modelius: Emilijos C:\TEST_TEKLA_MODEL\TEST_EJ ir Jono Modelis_2026.
    static bool Bandomasis(Model model)
    {
        var mi = model.GetInfo();
        string path = (mi.ModelPath ?? "").TrimEnd('\\');
        return string.Equals(path, @"C:\TEST_TEKLA_MODEL\TEST_EJ", StringComparison.OrdinalIgnoreCase)
            || mi.ModelName.StartsWith("Modelis_2026");
    }

    // KA bandomieji atvejai: juostos – esamos juostos (srcId) kopijos, 30 m į +X; kiekvienam – KA komponentas.
    // srcId = 0 – juostos kuriamos iš naujo (220*500, C30/37), už visų modelio detalių ribų (+X, 10 m tarpas).
    static void KurtiKa(Model model, int srcId)
    {
        Beam src;
        double z, x0, y0;
        if (srcId == 0)
        {
            src = new Beam();
            src.Profile.ProfileString = "220*500";
            src.Material.MaterialString = "C30/37";
            src.Class = "8";
            src.Position.Plane = Position.PlaneEnum.MIDDLE;
            src.Position.Depth = Position.DepthEnum.MIDDLE;
            src.Position.Rotation = Position.RotationEnum.TOP;
            src.PartNumber.Prefix = "Gm.Ub"; src.AssemblyNumber.Prefix = "Gm.Ub";
            double maxX = 0, minY = 0; bool any = false;
            var all = model.GetModelObjectSelector().GetAllObjectsWithType(new Type[] { typeof(Beam), typeof(ContourPlate), typeof(PolyBeam) });
            while (all.MoveNext())
            {
                var pt = all.Current as Part; if (pt == null) continue;
                var so = pt.GetSolid();
                if (!any) { maxX = so.MaximumPoint.X; minY = so.MinimumPoint.Y; any = true; }
                maxX = Math.Max(maxX, so.MaximumPoint.X); minY = Math.Min(minY, so.MinimumPoint.Y);
            }
            z = 0; x0 = any ? maxX + 10000 : 0; y0 = any ? minY : 0;
        }
        else
        {
            src = model.SelectModelObject(new Tekla.Structures.Identifier(srcId)) as Beam;
            if (src == null) { Console.WriteLine("Nerasta juosta " + srcId); return; }
            z = src.StartPoint.Z;
            x0 = Math.Max(src.StartPoint.X, src.EndPoint.X) + 30000; y0 = Math.Min(src.StartPoint.Y, src.EndPoint.Y);
        }

        Func<string, double, double, double, double, string, Beam> beam = (name, xa, ya, xb, yb, prof) =>
        {
            var b = new Beam();
            b.StartPoint = new Tekla.Structures.Geometry3d.Point(xa, ya, z);
            b.EndPoint = new Tekla.Structures.Geometry3d.Point(xb, yb, z);
            b.Profile.ProfileString = prof ?? src.Profile.ProfileString;
            b.Material.MaterialString = src.Material.MaterialString;
            b.Class = src.Class;
            b.Name = name;
            b.Position.Plane = src.Position.Plane; b.Position.PlaneOffset = src.Position.PlaneOffset;
            b.Position.Depth = src.Position.Depth; b.Position.DepthOffset = src.Position.DepthOffset;
            b.Position.Rotation = src.Position.Rotation; b.Position.RotationOffset = src.Position.RotationOffset;
            b.PartNumber.Prefix = src.PartNumber.Prefix; b.AssemblyNumber.Prefix = src.AssemblyNumber.Prefix;
            b.Insert();
            Console.WriteLine($"  juosta {name} id={b.Identifier.ID}");
            return b;
        };
        Action<string, Beam, Beam> ka = (name, first, second) =>
        {
            var c = new Component();
            c.Name = "Monolitiniu_Ruozu_Kampu_Armavimas";
            c.Number = BaseComponent.PLUGIN_OBJECT_NUMBER;
            var ci = new ComponentInput();
            ci.AddInputObject(first); ci.AddInputObject(second);
            c.SetComponentInput(ci);
            Console.WriteLine($"{name}: KA Insert={c.Insert()} id={c.Identifier.ID}");
        };

        double s = 0;
        // 1. T: ištisinė (x kryptimi) pirmoji
        var t1a = beam("TEST_KA_T1", x0, y0, x0 + 4000, y0, null);
        var t1b = beam("TEST_KA_T1", x0 + 2000, y0, x0 + 2000, y0 + 3000, null);
        ka("TEST_KA_T1", t1a, t1b);
        // 2. T: pirmiau besibaigianti
        s = 6000;
        var t2a = beam("TEST_KA_T2", x0, y0 + s, x0 + 4000, y0 + s, null);
        var t2b = beam("TEST_KA_T2", x0 + 2000, y0 + s, x0 + 2000, y0 + s + 3000, null);
        ka("TEST_KA_T2", t2b, t2a);
        // 3. L 60°
        s = 12000;
        var l1 = beam("TEST_KA_L60", x0, y0 + s, x0 + 3000, y0 + s, null);
        var l2 = beam("TEST_KA_L60", x0, y0 + s, x0 + 3000 * Math.Cos(Math.PI / 3), y0 + s + 3000 * Math.Sin(Math.PI / 3), null);
        ka("TEST_KA_L60", l1, l2);
        // 4. L 90°, antra juosta aukštesnė
        s = 18000;
        var h1 = beam("TEST_KA_LH", x0, y0 + s, x0 + 3000, y0 + s, null);
        string p = src.Profile.ProfileString, p2 = p.StartsWith("220*") ? "300*" + p.Substring(4) : p;
        var h2 = beam("TEST_KA_LH", x0, y0 + s, x0, y0 + s + 3000, p2);
        ka("TEST_KA_LH", h1, h2);
        model.CommitChanges();
    }

    // UA bandomieji atvejai: juostos (srcStrip kopijos, išilgai Y) ir HC plokštės (srcSlab kopijos, išilgai X, skersai juostos).
    // Vieta – X nuo 350 m, Y nuo −60 m (žemiau viso modelio, šalia TEST_KA). Visi pavadinti TEST_UA_….
    static void KurtiUa(Model model, int srcStripId, int srcSlabId)
    {
        var st = model.SelectModelObject(new Tekla.Structures.Identifier(srcStripId)) as Beam;
        var sl = model.SelectModelObject(new Tekla.Structures.Identifier(srcSlabId)) as Beam;
        if (st == null || sl == null) { Console.WriteLine("Nerasta juosta ar plokštė"); return; }
        double zSt = st.StartPoint.Z, zSl = sl.StartPoint.Z;
        Func<Beam, string, double, double, double, double, double, string, Beam> copy = (src, name, xa, ya, xb, yb, z, prof) =>
        {
            var b = new Beam();
            b.StartPoint = new Tekla.Structures.Geometry3d.Point(xa, ya, z);
            b.EndPoint = new Tekla.Structures.Geometry3d.Point(xb, yb, z);
            b.Profile.ProfileString = prof ?? src.Profile.ProfileString;
            b.Material.MaterialString = src.Material.MaterialString;
            b.Class = src.Class;
            b.Name = name;
            b.Position.Plane = src.Position.Plane; b.Position.PlaneOffset = src.Position.PlaneOffset;
            b.Position.Depth = src.Position.Depth; b.Position.DepthOffset = src.Position.DepthOffset;
            b.Position.Rotation = src.Position.Rotation; b.Position.RotationOffset = src.Position.RotationOffset;
            b.PartNumber.Prefix = src.PartNumber.Prefix; b.AssemblyNumber.Prefix = src.AssemblyNumber.Prefix;
            b.Insert();
            return b;
        };
        // name, juostos plotis, ilgis, plokštės: 0 – nėra, 1 – viena pusė (+X), 2 – abi
        var cases = new[] {
            Tuple.Create("TEST_UA_O2", 500.0, 6000.0, 2),
            Tuple.Create("TEST_UA_K2", 140.0, 6000.0, 2),
            Tuple.Create("TEST_UA_K1", 80.0, 6000.0, 2),
            Tuple.Create("TEST_UA_SAND", 500.0, 15000.0, 1),
            Tuple.Create("TEST_UA_BE", 500.0, 6000.0, 0) };
        string sp = st.Profile.ProfileString;            // pvz. 220*500 – aukštis*plotis
        string h = sp.Contains("*") ? sp.Substring(0, sp.IndexOf('*')) : "220";
        // Ub profiliai būna „plotis*aukštis“ (139.99*210) – aukštis ta dalis, kuri sutampa su kūno aukščiu
        bool widthFirst = false;
        if (sp.Contains("*"))
        {
            var sso = st.GetSolid(); double hz = sso.MaximumPoint.Z - sso.MinimumPoint.Z;
            double p2 = double.Parse(sp.Substring(sp.IndexOf('*') + 1), System.Globalization.CultureInfo.InvariantCulture);
            if (Math.Abs(p2 - hz) < 1) { widthFirst = true; h = sp.Substring(sp.IndexOf('*') + 1); }
        }
        double x = 350000, y0 = -60000;
        const double slabW = 1200, gap = 20, slabL = 3000;
        foreach (var c in cases)
        {
            double hw = c.Item2 / 2;
            var strip = copy(st, c.Item1, x, y0, x, y0 + c.Item3, zSt, widthFirst ? c.Item2.ToString("0") + "*" + h : h + "*" + c.Item2.ToString("0"));
            int ns = 0;
            for (double yc = y0 + slabW / 2; yc + slabW / 2 <= y0 + c.Item3 + 1; yc += slabW + gap)
            {
                if (c.Item4 >= 1) { copy(sl, c.Item1, x + hw, yc, x + hw + slabL, yc, zSl, null); ns++; }
                if (c.Item4 >= 2) { copy(sl, c.Item1, x - hw - slabL, yc, x - hw, yc, zSl, null); ns++; }
            }
            var comp = new Component();
            comp.Name = "Uzpildymo_Betono_Armavimas";
            comp.Number = BaseComponent.PLUGIN_OBJECT_NUMBER;
            var ci = new ComponentInput();
            ci.AddInputObject(strip);
            comp.SetComponentInput(ci);
            bool ok = comp.Insert();
            var so = strip.GetSolid();
            Console.WriteLine($"{c.Item1}: juosta id={strip.Identifier.ID} min=({so.MinimumPoint.X:0},{so.MinimumPoint.Y:0},{so.MinimumPoint.Z:0}) max=({so.MaximumPoint.X:0},{so.MaximumPoint.Y:0},{so.MaximumPoint.Z:0}), plokščių {ns}, UA Insert={ok} id={comp.Identifier.ID}");
            x += 10000;
        }
        model.CommitChanges();
    }

    static void Run()
    {
        var model = new Model();
        if (!model.GetConnectionStatus()) { Console.WriteLine("Nėra ryšio su Tekla"); return; }
        Console.WriteLine("Modelis: " + model.GetInfo().ModelName + "  (" + model.GetInfo().ModelPath + ")" + (Bandomasis(model) ? "  – bandomasis" : "  – NE bandomasis, rašyti negalima"));
        if (_args.Length == 2 && _args[0] == "deiua")
        {
            // deiua <juostos id> – įdėti UA komponentą ant esamos juostos (tik bandomajame modelyje)
            if (!Bandomasis(model)) { Console.WriteLine("Ne bandomasis modelis – nekuriu"); return; }
            var b = model.SelectModelObject(new Tekla.Structures.Identifier(int.Parse(_args[1]))) as Beam;
            if (b == null) { Console.WriteLine("Nerasta juosta"); return; }
            var c = new Component { Name = "Uzpildymo_Betono_Armavimas", Number = BaseComponent.PLUGIN_OBJECT_NUMBER };
            var ci = new ComponentInput(); ci.AddInputObject(b); c.SetComponentInput(ci);
            Console.WriteLine($"UA ant {b.Name} {b.Profile.ProfileString} id={b.Identifier.ID}: Insert={c.Insert()} id={c.Identifier.ID}");
            model.CommitChanges();
            return;
        }
        if (_args.Length == 2 && _args[0] == "zymeti")
        {
            // zymeti <id> – pažymėti objektą Teklos lange (modelio nekeičia) ir priartinti
            var mo = model.SelectModelObject(new Tekla.Structures.Identifier(int.Parse(_args[1])));
            if (mo == null) { Console.WriteLine("Nerastas"); return; }
            var al = new System.Collections.ArrayList { mo };
            Console.WriteLine("Pažymėta: " + new Tekla.Structures.Model.UI.ModelObjectSelector().Select(al));
            Tekla.Structures.ModelInternal.Operation.dotStartAction("ZoomToSelected", "");
            return;
        }
        if (_args.Length == 2 && _args[0] == "nekirpti")
        {
            // nekirpti <iškirpimo id> – pašalinti bandomąjį iškirpimą (tik BooleanPart, tik bandomajame modelyje)
            if (!Bandomasis(model)) { Console.WriteLine("Ne bandomasis modelis – netrinu"); return; }
            var bp = model.SelectModelObject(new Tekla.Structures.Identifier(int.Parse(_args[1]))) as BooleanPart;
            if (bp == null) { Console.WriteLine("Tai ne iškirpimas – netrinu"); return; }
            Console.WriteLine($"Iškirpimas {_args[1]} pašalintas: {bp.Delete()}");
            model.CommitChanges();
            return;
        }
        if (_args.Length == 6 && _args[0] == "kirpti")
        {
            // kirpti <plokštės id> x0 y0 x1 y1 – stačiakampis polygon cut per visą plokštės aukštį (tik bandomajame modelyje)
            if (!Bandomasis(model)) { Console.WriteLine("Ne bandomasis modelis – nekerpu"); return; }
            var sl = model.SelectModelObject(new Tekla.Structures.Identifier(int.Parse(_args[1]))) as Part;
            if (sl == null) { Console.WriteLine("Nerasta plokštė"); return; }
            var so = sl.GetSolid();
            double x0 = double.Parse(_args[2]), y0 = double.Parse(_args[3]), x1 = double.Parse(_args[4]), y1 = double.Parse(_args[5]);
            double zc = (so.MinimumPoint.Z + so.MaximumPoint.Z) / 2.0, h = so.MaximumPoint.Z - so.MinimumPoint.Z + 100;
            var cp = new ContourPlate();
            foreach (var p in new[] { new[] { x0, y0 }, new[] { x1, y0 }, new[] { x1, y1 }, new[] { x0, y1 } })
                cp.AddContourPoint(new ContourPoint(new Tekla.Structures.Geometry3d.Point(p[0], p[1], zc), null));
            cp.Profile.ProfileString = "PL" + h.ToString("0");
            cp.Material.MaterialString = "C40/50";
            cp.Class = BooleanPart.BooleanOperativeClassName;
            cp.Name = "TEST_ANGA";
            cp.Position.Depth = Position.DepthEnum.MIDDLE;
            Console.WriteLine("Operatyvinė: " + cp.Insert());
            var bp = new BooleanPart { Father = sl };
            bp.SetOperativePart(cp);
            Console.WriteLine($"Iškirpimas plokštėje {sl.Identifier.ID}: {bp.Insert()} id={bp.Identifier.ID}");
            cp.Delete();
            model.CommitChanges();
            return;
        }
        if (_args.Length > 0 && _args[0] == "detales")
        {
            // detales – detalių kiekis pagal prefiksą ir profilį (tik skaito)
            var cnt = new System.Collections.Generic.SortedDictionary<string, int>();
            var first = new System.Collections.Generic.Dictionary<string, string>();
            var all = model.GetModelObjectSelector().GetAllObjectsWithType(new Type[] { typeof(Beam), typeof(ContourPlate), typeof(PolyBeam) });
            while (all.MoveNext())
            {
                var p = all.Current as Part; if (p == null) continue;
                string k = $"{p.PartNumber.Prefix,-10} {p.GetType().Name,-12} {p.Profile.ProfileString,-20} {p.Name}";
                cnt[k] = cnt.TryGetValue(k, out int v) ? v + 1 : 1;
                if (!first.ContainsKey(k)) { var so = p.GetSolid(); first[k] = $"id={p.Identifier.ID} min=({so.MinimumPoint.X:0},{so.MinimumPoint.Y:0},{so.MinimumPoint.Z:0}) max=({so.MaximumPoint.X:0},{so.MaximumPoint.Y:0},{so.MaximumPoint.Z:0})"; }
            }
            foreach (var kv in cnt) Console.WriteLine($"{kv.Value,4} × {kv.Key}  pvz. {first[kv.Key]}");
            return;
        }
        if (_args.Length > 2 && _args[0] == "kurtiua")
        {
            if (!Bandomasis(model)) { Console.WriteLine("Ne bandomasis modelis – nekuriu"); return; }
            KurtiUa(model, int.Parse(_args[1]), int.Parse(_args[2]));
            return;
        }
        if (_args.Length > 1 && _args[0] == "kurtika")
        {
            if (!Bandomasis(model)) { Console.WriteLine("Ne bandomasis modelis – nekuriu"); return; }
            KurtiKa(model, int.Parse(_args[1]));
            return;
        }
        if (_args.Length > 1 && _args[0] == "aplink")
        {
            // aplink <detalės id> [mm] – detalės aplink nurodytą (ribos ± mm), su tipu, profiliu, prefiksais ir ribomis
            var c0 = model.SelectModelObject(new Tekla.Structures.Identifier(int.Parse(_args[1]))) as Part;
            double r = _args.Length > 2 ? double.Parse(_args[2]) : 300;
            var s0 = c0.GetSolid();
            var en = model.GetModelObjectSelector().GetObjectsByBoundingBox(
                new Tekla.Structures.Geometry3d.Point(s0.MinimumPoint.X - r, s0.MinimumPoint.Y - r, s0.MinimumPoint.Z - 2000),
                new Tekla.Structures.Geometry3d.Point(s0.MaximumPoint.X + r, s0.MaximumPoint.Y + r, s0.MaximumPoint.Z + 2000));
            var seen = new System.Collections.Generic.HashSet<int>();
            while (en.MoveNext())
            {
                var p = en.Current as Part;
                if (p == null || !seen.Add(p.Identifier.ID)) continue;
                var so = p.GetSolid();
                Console.WriteLine($"{p.GetType().Name,-12} id={p.Identifier.ID} '{p.Name}' {p.Profile.ProfileString} part={p.PartNumber.Prefix} asm={p.AssemblyNumber.Prefix} " +
                    $"min=({so.MinimumPoint.X:0},{so.MinimumPoint.Y:0},{so.MinimumPoint.Z:0}) max=({so.MaximumPoint.X:0},{so.MaximumPoint.Y:0},{so.MaximumPoint.Z:0})");
            }
            return;
        }
        if (_args.Length > 0 && (_args[0] == "ribos" || _args[0] == "perkelk"))
        {
            // ribos – modelio detalių ribos be TEST_; perkelk – visas TEST_ juostas perkelti už ribų (+X, 10 m tarpas)
            double minX = double.MaxValue, minY = double.MaxValue, maxX = double.MinValue, maxY = double.MinValue;
            double tMinX = double.MaxValue, tMinY = double.MaxValue, tMaxY = double.MinValue;
            var tests = new System.Collections.Generic.List<Beam>();
            var all = model.GetModelObjectSelector().GetAllObjectsWithType(new Type[] { typeof(Beam), typeof(ContourPlate), typeof(PolyBeam) });
            while (all.MoveNext())
            {
                var p = all.Current as Part;
                if (p == null) continue;
                var so = p.GetSolid();
                if (p.Name.StartsWith("TEST_"))
                {
                    if (p is Beam) tests.Add((Beam)p);
                    tMinX = Math.Min(tMinX, so.MinimumPoint.X); tMinY = Math.Min(tMinY, so.MinimumPoint.Y); tMaxY = Math.Max(tMaxY, so.MaximumPoint.Y);
                    continue;
                }
                minX = Math.Min(minX, so.MinimumPoint.X); minY = Math.Min(minY, so.MinimumPoint.Y);
                maxX = Math.Max(maxX, so.MaximumPoint.X); maxY = Math.Max(maxY, so.MaximumPoint.Y);
            }
            Console.WriteLine($"Modelio ribos be TEST_: X {minX:0}…{maxX:0}, Y {minY:0}…{maxY:0}; TEST_ juostų: {tests.Count}, jų min ({tMinX:0},{tMinY:0})");
            if (_args[0] == "perkelk" && tests.Count > 0)
            {
                if (!Bandomasis(model)) { Console.WriteLine("Ne bandomasis modelis"); return; }
                double dx = 0, dy = minY - 10000 - tMaxY;   // žemiau viso modelio, X nekeičiama
                foreach (var b in tests)
                {
                    b.StartPoint = new Tekla.Structures.Geometry3d.Point(b.StartPoint.X + dx, b.StartPoint.Y + dy, b.StartPoint.Z);
                    b.EndPoint = new Tekla.Structures.Geometry3d.Point(b.EndPoint.X + dx, b.EndPoint.Y + dy, b.EndPoint.Z);
                    b.Modify();
                }
                model.CommitChanges();
                Console.WriteLine($"Perkelta per dx={dx:0}, dy={dy:0}");
            }
            return;
        }
        if (_args.Length > 2 && _args[0] == "pratesk")
        {
            // pratesk <juostos id> <mm> – juostos pradžią paslinkti atgal per mm (tik TEST_ juostoms)
            if (!Bandomasis(model)) { Console.WriteLine("Ne bandomasis modelis"); return; }
            var b = model.SelectModelObject(new Tekla.Structures.Identifier(int.Parse(_args[1]))) as Beam;
            if (b == null || !b.Name.StartsWith("TEST_")) { Console.WriteLine("Ne TEST_ juosta – nekeičiu"); return; }
            double mm = double.Parse(_args[2], System.Globalization.CultureInfo.InvariantCulture);
            var d = new Tekla.Structures.Geometry3d.Vector(b.EndPoint.X - b.StartPoint.X, b.EndPoint.Y - b.StartPoint.Y, 0);
            d.Normalize();
            b.StartPoint = new Tekla.Structures.Geometry3d.Point(b.StartPoint.X - d.X * mm, b.StartPoint.Y - d.Y * mm, b.StartPoint.Z);
            Console.WriteLine($"{b.Name} id={b.Identifier.ID} pratęsta {mm} mm: Modify={b.Modify()}");
            model.CommitChanges();
            return;
        }
        if (_args.Length > 2 && _args[0] == "laukai")
        {
            // laukai <id> <failas> – laukų testas: failo eilutės „Vardas tipas reikšmė“ (tipas int|double|string; reikšmė gali būti tuščia).
            // Įrašo visus, Modify, perskaito komponentą iš naujo ir lygina; išveda strypų grupių savybes.
            if (!Bandomasis(model)) { Console.WriteLine("Ne bandomasis modelis – nerašau"); return; }
            int cid = int.Parse(_args[1]);
            var comp0 = model.SelectModelObject(new Tekla.Structures.Identifier(cid)) as BaseComponent;
            if (comp0 == null) { Console.WriteLine("Nerastas komponentas"); return; }
            var ic = System.Globalization.CultureInfo.InvariantCulture;
            var rows = new System.Collections.Generic.List<string[]>();
            foreach (var line in System.IO.File.ReadAllLines(_args[2]))
            {
                if (line.Trim().Length == 0 || line.StartsWith("#")) continue;
                var p = line.Split(new[] { ' ' }, 3);
                rows.Add(new[] { p[0], p[1], p.Length > 2 ? p[2] : "" });
            }
            foreach (var r in rows)
            {
                if (r[1] == "int") comp0.SetAttribute(r[0], int.Parse(r[2]));
                else if (r[1] == "double") comp0.SetAttribute(r[0], double.Parse(r[2], ic));
                else comp0.SetAttribute(r[0], r[2]);
            }
            Console.WriteLine("Modify: " + comp0.Modify());
            model.CommitChanges();
            var comp1 = model.SelectModelObject(new Tekla.Structures.Identifier(cid)) as BaseComponent;
            int bad = 0;
            foreach (var r in rows)
            {
                string got;
                if (r[1] == "int") { int v = int.MinValue; comp1.GetAttribute(r[0], ref v); got = v.ToString(); }
                else if (r[1] == "double") { double v = double.MinValue; comp1.GetAttribute(r[0], ref v); got = v.ToString(ic); }
                else { string v = "(nėra)"; comp1.GetAttribute(r[0], ref v); got = v; }
                bool ok = r[1] == "double" ? Math.Abs(double.Parse(got, ic) - double.Parse(r[2], ic)) < 1e-6 : got == r[2];
                if (!ok) { bad++; Console.WriteLine($"  NEIŠLIKO {r[0]}: įrašyta „{r[2]}“, yra „{got}“"); }
            }
            Console.WriteLine($"Laukų {rows.Count}, neišliko {bad}");
            var chl = comp1.GetChildren();
            while (chl.MoveNext())
            {
                var g = chl.Current as RebarGroup; if (g == null) continue;
                int cnt = 0; g.GetReportProperty("NUMBER", ref cnt);
                Console.WriteLine($"  grupė: pav=„{g.Name}“ Ø{g.Size} kl={g.Class} markė={g.Grade} pref=„{g.NumberingSeries.Prefix}“ nr={g.NumberingSeries.StartNumber} strypų={cnt}");
            }
            return;
        }
        // „id <n>“ – komponentas pagal ID; kitaip – pažymėti objektai
        var list = new System.Collections.Generic.List<object>();
        if (_args.Length > 2 && _args[0] == "setid")
        {
            // setid <n> Vardas=r ... – nustatyti komponento <n> atributus ir Modify (testams), parodyti su taškais
            list.Add(model.SelectModelObject(new Tekla.Structures.Identifier(int.Parse(_args[1]))));
            var rest = new System.Collections.Generic.List<string> { "set" };
            for (int k = 2; k < _args.Length; k++) rest.Add(_args[k]);
            _args = rest.ToArray();
            _pts = true;
        }
        else if (_args.Length > 1 && (_args[0] == "id" || _args[0] == "mod"))
        {
            // id <n> – parodyti su strypų taškais; mod <n> – dar ir perskaičiuoti (Modify be reikšmių keitimo)
            var mo = model.SelectModelObject(new Tekla.Structures.Identifier(int.Parse(_args[1])));
            if (_args[0] == "mod" && mo is BaseComponent)
            {
                if (!Bandomasis(model)) { Console.WriteLine("Ne bandomasis modelis – nerašau"); return; }
                Console.WriteLine("Modify: " + ((BaseComponent)mo).Modify()); model.CommitChanges();
                mo = model.SelectModelObject(new Tekla.Structures.Identifier(int.Parse(_args[1])));
            }
            list.Add(mo);
            _pts = true;
            _args = new string[0];
        }
        else if (_args.Length > 0 && _args[0] == "all")
        {
            // visi Monolito_Armavimas komponentai modelyje
            var all = model.GetModelObjectSelector().GetAllObjectsWithType(ModelObject.ModelObjectEnum.COMPONENT);
            while (all.MoveNext())
            {
                var bc = all.Current as BaseComponent;
                if (bc != null && (bc.Name == "Uzpildymo_Betono_Armavimas" || bc.Name == "Monolitiniu_Ruozu_Kampu_Armavimas")) list.Add(bc);
            }
            _args = new string[0];
        }
        else
        {
            var sel = new Tekla.Structures.Model.UI.ModelObjectSelector().GetSelectedObjects();
            while (sel.MoveNext()) list.Add(sel.Current);
        }
        int n = 0;
        foreach (var o in list)
        {
            var c = o as BaseComponent;
            if (c == null) continue;
            n++;
            Console.WriteLine($"\nKomponentas: {c.Name}  id={c.Identifier.ID}");
            // set Vardas=sveikasis ... – tik Modelis_2026, tik pažymėtam komponentui (testams)
            if (_args.Length > 0 && _args[0] == "set")
            {
                if (!Bandomasis(model)) { Console.WriteLine("Ne bandomasis modelis – nerašau"); return; }
                for (int k = 1; k < _args.Length; k++)
                {
                    // d:Vardas=reikšmė – double (Distance / Double), kitaip – int
                    var kv = _args[k].Split('=');
                    if (kv[0].StartsWith("s:")) c.SetAttribute(kv[0].Substring(2), kv[1]);
                    else if (kv[0].StartsWith("d:")) c.SetAttribute(kv[0].Substring(2), double.Parse(kv[1], System.Globalization.CultureInfo.InvariantCulture));
                    else c.SetAttribute(kv[0], int.Parse(kv[1]));
                    Console.WriteLine("  nustatyta " + _args[k]);
                }
                Console.WriteLine("  Modify: " + c.Modify());
                model.CommitChanges();
                c.Select();
            }
            // Įvestis: juostos (profilis, ilgis, kryptis plane)
            var comp = c as Component;
            if (comp != null)
            {
                var ci = comp.GetComponentInput();
                if (ci != null)
                {
                    var e = ci.GetEnumerator();
                    while (e.MoveNext())
                    {
                        var it = e.Current as InputItem;
                        var b = it != null ? it.GetData() as Beam : null;
                        if (b == null) continue;
                        double dx = b.EndPoint.X - b.StartPoint.X, dy = b.EndPoint.Y - b.StartPoint.Y;
                        Console.WriteLine($"  Įvestis: {b.Name} {b.Profile.ProfileString} ilgis={Math.Sqrt(dx * dx + dy * dy):0} kryptis={Math.Atan2(dy, dx) * 180 / Math.PI:0.0}° id={b.Identifier.ID}");
                        var so = b.GetSolid(); Console.WriteLine($"           kūnas min=({so.MinimumPoint.X:0},{so.MinimumPoint.Y:0},{so.MinimumPoint.Z:0}) max=({so.MaximumPoint.X:0},{so.MaximumPoint.Y:0},{so.MaximumPoint.Z:0})");
                    }
                }
            }
            foreach (var a in new[] { "NTop", "NBot", "NSide", "Mode", "UseStrip", "UseC" })
            {
                int i = int.MinValue; c.GetAttribute(a, ref i);
                Console.WriteLine($"  {a} = {(i == int.MinValue ? "(nėra)" : i.ToString())}");
            }
            foreach (var a in new[] { "Cover", "OMinWidth", "HookAngle", "HookFactor", "OSpacing", "KGap", "KDist", "KRSpacing", "EDist", "FirstDist", "OffDiam", "EdgeDist" })
            {
                double d = double.MinValue; c.GetAttribute(a, ref d);
                Console.WriteLine($"  {a} = {(d == double.MinValue ? "(nėra)" : d.ToString())}");
            }
            foreach (var a in new[] { "CDist", "CSize", "KLSize", "KRSize", "SlabPrefix", "H1", "H2", "H3", "B1", "B2", "B3" })
            {
                string s = "(nėra)"; c.GetAttribute(a, ref s);
                Console.WriteLine($"  {a} = {s}");
            }
            var ch = c.GetChildren();
            while (ch.MoveNext())
            {
                var g = ch.Current as RebarGroup;
                if (g == null) continue;
                string tag = ""; g.GetReportProperty("NAME", ref tag);
                int cnt = 0; g.GetReportProperty("NUMBER", ref cnt);
                Console.WriteLine($"  Grupė: {g.Name,-22} Ø{g.Size,-4} strypų={cnt}  SpacingType={g.SpacingType}  Spacings={string.Join(",", g.Spacings.ToArray())}");
                if (_pts)
                {
                    Console.WriteLine($"    paskirstymas: nuo ({g.StartPoint.X:0},{g.StartPoint.Y:0},{g.StartPoint.Z:0}) iki ({g.EndPoint.X:0},{g.EndPoint.Y:0},{g.EndPoint.Z:0})");
                }
                if (_pts)
                    foreach (Polygon pg in g.Polygons)
                    {
                        var s = new System.Text.StringBuilder("    taškai:");
                        foreach (Tekla.Structures.Geometry3d.Point p in pg.Points) s.AppendFormat(" ({0:0},{1:0},{2:0})", p.X, p.Y, p.Z);
                        Console.WriteLine(s.ToString());
                    }
            }
        }
        if (n == 0) Console.WriteLine("Nepažymėtas nė vienas komponentas.");
    }
}
