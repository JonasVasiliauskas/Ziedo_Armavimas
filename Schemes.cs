// =====================================================================
//  Dialogų schemos (STRUCTUS komponentų stilius 2026-12-01) – abiem Monolito_Armavimas komponentams
//
//  v1.4 (2026-12-01): HC plokštės schemose – skersai juostos (pjūvis per siūlę, tuštuma brūkšnine linija), kaip modelyje.
//  v1.3 (2026-12-01): pirmoji versija. Pilka – esamos detalės (juosta, plokštės), oranžiniai strypai – komponento rezultatas;
//  ORANŽINIAI matmenys – to skirtuko laukai, pilki – kiti / skaičiuojami. Įrašyta reikšmė rodoma prie žymėjimo („c = 25“).
//  Raktai – komponento [StructuresField] vardai (Cover, OMinWidth …); sąrašai – punkto nr.
//  Tik System.Drawing – peržiūra be Teklos: tools\DialogoNuotrauka.
// =====================================================================
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Globalization;

namespace MonolitoArmavimas
{
    public static class Schemes
    {
        public const int BaseW = 420, BaseH = 360;

        // Užpildymo betono armavimas
        public const int UbGeneral = 0, UbO = 1, UbLadder = 2, UbC = 3, UbLap = 4;
        // Kampų armavimas
        public const int KaNode = 10, KaOffsets = 11, KaBars = 12;

        private static readonly Color Ink = Color.FromArgb(75, 80, 88);          // #4B5058
        private static readonly Color Orange = Color.FromArgb(255, 130, 0);      // #FF8200
        private static readonly Color Hint = Color.FromArgb(120, 124, 130);      // #787C82
        private static readonly Color Frame = Color.FromArgb(200, 203, 208);     // #C8CBD0
        private static readonly Color Part = Color.FromArgb(226, 229, 233);      // esamos detalės
        private static readonly Color PartDark = Color.FromArgb(196, 200, 206);  // plokštės
        private static readonly Color Bar = Color.FromArgb(217, 110, 0);         // strypai (#D96E00)
        private static readonly Color Off = Color.FromArgb(200, 203, 208);       // išjungta

        public static void Paint(Graphics g, Size size, int page, IDictionary<string, string> values)
        {
            _values = values;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
            g.Clear(Color.White);
            if (size.Width < 10 || size.Height < 10) return;
            float k = Math.Min(size.Width / (float)BaseW, size.Height / (float)BaseH);
            GraphicsState st = g.Save();
            g.TranslateTransform((size.Width - BaseW * k) / 2f, (size.Height - BaseH * k) / 2f);
            g.ScaleTransform(k, k);
            using (Pen pen = new Pen(Frame)) g.DrawRectangle(pen, 0, 0, BaseW - 1, BaseH - 1);
            switch (page)
            {
                case UbGeneral: General(g); break;
                case UbO: OStirrup(g); break;
                case UbLadder: Ladder(g); break;
                case UbC: CBars(g); break;
                case UbLap: Lap(g); break;
                case KaNode: Node(g); break;
                case KaOffsets: Offsets(g); break;
                case KaBars: KaSection(g); break;
            }
            g.Restore(st);
        }

