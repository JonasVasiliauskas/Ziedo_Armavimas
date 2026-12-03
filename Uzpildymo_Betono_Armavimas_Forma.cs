// =====================================================================
//  Užpildymo betono armavimas – komponento dialogas, STRUCTUS stilius
//  VERSIJA – žr. UbInfo.VERSIJA (Info.cs)
//
//  v1.24 (2026-12-03): „Žingsnis s_A“ (OStep) ir „Žingsnis s_S“ (KRStep) – tolygiai ≤ s arba tiksliai s, likutis pirmame ir paskutiniame tarpe.
//  v1.21 (2026-12-03): C – „C siūlėse su anga“ (CutC).
//  v1.20 (2026-12-03): pastaba – kraštinis C dedamas ir už juostos ribų.
//  v1.19 (2026-12-03): C – laukas e_kr (EdgeDist), C prie kraštinių plokščių.
//  v1.17 (2026-12-03): C – laukas c_C „viršus apačia“ (CDist) vietoj c_v.
//  v1.16 (2026-12-03): pastaba – apkaba / strypeliai iki juostos apačios.
//  v1.15 (2026-12-03): C strypai – laukas c_v (CTop).
//  v1.14 (2026-12-03): pradinis numeris kiekvienam strypų tipui (StructusForma v1.10).
//  v1.13 (2026-12-03): pavadinimų laukai – tuščias leidžiamas (nebeužpildomi).
//  v1.12 (2026-12-03): 2 kopėtėlės su C – arčiau šono (pastaba).
//  v1.11 (2026-12-03): kopėtėlės – laukas a_K (KDist), strypeliai iki c; e_A (EDist) – 1-oji apkaba / strypelis nuo galo; pastabos.
//  v1.10 (2026-12-03): pastabos – O apkaba C sluoksnyje, išilginiai po C, kopėtėlių strypeliai išorėje.
//  v1.9 (2026-12-01): numatytosios pagal Emilijos karkasus (Teklos klasės 193 / 350 / 194 / 336, prefiksai tušti,
//                    apkaba Ø6 @250, strypeliai @150, C kojelės 1700); nenaudojamos armatūros laukai pilki.
//  v1.8 (2026-12-01): Sandūros – „Daryti / Nedaryti“.
//  v1.4 (2026-12-01): tuščių laukų numatytosios reikšmės (kaip komponente); kablys – iš rebar katalogo.
//  v1.3 (2026-12-01): STRUCTUS komponentų stilius – skirtukai po temą su schemomis:
//                    Bendra | Išilginiai | O apkaba | Kopėtėlės | C strypai | Sandūros | Apie;
//                    etiketės prasideda žymėjimu iš schemos. Atributų vardai nepakeisti.
//  v1.1 (2026-12-01): bendros dalys perkeltos į StructusForma.cs; laukai ir skirtukai nepakeisti.
//  v1.0 (2026-11-30): pirmoji versija. Skirtukai: Bendra | O apkaba | Kopėtėlės | C strypai | Apie.
// =====================================================================
using System;
using System.Windows.Forms;

namespace MonolitoArmavimas
{
    public class UbForma : StructusForma
    {
        protected override string FormTitle { get { return UbInfo.TITLE; } }
        protected override string FormVersion { get { return UbInfo.VERSIJA; } }

        protected override void BuildTabs(TabControl tabs)
        {
            BuildGeneralTab(AddTab(tabs, "Bendra", Schemes.UbGeneral));
            BuildLongTab(AddTab(tabs, "Išilginiai", Schemes.UbO));
            BuildOTab(AddTab(tabs, "O apkaba", Schemes.UbO));
            BuildLadderTab(AddTab(tabs, "Kopėtėlės", Schemes.UbLadder));
            BuildCTab(AddTab(tabs, "C strypai", Schemes.UbC));
            BuildLapTab(AddTab(tabs, "Sandūros", Schemes.UbLap));
            AddAboutTab(tabs, AboutText());

            // v1.9: nenaudojamos armatūros laukai – pilki (reikšmės lieka)
            Func<bool> strip = () => Choice("UseStrip") != 0;
            Func<bool> useO = () => strip() && Choice("Mode") != 2;
            Func<bool> useK = () => strip() && Choice("Mode") != 1;
            ActiveWhen(strip, "Mode", "NoLap", "EDist");
            ActiveWhen(() => strip() && Choice("Mode") == 0, "OMinWidth");
            ActiveWhen(useO, Bar("OL")); ActiveWhen(useO, "NTop", "NBot", "NSide");
            ActiveWhen(useO, Bar("OS")); ActiveWhen(useO, "OSpacing", "OStep", "HookAngle", "HookFactor");
            ActiveWhen(useK, Bar("KL")); ActiveWhen(useK, "KGap", "KDist");
            ActiveWhen(useK, Bar("KR")); ActiveWhen(useK, "KRSpacing", "KRStep");
            ActiveWhen(() => strip() && Choice("NoLap") == 0, "MaxBarLen", "LapFactor");
            ActiveWhen(() => Choice("UseC") != 0, Bar("C"));
            ActiveWhen(() => Choice("UseC") != 0, "SlabPrefix", "CDist", "LTop", "LBot", "MaxGap", "Reach", "EdgeDist", "CutC");
        }

