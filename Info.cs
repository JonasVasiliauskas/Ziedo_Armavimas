// =====================================================================
//  Komponentų pavadinimai, versijos ir žymės (be Tekla priklausomybių – naudoja ir tools\DialogoNuotrauka)
//  v1.3 (2026-12-01): perkelta iš Uzpildymo_Betono_Armavimas.cs ir Monolitiniu_Ruozu_Kampu_Armavimas.cs.
//  Keičiant komponentą – VERSIJA keisti čia ir to komponento failo istorijoje.
// =====================================================================
namespace MonolitoArmavimas
{
    public static class UbInfo
    {
        public const string VERSIJA = "v1.12 (2026-12-03)";
        public const string TITLE   = "Užpildymo betono armavimas";
        public const string PLUGIN  = "Uzpildymo_Betono_Armavimas";
        public const string TAG     = "STRUCTUS_UB_ARMAV";   // ≤ 21 simbolis
        // Žymės reikšmė – strypų rūšis
        public const int T_C = 1, T_ISILG = 2, T_APKABA = 3, T_KOP_ISILG = 4, T_KOP_STRYP = 5;
    }

    public static class KaInfo
    {
        public const string VERSIJA = "v1.10 (2026-12-03)";
        public const string TITLE   = "Monolitinių ruožų kampų armavimas";
        public const string PLUGIN  = "Monolitiniu_Ruozu_Kampu_Armavimas";
        public const string TAG     = "STRUCTUS_MR_KAMPAI";   // ≤ 21 simbolis
        // Žymės reikšmė: 1 – išorė–išorė, 2 – išorė–vidus, 3 – vidus–išorė, 4 – T mazgo lankstinys
        public const int T_OO = 1, T_OI = 2, T_IO = 3, T_T = 4;
    }
}