        // =====================================================================================
        // UA 0. Bendra – juostos pjūvis tarp HC plokščių
        // =====================================================================================
        private static void General(Graphics g)
        {
            Title(g, "Pjūvis per siūlę skersai juostos");
            bool strip = Sel("UseStrip", 1) == 1, useC = Sel("UseC", 1) == 1;
            int mode = Sel("Mode", 0);
            string[] modes = { "Automatinis", "Tik O apkaba", "Tik kopėtėlės" };
            Text(g, "Būdas: " + modes[Math.Max(0, Math.Min(2, mode))], 270, 26, Orange, 8f);

            const float L = 150, R = 270, T = 80, B = 230;
            Slab(g, 14, L, T + 10, B, true);
            Slab(g, R, 406, T + 10, B, false);
            Box(g, L, T, R - L, B - T, Part);
            Text(g, "juosta", (L + R) / 2f - 16, B + 6, Hint, 7.5f);
            Text(g, "HC plokštė (tuštuma už siūlės)", 16, B + 6, Hint, 7.5f);
            Text(g, "HC plokštė", 330, B + 6, Hint, 7.5f);

            float c = 14;   // sluoksnis piešinyje
            if (useC)
            {
                // kairės pusės C – nugarėlė dešiniame juostos šone; dešinės – kairiame
                CShape(g, 40, R - c, T + c, B - c, Bar, false);
                CShape(g, 380, L + c, T + c + 4, B - c - 4, Bar, true);
            }
            else Text(g, "C strypai – nekuriami", 20, 50, Hint, 7.5f);

            float inC = useC ? c + 6 : c;
            Color sc = strip ? Bar : Off;
            if (mode == 2)
            {
                LadderSection(g, L + inC, T + inC, B - inC, sc, true);
                LadderSection(g, R - inC, T + inC, B - inC, sc, false);
            }
            else
            {
                Stirrup(g, L + inC, T + inC, R - inC, B - inC, sc);
                Dot(g, L + inC + 5, T + inC + 5, sc); Dot(g, R - inC - 5, T + inC + 5, sc);
                Dot(g, L + inC + 5, B - inC - 5, sc); Dot(g, R - inC - 5, B - inC - 5, sc);
            }
            if (!strip) Text(g, "juostos armatūra – nekuriama", L - 10, B + 22, Hint, 7.5f);

            DimH(g, L, R, 58, "b", Ink);
            DimV(g, L - 8 < 30 ? 30 : 120, T, T + c, V("Cover", "c"), Orange);
            Text(g, "b ≥ " + V("OMinWidth", "b_O") + " ir apkaba telpa → O apkaba;", 12, 300, Orange, 7.5f);
            Text(g, "kitaip 2 kopėtėlės prie šonų; netelpa – 1 per vidurį.", 12, 314, Ink, 7.5f);
            Text(g, "Su C: O apkaba – per c nuo juostos paviršių, išilginiai – C viduje.", 12, 330, Ink, 7.5f);
        }

        // =====================================================================================
        // UA 1. O apkaba – pjūvis ir vaizdas iš šono
        // =====================================================================================
        private static void OStirrup(Graphics g)
        {
            Title(g, "Pjūvis skersai juostos (O apkaba)");
            int nTop = Math.Max(2, Int("NTop", 2)), nBot = Math.Max(2, Int("NBot", 2)), nSide = Math.Max(0, Int("NSide", 0));
            nTop = Math.Min(nTop, 8); nBot = Math.Min(nBot, 8); nSide = Math.Min(nSide, 5);

            const float L = 50, R = 210, T = 40, B = 210;
            Box(g, L, T, R - L, B - T, Part);
            const float c = 16;
            float x0 = L + c, x1 = R - c, y0 = T + c, y1 = B - c;
            Stirrup(g, x0, y0, x1, y1, Bar);
            // kablys 135° kairiame viršutiniame kampe
            using (Pen p = new Pen(Bar, 2.2f))
            {
                g.DrawLine(p, x0 + 2, y0 + 2, x0 + 22, y0 + 22);
                g.DrawLine(p, x0 + 10, y0 + 0, x0 + 28, y0 + 18);
            }
            float d = 6;
            Row(g, x0 + d, x1 - d, y0 + d, nTop);
            Row(g, x0 + d, x1 - d, y1 - d, nBot);
            for (int i = 1; i <= nSide; i++)
            {
                float y = y0 + d + (y1 - y0 - 2 * d) * i / (nSide + 1);
                Dot(g, x0 + d, y, Bar); Dot(g, x1 - d, y, Bar);
            }
            float ym = (y0 + y1) / 2f;
            Leader(g, x1 - d, y0 + d, 240, 44, V("NTop", "n_v") + "   " + V("OLSize", "Ø_I"), Orange);
            Leader(g, x0 + 24, y0 + 20, 240, 80, V("HookAngle", "α") + "°,  " + V("HookFactor", "l_k") + "·Ø", Orange);
            Leader(g, x1, ym - 30, 240, 116, V("OSSize", "Ø_A") + " (apkaba)", Orange);
            Leader(g, x1 - d, ym, 240, 152, V("NSide", "n_š") + " (kiekviename šone)", Orange);
            Leader(g, x1 - d, y1 - d, 240, 200, V("NBot", "n_a"), Orange);
            DimV(g, 36, T, y0, "c", Ink);

            // vaizdas iš šono – apkabų žingsnis
            Text(g, "Vaizdas iš šono", 10, 228, Ink, 8f, true);
            const float sy0 = 250, sy1 = 300;
            Box(g, 30, sy0, 360, sy1 - sy0, Part);
            using (Pen p = new Pen(Bar, 1.6f))
            {
                g.DrawLine(p, 30, sy0 + 8, 390, sy0 + 8);
                g.DrawLine(p, 30, sy1 - 8, 390, sy1 - 8);
                for (float x = 60; x <= 380; x += 50) g.DrawLine(p, x, sy0 + 5, x, sy1 - 5);
            }
            DimH(g, 160, 210, 322, V("OSpacing", "s_A"), Orange);
            Text(g, "Apkaba – kaip C (per c); išilginiai – po C kojelėmis; vidinių apkabų nėra.", 12, 336, Ink, 7.5f);
        }