        private static string[] Bar(string p)
        {
            return new[] { p + "Grade", p + "Size", p + "Class", p + "Name", p + "Prefix", p + "Start" };
        }

        // ------------------------- Skirtukai -------------------------
        private void BuildGeneralTab(TabPage page)
        {
            GroupBox box = NewBox("Kas dedama ir kaip");
            AddCombo("Juostos armatūra", "UseStrip", new string[] { "Nedėti", "Dėti" }, 1);
            AddCombo("C strypai į siūles", "UseC", new string[] { "Nedėti", "Dėti" }, 1);
            AddCombo("Juostos armavimo būdas", "Mode", new string[] { "Automatinis", "Tik O apkaba", "Tik kopėtėlės" });
            AddRow("c – apsauginis sluoksnis, mm", "Cover", "Distance", "25");
            AddRow("b_O – O apkaba nuo pločio, mm", "OMinWidth", "Distance", "150");
            AddRow("e_A – 1-oji apkaba / strypelis nuo galo, mm (tuščia – 2·c)", "EDist", "Distance");
            FinishBox(page, box,
                "Automatinis: juostos plotis b ≥ b_O ir apkaba telpa → O apkaba; kitaip 2 kopėtėlės prie šonų; " +
                "netelpa – 1 kopėtėlė per vidurį; netelpa ir ji – klaida. b ≥ b_O, bet O netelpa – kopėtėlės ir pranešimas.\n\n" +
                "Su C strypais: O apkaba – tame pačiame sluoksnyje kaip C (sutampanti su C – paslenkama šalia), išilginiai – po C kojelėmis, " +
                "apkaba ir strypeliai apačioje – iki c nuo juostos apačios, išilginiai – virš C apatinės kojelės. Be C – per c nuo juostos paviršių.\n" +
                "e_A – nuo juostos galo iki pirmosios apkabos / strypelio paviršiaus (kad nesikirstų su KA L lankstiniais).");
        }

        private void BuildLongTab(TabPage page)
        {
            GroupBox box = NewBox("O apkabos išilginiai strypai");
            AddBarRows("OL", "Ø_I", "12", "", "", "193");   // v1.13: pavadinimas – tuščias leidžiamas
            AddRow("n_v – strypų viršuje (≥ 2)", "NTop", "Integer", "2");
            AddRow("n_a – strypų apačioje (≥ 2)", "NBot", "Integer", "2");
            AddRow("n_š – kiekviename šone", "NSide", "Integer", "0");
            FinishBox(page, box,
                "Kampiniai strypai – po C kojelėmis / šalia C nugarėlės, atitraukti nuo C lenkimo, apkabos viduje (su C nesikerta). n_š – papildomi strypai kiekviename šone tarp viršutinio ir apatinio.\n" +
                "Ilgesni nei L_max – su sandūromis (skirtukas „Sandūros“).");
        }

        private void BuildOTab(TabPage page)
        {
            GroupBox box = NewBox("Apkabos");
            AddBarRows("OS", "Ø_A", "6", "", "", "350");   // v1.13: pavadinimas – tuščias leidžiamas
            AddRow("s_A – apkabų žingsnis, mm", "OSpacing", "Distance", "250");
            AddCombo("Žingsnis s_A", "OStep", new string[] { "Tolygiai ≤ s", "Tiksliai s, likutis galuose" });   // v1.24
            AddRow("α – kablio kampas (90 / 135 / 180), °", "HookAngle", "Double", "135");
            AddRow("l_k – kablio ilgis, ×Ø (tuščia – katalogas)", "HookFactor", "Double");
            FinishBox(page, box,
                "Uždara O apkaba su standartiniais kabliais abiejuose galuose – ilgis ir spindulys iš Teklos rebar katalogo " +
                "pagal markę ir Ø (kaip Tekla rebar taisyklės). Įrašius l_k – savas ilgis l_k·Ø. Papildomų vidinių apkabų nėra.\n" +
                "Armatūros klasė – numatyta B500B, kitą galima pasirinkti per Select.");
        }

        private void BuildLadderTab(TabPage page)
        {
            GroupBox box2 = NewBox("Strypeliai (vertikalūs)");
            AddBarRows("KR", "Ø_S", "6", "", "", "194");   // v1.13: pavadinimas – tuščias leidžiamas
            AddRow("s_S – strypelių žingsnis, mm", "KRSpacing", "Distance", "150");
            AddCombo("Žingsnis s_S", "KRStep", new string[] { "Tolygiai ≤ s", "Tiksliai s, likutis galuose" });   // v1.24
            FinishBox(page, box2, null);

            GroupBox box1 = NewBox("Išilginiai strypai (viršus ir apačia)");
            AddBarRows("KL", "Ø_K", "12", "", "", "193");   // v1.13: pavadinimas – tuščias leidžiamas
            AddRow("g_k – mažiausias tarpas, mm", "KGap", "Distance", "25");
            AddRow("a_K – išilginiai nuo paviršiaus, mm (tuščia – c_C viršus + Ø_C + Ø_S)", "KDist", "Distance");
            FinishBox(page, box1,
                "Strypeliai – per visą aukštį iki apsauginio c (kaip O apkaba), sutampantys su C – paslenkami šalia C. " +
                "2 kopėtėlės su C: išilginis iškart už C nugarėlės, strypelis jį liečia iš išorės (≈ c + Ø_C − Ø_S nuo šono). " +
                "Išilginiai – strypelių viduje, a_K nuo juostos viršaus / plokštės apačios iki strypo paviršiaus. " +
                "Didinkite a_K, jei kertasi su KA L lankstiniais.");
        }

