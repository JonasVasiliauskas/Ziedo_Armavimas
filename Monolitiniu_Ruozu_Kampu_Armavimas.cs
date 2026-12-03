// =====================================================================
//  Monolitinių ruožų kampų armavimas – Tekla Structures 2026 komponentas
//
//  VERSIJA v1.14 (2026-12-03)
//
//  Versijų istorija:
//  v1.14 (2026-12-03) Dialogas: prie kiekvieno lauko Teklos filtro varnelė – Modify keičia tik pažymėtus laukus (StructusForma v1.11).
//  v1.13 (2026-12-03) Laukai b₁, b₂, b₃ – kiekvieno lankstinio atstumai nuo šono iki strypo paviršiaus „1-oje 2-oje juostoje“
//                    (T – ištisinėje, besibaigiančioje; vienas skaičius – abu; tuščia – kaip anksčiau c + Ø_a). Tikrinama ≥ c ir telpa.
//  v1.12 (2026-12-03) Lankstinių pradinis numeris (KStart; tuščia – 1).
//  v1.11 (2026-12-03) T mazgas: antrasis lankstinys – 2-ajame lygyje (h₂, tuščia – a₀ + Ø), kad nesikirstų su pirmuoju (h₁).
//                    Pavadinimas – numatytasis tuščias (galima palikti tuščią; anksčiau tuščias → „Kampo lankstinys“).
//  v1.10 (2026-12-03) Laukai h₁, h₂, h₃ – kiekvieno lankstinio atstumai nuo paviršiaus iki strypo paviršiaus „viršus apačia“
//                    (vienas skaičius – abu vienodi; tuščia – a₀ + (n−1)·Ø). Tikrinama tik, ar telpa juostoje (≥ c).
//                    A: h₁ išorė–išorė, h₂ išorė–vidus, h₃ vidus–išorė; B: h₁ išorė–vidus, h₂ vidus–išorė; T: h₁.
//  v1.9 (2026-12-03) Naujas laukas a₀ (FirstDist): atstumas nuo paviršiaus iki 1-ojo lygio strypo paviršiaus viršuje ir apačioje
//                    (kad nesikirstų su kito ruožo išilginiais); kiti lygiai – kas Ø. Tuščia – c + 2·Ø (kaip v1.8).
//  v1.8 (2026-12-02) Strypai nebesikerta: viršuje / apačioje skirtingi lygiai – 1-asis per c + 2·Ø iki strypo paviršiaus,
//                    kiekvienas kitas dar +Ø (Ø – faktinis iš katalogo); T mazge – 1-asis lygis. Šonuose – kaip anksčiau.
//                    Numatytosios (Emilija): kojelės 480 / 480, Teklos klasė 352, prefiksas tuščias.
//  v1.7 (2026-12-01) Dialogas: „Armatūros klasė“ / „Teklos klasė“ (StructusForma v1.9); skaičiavimai nepakeisti.
//  v1.6 (2026-12-01) Dialogas: numatytosios įrašomos ir perjungus skirtuką (StructusForma v1.8); skaičiavimai nepakeisti.
//  v1.5 (2026-12-01) Galo tolerancija pagal kampą (ne 90° L kampas nebeatpažįstamas kaip T); kojelės apkerpamos ties juostos galu (− sluoksnis), pranešime – kiek.
//  v1.4 (2026-12-01) Dialogo laukai vėl susieti su Tekla (anksčiau Modify / Get reikšmių neperduodavo – žr. StructusForma v1.5).
//  v1.3 (2026-12-01) L kampas, variantas A: išorė(1)–vidus(2) ir vidus(1)–išorė(2) išorinės kojelės atitrauktos per Ø nuo
//                    išorė–išorė strypo (anksčiau modelyje sutapo). Dialoge – numatytosios reikšmės tuštiems laukams.
//  v1.2 (2026-12-01) Dialogas pagal STRUCTUS komponentų stilių: skirtukai su schemomis (Schemes.cs); skaičiavimai nepakeisti.
//  v1.1 (2026-12-01) Dialogas: naudojamas paveldėtas structuresExtender (CS0108 pataisa); skaičiavimai nepakeisti.
//  v1.0 (2026-12-01) Pirmoji versija: L ir T mazgai, L formos lankstiniai plane (viršuje ir apačioje).
//
//  Įvestis: dvi monolitinės juostos (Concrete beam). Tipas nustatomas pagal ašių susikirtimą:
//  abiejų galai → L; vienos galas, kitos vidurys → T; abiejų vidurys → klaida.
//
//  Sutarta 2026-12-01:
//  - L kampas, variantas A: išorė–išorė + išorė(1)–vidus(2) + vidus(1)–išorė(2);
//    variantas B: tik išorė(1)–vidus(2) + vidus(1)–išorė(2).
//  - T mazgas: du L lankstiniai prie abiejų besibaigiančios juostos šonų; ištisinėje juostoje kojelės –
//    prie tolimesnio šono, į priešingas puses.
//  - Kiekvienas lankstinys – du strypai: viršuje ir apačioje.
//  - Atitraukimas nuo paviršių = apsauginis sluoksnis + atitraukimo Ø (laukai), strypo ašis – dar + Ø/2.
//  - Juostos gali susikirsti ne 90°, aukščiai gali skirtis (imama abiem bendra aukščio dalis).
//  - Kojelės matuojamos nuo lenkimo išorės; lenkimo spindulys – iš rebar katalogo.
// =====================================================================
using System;
using System.Collections;
using System.Collections.Generic;
using System.Windows.Forms;
using Tekla.Structures;
using Tekla.Structures.Geometry3d;
using Tekla.Structures.Model;
using Tekla.Structures.Model.Operations;
using Tekla.Structures.Plugins;
using UI = Tekla.Structures.Model.UI;
using TPoint = Tekla.Structures.Geometry3d.Point;