        // =====================================================================================
        // UA 2. Kopėtėlės
        // =====================================================================================
        private static void Ladder(Graphics g)
        {
            Title(g, "Pjūvis skersai juostos (2 kopėtėlės)");
            const float L = 40, R = 240, T = 40, B = 200, c = 16;
            Box(g, L, T, R - L, B - T, Part);
            float xl = L + c, xr = R - c;
            LadderSection(g, xl, T + c, B - c, Bar, true);
            LadderSection(g, xr, T + c, B - c, Bar, false);
            DimH(g, xl + 14, xr - 14, 120, V("KGap", "g_k") + " (min)", Orange);
            Leader(g, xr - 6, T + c + 16, 262, 60, V("KLSize", "Ø_K") + " (išilginiai)", Orange);
            Leader(g, xr + 1, (T + B) / 2f + 30, 262, 160, V("KRSize", "Ø_S") + " (strypeliai)", Orange);
            DimV(g, L - 14, T, T + c + 16 - 4, V("KDist", "a_K"), Orange);
            Text(g, "Netelpa 2 – viena kopėtėlė per vidurį.", 40, 204, Hint, 7.5f);

            Text(g, "Kopėtėlė – vaizdas iš šono", 10, 228, Ink, 8f, true);
            const float sy0 = 252, sy1 = 300;
            using (Pen p = new Pen(Bar, 2f))
            {
                g.DrawLine(p, 30, sy0, 390, sy0);
                g.DrawLine(p, 30, sy1, 390, sy1);
            }
            using (Pen p = new Pen(Bar, 1.3f))
                for (float x = 50; x <= 380; x += 55) g.DrawLine(p, x, sy0 - 10, x, sy1 + 10);   // v1.11: strypeliai išlindę iki c
            DimH(g, 160, 215, 322, V("KRSpacing", "s_S"), Orange);
            Text(g, "Strypeliai išorėje iki c (šalia C – paslenkami), išilginiai viduje per a_K.", 12, 336, Ink, 7.5f);
        }