        private void BuildCTab(TabPage page)
        {
            GroupBox box = NewBox("C lankstiniai siūlėse");
            AddRow("Plokščių prefiksas", "SlabPrefix", "String", "Gs.Pl.K");
            AddBarRows("C", "Ø_C", "12", "", "", "336");   // v1.13: pavadinimas – tuščias leidžiamas
            AddRow("c_C – C kojelės: viršus apačia, mm (tuščia – c)", "CDist", "String");
            AddRow("L_v – viršutinė kojelė, mm", "LTop", "Distance", "1700");
            AddRow("L_a – apatinė kojelė, mm (0 – L)", "LBot", "Distance", "1700");
            AddRow("t_max – siūlė tarp plokščių, mm", "MaxGap", "Distance", "150");
            AddRow("r – plokštės galas iki juostos, mm", "Reach", "Distance", "300");
            AddRow("e_kr – C prie kraštinės plokštės, mm (tuščia – nededa)", "EdgeDist", "Distance");   // v1.19
            AddCombo("C siūlėse su anga", "CutC", new string[] { "Nedėti", "Dėti" });   // v1.21
            FinishBox(page, box,
                "Plokštės randamos abiejose juostos pusėse. Kojelės – nuo lenkimo išorės. c_C – „viršus apačia“: viršutinė kojelė nuo juostos viršaus, " +
                "apatinė – nuo plokštės apačios iki strypo paviršiaus (pvz. 40 30; vienas skaičius – abu); juostos armatūra – C viduje. " +
                "Kiekvienos pusės C nugarėlė – priešingame juostos šone. " +
                "e_kr – prie kraštinės plokštės (šalia nėra kitos per t_max) C dedamas už jos krašto: nuo krašto iki strypo paviršiaus (ir už juostos ribų – gretimame ruože); tuščia – nededa. " +
                "Siūlėse, kurias kerta plokštės anga (slab cut, part / polygon cut) – C nededamas (galima „Dėti“). " +
                "Pasislinkus tik plokštėms – Modify.");
        }

        private void BuildLapTab(TabPage page)
        {
            GroupBox box = NewBox("Sandūros");
            AddCombo("Sandūros", "NoLap", new string[] { "Daryti", "Nedaryti" });
            AddRow("L_max – didžiausias strypo ilgis, mm", "MaxBarLen", "Distance", "12000");
            AddRow("k – užleidimas l_s = k·Ø", "LapFactor", "Double", "50");
            FinishBox(page, box,
                "Galioja visiems išilginiams strypams (O apkabos ir kopėtėlių). " +
                "Ilgesnis nei L_max strypas dalijamas į kelis, gretimi persidengia l_s = k·Ø.\n\n" +
                "Nedaryti – išilginiai vientisi per visą juostos ilgį (pvz. kai strypams neduodama pozicijų ir " +
                "imamas tik bendras kiekis); L_max ir k tada netaikomi.");
        }

        private static string AboutText()
        {
            return
                UbInfo.TITLE + "  " + UbInfo.VERSIJA + "\n\n" +
                "Užpildymo betono juostos (Gm.Ub) armatūra ir C lankstiniai į HC plokščių siūles.\n\n" +
                "Juostos armatūra: O apkaba su išilginiais strypais, 2 kopėtėlės prie šonų arba 1 per vidurį\n" +
                "(parenkama automatiškai pagal juostos plotį ir tai, kas telpa).\n" +
                "C strypai – per apsauginį sluoksnį; juostos armatūra – jų viduje, išilginiai – C kampuose.\n" +
                "Strypai: strypų grupės, priskirtos juostai; lenkimo spinduliai – iš rebar katalogo.\n\n" +
                "Įvestis: užpildymo betono juosta (Concrete beam).\n" +
                "Atnaujinimas: pakeitus juostą ar parametrus – automatiškai; pasislinkus tik plokštėms – pažymėkite komponentą ir spauskite Modify.\n" +
                "Nepavykus – komponento simbolis raudonas, rodoma priežastis.\n\n" +
                "Pakeičia HC_Diafragma_C. Žymė: " + UbInfo.TAG + "\n" +
                "Diegimas: ...\\Environments\\common\\extensions\\Monolito_Armavimas\\Monolito_Armavimas.dll\n\n" +
                "Rezultatai pagalbiniai – galutinį sprendimą priima atsakingas konstruktorius.";
        }
    }
}