namespace MonolitoArmavimas
{

    public class KaData
    {
        [StructuresField("Variant")]   public int    Variant;   // 0 – A (3 strypai), 1 – B (2 strypai)
        [StructuresField("Cover")]     public double Cover;
        [StructuresField("OffDiam")]   public double OffDiam;
        [StructuresField("Leg1")]      public double Leg1;
        [StructuresField("Leg2")]      public double Leg2;
        [StructuresField("KGrade")]    public string KGrade;
        [StructuresField("KSize")]     public string KSize;
        [StructuresField("KClass")]    public int    KClass;
        [StructuresField("KName")]     public string KName;
        [StructuresField("KPrefix")]   public string KPrefix;
        [StructuresField("KStart")]    public int    KStart;    // v1.12: numeravimo pradžia; tuščia – 1
        [StructuresField("FirstDist")] public double FirstDist; // v1.9: iki 1-ojo lygio strypo paviršiaus; tuščia – c + 2·Ø
        [StructuresField("H1")]        public string H1;        // v1.10: 1-ojo lankstinio „viršus apačia“, mm; tuščia – a₀
        [StructuresField("H2")]        public string H2;        // v1.10: 2-ojo; tuščia – a₀ + Ø
        [StructuresField("H3")]        public string H3;        // v1.10: 3-iojo; tuščia – a₀ + 2·Ø
        [StructuresField("B1")]        public string B1;        // v1.13: 1-ojo lankstinio atstumai nuo šono „1-oje 2-oje juostoje“; tuščia – c + Ø_a
        [StructuresField("B2")]        public string B2;        // v1.13: 2-ojo
        [StructuresField("B3")]        public string B3;        // v1.13: 3-iojo
    }

    [Plugin(KaInfo.PLUGIN)]
    [PluginUserInterface("MonolitoArmavimas.KaForma")]
    public class MonolitiniuRuozuKampuArmavimas : PluginBase
    {
        const double END_TOL = 50.0;   // kiek susikirtimas gali būti už juostos galo, mm

        readonly Model _model;
        readonly KaData _data;

        int _variant;
        double _cover, _offDiam, _leg1, _leg2, _firstDist;
        double[][] _h;   // v1.10: lankstinių 1–3 atstumai {viršus, apačia} arba null
        double[][] _b;   // v1.13: lankstinių 1–3 atstumai nuo šono {1-oji juosta, 2-oji} arba null
        BarSpec _s;
        Part _father;
        int _nGroups, _nFailed, _nClipped;