        // =====================================================================================
        // UA 3. C strypai
        // =====================================================================================
        private static void CBars(Graphics g)
        {
            Title(g, "Pjūvis per siūlę (kairės pusės C)");
            const float L = 230, R = 330, T = 60, B = 170, c = 14;
            Slab(g, 20, L, T + 8, B, true);
            Box(g, L, T, R - L, B - T, Part);
            Text(g, "juosta", L + 30, B + 2, Hint, 7.5f);
            Text(g, V("SlabPrefix", "HC plokštė"), 24, B + 2, Hint, 7.5f);
            CShape(g, 60, R - c, T + c, B - c, Bar, false);
            DimH(g, 60, R - c, 44, V("LTop", "L_v"), Orange);
            DimH(g, 100, R - c, B + 30, V("LBot", "L_a") + " (0 – L forma)", Orange);
            DimV(g, R + 22, B - c, B, "c", Ink);
            Leader(g, R - c, (T + B) / 2f, 350, 100, V("CSize", "Ø_C"), Orange);

            Text(g, "Planas", 10, 214, Ink, 8f, true);
            const float py0 = 236, py1 = 306;
            Box(g, 330, py0 - 6, 50, py1 - py0 + 12, Part);
            Box(g, 120, py0, 90, 30, PartDark);
            Box(g, 120, py0 + 40, 90, 30, PartDark);
            Box(g, 222, py0, 94, 30, PartDark);
            Box(g, 222, py0 + 40, 94, 30, PartDark);
            using (Pen p = new Pen(Bar, 2f)) g.DrawLine(p, 150, py0 + 35, 362, py0 + 35);
            DimV(g, 104, py0 + 30, py0 + 40, V("MaxGap", "t_max"), Orange);
            DimH(g, 316, 330, py1 + 14, V("Reach", "r"), Orange);
            // v1.19: C prie kraštinės plokštės (e_kr), už apatinės plokštės krašto
            using (Pen p = new Pen(Bar, 2f) { DashStyle = System.Drawing.Drawing2D.DashStyle.Dash }) g.DrawLine(p, 230, py1 + 8, 362, py1 + 8);
            DimV(g, 214, py1, py1 + 8, "", Orange);
            Text(g, V("EdgeDist", "e_kr") + " – kraštinė (tuščia – nėra)", 130, py1 + 10, Orange, 7.5f);
            Text(g, "Siūlė ≤ t_max, plokštės galas ≤ r nuo juostos.", 12, 336, Ink, 7.5f);
        }

        // =====================================================================================
        // UA 4. Sandūros
        // =====================================================================================
        private static void Lap(Graphics g)
        {
            Title(g, "Vaizdas iš šono – ilgas strypas");
            Box(g, 20, 80, 380, 90, Part);
            Text(g, "juosta", 26, 84, Hint, 7.5f);
            if (Sel("NoLap", 0) == 1)
            {
                // v1.8: sandūrų nedaryti – vientisas strypas per visą juostą
                using (Pen p = new Pen(Bar, 2.4f)) g.DrawLine(p, 30, 124, 390, 124);
                DimH(g, 30, 390, 60, "vientisas – visas juostos ilgis", Orange);
                Text(g, "Sandūros nedaromos: išilginiai vientisi per visą juostos ilgį.", 12, 220, Ink, 7.5f);
                Text(g, "L_max ir k netaikomi.", 12, 234, Hint, 7.5f);
                return;
            }
            using (Pen p = new Pen(Bar, 2.4f))
            {
                g.DrawLine(p, 30, 120, 250, 120);
                g.DrawLine(p, 170, 128, 390, 128);
            }
            DimH(g, 30, 250, 60, V("MaxBarLen", "L_max"), Orange);
            string k = Val("LapFactor");
            DimH(g, 170, 250, 160, "l_s = " + (k ?? "k") + "·Ø", Orange);
            Text(g, "Ilgesnis nei L_max strypas dalijamas į kelis;", 12, 220, Ink, 7.5f);
            Text(g, "gretimi persidengia užleidimu l_s = k·Ø (Ø – to strypo skersmuo).", 12, 234, Ink, 7.5f);
            Text(g, "Sandūros dedamos toje pačioje vietoje visiems strypams.", 12, 248, Hint, 7.5f);
        }

