// =====================================================================
//  Užpildymo betono armavimas – Tekla Structures 2026 komponentas
//
//  VERSIJA v1.24 (2026-12-03)
//
//  Versijų istorija:
//  v1.24 (2026-12-03) Apkabų ir kopėtėlių strypelių žingsnis – pasirinkimas „Tiksliai s, likutis pirmame ir paskutiniame tarpe“ (OStep, KRStep; kaip Teklos flexible first and last), numatytasis – tolygiai ≤ s kaip anksčiau.
//  v1.23 (2026-12-03) Dialogas: prie kiekvieno lauko Teklos filtro varnelė – Modify keičia tik pažymėtus laukus (StructusForma v1.11).
//  v1.22 (2026-12-03) Anga praleidžia C siūlėje tik kai iškirpimas kerta siūlę ir įlenda ≥ 50 mm į abi gretimas plokštes; v1.21 praleisdavo ir dėl
//                    plokštės galo iškirpimų iki krašto (tikrajame modelyje dingo visi C siūlėse).
//  v1.21 (2026-12-03) C nededami siūlėse, kurias kerta plokštės anga (BooleanPart: slab cut, part / polygon cut; line cut ir fitting – ne):
//                    siūlė ± Ø/2, nuo plokštės galo per ilgesnę kojelę. Laukas CutC: Nedėti (numatytasis) / Dėti. Pranešime – kiek praleista.
//  v1.20 (2026-12-03) Kraštiniai C dedami visada – ir už juostos ribų (gretimame ruože / užpildymo betone); v1.19 tokius praleisdavo.
//  v1.19 (2026-12-03) C prie kraštinių plokščių (EdgeDist e_kr): prie plokštės šono, šalia kurio per t_max nėra kitos plokštės,
//                    C dedamas už krašto e_kr atstumu (iki strypo paviršiaus); tuščia – nededa (kaip anksčiau). Netilpę juostoje – praleidžiami.
//  v1.18 (2026-12-03) Kopėtėlių strypeliai: galai lygiai c nuo juostos apačios / viršaus (anksčiau c + Ø/2).
//  v1.17 (2026-12-03) C strypai: c_v (CTop) pakeistas lauku CDist „viršus apačia“ – viršutinė kojelė nuo juostos viršaus,
//                    apatinė – nuo plokštės apačios iki strypo paviršiaus (vienas skaičius – abu; tuščia – c).
//  v1.16 (2026-12-03) Su C: O apkaba ir kopėtėlių strypeliai apačioje – iki c nuo JUOSTOS apačios (anksčiau nuo HC plokštės
//                    apačios); išilginiai ir a_K apačioje – kaip anksčiau (virš C apatinės kojelės / nuo plokštės apačios).
//  v1.15 (2026-12-03) C strypai: laukas c_v (CTop) – viršutinės kojelės atstumas nuo juostos viršaus iki strypo paviršiaus
//                    (tuščia – c); juostos armatūra po C ir a_K numatytoji skaičiuojami nuo jo.
//  v1.14 (2026-12-03) Kiekvienam strypų tipui – pradinis numeris (OLStart, OSStart, KLStart, KRStart, CStart; tuščia – 1).
//  v1.13 (2026-12-03) Strypų pavadinimai – numatytasis tuščias (galima palikti tuščią; anksčiau tuščias → „Armatūra“ / „Lankstinys“).
//  v1.12 (2026-12-03) 2 kopėtėlės su C: patrauktos į išorę – išilginis iškart už C nugarėlės (ne į C lenkimą), strypelis jį liečia
//                    iš išorės (C nugarėlės plokštumoje, ≈ c + Ø_C − Ø_S nuo šono; prie C – paslenkamas). Be C – kaip anksčiau (per c).
//  v1.11 (2026-12-03) Kopėtėlės: strypeliai per visą aukštį iki apsauginio c (kaip O apkaba), sutampantys su C – paslenkami šalia C;
//                    išilginiai įleisti – laukas a_K (KDist) nuo paviršiaus iki strypo paviršiaus, tuščia – c + Ø_C + Ø_S.
//                    O apkaba su C: kampiniai išilginiai atitraukti nuo C lenkimo (liečia vidinį lanką, R_C iš katalogo).
//                    Pirmoji / paskutinė apkaba ir strypelis – e_A (EDist) nuo juostos galo iki strypo paviršiaus, tuščia – 2·c.
//  v1.10 (2026-12-03) O apkaba – tas pats apsauginis sluoksnis kaip C (anksčiau C viduje); apkaba, sutampanti su C, paslenkama
//                    šalia C (per (Ø_C + Ø_A)/2). Išilginiai – po C kojelėmis / šalia C nugarėlės (c + max(Ø_C, Ø_A)), apkabos
//                    viduje – su C nesikerta. 2 kopėtėlės: strypeliai išorėje (prie šono / C nugarėlės), išilginiai – jų viduje.
//  v1.9 (2026-12-01) Numatytosios pagal Emilijos rankinius karkasus: išilginiai Ø12 kl. 193 „Armatūra“; apkaba Ø6 kl. 350
//                    „Lankstinys“, žingsnis 250; kopėtėlės Ø12 kl. 193, strypeliai Ø6 kl. 194 „Armatūra“, žingsnis 150;
//                    C Ø12 kl. 336, kojelės 1700 / 1700; numeravimo prefiksai tušti. Dialogas: nenaudojamų strypų laukai pilki.
//  v1.8 (2026-12-01) Sandūros: „Daryti / Nedaryti“ (NoLap) – nedarant išilginiai vientisi per visą juostą (pvz. be pozicijų, tik bendras kiekis).
//  v1.7 (2026-12-01) Kai siūlės abiejose juostos pusėse sutampa – − pusės C paslenkamas per Ø išilgai juostos (anksčiau gulėjo ant + pusės C).
//  v1.6 (2026-12-01) Užleidimas l_s = k·Ø ir savas kablio ilgis l_k·Ø – nuo VARDINIO Ø (anksčiau nuo katalogo faktinio, Ø12 → 14).
//  v1.5 (2026-12-01) Dialogo laukai vėl susieti su Tekla (anksčiau Modify / Get reikšmių neperduodavo – žr. StructusForma v1.5).
//  v1.4 (2026-12-01) O apkabos kablys – standartinis Teklos (90 / 135 / 180°), ilgis ir spindulys iš rebar katalogo;
//                    savas ilgis tik įrašius l_k (anksčiau visada CUSTOM_HOOK 10·Ø – per ilgas). Dialoge – numatytosios reikšmės.
//  v1.3 (2026-12-01) Dialogas pagal STRUCTUS komponentų stilių: skirtukai po temą su schemomis (Schemes.cs); skaičiavimai nepakeisti.
//  v1.2 (2026-12-01) Dialogas: naudojamas paveldėtas structuresExtender (CS0108 pataisa); skaičiavimai nepakeisti.
//  v1.1 (2026-12-01) Dialogas perkeltas į bendrą StructusForma bazę; skaičiavimai nepakeisti.
//  v1.0 (2026-11-30) Pirmoji versija. Pakeičia HC_Diafragma_C (C strypų logika perkelta iš jo v2.0):
//                    juostos armatūra (O apkaba / 2 kopėtėlės / 1 kopėtėlė) + C lankstiniai į HC siūles.
//
//  Įvestis: viena užpildymo betono juosta (Gm.Ub, Concrete beam).
//  Vietinė sistema: X – skersai juostos, Y – išilgai juostos, Z – vertikaliai.
//
//  Juostos armatūra (sutarta 2026-11-30):
//  - Būdas „Automatinis“: juostos plotis ≥ „O apkaba nuo pločio“ ir apkaba telpa → O apkaba + išilginiai;
//    kitaip 2 kopėtėlės prie šonų; kitaip 1 kopėtėlė per vidurį; kitaip – klaida.
//    Plotis viršija ribą, bet O netelpa → kopėtėlės + pranešimas.
//  - C strypai – per apsauginį sluoksnį; juostos armatūra – C strypų viduje
//    (išilginiai C kampuose). Be C – per sluoksnį nuo juostos paviršių.
//  - Apačia: kai yra C strypai – nuo plokštės apačios (kaip C), kitaip – nuo juostos apačios.
//  - Visi strypai – atskiros strypų grupės, priskirtos juostai, žymė STRUCTUS_UB_ARMAV.
//  - Lenkimo spinduliai ir skersmenys – iš rebar katalogo.
// =====================================================================
using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Reflection;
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

    // ------------------------- Parametrai -------------------------
    public class UbData
    {
        // Bendra
        [StructuresField("Mode")]       public int    Mode;        // 0 – automatinis, 1 – tik O, 2 – tik kopėtėlės
        [StructuresField("UseStrip")]   public int    UseStrip;    // 1 – juostos armatūra
        [StructuresField("UseC")]       public int    UseC;        // 1 – C strypai
        [StructuresField("Cover")]      public double Cover;
        [StructuresField("OMinWidth")]  public double OMinWidth;
        [StructuresField("MaxBarLen")]  public double MaxBarLen;
        [StructuresField("LapFactor")]  public double LapFactor;
        [StructuresField("NoLap")]      public int    NoLap;       // v1.8: 0 – daryti sandūras, 1 – nedaryti (vientisi strypai)

        // O apkaba – išilginiai
        [StructuresField("OLGrade")]    public string OLGrade;
        [StructuresField("OLSize")]     public string OLSize;
        [StructuresField("OLClass")]    public int    OLClass;
        [StructuresField("OLName")]     public string OLName;
        [StructuresField("OLPrefix")]   public string OLPrefix;
        [StructuresField("OLStart")]    public int    OLStart;    // v1.14: numeravimo pradžia; tuščia – 1
        [StructuresField("NTop")]       public int    NTop;
        [StructuresField("NBot")]       public int    NBot;
        [StructuresField("NSide")]      public int    NSide;
        // O apkaba – apkabos
        [StructuresField("OSGrade")]    public string OSGrade;
        [StructuresField("OSSize")]     public string OSSize;
        [StructuresField("OSClass")]    public int    OSClass;
        [StructuresField("OSName")]     public string OSName;
        [StructuresField("OSPrefix")]   public string OSPrefix;
        [StructuresField("OSStart")]    public int    OSStart;    // v1.14: numeravimo pradžia; tuščia – 1
        [StructuresField("OSpacing")]   public double OSpacing;
        [StructuresField("OStep")]      public int    OStep;     // v1.24: 0 – tolygiai ≤ s_A, 1 – tiksliai s_A (likutis pirmame ir paskutiniame)
        [StructuresField("HookAngle")]  public double HookAngle;
        [StructuresField("HookFactor")] public double HookFactor;

        // Kopėtėlės – išilginiai
        [StructuresField("KLGrade")]    public string KLGrade;
        [StructuresField("KLSize")]     public string KLSize;
        [StructuresField("KLClass")]    public int    KLClass;
        [StructuresField("KLName")]     public string KLName;
        [StructuresField("KLPrefix")]   public string KLPrefix;
        [StructuresField("KLStart")]    public int    KLStart;    // v1.14: numeravimo pradžia; tuščia – 1
        // Kopėtėlės – strypeliai
        [StructuresField("KRGrade")]    public string KRGrade;
        [StructuresField("KRSize")]     public string KRSize;
        [StructuresField("KRClass")]    public int    KRClass;
        [StructuresField("KRName")]     public string KRName;
        [StructuresField("KRPrefix")]   public string KRPrefix;
        [StructuresField("KRStart")]    public int    KRStart;    // v1.14: numeravimo pradžia; tuščia – 1
        [StructuresField("KRSpacing")]  public double KRSpacing;
        [StructuresField("KRStep")]     public int    KRStep;    // v1.24: 0 – tolygiai ≤ s_S, 1 – tiksliai s_S (likutis pirmame ir paskutiniame)
        [StructuresField("KGap")]       public double KGap;
        [StructuresField("KDist")]      public double KDist;     // v1.11: kopėtėlių išilginiai nuo paviršiaus iki strypo paviršiaus; tuščia – c + Ø_C + Ø_S
        [StructuresField("EDist")]      public double EDist;     // v1.11: pirmoji apkaba / strypelis nuo juostos galo; tuščia – 2·c

        // C strypai (kaip HC_Diafragma_C v2.0)
        [StructuresField("SlabPrefix")] public string SlabPrefix;
        [StructuresField("CGrade")]     public string CGrade;
        [StructuresField("CSize")]      public string CSize;
        [StructuresField("CClass")]     public int    CClass;
        [StructuresField("CName")]      public string CName;
        [StructuresField("CPrefix")]    public string CPrefix;
        [StructuresField("CStart")]    public int    CStart;    // v1.14: numeravimo pradžia; tuščia – 1
        [StructuresField("CDist")]      public string CDist;     // v1.17: C kojelių atstumai „viršus apačia“ iki strypo paviršiaus; tuščia – c
        [StructuresField("LTop")]       public double LTop;
        [StructuresField("LBot")]       public double LBot;
        [StructuresField("MaxGap")]     public double MaxGap;
        [StructuresField("Reach")]      public double Reach;
        [StructuresField("EdgeDist")]   public double EdgeDist;  // v1.19: C prie kraštinės plokštės – nuo plokštės krašto iki strypo paviršiaus; tuščia – nededa
        [StructuresField("CutC")]       public int    CutC;      // v1.21: C siūlėse su anga (iškirpimu): 0 – nedėti (numatytasis), 1 – dėti
    }

    // Vieno strypų tipo savybės + duomenys iš katalogo
    public class BarSpec
    {
        public string Grade, Size, Name, Prefix;
        public int Class;
        public int Start = 1;   // v1.14: numeravimo pradžia
        public double D, R;   // faktinis skersmuo (atstumams) ir lenkimo spindulys iš katalogo
        public double Dn;     // v1.6: vardinis skersmuo (užleidimui k·Ø ir kablio l_k·Ø)
    }

    // ------------------------- Komponentas -------------------------
    [Plugin(UbInfo.PLUGIN)]
    [PluginUserInterface("MonolitoArmavimas.UbForma")]
    public class UzpildymoBetonoArmavimas : PluginBase
    {
        const double TOL      = 50.0;   // siūlė gali būti tiek už juostos ribų, mm
        const double CUT_IN   = 50.0;   // v1.22: kiek anga turi įlįsti į abi gretimas plokštes, kad C siūlėje būtų praleistas, mm
        const double SAME_TOL = 5.0;    // vienodos formos siūlės – viena grupė, mm

        readonly Model _model;
        readonly UbData _data;

        int _mode;
        bool _useStrip, _useC;
        double _cover, _oMinWidth, _maxBarLen, _lapFactor;
        bool _noLap;
        int _nTop, _nBot, _nSide;
        double _oSpacing, _hookAngle, _hookFactor, _krSpacing, _kGap, _kDist, _eDist, _cTop, _cBot;
        string _slabPrefix;
        double _lTop, _lBot, _maxGap, _reach, _edgeDist;
        int _nEdgeC;   // v1.19: kraštinių C sudėta
        bool _oExact, _krExact;   // v1.24: tikslus žingsnis (likutis abiejuose galuose)
        bool _cutC;        // v1.21: true – C dėti ir per angas
        int _nCutSkip;     // v1.21: C praleista dėl angų
        BarSpec _ol, _os, _kl, _kr, _c;

        readonly List<string> _warn = new List<string>();
        readonly List<string> _err  = new List<string>();
        int _nGroups, _nFailed;

        public UzpildymoBetonoArmavimas(UbData data)
        {
            _model = new Model();
            _data = data;
        }

        public override List<InputDefinition> DefineInput()
        {
            UI.Picker picker = new UI.Picker();
            ModelObject fill = picker.PickObject(UI.Picker.PickObjectEnum.PICK_ONE_PART,
                "Parinkite užpildymo betono juostą (Gm.Ub)");
            return new List<InputDefinition> { new InputDefinition(fill.Identifier) };
        }

        public override bool Run(List<InputDefinition> Input)
        {
            try
            {
                ReadValues();
                if (!_useStrip && !_useC)
                    return Fail("Išjungta ir juostos armatūra, ir C strypai – nėra ką dėti.");

                string err;
                if (_useStrip)
                {
                    if (!Catalog(_ol, out err)) return Fail(err);
                    if (!Catalog(_os, out err)) return Fail(err);
                    if (!Catalog(_kl, out err)) return Fail(err);
                    if (!Catalog(_kr, out err)) return Fail(err);
                }
                if (_useC && !Catalog(_c, out err)) return Fail(err);

                WorkPlaneHandler wph = _model.GetWorkPlaneHandler();
                TransformationPlane original = wph.GetCurrentTransformationPlane();
                try
                {
                    wph.SetCurrentTransformationPlane(new TransformationPlane());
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

        // ------------------------- Pranešimai -------------------------
        static bool Fail(string reason)
        {
            string msg = "Armatūros sudėti nepavyko.\n\n" + reason;
            try { Operation.DisplayPrompt(UbInfo.PLUGIN + ": " + reason.Replace("\n", " ")); }
            catch (Exception ex) { System.Diagnostics.Debug.WriteLine("UB DisplayPrompt: " + ex.Message); }
            try { MessageBox.Show(msg, UbInfo.TITLE + " " + UbInfo.VERSIJA, MessageBoxButtons.OK, MessageBoxIcon.Warning); }
            catch (Exception ex) { System.Diagnostics.Debug.WriteLine("UB MessageBox: " + ex.Message); }
            return false;
        }

        static void Warn(string text)
        {
            try { MessageBox.Show(text, UbInfo.TITLE + " " + UbInfo.VERSIJA, MessageBoxButtons.OK, MessageBoxIcon.Information); }
            catch (Exception ex) { System.Diagnostics.Debug.WriteLine("UB MessageBox: " + ex.Message); }
        }

        // ------------------------- Reikšmės -------------------------
        void ReadValues()
        {
            _mode      = Int(_data.Mode, 0);
            _useStrip  = Int(_data.UseStrip, 1) != 0;
            _useC      = Int(_data.UseC, 1) != 0;
            _cover     = Dbl(_data.Cover, 25);
            _oMinWidth = Dbl(_data.OMinWidth, 150);
            _maxBarLen = Dbl(_data.MaxBarLen, 12000);
            _lapFactor = Dbl(_data.LapFactor, 50);
            _noLap     = Int(_data.NoLap, 0) != 0;

            // v1.9: numatytosios – pagal Emilijos rankinius karkasus (TEST_EJ); prefiksai tušti
            _ol = Spec(_data.OLGrade, _data.OLSize, _data.OLClass, _data.OLName, _data.OLPrefix, "12", 193, "", "");   // v1.13: pavadinimas – tuščias leidžiamas
            _ol.Start = Math.Max(1, Int(_data.OLStart, 1));   // v1.14
            _nTop  = Math.Max(2, Int(_data.NTop, 2));
            _nBot  = Math.Max(2, Int(_data.NBot, 2));
            _nSide = Math.Max(0, Int(_data.NSide, 0));
            _os = Spec(_data.OSGrade, _data.OSSize, _data.OSClass, _data.OSName, _data.OSPrefix, "6", 350, "", "");   // v1.13: pavadinimas – tuščias leidžiamas
            _os.Start = Math.Max(1, Int(_data.OSStart, 1));   // v1.14
            _oSpacing   = Dbl(_data.OSpacing, 250);
            _hookAngle  = Dbl(_data.HookAngle, 135);
            _hookFactor = Dbl(_data.HookFactor, 0);   // 0 – standartinis kablys iš rebar katalogo

            _kl = Spec(_data.KLGrade, _data.KLSize, _data.KLClass, _data.KLName, _data.KLPrefix, "12", 193, "", "");   // v1.13: pavadinimas – tuščias leidžiamas
            _kl.Start = Math.Max(1, Int(_data.KLStart, 1));   // v1.14
            _kr = Spec(_data.KRGrade, _data.KRSize, _data.KRClass, _data.KRName, _data.KRPrefix, "6", 194, "", "");   // v1.13: pavadinimas – tuščias leidžiamas
            _kr.Start = Math.Max(1, Int(_data.KRStart, 1));   // v1.14
            _krSpacing = Dbl(_data.KRSpacing, 150);
            _kGap      = Dbl(_data.KGap, 25);
            _kDist     = Dbl(_data.KDist, -1);   // ≤ 0 – c + Ø_C + Ø_S
            _eDist     = Dbl(_data.EDist, -1);   // ≤ 0 – 2·c
            // v1.17: „40 30“ – viršus 40 (nuo juostos viršaus), apačia 30 (nuo plokštės apačios); vienas skaičius – abu; tuščia – c
            ParseTB(Str(_data.CDist, ""), out _cTop, out _cBot);

            _slabPrefix = Str(_data.SlabPrefix, "Gs.Pl.K");
            _c = Spec(_data.CGrade, _data.CSize, _data.CClass, _data.CName, _data.CPrefix, "12", 336, "", "");   // v1.13: pavadinimas – tuščias leidžiamas
            _c.Start = Math.Max(1, Int(_data.CStart, 1));   // v1.14
            _lTop   = Dbl(_data.LTop, 1700);
            _lBot   = Dbl(_data.LBot, 1700);
            _maxGap = Dbl(_data.MaxGap, 150);
            _reach  = Dbl(_data.Reach, 300);
            _edgeDist = Dbl(_data.EdgeDist, -1);   // v1.19: < 0 – kraštinių C nededa
            _cutC = Int(_data.CutC, 0) != 0;       // v1.21
            _oExact = Int(_data.OStep, 0) != 0;     // v1.24
            _krExact = Int(_data.KRStep, 0) != 0;   // v1.24
        }

        BarSpec Spec(string grade, string size, int cls, string name, string prefix,
                     string dSize, int dClass, string dName, string dPrefix)
        {
            BarSpec s = new BarSpec();
            s.Grade  = Str(grade, "B500B");
            s.Size   = Str(size, dSize);
            s.Class  = Int(cls, dClass);
            s.Name   = Str(name, dName);
            s.Prefix = Str(prefix, dPrefix);
            return s;
        }

        string Str(string v, string d) { return IsDefaultValue(v) || string.IsNullOrEmpty(v) ? d : v.Trim(); }
        int Int(int v, int d) { return IsDefaultValue(v) ? d : v; }
        double Dbl(double v, double d) { return IsDefaultValue(v) ? d : v; }

        // ------------------------- Geometrija -------------------------
        class Box
        {
            public Part P;
            public double X0, X1, Y0, Y1, Z0, Z1;
            public double Xc { get { return (X0 + X1) / 2.0; } }
            public double Yc { get { return (Y0 + Y1) / 2.0; } }
        }

        class Hit { public double Sg, Y, XEnd, ZBot; }

        class Cluster
        {
            public double Sg, XEnd, ZBot;
            public List<double> Ys = new List<double>();
        }

        bool Create(List<InputDefinition> input)
        {
            Identifier id = input[0].GetInput() as Identifier;
            Part fill = id != null ? _model.SelectModelObject(id) as Part : null;
            if (fill == null) return Fail("Nerasta parinkta užpildymo betono juosta (Gm.Ub).");

            // Juostos ašis (globaliai) → vietinė sistema: X skersai, Y išilgai, Z aukštyn
            TPoint origin; Vector yAxis;
            if (!GetAxis(fill, out origin, out yAxis)) return Fail("Nepavyko nustatyti juostos krypties.");
            Vector xAxis = yAxis.Cross(new Vector(0, 0, 1));
            xAxis.Normalize();

            // Plokščių paieška (globaliai, kol sistema dar globali)
            List<Part> slabParts = new List<Part>();
            if (_useC)
            {
                Solid fs = fill.GetSolid();
                TPoint a = fs.MinimumPoint, b = fs.MaximumPoint;
                TPoint smin = new TPoint(a.X - _reach, a.Y - _reach, a.Z - 2000);
                TPoint smax = new TPoint(b.X + _reach, b.Y + _reach, b.Z + 2000);
                Dictionary<int, bool> seen = new Dictionary<int, bool>();
                ModelObjectEnumerator en = _model.GetModelObjectSelector().GetObjectsByBoundingBox(smin, smax);
                while (en.MoveNext())
                {
                    Part p = en.Current as Part;
                    if (p == null || seen.ContainsKey(p.Identifier.ID)) continue;
                    seen[p.Identifier.ID] = true;
                    if (HasPrefix(p, _slabPrefix)) slabParts.Add(p);
                }
            }

            _model.GetWorkPlaneHandler().SetCurrentTransformationPlane(new TransformationPlane(origin, xAxis, yAxis));
            fill.Select();
            _fill = fill;
            Box F = MakeBox(fill);

            // ---- C strypai ----
            List<Cluster> clusters = new List<Cluster>();
            if (_useC) clusters = FindCClusters(slabParts, F);

            bool cPlus = false, cMinus = false;   // + pusės C nugarėlė prie X0, − pusės – prie X1
            double zSlabBot = double.MinValue;
            foreach (Cluster c in clusters)
            {
                if (c.Sg > 0) cPlus = true; else cMinus = true;
                zSlabBot = Math.Max(zSlabBot, c.ZBot);
            }
            bool hasC = clusters.Count > 0;

            // v1.7: kai siūlės abiejose pusėse sutampa, − pusės C juostoje gulėtų ant + pusės C (tos pačios y ir z).
            // Tokį − pusės C paslenkame išilgai juostos per Ø (faktinį) – guli šalia, liečiasi (kaip KA).
            int cShifted = ShiftOpposingC(clusters, F);

            int cBars = 0;
            _cYs.Clear();
            foreach (Cluster c in clusters)
            {
                if (Insert(BuildCGroup(c, F), UbInfo.T_C)) cBars += c.Ys.Count;
                _cYs.AddRange(c.Ys);
            }

            // ---- Juostos armatūra ----
            string stripInfo = "";
            if (_useStrip)
            {
                double dC = hasC ? _c.D : 0.0;
                // fr – vidinis rėmas (C jau atimti): išilginiai, kopėtėlės
                Frame fr = new Frame();
                fr.XL = F.X0 + _cover + (cPlus ? _c.D : 0.0);
                fr.XR = F.X1 - _cover - (cMinus ? _c.D : 0.0);
                fr.ZT = F.Z1 - (hasC ? CTop() : _cover) - dC;   // v1.15: C viršus – c_v
                fr.ZB = hasC ? zSlabBot + CBot() + _c.D : F.Z0 + _cover;   // v1.17: C apačia
                fr.Y0 = F.Y0 + _cover;
                fr.Y1 = F.Y1 - _cover;
                // v1.10: fo – išorinis rėmas (tik sluoksnis, kaip C): O apkaba
                Frame fo = new Frame();
                fo.XL = F.X0 + _cover;
                fo.XR = F.X1 - _cover;
                fo.ZT = F.Z1 - _cover;
                fo.ZB = F.Z0 + _cover;   // v1.16: apkaba / strypeliai – iki c nuo juostos apačios (ne nuo plokštės)
                fo.Y0 = fr.Y0;
                fo.Y1 = fr.Y1;
                stripInfo = PlaceStrip(F, fr, fo);
            }

            if (_nGroups == 0)
            {
                List<string> all = new List<string>(_err);
                all.AddRange(_warn);
                if (all.Count == 0) all.Add("Tekla nesukūrė nė vienos strypų grupės. Patikrinkite parametrus.");
                return Fail(string.Join("\n", all.ToArray()));
            }

            string msg = string.Format("{0} {1}: grupių {2}", UbInfo.PLUGIN, UbInfo.VERSIJA, _nGroups);
            if (_useC) msg += ", C strypų " + cBars;
            if (cShifted > 0) msg += " (paslinkta per Ø dėl sutampančių siūlių: " + cShifted + ")";
            if (_nEdgeC > 0) msg += ", iš jų prie kraštinių plokščių " + _nEdgeC;
            if (_nCutSkip > 0) msg += ", praleista dėl angų " + _nCutSkip;
            if (stripInfo.Length > 0) msg += ", " + stripInfo;
            if (_nFailed > 0) msg += ". Nepavyko sukurti grupių: " + _nFailed;
            Operation.DisplayPrompt(msg + ".");

            List<string> notes = new List<string>(_err);
            notes.AddRange(_warn);
            if (notes.Count > 0) Warn("Armatūra sudėta, bet:\n\n" + string.Join("\n", notes.ToArray()));
            return true;
        }

        bool Insert(RebarGroup g, int kind)
        {
            if (g == null) return false;
            if (g.Insert())
            {
                g.SetUserProperty(UbInfo.TAG, kind);
                _nGroups++;
                return true;
            }
            _nFailed++;
            return false;
        }

        // Vidinis armavimo „rėmas“ – paviršiai, iki kurių gali eiti juostos armatūra (C jau atimti)
        class Frame { public double XL, XR, ZT, ZB, Y0, Y1; }

        // ------------------------- Juostos armatūra -------------------------
        readonly List<double> _cYs = new List<double>();   // v1.10: visų C strypų y (O apkabos neturi su jais sutapti)

        string PlaceStrip(Box F, Frame fr, Frame fo)
        {
            double width = F.X1 - F.X0;
            if (fr.Y1 - fr.Y0 < 100) { _err.Add("Juosta per trumpa juostos armatūrai."); return ""; }

            bool wantO = _mode == 1 || (_mode == 0 && width >= _oMinWidth - 0.5);
            if (wantO)
            {
                string why;
                if (OFits(fr, fo, out why)) return PlaceO(fr, fo);
                if (_mode == 1) { _err.Add("O apkaba netelpa: " + why); return ""; }
                _warn.Add("Juostos plotis " + Fmt(width) + " mm ≥ " + Fmt(_oMinWidth) + " mm, bet O apkaba netelpa (" + why + ") – sudėtos kopėtėlės.");
            }

            // Kopėtėlės
            // v1.11: išilginiai – per a_K nuo paviršiaus (viršuje) / nuo plokštės apačios arba juostos apačios (apačioje)
            double aK = KDist();
            // v1.16: apačioje a_K – nuo plokštės apačios (su C) arba juostos apačios
            double botRef = fr.ZT < fo.ZT - 0.1 ? fr.ZB - CBot() - _c.D : fo.ZB - _cover;   // = plokštės apačia
            double kzu = fo.ZT + _cover - aK - _kl.D / 2.0, kzl = botRef + aK + _kl.D / 2.0;
            if (kzu - kzl < _kl.D)
            { _err.Add("Kopėtėlės netelpa į juostos aukštį: a_K = " + Fmt(aK) + " mm per didelis."); return ""; }
            // v1.12: 2 kopėtėlės prie šonų – išilginis iškart už C nugarėlės (ir ne į C lenkimą), strypelis jį liečia iš išorės
            // (C nugarėlės plokštumoje, prie C – paslenkamas); be C – strypelis per c nuo šono
            double tK = _kl.D / 2.0;
            if (fr.ZT < fo.ZT - 0.1)
                tK = Math.Max(tK, Math.Max(BendClear(fr.ZT - kzu, _kl.D), BendClear(kzl - fr.ZB, _kl.D)));
            double xl = Math.Max(fo.XL + _kr.D + _kl.D / 2.0, fr.XL + tK), xr = Math.Min(fo.XR - _kr.D - _kl.D / 2.0, fr.XR - tK);
            double clear = (xr - _kl.D / 2.0) - (xl + _kl.D / 2.0);
            if (clear >= _kGap) return PlaceLadders(fr, fo, kzl, kzu, new double[] { xl, xr }, new double[] { -1, +1 });

            if (fr.XR - fr.XL >= _kl.D + _kr.D)
            {
                double xc = (fr.XL + fr.XR) / 2.0 - _kr.D / 2.0;
                return PlaceLadders(fr, fo, kzl, kzu, new double[] { xc }, new double[] { +1 });
            }
            _err.Add("Juosta per siaura – netelpa nė viena kopėtėlė (plotis " + Fmt(width) + " mm).");
            return "";
        }

        // v1.10: išilginių ribos – po C kojele / šalia C nugarėlės ir apkabos viduje: max(c + Ø_C, c + Ø_A) nuo paviršiaus
        void LongBounds(Frame fr, Frame fo, out double xl, out double xr, out double zl, out double zu)
        {
            double dS = _os.D, dL = _ol.D;
            // v1.11: su C – kampinis strypas ne į C lenkimą: centras nuo C vidinių paviršių t, kad liestų lenkimo vidinį lanką
            // (vidinis spindulys R_C): t = R − (R − Ø/2)/√2, ne mažiau Ø/2
            bool hasC = fr.ZT < fo.ZT - 0.1;
            double t = dL / 2.0;
            if (hasC && _c.R > dL / 2.0) t = Math.Max(t, _c.R - (_c.R - dL / 2.0) / Math.Sqrt(2.0));
            xl = Math.Max(fo.XL + dS + dL / 2.0, fr.XL + t);
            xr = Math.Min(fo.XR - dS - dL / 2.0, fr.XR - t);
            zl = Math.Max(fo.ZB + dS + dL / 2.0, fr.ZB + t);
            zu = Math.Min(fo.ZT - dS - dL / 2.0, fr.ZT - t);
        }

        bool OFits(Frame fr, Frame fo, out string why)
        {
            why = "";
            double dS = _os.D, dL = _ol.D, rS = _os.R;
            double w = (fo.XR - fo.XL) - dS;       // apkabos ašių atstumas
            double h = (fo.ZT - fo.ZB) - dS;
            double need = 2.0 * (rS + dS / 2.0);    // du lenkimai
            if (w < need || h < need) { why = "per mažas lenkimo spinduliui"; return false; }
            double xl, xr, zl, zu;
            LongBounds(fr, fo, out xl, out xr, out zl, out zu);
            double innerW = (xr - xl) + dL, innerH = (zu - zl) + dL;
            if (innerW < 2 * dL || innerH < 2 * dL) { why = "netelpa išilginiai strypai"; return false; }
            double needW = (Math.Max(_nTop, _nBot)) * dL, needH = (_nSide + 2) * dL;
            if (innerW < needW || innerH < needH) { why = "netelpa nurodytas strypų kiekis"; return false; }
            return true;
        }

        // v1.24: exact – vidiniai tarpai lygiai s, likutis per pusę pirmame ir paskutiniame (pvz. 140 250 … 250 140); sutampantys taškai (r≈0) šalinami žemiau
        // v1.10: apkabų vietos išilgai juostos – tolygiai ≤ s_A; sutampanti su C (|Δy| < (Ø_C + Ø_A)/2) paslenkama šalia C
        List<double> StirrupYs(double ys, double ye, double dS, double spacing, bool exact, out int shifted)
        {
            shifted = 0;
            List<double> list = new List<double>();
            int n = Math.Max(1, (int)Math.Ceiling((ye - ys) / Math.Max(spacing, 10.0) - 1e-6));
            double step = (ye - ys) / n;
            double half = (_c.D + dS) / 2.0 + 0.5;
            // Draudžiamos zonos aplink C – sujungtos (abiejų pusių C gali būti vos per Ø vienas nuo kito)
            List<double> cs = new List<double>(_cYs); cs.Sort();
            List<double[]> zones = new List<double[]>();
            foreach (double yc in cs)
            {
                if (zones.Count > 0 && yc - half <= zones[zones.Count - 1][1]) zones[zones.Count - 1][1] = yc + half;
                else zones.Add(new[] { yc - half, yc + half });
            }
            List<double> raw = new List<double>();
            if (exact)
            {
                // v1.24: kaip Teklos „exact spacing value with flexible first and last space“
                double s = Math.Max(spacing, 10.0), L = ye - ys;
                int m = (int)Math.Floor(L / s + 1e-6);
                double r = L - m * s;
                raw.Add(ys);
                for (int k = 0; k <= m; k++) raw.Add(ys + r / 2.0 + k * s);
                raw.Add(ye);
            }
            else
                for (int i = 0; i <= n; i++) raw.Add(ys + i * step);
            foreach (double p0 in raw)
            {
                double p = p0;
                foreach (double[] z in zones)
                {
                    if (p <= z[0] || p >= z[1]) continue;
                    double mid = (z[0] + z[1]) / 2.0;
                    double q = p <= mid ? (z[0] >= ys ? z[0] : z[1]) : (z[1] <= ye ? z[1] : z[0]);
                    if (q >= ys && q <= ye) { p = q; shifted++; }
                    break;
                }
                list.Add(p);
            }
            list.Sort();
            for (int i = list.Count - 1; i > 0; i--)
                if (list[i] - list[i - 1] < dS) list.RemoveAt(i);
            return list;
        }

        string PlaceO(Frame fr, Frame fo)
        {
            double dS = _os.D, dL = _ol.D;
            // Apkaba (ašis) – v1.10: tas pats sluoksnis kaip C
            double xa = fo.XL + dS / 2.0, xb = fo.XR - dS / 2.0;
            double za = fo.ZB + dS / 2.0, zb = fo.ZT - dS / 2.0;
            double ys = fo.Y0 + EShift() + dS / 2.0, ye = fo.Y1 - EShift() - dS / 2.0;   // v1.11: e_A nuo galo

            List<TPoint> pts = new List<TPoint>();
            pts.Add(new TPoint(xa, ys, zb));
            pts.Add(new TPoint(xb, ys, zb));
            pts.Add(new TPoint(xb, ys, za));
            pts.Add(new TPoint(xa, ys, za));
            pts.Add(new TPoint(xa, ys, zb));
            // Kablys: standartinis (ilgis ir spindulys – iš rebar katalogo pagal markę ir Ø, kaip Tekla rebar taisyklės);
            // savas – tik įrašius l_k arba nestandartinį kampą.
            RebarHookData hook = new RebarHookData();
            bool std = _hookFactor <= 0 && (Math.Abs(_hookAngle - 90) < 0.5 || Math.Abs(_hookAngle - 135) < 0.5 || Math.Abs(_hookAngle - 180) < 0.5);
            if (std)
            {
                hook.Shape = Math.Abs(_hookAngle - 90) < 0.5 ? RebarHookData.RebarHookShapeEnum.HOOK_90_DEGREES
                           : Math.Abs(_hookAngle - 180) < 0.5 ? RebarHookData.RebarHookShapeEnum.HOOK_180_DEGREES
                           : RebarHookData.RebarHookShapeEnum.HOOK_135_DEGREES;
            }
            else
            {
                hook.Shape  = RebarHookData.RebarHookShapeEnum.CUSTOM_HOOK;
                hook.Angle  = _hookAngle;
                hook.Length = (_hookFactor > 0 ? _hookFactor : 10) * _os.Dn;
                hook.Radius = _os.R;
            }
            int oShifted;
            List<double> yst = StirrupYs(ys, ye, dS, _oSpacing, _oExact, out oShifted);
            for (int i = 0; i < pts.Count; i++) pts[i] = new TPoint(pts[i].X, yst[0], pts[i].Z);
            RebarGroup st;
            if (yst.Count == 1)
                st = Group(pts, _os, new TPoint(xa, yst[0], zb), new TPoint(xa, yst[0] + 1.0, zb),
                    RebarGroup.RebarGroupSpacingTypeEnum.SPACING_TYPE_EXACT_NUMBER, 1, hook);
            else
            {
                st = Group(pts, _os, new TPoint(xa, yst[0], zb), new TPoint(xa, yst[yst.Count - 1], zb),
                    RebarGroup.RebarGroupSpacingTypeEnum.SPACING_TYPE_EXACT_SPACINGS, 0, hook);
                st.Spacings = new ArrayList();
                for (int i = 1; i < yst.Count; i++) st.Spacings.Add(yst[i] - yst[i - 1]);
            }
            Insert(st, UbInfo.T_APKABA);

            // Išilginiai – po C kojelėmis / šalia C nugarėlės, apkabos viduje (v1.10)
            double xl, xr, zl, zu;
            LongBounds(fr, fo, out xl, out xr, out zl, out zu);
            int n = 0;
            n += LongLayerX(fr, _ol, xl, xr, zu, _nTop);
            n += LongLayerX(fr, _ol, xl, xr, zl, _nBot);
            if (_nSide > 0)
            {
                double step = (zu - zl) / (_nSide + 1);
                n += LongLayerZ(fr, _ol, xl, zl + step, zu - step, _nSide);
                n += LongLayerZ(fr, _ol, xr, zl + step, zu - step, _nSide);
            }
            return "O apkaba (" + yst.Count + (oShifted > 0 ? ", šalia C paslinkta " + oShifted : "") + "), išilginių " + n;
        }

        // v1.12: išilginio (Ø d) centro atstumas nuo C nugarėlės vidinio paviršiaus, kad nekirstų C lenkimo;
        // h – centro atstumas nuo C kojelės vidinio paviršiaus (vertikaliai). Vidinis lankas: spindulys R_C.
        double BendClear(double h, double d)
        {
            double R = _c.R, r = R - d / 2.0;
            if (h >= R || r <= 0) return d / 2.0;
            double dz = R - h;
            if (dz >= r) return R + d / 2.0;
            return Math.Max(d / 2.0, R - Math.Sqrt(r * r - dz * dz));
        }

        // v1.11: a_K – nuo paviršiaus iki kopėtėlių išilginio strypo paviršiaus; tuščia – c + Ø_C + Ø_S
        double KDist() { return _kDist > 0 ? _kDist : CTop() + _c.D + _kr.D; }   // v1.15: nuo C viršaus
        // v1.15: C viršutinės kojelės atstumas nuo juostos viršaus iki strypo paviršiaus; tuščia – c
        double CTop() { return _cTop > 0 ? _cTop : _cover; }
        double CBot() { return _cBot > 0 ? _cBot : _cover; }

        static void ParseTB(string v, out double top, out double bot)
        {
            top = -1; bot = -1;
            if (string.IsNullOrEmpty(v)) return;
            string[] p = v.Replace(',', '.').Split(new[] { ' ', ';', '/', '\t' }, StringSplitOptions.RemoveEmptyEntries);
            System.Globalization.CultureInfo ci = System.Globalization.CultureInfo.InvariantCulture;
            double a, b;
            if (p.Length == 0 || !double.TryParse(p[0], System.Globalization.NumberStyles.Float, ci, out a)) return;
            if (p.Length < 2 || !double.TryParse(p[1], System.Globalization.NumberStyles.Float, ci, out b)) b = a;
            top = a; bot = b;
        }
        // v1.11: e_A – pirmoji apkaba / strypelis nuo juostos galo iki strypo paviršiaus; tuščia – 2·c. Grąžina papildomą poslinkį nuo fo.Y0 (= galas + c)
        double EShift() { return Math.Max(0.0, (_eDist > 0 ? _eDist : 2 * _cover) - _cover); }

        string PlaceLadders(Frame fr, Frame fo, double zl, double zu, double[] xs, double[] inward)
        {
            double dL = _kl.D, dR = _kr.D;
            int n = 0;
            // Išilginiai: viršus ir apačia, viena grupė visoms kopėtėlėms
            double x0 = xs[0], x1 = xs[xs.Length - 1];
            n += LongLayerX(fr, _kl, x0, x1, zu, xs.Length, UbInfo.T_KOP_ISILG);
            n += LongLayerX(fr, _kl, x0, x1, zl, xs.Length, UbInfo.T_KOP_ISILG);

            // Strypeliai – vertikalūs; inward: +1 – vidinėje pusėje (1 kopėtėlė), −1 – išorėje, prie šono (v1.10, 2 kopėtėlės)
            // v1.11: strypeliai – iki apsauginio sluoksnio (kaip O apkaba), sutampantys su C – paslenkami šalia C
            double ys = fo.Y0 + EShift() + dR / 2.0, ye = fo.Y1 - EShift() - dR / 2.0;   // v1.11: e_A nuo galo
            double ra = fo.ZB, rb = fo.ZT;   // v1.18: strypelio galas – lygiai c nuo paviršiaus (be Ø/2)
            int shifted;
            List<double> yr = StirrupYs(ys, ye, dR, _krSpacing, _krExact, out shifted);
            for (int i = 0; i < xs.Length; i++)
            {
                double xr = xs[i] + inward[i] * (dL / 2.0 + dR / 2.0);
                List<TPoint> pts = new List<TPoint>();
                pts.Add(new TPoint(xr, yr[0], ra));
                pts.Add(new TPoint(xr, yr[0], rb));
                RebarGroup g;
                if (yr.Count == 1)
                    g = Group(pts, _kr, new TPoint(xr, yr[0], ra), new TPoint(xr, yr[0] + 1.0, ra),
                        RebarGroup.RebarGroupSpacingTypeEnum.SPACING_TYPE_EXACT_NUMBER, 1, null);
                else
                {
                    g = Group(pts, _kr, new TPoint(xr, yr[0], ra), new TPoint(xr, yr[yr.Count - 1], ra),
                        RebarGroup.RebarGroupSpacingTypeEnum.SPACING_TYPE_EXACT_SPACINGS, 0, null);
                    g.Spacings = new ArrayList();
                    for (int k = 1; k < yr.Count; k++) g.Spacings.Add(yr[k] - yr[k - 1]);
                }
                Insert(g, UbInfo.T_KOP_STRYP);
            }
            return (xs.Length == 2 ? "2 kopėtėlės" : "1 kopėtėlė") + ", išilginių " + n +
                   (shifted > 0 ? ", strypelių šalia C paslinkta " + shifted : "");
        }

        // Tiesūs išilginiai strypai vienu aukščiu z, nuo x0 iki x1 (count vnt.); grąžina strypų skaičių
        int LongLayerX(Frame fr, BarSpec s, double x0, double x1, double z, int count)
        {
            return LongLayerX(fr, s, x0, x1, z, count, UbInfo.T_ISILG);
        }

        int LongLayerX(Frame fr, BarSpec s, double x0, double x1, double z, int count, int kind)
        {
            int n = 0;
            foreach (double[] seg in Segments(fr.Y0, fr.Y1, s.Dn))
            {
                List<TPoint> pts = new List<TPoint>();
                pts.Add(new TPoint(x0, seg[0], z));
                pts.Add(new TPoint(x0, seg[1], z));
                RebarGroup g = Group(pts, s, new TPoint(x0, seg[0], z), new TPoint(count > 1 ? x1 : x0 + 1.0, seg[0], z),
                    RebarGroup.RebarGroupSpacingTypeEnum.SPACING_TYPE_EXACT_NUMBER, count, null);
                if (Insert(g, kind)) n += count;
            }
            return n;
        }

        // Tiesūs išilginiai strypai vienoje vertikalėje x, nuo z0 iki z1 (count vnt.)
        int LongLayerZ(Frame fr, BarSpec s, double x, double z0, double z1, int count)
        {
            int n = 0;
            foreach (double[] seg in Segments(fr.Y0, fr.Y1, s.Dn))
            {
                List<TPoint> pts = new List<TPoint>();
                pts.Add(new TPoint(x, seg[0], z0));
                pts.Add(new TPoint(x, seg[1], z0));
                RebarGroup g = Group(pts, s, new TPoint(x, seg[0], z0), new TPoint(x, seg[0], count > 1 ? z1 : z0 + 1.0),
                    RebarGroup.RebarGroupSpacingTypeEnum.SPACING_TYPE_EXACT_NUMBER, count, null);
                if (Insert(g, UbInfo.T_ISILG)) n += count;
            }
            return n;
        }

        // Ilgio dalijimas į strypus ≤ MaxBarLen su užleidimu LapFactor·Ø
        List<double[]> Segments(double y0, double y1, double d)
        {
            List<double[]> list = new List<double[]>();
            double L = y1 - y0, lap = _lapFactor * d;
            if (_noLap || _maxBarLen <= lap + 100 || L <= _maxBarLen)   // v1.8: „Nedaryti“ – vientisas strypas
            {
                list.Add(new double[] { y0, y1 });
                return list;
            }
            int n = (int)Math.Ceiling((L - lap) / (_maxBarLen - lap));
            double seg = (L + (n - 1) * lap) / n;
            for (int i = 0; i < n; i++)
            {
                double a = y0 + i * (seg - lap);
                list.Add(new double[] { a, Math.Min(a + seg, y1) });
            }
            return list;
        }

        RebarGroup Group(List<TPoint> pts, BarSpec s, TPoint start, TPoint end,
                         RebarGroup.RebarGroupSpacingTypeEnum spacingType, double spacing, RebarHookData hook)
        {
            Polygon pg = new Polygon();
            foreach (TPoint p in pts) pg.Points.Add(p);

            RebarGroup g = new RebarGroup();
            g.Polygons.Add(pg);
            g.Size = s.Size;
            g.Grade = s.Grade;
            g.Name = s.Name;
            g.Class = s.Class;
            g.RadiusValues = new ArrayList { s.R };
            g.NumberingSeries = new NumberingSeries(s.Prefix, s.Start);   // v1.14: pradinis numeris
            g.StartHook = hook ?? new RebarHookData { Shape = RebarHookData.RebarHookShapeEnum.NO_HOOK };
            g.EndHook = hook ?? new RebarHookData { Shape = RebarHookData.RebarHookShapeEnum.NO_HOOK };
            g.OnPlaneOffsets = new ArrayList();
            for (int i = 0; i < pg.Points.Count - 1; i++) g.OnPlaneOffsets.Add(0.0);
            g.FromPlaneOffset = 0.0;
            g.StartFromPlaneOffset = 0.0;
            g.EndFromPlaneOffset = 0.0;
            g.StartPointOffsetValue = 0.0;
            g.EndPointOffsetValue = 0.0;
            g.ExcludeType = RebarGroup.ExcludeTypeEnum.EXCLUDE_TYPE_NONE;
            g.StartPoint = start;
            g.EndPoint = end;
            g.SpacingType = spacingType;
            g.Spacings = new ArrayList { spacing };
            g.Father = _fill;
            return g;
        }

        Part _fill;   // juosta – visų grupių tėvas

        // ------------------------- C strypai (iš HC_Diafragma_C v2.0) -------------------------
        List<Cluster> FindCClusters(List<Part> slabParts, Box F)
        {
            List<Cluster> none = new List<Cluster>();
            if (slabParts.Count == 0)
            {
                _warn.Add(string.Format("C strypai nesudėti: prie juostos nerasta plokščių su prefiksu {0} (paieškos atstumas {1} mm).",
                    _slabPrefix, Fmt(_reach)));
                return none;
            }

            List<Box> sideMinus = new List<Box>(), sidePlus = new List<Box>();
            foreach (Part p in slabParts)
            {
                p.Select();
                TPoint s; Vector d;
                if (!GetAxis(p, out s, out d) || Math.Abs(d.X) < 0.95) continue;   // plokštė statmena juostai
                Box sb = MakeBox(p);
                double dx = Math.Max(0, Math.Max(F.X0 - sb.X1, sb.X0 - F.X1));
                bool yOverlap = sb.Y1 > F.Y0 - TOL && sb.Y0 < F.Y1 + TOL;
                if (dx > _reach || !yOverlap) continue;
                if (sb.Xc < F.Xc) sideMinus.Add(sb); else sidePlus.Add(sb);
            }
            if (sidePlus.Count + sideMinus.Count == 0)
            {
                _warn.Add(string.Format("C strypai nesudėti: rasta plokščių {0} vnt., bet nė viena nesiremia į šią juostą statmenai (atstumas {1} mm).",
                    slabParts.Count, Fmt(_reach)));
                return none;
            }

            List<Hit> hits = new List<Hit>();
            CollectJoints(sidePlus,  +1.0, F, hits);
            CollectJoints(sideMinus, -1.0, F, hits);
            if (hits.Count == 0)
            {
                _warn.Add(string.Format("C strypai nesudėti: nerasta siūlių tarp plokščių (didžiausias tarpas {0} mm).", Fmt(_maxGap)));
                return none;
            }
            return MakeClusters(hits);
        }

        // sg = +1: plokštės +X pusėje (jų galas X0 prie juostos); sg = -1: -X pusėje (galas X1)
        void CollectJoints(List<Box> slabs, double sg, Box F, List<Hit> hits)
        {
            slabs.Sort(delegate (Box p, Box q) { return p.Yc.CompareTo(q.Yc); });
            for (int i = 0; i < slabs.Count - 1; i++)
            {
                Box A = slabs[i], B = slabs[i + 1];
                double gap = B.Y0 - A.Y1;
                if (gap < -5.0 || gap > _maxGap) continue;

                double yj = (A.Y1 + B.Y0) / 2.0;
                if (yj < F.Y0 - TOL || yj > F.Y1 + TOL) continue;

                double xEnd = sg > 0 ? (A.X0 + B.X0) / 2.0 : (A.X1 + B.X1) / 2.0;
                // v1.21: anga siūlėje; v1.22 – tik jei įlenda ≥ 50 mm į abi gretimas plokštes
                double ya = Math.Min(A.Y1, yj) - CUT_IN, yb = Math.Max(B.Y0, yj) + CUT_IN;
                if (CutAcross(A, ya, yb, xEnd, sg) || CutAcross(B, ya, yb, xEnd, sg)) { _nCutSkip++; continue; }
                Hit h = new Hit();
                h.Sg = sg; h.Y = yj; h.XEnd = xEnd; h.ZBot = Math.Max(A.Z0, B.Z0);
                hits.Add(h);
            }

            // v1.19: kraštinės plokštės – šonas, prie kurio per t_max nėra kitos plokštės; C – už krašto, e_kr iki strypo paviršiaus
            if (_edgeDist < 0) return;
            double d = _c.D;
            for (int i = 0; i < slabs.Count; i++)
            {
                Box A = slabs[i];
                for (int e = -1; e <= 1; e += 2)
                {
                    bool neighbour = false;
                    foreach (Box B in slabs)
                    {
                        if (B == A) continue;
                        double gap = e < 0 ? A.Y0 - B.Y1 : B.Y0 - A.Y1;
                        if (gap >= -5.0 && gap <= _maxGap && (e < 0 ? B.Yc < A.Yc : B.Yc > A.Yc)) { neighbour = true; break; }
                    }
                    if (neighbour) continue;
                    double edge = e < 0 ? A.Y0 : A.Y1;
                    if (edge < F.Y0 - TOL || edge > F.Y1 + TOL) continue;   // plokštės kraštas už juostos – ne šios juostos kraštas
                    double y = edge + e * (_edgeDist + d / 2.0);
                    // v1.20: dedama visada – ir už juostos ribų (gretimame ruože / užpildymo betone), kaip prašė Emilija
                    double xe = sg > 0 ? A.X0 : A.X1;
                    if (CutAcross(A, y - d / 2.0 - 1.0, y + d / 2.0 + 1.0, xe, sg)) { _nCutSkip++; continue; }   // v1.21
                    Hit h = new Hit();
                    h.Sg = sg; h.Y = y; h.XEnd = xe; h.ZBot = A.Z0;
                    hits.Add(h);
                    _nEdgeC++;
                }
            }
        }

        // v1.21: ar plokštės s iškirpimas (BooleanPart – slab cut, part / polygon cut; ne line cut ir ne fitting) kerta C vietą:
        // siūlės linija y ± Ø/2, nuo plokštės galo xEnd į plokštę per ilgesnę kojelę
        // v1.22: ya…yb – ką anga turi uždengti visą (siūlėje – nuo A.Y1 − 50 iki B.Y0 + 50, kraštinis – y ± Ø/2)
        bool CutAcross(Box s, double ya, double yb, double xEnd, double sg)
        {
            if (_cutC || s.P == null) return false;
            double len = Math.Max(_lTop, _lBot);
            double xa = sg > 0 ? xEnd - _cover : xEnd - len, xb = sg > 0 ? xEnd + len : xEnd + _cover;
            ModelObjectEnumerator en = s.P.GetBooleans();
            while (en.MoveNext())
            {
                BooleanPart bp = en.Current as BooleanPart;
                if (bp == null || bp.OperativePart == null) continue;
                bp.OperativePart.Select();
                Solid so = bp.OperativePart.GetSolid();
                if (so == null) continue;
                TPoint mn = so.MinimumPoint, mx = so.MaximumPoint;
                // v1.22: anga turi kirsti C vietą skersai (abiejose pusėse) – plokštės galo iškirpimas iki jos krašto netrukdo
                if (mn.Y <= ya && mx.Y >= yb && mn.X < xb && mx.X > xa) return true;
            }
            return false;
        }

        static List<Cluster> MakeClusters(List<Hit> hits)
        {
            List<Cluster> list = new List<Cluster>();
            foreach (Hit h in hits)
            {
                Cluster found = null;
                foreach (Cluster c in list)
                    if (c.Sg == h.Sg && Math.Abs(c.XEnd - h.XEnd) < SAME_TOL && Math.Abs(c.ZBot - h.ZBot) < SAME_TOL)
                    { found = c; break; }
                if (found == null)
                {
                    found = new Cluster();
                    found.Sg = h.Sg; found.XEnd = h.XEnd; found.ZBot = h.ZBot;
                    list.Add(found);
                }
                found.Ys.Add(h.Y);
            }
            foreach (Cluster c in list) c.Ys.Sort();
            return list;
        }

        int ShiftOpposingC(List<Cluster> clusters, Box F)
        {
            List<double> plus = new List<double>();
            foreach (Cluster c in clusters) if (c.Sg > 0) plus.AddRange(c.Ys);
            if (plus.Count == 0) return 0;
            double d = _c.D, yMin = F.Y0 + _cover + d / 2.0, yMax = F.Y1 - _cover - d / 2.0;
            int n = 0;
            foreach (Cluster c in clusters)
            {
                if (c.Sg > 0) continue;
                for (int i = 0; i < c.Ys.Count; i++)
                {
                    foreach (double yp in plus)
                    {
                        if (Math.Abs(c.Ys[i] - yp) >= d - 0.5) continue;
                        double y = c.Ys[i] >= yp ? yp + d : yp - d;           // šalia, per Ø nuo + pusės C
                        if (y > yMax || y < yMin) y = c.Ys[i] >= yp ? yp - d : yp + d;   // prie juostos galo – į kitą pusę
                        c.Ys[i] = y;
                        n++;
                        break;
                    }
                }
                c.Ys.Sort();
            }
            return n;
        }

        RebarGroup BuildCGroup(Cluster c, Box F)
        {
            double diam = _c.D;
            double sg = c.Sg;
            double ax = _cover + diam / 2.0;
            double xOuter = sg > 0 ? F.X0 : F.X1;
            double xBend = xOuter + sg * ax;
            double xLegStart = xBend - sg * diam / 2.0;
            double zt = F.Z1 - CTop() - diam / 2.0;   // v1.15: c_v
            double zb = c.ZBot + CBot() + diam / 2.0;   // v1.17: C apačia
            double y0 = c.Ys[0];

            List<TPoint> pts = new List<TPoint>();
            pts.Add(new TPoint(xLegStart + sg * _lTop, y0, zt));
            pts.Add(new TPoint(xBend, y0, zt));
            if (zt - zb > diam)
            {
                pts.Add(new TPoint(xBend, y0, zb));
                if (_lBot > 0) pts.Add(new TPoint(xLegStart + sg * _lBot, y0, zb));
            }

            TPoint p0 = pts[0];
            if (c.Ys.Count == 1)
                return Group(pts, _c, new TPoint(p0.X, y0, p0.Z), new TPoint(p0.X, y0 + 1.0, p0.Z),
                    RebarGroup.RebarGroupSpacingTypeEnum.SPACING_TYPE_EXACT_NUMBER, 1, null);

            RebarGroup g = Group(pts, _c, new TPoint(p0.X, y0, p0.Z), new TPoint(p0.X, c.Ys[c.Ys.Count - 1], p0.Z),
                RebarGroup.RebarGroupSpacingTypeEnum.SPACING_TYPE_EXACT_SPACINGS, 0, null);
            g.Spacings = new ArrayList();
            for (int i = 1; i < c.Ys.Count; i++) g.Spacings.Add(c.Ys[i] - c.Ys[i - 1]);
            return g;
        }

        // ------------------------- Pagalbinės -------------------------
        internal static string Fmt(double v) { return v.ToString("0", CultureInfo.InvariantCulture); }

        static Box MakeBox(Part p)
        {
            Solid sol = p.GetSolid();
            TPoint mn = sol.MinimumPoint, mx = sol.MaximumPoint;
            Box b = new Box();
            b.P = p; b.X0 = mn.X; b.X1 = mx.X; b.Y0 = mn.Y; b.Y1 = mx.Y; b.Z0 = mn.Z; b.Z1 = mx.Z;
            return b;
        }

        static bool HasPrefix(Part p, string prefix)
        {
            if (string.IsNullOrEmpty(prefix)) return false;
            return Starts(p.PartNumber != null ? p.PartNumber.Prefix : null, prefix)
                || Starts(p.AssemblyNumber != null ? p.AssemblyNumber.Prefix : null, prefix)
                || Starts(p.Name, prefix);
        }

        static bool Starts(string s, string prefix)
        {
            return !string.IsNullOrEmpty(s) && s.StartsWith(prefix, StringComparison.OrdinalIgnoreCase);
        }

        // Ašis plane (be Z): sija – nuo pradžios iki galo; kontūrinė plokštė – ilgiausia kraštinė
        internal static bool GetAxis(Part p, out TPoint start, out Vector dir)
        {
            start = new TPoint(); dir = new Vector();
            Beam b = p as Beam;
            ContourPlate cp = p as ContourPlate;
            if (b != null)
            {
                start = new TPoint(b.StartPoint);
                dir = new Vector(b.EndPoint.X - b.StartPoint.X, b.EndPoint.Y - b.StartPoint.Y, 0);
            }
            else if (cp != null && cp.Contour.ContourPoints.Count > 1)
            {
                ArrayList cps = cp.Contour.ContourPoints;
                double best = -1;
                for (int i = 0; i < cps.Count; i++)
                {
                    TPoint p1 = (TPoint)cps[i], p2 = (TPoint)cps[(i + 1) % cps.Count];
                    double d = Distance.PointToPoint(p1, p2);
                    if (d > best) { best = d; start = new TPoint(p1); dir = new Vector(p2.X - p1.X, p2.Y - p1.Y, 0); }
                }
            }
            else
            {
                CoordinateSystem cs = p.GetCoordinateSystem();
                start = new TPoint(cs.Origin);
                dir = new Vector(cs.AxisX.X, cs.AxisX.Y, 0);
            }
            if (dir.GetLength() < 1.0) return false;
            dir.Normalize();
            return true;
        }

        // ---------- Rebar katalogas (rebar_database.inp) ----------
        internal static bool Catalog(BarSpec s, out string err)
        {
            double r, d;
            double dn;
            bool ok = RebarCatalog(s.Grade, s.Size, out r, out d, out dn, out err);
            s.R = r; s.D = d; s.Dn = dn;
            return ok;
        }

        static bool RebarCatalog(string grade, string size, out double bendR, out double diam, out double nominal, out string err)
        {
            bendR = 0; diam = 0; nominal = 0; err = "";
            try
            {
                Type chType = FindType("Tekla.Structures.Catalogs.CatalogHandler");
                if (chType == null) { err = "Nepavyko pasiekti Tekla rebar katalogo."; return false; }
                object ch = Activator.CreateInstance(chType);
                object en = chType.GetMethod("GetRebarItems", Type.EmptyTypes).Invoke(ch, null);
                MethodInfo moveNext = en.GetType().GetMethod("MoveNext");
                PropertyInfo current = en.GetType().GetProperty("Current");
                while ((bool)moveNext.Invoke(en, null))
                {
                    object it = current.GetValue(en, null);
                    if (it == null) continue;
                    if (!Same(Convert.ToString(Prop(it, "Grade")), grade) || !Same(Convert.ToString(Prop(it, "Size")), size)) continue;
                    bendR = Convert.ToDouble(Prop(it, "BendRadius"), CultureInfo.InvariantCulture);
                    object d = Prop(it, "ActualDiameter") ?? Prop(it, "NominalDiameter");
                    diam = d != null ? Convert.ToDouble(d, CultureInfo.InvariantCulture)
                                     : double.Parse(size.Replace(',', '.'), CultureInfo.InvariantCulture);
                    // v1.6: vardinis – užleidimui ir kablio ilgiui (k·Ø); nėra – dydis, nėra ir jo – faktinis
                    object dn = Prop(it, "NominalDiameter");
                    double sz;
                    nominal = dn != null ? Convert.ToDouble(dn, CultureInfo.InvariantCulture)
                            : double.TryParse(size.Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture, out sz) ? sz : diam;
                    if (nominal <= 0) nominal = diam;
                    if (bendR <= 0) { err = "Rebar kataloge markei " + grade + ", dydžiui " + size + " nenurodytas lenkimo spindulys."; return false; }
                    return true;
                }
                err = "Rebar kataloge nerasta: markė " + grade + ", dydis " + size + ".";
                return false;
            }
            catch (Exception ex)
            {
                err = "Klaida skaitant rebar katalogą: " + (ex.InnerException != null ? ex.InnerException.Message : ex.Message);
                return false;
            }
        }

        static object Prop(object o, string name)
        {
            PropertyInfo p = o.GetType().GetProperty(name);
            return p != null ? p.GetValue(o, null) : null;
        }

        static bool Same(string a, string b)
        {
            return string.Equals((a ?? "").Trim(), (b ?? "").Trim(), StringComparison.OrdinalIgnoreCase);
        }

        static Type FindType(string name)
        {
            foreach (System.Reflection.Assembly asm in AppDomain.CurrentDomain.GetAssemblies())
            {
                Type t = asm.GetType(name);
                if (t != null) return t;
            }
            try
            {
                string dir = Path.GetDirectoryName(typeof(Model).Assembly.Location);
                return System.Reflection.Assembly.LoadFrom(Path.Combine(dir, "Tekla.Structures.Catalogs.dll")).GetType(name);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("UB FindType: " + ex.Message);
                return null;
            }
        }
    }
}