        public MonolitiniuRuozuKampuArmavimas(KaData data)
        {
            _model = new Model();
            _data = data;
        }

        public override List<InputDefinition> DefineInput()
        {
            UI.Picker picker = new UI.Picker();
            ModelObject a = picker.PickObject(UI.Picker.PickObjectEnum.PICK_ONE_PART,
                "Parinkite pirmą juostą (T mazge – ištisinę)");
            ModelObject b = picker.PickObject(UI.Picker.PickObjectEnum.PICK_ONE_PART,
                "Parinkite antrą juostą");
            return new List<InputDefinition> { new InputDefinition(a.Identifier), new InputDefinition(b.Identifier) };
        }

        public override bool Run(List<InputDefinition> Input)
        {
            _nGroups = 0; _nFailed = 0; _nClipped = 0;
            try
            {
                ReadValues();
                string err;
                if (!UzpildymoBetonoArmavimas.Catalog(_s, out err)) return Fail(err);

                WorkPlaneHandler wph = _model.GetWorkPlaneHandler();
                TransformationPlane original = wph.GetCurrentTransformationPlane();
                try
                {
                    return Create(Input);
                }
                finally
                {
                    wph.SetCurrentTransformationPlane(original);
                }
            }
            catch (Exception ex)
            {
                return Fail("Netikėta klaida: " + ex.Message);
            }
        }

        static bool Fail(string reason)
        {
            string msg = "Kampo armatūros sudėti nepavyko.\n\n" + reason;
            try { Operation.DisplayPrompt(KaInfo.PLUGIN + ": " + reason.Replace("\n", " ")); }
            catch (Exception ex) { System.Diagnostics.Debug.WriteLine("KA DisplayPrompt: " + ex.Message); }
            try { MessageBox.Show(msg, KaInfo.TITLE + " " + KaInfo.VERSIJA, MessageBoxButtons.OK, MessageBoxIcon.Warning); }
            catch (Exception ex) { System.Diagnostics.Debug.WriteLine("KA MessageBox: " + ex.Message); }
            return false;
        }

        void ReadValues()
        {
            _variant = IsDefaultValue(_data.Variant) ? 0 : _data.Variant;
            _cover   = IsDefaultValue(_data.Cover) ? 25 : _data.Cover;
            _offDiam = IsDefaultValue(_data.OffDiam) ? 12 : _data.OffDiam;
            _leg1    = IsDefaultValue(_data.Leg1) ? 480 : _data.Leg1;
            _leg2    = IsDefaultValue(_data.Leg2) ? 480 : _data.Leg2;
            _firstDist = IsDefaultValue(_data.FirstDist) || _data.FirstDist <= 0 ? -1 : _data.FirstDist;
            _h = new[] { ParseH(Str(_data.H1, "")), ParseH(Str(_data.H2, "")), ParseH(Str(_data.H3, "")) };
            _b = new[] { ParseH(Str(_data.B1, "")), ParseH(Str(_data.B2, "")), ParseH(Str(_data.B3, "")) };
            _s = new BarSpec();
            _s.Grade  = Str(_data.KGrade, "B500B");
            _s.Size   = Str(_data.KSize, "12");
            _s.Class  = IsDefaultValue(_data.KClass) ? 352 : _data.KClass;
            _s.Name   = Str(_data.KName, "");   // v1.11: pavadinimą galima palikti tuščią
            _s.Prefix = Str(_data.KPrefix, "");
            _s.Start  = IsDefaultValue(_data.KStart) || _data.KStart < 1 ? 1 : _data.KStart;   // v1.12
        }

        string Str(string v, string d) { return IsDefaultValue(v) || string.IsNullOrEmpty(v) ? d : v.Trim(); }

        // ------------------------- Juostos geometrija (globaliai, plane) -------------------------
        class Strip
        {
            public Part P;
            public double X0, Y0, X1, Y1;   // ašies (vidurio linijos) galai plane
            public double Dx, Dy, Len;      // vienetinė kryptis ir ilgis
            public double HalfW;            // pusė pločio
            public double ZBot, ZTop;       // globalūs aukščiai
        }