        // =====================================================================================
        // KA 10. Mazgas – L kampas ir T mazgas plane
        // =====================================================================================
        private static void Node(Graphics g)
        {
            Title(g, "Planas – L kampas");
            bool a = Sel("Variant", 0) == 0;
            const float W = 60;
            float x0 = 30, y1 = 300;
            // 1-oji juosta – horizontali, 2-oji – vertikali
            Box(g, x0, y1 - W, 230, W, Part);
            Box(g, x0, 60, W, y1 - W - 60, Part);
            Text(g, "1-oji juosta", 150, y1 + 4, Hint, 7.5f);
            Text(g, "2-oji", x0 + 6, 66, Hint, 7.5f);
            float o = 8, i = W - 8;
            using (Pen p = new Pen(a ? Bar : Off, 2f) { DashStyle = a ? DashStyle.Solid : DashStyle.Dash })
                g.DrawLines(p, new[] { new PointF(x0 + o, 90), new PointF(x0 + o, y1 - o), new PointF(240, y1 - o) });
            using (Pen p = new Pen(Bar, 2f))
            {
                g.DrawLines(p, new[] { new PointF(x0 + i - 4, 100), new PointF(x0 + i - 4, y1 - o - 4), new PointF(230, y1 - o - 4) });
                g.DrawLines(p, new[] { new PointF(x0 + o + 4, 110), new PointF(x0 + o + 4, y1 - i + 4), new PointF(220, y1 - i + 4) });
            }
            Text(g, a ? "A: išorė–išorė + 2" : "B: be išorė–išorė", 100, 140, Orange, 8f, true);
            Text(g, a ? "1 – išorė–išorė" : "1 – nekuriamas", 100, 158, a ? Ink : Hint, 7.5f);
            Text(g, "2 – išorė(1)–vidus(2)", 100, 172, Ink, 7.5f);
            Text(g, "3 – vidus(1)–išorė(2)", 100, 186, Ink, 7.5f);

            // T mazgas
            Text(g, "T mazgas", 270, 40, Ink, 8f, true);
            const float tx0 = 270, tx1 = 405, ty0 = 170, ty1 = 205, ex0 = 322, ex1 = 352;
            Box(g, tx0, ty0, tx1 - tx0, ty1 - ty0, Part);
            Box(g, ex0, 60, ex1 - ex0, ty0 - 60, Part);
            using (Pen p = new Pen(Bar, 2f))
            {
                g.DrawLines(p, new[] { new PointF(ex0 + 5, 80), new PointF(ex0 + 5, ty1 - 5), new PointF(tx0 + 8, ty1 - 5) });
                g.DrawLines(p, new[] { new PointF(ex1 - 5, 80), new PointF(ex1 - 5, ty1 - 9), new PointF(tx1 - 8, ty1 - 9) });
            }
            Text(g, "ištisinė (1-oji)", tx0, ty1 + 4, Hint, 7.5f);
            Text(g, "Kojelės – prie tolimesnio šono, į priešingas puses.", 12, 320, Ink, 7.5f);
            Text(g, "Mazgo tipas nustatomas pats (L / T). Kampas gali būti ne 90°.", 12, 334, Ink, 7.5f);
        }

        // =====================================================================================
        // KA 11. Atitraukimai ir kojelės
        // =====================================================================================
        private static void Offsets(Graphics g)
        {
            Title(g, "Planas – išorė–išorė lankstinys");
            const float W = 90, x0 = 90, y1 = 300;
            Box(g, x0, y1 - W, 310, W, Part);
            Box(g, x0, 40, W, y1 - W - 40, Part);
            Text(g, "1-oji juosta", 300, y1 - W + 4, Hint, 7.5f);
            Text(g, "2-oji", x0 + 4, 44, Hint, 7.5f);
            float o = 26;
            using (Pen p = new Pen(Bar, 2.4f))
                g.DrawLines(p, new[] { new PointF(x0 + o, 70), new PointF(x0 + o, y1 - o), new PointF(380, y1 - o) });
            DimH(g, x0, 380, y1 + 18, V("Leg1", "a₁"), Orange);
            DimV(g, x0 - 14, 70, y1, V("Leg2", "a₂"), Orange);
            DimV(g, x0 + W + 30, y1 - o, y1, "", Orange);
            Text(g, V("B1", "b₁") + " (1-as sk.)", x0 + W + 36, y1 - o - 2, Orange, 8f, false, true);   // v1.13: b – iki strypo paviršiaus
            DimH(g, x0, x0 + o - 2, 58, "", Orange);
            Text(g, "b₁ (2-as sk.)", x0 + o + 6, 66, Orange, 8f);
            Text(g, "b tuščia – c + Ø_a (iki strypo paviršiaus)", 196, 166, Hint, 7.5f);
            Text(g, "Kojelės matuojamos nuo lenkimo išorės.", 196, 100, Ink, 7.5f);
            Text(g, "Ø_a – C ar išilginio strypo skersmuo,", 196, 116, Ink, 7.5f);
            Text(g, "kad lankstinys eitų šalia jų.", 196, 130, Ink, 7.5f);
            Text(g, "Tas pats – viršuje ir apačioje.", 196, 146, Hint, 7.5f);
        }

