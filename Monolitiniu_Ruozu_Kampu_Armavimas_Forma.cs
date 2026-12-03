// =====================================================================
//  Monolitinių ruožų kampų armavimas – komponento dialogas, STRUCTUS stilius
//  VERSIJA – žr. KaInfo.VERSIJA (Info.cs)
//
//  v1.13 (2026-12-03): laukai b₁, b₂, b₃ (B1–B3) – atstumai nuo šono „1-oje 2-oje juostoje“.
//  v1.12 (2026-12-03): pradinis numeris (StructusForma v1.10).
//  v1.11 (2026-12-03): T mazge antrasis lankstinys – h₂; pavadinimą galima palikti tuščią (numatytasis tuščias).
//  v1.10 (2026-12-03): laukai h₁, h₂, h₃ (H1–H3) – kiekvieno lankstinio „viršus apačia“.
//  v1.9 (2026-12-03): laukas a₀ (FirstDist) – atstumas iki 1-ojo L strypo lygio (tuščia – c + 2·Ø).
//  v1.8 (2026-12-02): numatytosios – kojelės 480 / 480, Teklos klasė 352, prefiksas tuščias; pastaba apie lygius.
//  v1.7 (2026-12-01): „Plieno markė“ → „Armatūros klasė“, „Klasė“ → „Teklos klasė“ (bendra StructusForma dalis).
//  v1.3 (2026-12-01): tuščių laukų numatytosios reikšmės (kaip komponente).
//  v1.2 (2026-12-01): STRUCTUS komponentų stilius – skirtukai su schemomis: Mazgas | Atitraukimai | Strypai | Apie.
//                    Atributų vardai nepakeisti.
//  v1.0 (2026-12-01): pirmoji versija. Skirtukai: Turinys | Apie.
// =====================================================================
using System;
using System.Windows.Forms;

namespace MonolitoArmavimas
{
    public class KaForma : StructusForma
    {
        protected override string FormTitle { get { return KaInfo.TITLE; } }
        protected override string FormVersion { get { return KaInfo.VERSIJA; } }