        Strip ReadStrip(Part p)
        {
            WorkPlaneHandler wph = _model.GetWorkPlaneHandler();
            wph.SetCurrentTransformationPlane(new TransformationPlane());
            p.Select();
            TPoint o; Vector d;
            if (!UzpildymoBetonoArmavimas.GetAxis(p, out o, out d)) return null;
            Vector x = d.Cross(new Vector(0, 0, 1));
            x.Normalize();

            // Juostos sistemoje: X skersai, Y išilgai, Z aukštyn
            wph.SetCurrentTransformationPlane(new TransformationPlane(o, x, d));
            p.Select();
            Solid sol = p.GetSolid();
            TPoint mn = sol.MinimumPoint, mx = sol.MaximumPoint;
            wph.SetCurrentTransformationPlane(new TransformationPlane());
            p.Select();

            double xc = (mn.X + mx.X) / 2.0;
            Strip s = new Strip();
            s.P = p;
            s.Dx = d.X; s.Dy = d.Y;
            s.X0 = o.X + x.X * xc + d.X * mn.Y; s.Y0 = o.Y + x.Y * xc + d.Y * mn.Y;
            s.X1 = o.X + x.X * xc + d.X * mx.Y; s.Y1 = o.Y + x.Y * xc + d.Y * mx.Y;
            s.Len = mx.Y - mn.Y;
            s.HalfW = (mx.X - mn.X) / 2.0;
            s.ZBot = o.Z + mn.Z;
            s.ZTop = o.Z + mx.Z;
            return s;
        }

        static double Cross(double ax, double ay, double bx, double by) { return ax * by - ay * bx; }

        // Linija plane: taškas (px, py) ir kryptis (dx, dy)
        struct Line2 { public double Px, Py, Dx, Dy; }

        static bool Intersect(Line2 a, Line2 b, out double x, out double y)
        {
            x = 0; y = 0;
            double den = Cross(a.Dx, a.Dy, b.Dx, b.Dy);
            if (Math.Abs(den) < 1e-6) return false;
            double t = Cross(b.Px - a.Px, b.Py - a.Py, b.Dx, b.Dy) / den;
            x = a.Px + a.Dx * t; y = a.Py + a.Dy * t;
            return true;
        }