        // =====================================================================================
        // KA 12. Strypai – pjūvis
        // =====================================================================================
        private static void KaSection(Graphics g)
        {
            Title(g, "Pjūvis per juostą");
            const float L = 140, R = 280, T = 50, B = 220, c = 22;
            Box(g, L, T, R - L, B - T, Part);
            // v1.8: lygiai – 1-asis per a₀ (v1.9; tuščia – c + 2·Ø) iki strypo paviršiaus, kiti kas Ø (strypai nesikerta)
            const float d = 10;
            for (int k = 0; k < 3; k++)
            {
                Dot(g, L + 30 + k * 34, T + c + k * d, Bar, 5);
                Dot(g, L + 30 + k * 34, B - c - k * d, Bar, 5);
            }
            Leader(g, L + 30, T + c, 300, 64, "h₁ (1-asis)", Orange);
            Leader(g, L + 98, T + c + 2 * d, 300, 92, "h₂, h₃ (tuščia – kas Ø)", Orange);
            Leader(g, L + 30, B - c, 300, 204, "apačioje – 2-as h skaičius", Orange);
            DimV(g, L - 14, T, T + c - 5, "a₀", Ink);   // v1.9: tuščia – c + 2·Ø
            Text(g, "a₀ – tuščia: c + 2·Ø. Bendra abiejų juostų aukščio dalis. Ø – faktinis.", 12, 232, Hint, 7.5f);

            float y = 258;
            Text(g, "Lankstinys (grupė iš 2 strypų)", 12, y, Ink, 8f, true);
            string grade = Val("KGrade"), size = Val("KSize"), cls = Val("KClass"), name = Val("KName"), pref = Val("KPrefix");
            Text(g, "Armatūros klasė / Ø:  " + (grade ?? "B500B") + "  Ø" + (size ?? "12"), 20, y + 18, grade != null || size != null ? Orange : Hint, 8f);
            Text(g, "Teklos klasė:  " + (cls ?? "352") + "     Pavadinimas:  " + (name ?? "–"), 20, y + 34, cls != null || name != null ? Orange : Hint, 8f);
            Text(g, "Prefiksas:  " + (pref ?? "–") + "     Lenkimo spindulys – iš katalogo", 20, y + 50, pref != null ? Orange : Hint, 8f);
        }

        // =====================================================================================
        // Elementai
        // =====================================================================================
        private static void Slab(Graphics g, float x0, float x1, float y0, float y1, bool left)
        {
            // v1.4: plokštės eina SKERSAI juostos – pjūvyje per siūlę tuštuma matoma kaip išilginė juosta už siūlės (brūkšninė)
            Box(g, x0, y0, x1 - x0, y1 - y0, PartDark);
            float r = Math.Min(15f, (y1 - y0) * 0.25f), cy = (y0 + y1) / 2f;
            float xa = left ? x0 + 8 : x0, xb = left ? x1 : x1 - 8;   // tuštuma atvira prie juostos
            using (Pen p = new Pen(Ink, 1f) { DashStyle = DashStyle.Dash })
            {
                g.DrawLine(p, xa, cy - r, xb, cy - r);
                g.DrawLine(p, xa, cy + r, xb, cy + r);
                float xe = left ? xa : xb;
                g.DrawLine(p, xe, cy - r, xe, cy + r);
            }
        }