        protected override void BuildTabs(TabControl tabs)
        {
            TabPage node = AddTab(tabs, "Mazgas", Schemes.KaNode);
            GroupBox b1 = NewBox("Mazgas");
            AddCombo("L kampo variantas", "Variant", new string[] { "A – visi trys", "B – be išorė–išorė" });
            FinishBox(node, b1,
                "Įvestis: dvi juostos. Mazgo tipas nustatomas pagal ašių susikirtimą: abiejų galai – L, " +
                "galas ir vidurys – T, abiejų vidurys – klaida.\n\n" +
                "L kampas: A – išorė–išorė, išorė(1)–vidus(2), vidus(1)–išorė(2); B – be išorė–išorė.\n" +
                "T mazgas: du lankstiniai prie besibaigiančios juostos šonų; ištisinėje juostoje – prie tolimesnio šono, " +
                "skirtinguose lygiuose (h₁ ir h₂), " +
                "į priešingas puses (variantas netaikomas).\n\n" +
                "Kiekvienas lankstinys – du strypai: viršuje ir apačioje. „1-oji juosta“ – pirmoji parinkta.");

            TabPage off = AddTab(tabs, "Atitraukimai", Schemes.KaOffsets);
            GroupBox b2 = NewBox("Atitraukimai ir kojelės");
            AddRow("c – apsauginis sluoksnis, mm", "Cover", "Distance", "25");
            AddRow("Ø_a – atitraukimo Ø (C / išilg.), mm", "OffDiam", "Distance", "12");
            AddRow("a₁ – kojelė 1-oje juostoje, mm", "Leg1", "Distance", "480");
            AddRow("a₂ – kojelė 2-oje juostoje, mm", "Leg2", "Distance", "480");
            AddRow("a₀ – iki 1-ojo L strypo, mm (tuščia – c + 2·Ø)", "FirstDist", "Distance");
            AddRow("h₁ – 1-asis lankstinys: viršus apačia, mm", "H1", "String");
            AddRow("h₂ – 2-asis lankstinys: viršus apačia, mm", "H2", "String");
            AddRow("h₃ – 3-iasis lankstinys: viršus apačia, mm", "H3", "String");
            AddRow("b₁ – 1-asis: nuo šono 1-oje 2-oje juostoje, mm", "B1", "String");   // v1.13
            AddRow("b₂ – 2-asis: nuo šono 1-oje 2-oje juostoje, mm", "B2", "String");
            AddRow("b₃ – 3-iasis: nuo šono 1-oje 2-oje juostoje, mm", "B3", "String");
            FinishBox(off, b2,
                "Šonuose: atitraukimas nuo paviršių = c + Ø_a; strypo ašis – dar + Ø/2. " +
                "Viršuje ir apačioje strypai skirtinguose lygiuose (nesikerta): 1-asis – a₀ nuo paviršiaus iki strypo paviršiaus " +
                "(tuščia – c + 2·Ø; didinkite, jei kertasi su kito ruožo išilginiais), " +
                "kiekvienas kitas – dar Ø (Ø – faktinis iš katalogo). " +
                "h₁…h₃ – kiekvieno lankstinio atstumai iki strypo paviršiaus „viršus apačia“ (pvz. 40 50; vienas skaičius – abu; " +
                "tuščia – pagal a₀). A: h₁ išorė–išorė, h₂ išorė–vidus, h₃ vidus–išorė; B: h₁ išorė–vidus, h₂ vidus–išorė; T: h₁ ir h₂ (antrasis lankstinys – kitame lygyje). " +
                "b₁…b₃ – tų pačių lankstinių atstumai nuo juostos šono iki strypo paviršiaus „1-oje 2-oje juostoje“ " +
                "(T: ištisinėje, besibaigiančioje; vienas skaičius – abu; tuščia – c + Ø_a, A 2-ojo ir 3-iojo išorinė kojelė – dar + Ø). " +
                "Tikrinama tik, ar telpa juostoje – ar lankstiniai nesikerta tarpusavyje, žiūrėkite patys. " +
                "Kojelės matuojamos nuo lenkimo išorės. Juostų kampas gali būti ne 90°, aukščiai gali skirtis " +
                "(imama abiem bendra aukščio dalis).");

            TabPage bars = AddTab(tabs, "Strypai", Schemes.KaBars);
            GroupBox b3 = NewBox("Lankstiniai");
            AddBarRows("K", "Ø", "12", "", "", "352");   // v1.11: pavadinimas – tuščias leidžiamas
            FinishBox(bars, b3,
                "Lankstiniai priskiriami pirmajai (T mazge – ištisinei) juostai. Lenkimo spindulys – iš rebar katalogo.");

            AddAboutTab(tabs,
                KaInfo.TITLE + "  " + KaInfo.VERSIJA + "\n\n" +
                "L formos lankstiniai monolitinių juostų mazguose (planas).\n\n" +
                "L kampas: A – išorė–išorė, išorė–vidus, vidus–išorė; B – be išorė–išorė.\n" +
                "T mazgas: du lankstiniai prie besibaigiančios juostos šonų, ištisinėje juostoje – prie tolimesnio šono, į priešingas puses.\n" +
                "Kiekvienas lankstinys – du strypai: viršuje ir apačioje.\n" +
                "Juostų kampas gali būti ne 90°, aukščiai gali skirtis (imama bendra dalis).\n\n" +
                "Įvestis: dvi juostos (Concrete beam); T mazge pirmiausia – ištisinė.\n" +
                "Nepavykus – komponento simbolis raudonas, rodoma priežastis.\n\n" +
                "Žymė: " + KaInfo.TAG + "\n\n" +
                "Rezultatai pagalbiniai – galutinį sprendimą priima atsakingas konstruktorius.");
        }
    }
}