        bool Create(List<InputDefinition> input)
        {
            Identifier ia = input[0].GetInput() as Identifier;
            Identifier ib = input[1].GetInput() as Identifier;
            Part pa = ia != null ? _model.SelectModelObject(ia) as Part : null;
            Part pb = ib != null ? _model.SelectModelObject(ib) as Part : null;
            if (pa == null || pb == null) return Fail("Nerastos parinktos juostos.");
            if (pa.Identifier.ID == pb.Identifier.ID) return Fail("Parinkta ta pati juosta du kartus.");

            Strip A = ReadStrip(pa), B = ReadStrip(pb);
            if (A == null || B == null) return Fail("Nepavyko nustatyti juostų krypčių.");

            // Ašių susikirtimas
            Line2 la = new Line2 { Px = A.X0, Py = A.Y0, Dx = A.Dx, Dy = A.Dy };
            Line2 lb = new Line2 { Px = B.X0, Py = B.Y0, Dx = B.Dx, Dy = B.Dy };
            double ix, iy;
            if (Math.Abs(Cross(A.Dx, A.Dy, B.Dx, B.Dy)) < Math.Sin(10.0 * Math.PI / 180.0) || !Intersect(la, lb, out ix, out iy))
                return Fail("Juostos lygiagrečios arba beveik lygiagrečios – mazgo nėra.");

            double ta = (ix - A.X0) * A.Dx + (iy - A.Y0) * A.Dy;   // padėtis išilgai A (0..Len)
            double tb = (ix - B.X0) * B.Dx + (iy - B.Y0) * B.Dy;
            // v1.5: galo tolerancija pagal kampą tarp juostų (90° – kaip anksčiau)
            double sinT = Math.Abs(Cross(A.Dx, A.Dy, B.Dx, B.Dy)), cosT = Math.Abs(A.Dx * B.Dx + A.Dy * B.Dy);
            int endA = EndAt(ta, A.Len, B.HalfW, A.HalfW, sinT, cosT), endB = EndAt(tb, B.Len, A.HalfW, B.HalfW, sinT, cosT);
            if (endA == -2 || endB == -2)
                return Fail("Juostų ašys susikerta už juostų ribų – parinktos juostos nesusiduria.");

            // Aukščiai – bendra abiem juostoms dalis
            _s.D = _s.D <= 0 ? 12 : _s.D;
            double off = _cover + _offDiam + _s.D / 2.0;    // šonuose: nuo paviršiaus iki strypo ašies
            // v1.8: viršuje / apačioje – lygiais (LevelZ): 1-asis per c + 2·Ø iki strypo paviršiaus, kiti – kas Ø (faktinis)
            double zTop = Math.Min(A.ZTop, B.ZTop);         // paviršiai
            double zBot = Math.Max(A.ZBot, B.ZBot);
            int maxLevel = (endA != 0 && endB != 0) ? (_variant == 0 ? 2 : 1) : 1;   // v1.11: T – 2 lygiai
            // v1.10: kiekvienas lankstinys – savo aukščiai (h₁…h₃); tikrinama tik, ar telpa juostoje (lankstinių tarpusavio – ne)
            for (int k = 0; k <= maxLevel; k++)
            {
                double ht = LevelDist(k, true), hb = LevelDist(k, false);
                if (ht < _cover - 0.5 || hb < _cover - 0.5)
                    return Fail("h" + (k + 1) + " mažesnis už apsauginį sluoksnį c = " + _cover.ToString("0") + " mm.");
                if (LevelZ(zTop, zBot, k, true) - LevelZ(zTop, zBot, k, false) < _s.D)
                    return Fail("Lankstinys " + (k + 1) + " netelpa: viršuje " + ht.ToString("0") + ", apačioje " + hb.ToString("0") +
                                " mm, o bendras juostų aukštis " + (zTop - zBot).ToString("0") + " mm. Sumažinkite h" + (k + 1) + " arba a₀.");
            }
            // v1.13: b₁…b₃ – atstumai nuo šono iki strypo paviršiaus; 1-asis skaičius – 1-oji (T – ištisinė) juosta, 2-asis – kita
            Strip sb1 = (endA != 0 && endB != 0) || endA == 0 ? A : B, sb2 = sb1 == A ? B : A;
            for (int k = 0; k <= maxLevel; k++)
            {
                if (_b[k] == null) continue;
                for (int j = 0; j < 2; j++)
                {
                    double bv = _b[k][j], w = 2 * (j == 0 ? sb1 : sb2).HalfW;
                    if (bv < _cover - 0.5)
                        return Fail("b" + (k + 1) + " mažesnis už apsauginį sluoksnį c = " + _cover.ToString("0") + " mm.");
                    if (bv + _s.D > w - _cover + 0.5)
                        return Fail("Lankstinys " + (k + 1) + " netelpa: b" + (k + 1) + " = " + bv.ToString("0") + " mm, o juostos plotis " +
                                    w.ToString("0") + " mm (su c ir Ø – iki " + (w - _cover - _s.D).ToString("0") + " mm).");
                }
            }

            int nBars;
            string kind;
            if (endA != 0 && endB != 0)
            {
                _father = A.P;
                nBars = PlaceL(A, endA, B, endB, ix, iy, off, zTop, zBot);
                kind = "L kampas";
            }
            else if (endA == 0 && endB != 0)
            {
                _father = A.P;
                nBars = PlaceT(A, B, endB, ix, iy, off, zTop, zBot);
                kind = "T mazgas";
            }
            else if (endB == 0 && endA != 0)
            {
                _father = B.P;
                nBars = PlaceT(B, A, endA, ix, iy, off, zTop, zBot);
                kind = "T mazgas";
            }
            else
                return Fail("Juostos kertasi abiejų viduryje (X mazgas) – šis komponentas daro tik L ir T mazgus.");

            if (_nGroups == 0)
                return Fail("Tekla nesukūrė nė vieno lankstinio. Patikrinkite kojelių ilgius ir juostų dydžius.");

            string msg = string.Format("{0} {1}: {2}, lankstinių {3}", KaInfo.PLUGIN, KaInfo.VERSIJA, kind, nBars);
            if (_nFailed > 0) msg += ". Nepavyko sukurti: " + _nFailed;
            if (_nClipped > 0) msg += ". Kojelių sutrumpinta iki juostos galo: " + _nClipped;
            Operation.DisplayPrompt(msg + ".");
            return true;
        }