        /// <summary>C lankstinys: kojelės nuo xFar iki nugarėlės xBack.</summary>
        private static void CShape(Graphics g, float xFar, float xBack, float yTop, float yBot, Color c, bool fromRight)
        {
            using (Pen p = new Pen(c, 2.2f))
                g.DrawLines(p, new[] { new PointF(xFar, yTop), new PointF(xBack, yTop), new PointF(xBack, yBot), new PointF(xFar, yBot) });
        }

        private static void Stirrup(Graphics g, float x0, float y0, float x1, float y1, Color c)
        {
            using (GraphicsPath gp = Rounded(x0, y0, x1 - x0, y1 - y0, 6))
            using (Pen p = new Pen(c, 2f)) g.DrawPath(p, gp);
        }

        private static void LadderSection(Graphics g, float x, float y0, float y1, Color c, bool left)
        {
            // v1.11: strypelis išorėje – per visą aukštį iki c; išilginiai jo viduje, įleisti per a_K
            float dx = left ? 6 : -6;
            using (Pen p = new Pen(c, 1.6f)) g.DrawLine(p, x + 1, y0, x + 1, y1);
            Dot(g, x + dx, y0 + 16, c); Dot(g, x + dx, y1 - 16, c);
        }

        private static void Row(Graphics g, float x0, float x1, float y, int n)
        {
            for (int i = 0; i < n; i++) Dot(g, n == 1 ? (x0 + x1) / 2f : x0 + (x1 - x0) * i / (n - 1), y, Bar);
        }

        private static void Dot(Graphics g, float x, float y, Color c, float r = 4)
        {
            using (Brush b = new SolidBrush(c)) g.FillEllipse(b, x - r, y - r, 2 * r, 2 * r);
        }

        private static GraphicsPath Rounded(float x, float y, float w, float h, float r)
        {
            GraphicsPath gp = new GraphicsPath();
            gp.AddArc(x, y, 2 * r, 2 * r, 180, 90);
            gp.AddArc(x + w - 2 * r, y, 2 * r, 2 * r, 270, 90);
            gp.AddArc(x + w - 2 * r, y + h - 2 * r, 2 * r, 2 * r, 0, 90);
            gp.AddArc(x, y + h - 2 * r, 2 * r, 2 * r, 90, 90);
            gp.CloseFigure();
            return gp;
        }

        // =====================================================================================
        // Reikšmės
        // =====================================================================================
        private static IDictionary<string, string> _values;   // tik UI gija

        private static string Val(string key)
        {
            string v;
            if (_values == null || !_values.TryGetValue(key, out v) || v == null) return null;
            v = v.Trim();
            return v.Length == 0 ? null : v;
        }

        /// <summary>Žymėjimas su įrašyta reikšme: „c = 25“; tuščias laukas – tik žymėjimas.</summary>
        private static string V(string key, string symbol)
        {
            string v = Val(key);
            return v == null ? symbol : symbol + " = " + v;
        }

        private static int Sel(string key, int def)
        {
            int i;
            string v = Val(key);
            return v != null && int.TryParse(v, out i) && i >= 0 ? i : def;
        }

        private static int Int(string key, int def)
        {
            double d;
            string v = Val(key);
            if (v != null && double.TryParse(v.Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture, out d)) return (int)Math.Round(d);
            return def;
        }

        // =====================================================================================
        // Piešimo pagalbinės (kaip etalono Schemes.cs)
        // =====================================================================================
        private static void Title(Graphics g, string text)
        {
            Text(g, text, 10, 8, Ink, 8.5f, true);
        }

        private static void Box(Graphics g, float x, float y, float w, float h, Color fill)
        {
            using (Brush b = new SolidBrush(fill)) g.FillRectangle(b, x, y, w, h);
            using (Pen p = new Pen(Ink, 1.2f)) g.DrawRectangle(p, x, y, w, h);
        }