        // v1.8: strypo ašies aukštis lygyje k (0, 1, 2): nuo paviršiaus iki strypo paviršiaus c + 2·Ø + k·Ø (Ø – faktinis)
        double LevelZ(double zTopSurf, double zBotSurf, int k, bool top)
        {
            double d = LevelDist(k, top) + _s.D / 2.0;
            return top ? zTopSurf - d : zBotSurf + d;
        }

        // v1.10: lankstinio k (0, 1, 2) atstumas nuo paviršiaus iki strypo paviršiaus – h_k iš dialogo („viršus apačia“),
        // tuščia – a₀ + k·Ø (v1.9)
        double LevelDist(int k, bool top)
        {
            double[] h = _h[k];
            if (h != null) return top ? h[0] : h[1];
            double a0 = _firstDist > 0 ? _firstDist : _cover + 2 * _s.D;   // v1.9: a₀ iš dialogo
            return a0 + k * _s.D;
        }

        // v1.13: atstumas nuo šono iki strypo ašies lankstiniui k (0–2) juostoje j (0 – 1-oji / ištisinė, 1 – kita);
        // b_k iš dialogo (iki strypo paviršiaus) + Ø/2, tuščia – dflt (kaip iki v1.13)
        double Side(int k, int j, double dflt)
        {
            double[] b = _b[k];
            return b == null ? dflt : b[j] + _s.D / 2.0;
        }

        // „40 50“ → viršus 40, apačia 50; „50“ → abu 50; tuščia / klaidinga → null
        static double[] ParseH(string v)
        {
            if (string.IsNullOrEmpty(v)) return null;
            string[] p = v.Replace(',', '.').Split(new[] { ' ', ';', '/', '\t' }, StringSplitOptions.RemoveEmptyEntries);
            if (p.Length == 0) return null;
            double a, b;
            System.Globalization.CultureInfo ci = System.Globalization.CultureInfo.InvariantCulture;
            if (!double.TryParse(p[0], System.Globalization.NumberStyles.Float, ci, out a)) return null;
            if (p.Length < 2 || !double.TryParse(p[1], System.Globalization.NumberStyles.Float, ci, out b)) b = a;
            if (a <= 0 || b <= 0) return null;
            return new[] { a, b };
        }

        // Kur susikirtimas juostos atžvilgiu: -1 – prie pradžios, +1 – prie galo, 0 – viduryje, -2 – už ribų
        // tol – atstumas nuo ašių susikirtimo iki išorės kampo išilgai juostos (+ END_TOL): kitos pusė pločio / sin θ + savo pusė pločio · cos θ / sin θ
        static int EndAt(double t, double len, double otherHalfW, double ownHalfW, double sinT, double cosT)
        {
            double tol = otherHalfW / sinT + ownHalfW * cosT / sinT + END_TOL;
            if (t < -tol || t > len + tol) return -2;
            if (t <= tol) return -1;
            if (t >= len - tol) return +1;
            return 0;
        }

        // Kryptis nuo mazgo į juostos vidų
        static void Away(Strip s, int end, out double ax, out double ay)
        {
            ax = end < 0 ? s.Dx : -s.Dx;
            ay = end < 0 ? s.Dy : -s.Dy;
        }

        // Šono linija: per ašį, paslinkta per (HalfW − off) į pusę n (vienetinis normalės vektorius plane)
        static Line2 FaceLine(Strip s, double ix, double iy, double nx, double ny, double off)
        {
            double k = s.HalfW - off;
            return new Line2 { Px = ix + nx * k, Py = iy + ny * k, Dx = s.Dx, Dy = s.Dy };
        }