        private static void DimH(Graphics g, float x1, float x2, float y, string text, Color c)
        {
            using (Pen p = new Pen(c, 1.1f))
            {
                g.DrawLine(p, x1, y, x2, y);
                g.DrawLine(p, x1, y - 6, x1, y + 6);
                g.DrawLine(p, x2, y - 6, x2, y + 6);
            }
            bool inside = x2 - x1 >= 16;
            Arrow(g, x1, y, inside ? 1 : -1, 0, c);
            Arrow(g, x2, y, inside ? -1 : 1, 0, c);
            if (string.IsNullOrEmpty(text)) return;
            SizeF sz = Measure(g, text);
            if (x2 - x1 >= sz.Width + 4) Text(g, text, (x1 + x2) / 2f - sz.Width / 2f, y - sz.Height - 1, c, 8.5f, false, true);
            else if (x2 - x1 >= 16) Text(g, text, (x1 + x2) / 2f - sz.Width / 2f, y + 2, c, 8.5f, false, true);
            else Text(g, text, x2 + 9, y - sz.Height / 2f, c, 8.5f, false, true);
        }

        private static void DimV(Graphics g, float x, float y1, float y2, string text, Color c)
        {
            using (Pen p = new Pen(c, 1.1f))
            {
                g.DrawLine(p, x, y1, x, y2);
                g.DrawLine(p, x - 6, y1, x + 6, y1);
                g.DrawLine(p, x - 6, y2, x + 6, y2);
            }
            bool inside = y2 - y1 >= 16;
            Arrow(g, x, y1, 0, inside ? 1 : -1, c);
            Arrow(g, x, y2, 0, inside ? -1 : 1, c);
            if (string.IsNullOrEmpty(text)) return;
            SizeF sz = Measure(g, text);
            Text(g, text, x - sz.Width - 4, (y1 + y2) / 2f - sz.Height / 2f, c, 8.5f, false, true);
        }

        private static void Arrow(Graphics g, float x, float y, int dx, int dy, Color c)
        {
            const float L = 6, W = 2.6f;
            PointF[] pts;
            if (dx != 0) pts = new[] { new PointF(x, y), new PointF(x + dx * L, y - W), new PointF(x + dx * L, y + W) };
            else pts = new[] { new PointF(x, y), new PointF(x - W, y + dy * L), new PointF(x + W, y + dy * L) };
            using (Brush b = new SolidBrush(c)) g.FillPolygon(b, pts);
        }

        private static void Leader(Graphics g, float x1, float y1, float x2, float y2, string text, Color c)
        {
            using (Pen p = new Pen(c, 1f)) g.DrawLine(p, x1, y1, x2, y2);
            using (Brush b = new SolidBrush(c)) g.FillEllipse(b, x1 - 2, y1 - 2, 4, 4);
            SizeF sz = Measure(g, text);
            float tx = x2 >= x1 ? x2 + 2 : x2 - sz.Width - 2;
            tx = Math.Max(4, Math.Min(BaseW - 4 - sz.Width, tx));   // neišlįsti už rėmelio
            Text(g, text, tx, y2 - sz.Height / 2f, c, 8.5f, false, true);
        }

        private static SizeF Measure(Graphics g, string text)
        {
            using (Font f = new Font("Segoe UI", 8.5f, FontStyle.Italic)) return g.MeasureString(text, f);
        }

        private static void Text(Graphics g, string text, float x, float y, Color c, float size, bool bold = false, bool symbol = false)
        {
            FontStyle fs = bold ? FontStyle.Bold : symbol ? FontStyle.Italic : FontStyle.Regular;
            using (Font f = new Font("Segoe UI", size, fs))
            {
                if (symbol)
                {
                    SizeF sz = g.MeasureString(text, f);
                    using (Brush w = new SolidBrush(Color.FromArgb(230, 255, 255, 255))) g.FillRectangle(w, x + 1, y + 2, sz.Width - 2, sz.Height - 4);
                }
                using (Brush b = new SolidBrush(c)) g.DrawString(text, f, b, x, y);
            }
        }
    }
}