        // ------------------------- L kampas -------------------------
        int PlaceL(Strip A, int endA, Strip B, int endB, double ix, double iy, double off, double zTop, double zBot)
        {
            double aax, aay, abx, aby;
            Away(A, endA, out aax, out aay);
            Away(B, endB, out abx, out aby);

            // Normalė į šoną: išorinė – ta, kuri nukreipta nuo kitos juostos
            double nAx = -aay, nAy = aax;
            if (nAx * abx + nAy * aby > 0) { nAx = -nAx; nAy = -nAy; }   // dabar nA – A išorė
            double nBx = -aby, nBy = abx;
            if (nBx * aax + nBy * aay > 0) { nBx = -nBx; nBy = -nBy; }   // nB – B išorė

            Line2 aOut = FaceLine(A, ix, iy, nAx, nAy, Side(0, 0, off)), aIn = FaceLine(A, ix, iy, -nAx, -nAy, Side(_variant == 0 ? 2 : 1, 0, off));
            Line2 bOut = FaceLine(B, ix, iy, nBx, nBy, Side(_variant == 0 ? 0 : 1, 1, off)), bIn = FaceLine(B, ix, iy, -nBx, -nBy, Side(_variant == 0 ? 1 : 0, 1, off));

            int n = 0;
            if (_variant == 0)
            {
                // A: išorė–išorė – prie pat išorės; 2 ir 3 strypų išorinės kojelės – šalia jo, per Ø į vidų (v1.4: anksčiau sutapo)
                n += LBar(A, aOut, aax, aay, _leg1, B, bOut, abx, aby, _leg2, LevelZ(zTop, zBot, 0, true), LevelZ(zTop, zBot, 0, false), KaInfo.T_OO);
                Line2 aOut2 = FaceLine(A, ix, iy, nAx, nAy, Side(1, 0, off + _s.D)), bOut2 = FaceLine(B, ix, iy, nBx, nBy, Side(2, 1, off + _s.D));
                n += LBar(A, aOut2, aax, aay, _leg1, B, bIn, abx, aby, _leg2, LevelZ(zTop, zBot, 1, true), LevelZ(zTop, zBot, 1, false), KaInfo.T_OI);
                n += LBar(A, aIn, aax, aay, _leg1, B, bOut2, abx, aby, _leg2, LevelZ(zTop, zBot, 2, true), LevelZ(zTop, zBot, 2, false), KaInfo.T_IO);
            }
            else
            {
                n += LBar(A, aOut, aax, aay, _leg1, B, bIn, abx, aby, _leg2, LevelZ(zTop, zBot, 0, true), LevelZ(zTop, zBot, 0, false), KaInfo.T_OI);
                n += LBar(A, aIn, aax, aay, _leg1, B, bOut, abx, aby, _leg2, LevelZ(zTop, zBot, 1, true), LevelZ(zTop, zBot, 1, false), KaInfo.T_IO);
            }
            return n;
        }

        // ------------------------- T mazgas -------------------------
        // T – ištisinė juosta, E – besibaigianti (endE – kuris jos galas prie mazgo)
        int PlaceT(Strip T, Strip E, int endE, double ix, double iy, double off, double zTop, double zBot)
        {
            double aex, aey;
            Away(E, endE, out aex, out aey);

            // Tolimesnis ištisinės juostos šonas – nukreiptas nuo besibaigiančios juostos
            double nTx = -T.Dy, nTy = T.Dx;
            if (nTx * aex + nTy * aey > 0) { nTx = -nTx; nTy = -nTy; }
            Line2 tFar0 = FaceLine(T, ix, iy, nTx, nTy, Side(0, 0, off)), tFar1 = FaceLine(T, ix, iy, nTx, nTy, Side(1, 0, off));

            int n = 0;
            // Du besibaigiančios juostos šonai; kiekvieno lankstinio kojelė ištisinėje juostoje – į to šono pusę
            double nEx = -aey, nEy = aex;
            for (int side = -1; side <= 1; side += 2)
            {
                double sx = nEx * side, sy = nEy * side;
                int lv = side < 0 ? 0 : 1;   // v1.11: antrasis lankstinys – kitame lygyje (h₂), kad nesikirstų su pirmuoju
                Line2 eFace = FaceLine(E, ix, iy, sx, sy, Side(lv, 1, off));   // v1.13: b – nuo šono
                double dirx = T.Dx, diry = T.Dy;
                if (dirx * sx + diry * sy < 0) { dirx = -dirx; diry = -diry; }

                n += LBar(T, lv == 0 ? tFar0 : tFar1, dirx, diry, _leg1, E, eFace, aex, aey, _leg2, LevelZ(zTop, zBot, lv, true), LevelZ(zTop, zBot, lv, false), KaInfo.T_T);
            }
            return n;
        }

        // Vienas L lankstinys (viršuje ir apačioje): kojelė 1 išilgai l1 kryptimi (d1x,d1y), kojelė 2 – išilgai l2
        // Kojelės ilgis nuo lenkimo taško (kx,ky) kryptimi d – ne toliau nei juostos galas minus sluoksnis (strypo ašis – dar Ø/2)
        double Clip(Strip s, double kx, double ky, double dx, double dy, double e)
        {
            double tk = (kx - s.X0) * s.Dx + (ky - s.Y0) * s.Dy;   // lenkimo vieta išilgai juostos
            double dir = dx * s.Dx + dy * s.Dy;                    // ±1 – kojelė į juostos galą ar pradžią
            double c = _cover + _s.D / 2.0;
            double room = dir > 0 ? (s.Len - c) - tk : tk - c;
            if (room < e)
            {
                _nClipped++;
                return Math.Max(room, 2 * _s.D);
            }
            return e;
        }

        // s1 / s2 – juostos, kuriose eina kojelės (v1.5: kojelė apkerpama, kad galas liktų per sluoksnį nuo juostos galo)
        int LBar(Strip s1, Line2 l1, double d1x, double d1y, double len1, Strip s2, Line2 l2, double d2x, double d2y, double len2,
                 double zTop, double zBot, int kind)
        {
            double kx, ky;
            if (!Intersect(l1, l2, out kx, out ky)) { _nFailed++; return 0; }
            double half = _s.D / 2.0;
            double e1 = Math.Max(len1 - half, 2 * _s.D), e2 = Math.Max(len2 - half, 2 * _s.D);
            e1 = Clip(s1, kx, ky, d1x, d1y, e1);
            e2 = Clip(s2, kx, ky, d2x, d2y, e2);

            List<TPoint> pts = new List<TPoint>();
            pts.Add(new TPoint(kx + d1x * e1, ky + d1y * e1, zTop));
            pts.Add(new TPoint(kx, ky, zTop));
            pts.Add(new TPoint(kx + d2x * e2, ky + d2y * e2, zTop));

            Polygon pg = new Polygon();
            foreach (TPoint p in pts) pg.Points.Add(p);

            RebarGroup g = new RebarGroup();
            g.Polygons.Add(pg);
            g.Size = _s.Size;
            g.Grade = _s.Grade;
            g.Name = _s.Name;
            g.Class = _s.Class;
            g.RadiusValues = new ArrayList { _s.R };
            g.NumberingSeries = new NumberingSeries(_s.Prefix, _s.Start);   // v1.12: pradinis numeris
            g.StartHook = new RebarHookData { Shape = RebarHookData.RebarHookShapeEnum.NO_HOOK };
            g.EndHook = new RebarHookData { Shape = RebarHookData.RebarHookShapeEnum.NO_HOOK };
            g.OnPlaneOffsets = new ArrayList { 0.0, 0.0 };
            g.FromPlaneOffset = 0.0;
            g.StartFromPlaneOffset = 0.0;
            g.EndFromPlaneOffset = 0.0;
            g.StartPointOffsetValue = 0.0;
            g.EndPointOffsetValue = 0.0;
            g.ExcludeType = RebarGroup.ExcludeTypeEnum.EXCLUDE_TYPE_NONE;
            // Du strypai: viršuje (zTop) ir apačioje (zBot)
            g.StartPoint = new TPoint(pts[0].X, pts[0].Y, zTop);
            g.EndPoint = new TPoint(pts[0].X, pts[0].Y, zBot);
            g.SpacingType = RebarGroup.RebarGroupSpacingTypeEnum.SPACING_TYPE_EXACT_NUMBER;
            g.Spacings = new ArrayList { 2.0 };
            g.Father = _father;

            if (g.Insert())
            {
                g.SetUserProperty(KaInfo.TAG, kind);
                _nGroups++;
                return 2;
            }
            _nFailed++;
            return 0;
        }
    }
}
