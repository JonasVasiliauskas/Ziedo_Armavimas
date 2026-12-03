# Perdavimas – Monolito_Armavimas (Tekla 2026 komponentai)

Data: 2026-12-01. Paskutinė versija: **Monolito_Armavimas v1.1** (`Monolito_Armavimas_v1.1.zip`).

> Šį failą galima naudoti dviem būdais:
> - **Claude Code:** nukopijuoti į `C:\TeklaKomponentai\Monolito_Armavimas\` ir pervadinti į `CLAUDE.md` – Claude Code jį perskaitys automatiškai.
> - **claude.ai pokalbis:** įkelti šį failą + `Monolito_Armavimas_v1.1.zip` + `STRUCTUS_UI_paketas_2026-11-17.zip` ir parašyti
>   „Tęsiame pagal Perdavimas_Monolito_Armavimas.md, laikykis 2 skyriaus taisyklių“.

---

## 1. Kontekstas

- **Tekla Structures 2026**, **Visual Studio 2026 Community** (.NET Framework 4.8), Windows mastelis > 100 %.
- Kuriami **Tekla komponentai (plugin .dll)**, ne makrosai.
- Projekto aplankas: `C:\Dev\Monolito_Armavimas\` (pas kolegę buvo `C:\TeklaKomponentai\...`; pas Joną visi projektai – `C:\Dev`).
  Kompiliuoti galima ir be VS: `dotnet build` projekto aplanke.
- Diegimo vieta (tik `.dll`, Tekla bibliotekų nekopijuoti):
  `C:\ProgramData\Trimble\Tekla Structures\2026.0\environments\common\extensions\Monolito_Armavimas\`
- Komponentų dialogų, schemų ir piktogramų stilius – `C:\Dev\_ui_pack\STRUCTUS_Komponentu_stilius\Stilius_komponentu_dialogas.md` (2026-12-01, pirmenybė).
- Stilius – **STRUCTUS** (paketas `STRUCTUS_UI_paketas_2026-11-17.zip`): antraštė su oranžiniais skliaustais,
  spalvos `#FF8200` / `#4B5058` / `#787C82`, Segoe UI, versija lango antraštėje, skirtukas „Apie“,
  failų vardai be lietuviškų raidžių (kiekvieno žodžio pirma raidė didžioji), žymės `STRUCTUS_<ĮRANKIS>` (≤ 21 simb.),
  piktograma – 2 raidės per `Piktogramos\Sukurti_piktograma.ps1`.
- GitHub (privatus): https://github.com/JonasVasiliauskas/Ziedo_Armavimas – kolegė ej912. Po kiekvieno patikrinto žingsnio – commit + push.
- Darbų lenta (planas + komandų žurnalas, claude.ai, privati – kolega gali neturėti prieigos):
  https://claude.ai/artifact/RMbqCqi3EbEKYjJ9K8DA8h
  Jei prieigos nėra – žurnalą vesti šio failo 9 skyriuje.

## 2. Darbo taisyklės (privaloma)

1. **Kodo nerašyti, kol nesutarta** – eiga: aptarimas → eskizas → patvirtinimas („taip“) → kodas.
2. **Nerašyti „atlikta“, kol nepatikrinta Tekloje.** Būsenos: mėlyna – parašyta/netikrinta, žalia – patikrinta Tekloje.
3. **Žurnale fiksuoti kiekvieną komandą** su data (lentoje arba 9 skyriuje).
4. **Vesti konkrečiais žingsniais po vieną**, kai reikia ką nors daryti kompiuteryje / VS / Tekloje.
5. Bendrauti **lietuviškai**.
6. Kiekvieną pakeitimą žymėti nauja versija (antraštėje ir failo viršuje esančioje istorijoje).

## 3. Komponentai (viename `Monolito_Armavimas.dll`)

| Komponentas | Versija | Įvestis | Žymė | Raidės | Būsena |
|---|---|---|---|---|---|
| `Uzpildymo_Betono_Armavimas` | v1.24 (2026-12-03) | 1 juosta | `STRUCTUS_UB_ARMAV` | UA | v1.24 įdiegtas (Emilija); žingsnis „Tiksliai s, likutis galuose“ (OStep, KRStep) – patikrinta per API (184); v1.23: filtro varnelės prie laukų – Modify keičia tik pažymėtus, patikrinta Tekloje (183); v1.22: anga – tik kertanti siūlę ≥ 50 mm į abi plokštes (182); v1.21: C nededami siūlėse su anga (CutC) – patikrinta per API (181); v1.20: kraštinis C – ir už juostos ribų (180); C prie kraštinių plokščių (e_kr) – patikrinta per API (179); v1.18: kopėtėlių strypelių galai lygiai c nuo juostos apačios / viršaus – patikrinta per API (177); C kojelės c_C „viršus apačia“ (174); pradiniai numeriai, apkaba / strypeliai iki juostos apačios – patikrinta per API (172). v1.13: pavadinimai gali būti tušti; visų 48 laukų testas per API (170). v1.12: patikrinta per API TEST_EJ (164): 2 kopėtėlės su C – strypelis ≈ 34 mm nuo šono. v1.11 (162): kopėtėlių a_K, strypeliai iki c, e_A = 2·c, O išilginiai nuo C lenkimo. v1.10 (159–160): O apkaba C sluoksnyje, išilginiai po C, sutampanti su C apkaba paslenkama, kopėtėlių strypeliai išorėje. Anksčiau per API: dialogas, O, kopėtėlės, be C, vienos pusės plokštės, sandūros (600), NoLap |
| `Monolitiniu_Ruozu_Kampu_Armavimas` | v1.14 (2026-12-03) | 2 juostos | `STRUCTUS_MR_KAMPAI` | KA | v1.14 įdiegtas (Emilija); filtro varnelės prie laukų (183); v1.13: laukai b₁–b₃ – atstumai nuo šono, patikrinta per API (178); pradinis numeris (172). v1.11: T mazge antrasis lankstinys h₂ lygyje, pavadinimas gali būti tuščias – patikrinta per API (168). laukai h₁–h₃ „viršus apačia“ – patikrinta per API (166). laukas a₀ (FirstDist) – iki 1-ojo lygio, patikrinta per API (159). Strypai skirtinguose lygiuose ir nesikerta (157) |
| `HC_Diafragma_C` (senas, atskiras `HcDiafragmaC.dll`) | v2.0 | 1 juosta | `STRUCTUS_HC_DIAFR` | HD | Paliekamas, kol modeliuose yra senų; po to pašalinti |

Projekto failai: `Monolito_Armavimas.csproj`, `Uzpildymo_Betono_Armavimas.cs`, `Uzpildymo_Betono_Armavimas_Forma.cs`,
`Monolitiniu_Ruozu_Kampu_Armavimas.cs`, `Monolitiniu_Ruozu_Kampu_Armavimas_Forma.cs`,
`StructusForma.cs` (bendra STRUCTUS dialogo bazė), `Schemes.cs` (dialogų schemos), `Info.cs` (pavadinimai, versijos, žymės),
`Diegti.cmd`, `README.md`, `Piktogramos\` (generatorius + .bmp/.png), `tools\DialogoNuotrauka\` (nuotraukos be Teklos),
`docs\nuotraukos\` (paskutinės dialogo nuotraukos).

### 3.1. Uzpildymo_Betono_Armavimas – sutarta

- Įvestis – užpildymo betono juosta (`Gm.Ub`, Concrete beam). Vietinė sistema pagal juostos ašį: X skersai, Y išilgai, Z aukštyn.
- **Sudėtis:** juostos armatūra + C lankstiniai į HC plokščių (`Gs.Pl.K`) siūles; kiekvieną galima išjungti.
  C strypų logika perkelta iš HC_Diafragma_C v2.0.
- **Būdo parinkimas (Automatinis):**
  plotis ≥ „O apkaba nuo juostos pločio“ (laukas, nustato vartotojas) ir apkaba telpa → **O apkaba + išilginiai**;
  kitaip **2 kopėtėlės** prie šonų; kitaip **1 kopėtėlė per vidurį**; kitaip – klaida.
  Plotis viršija ribą, bet O netelpa → kopėtėlės + pranešimas. Rankinis: „Tik O“ / „Tik kopėtėlės“.
- **Padėtis:** C strypai – per apsauginį sluoksnį; juostos armatūra – C viduje, išilginiai – **C kampuose**
  (atitraukta per sluoksnį + C Ø). Kiekvienos pusės C nugarėlė – **priešingame** juostos šone.
  Apačia: su C – nuo **plokštės** apačios (kaip C); be C – nuo juostos apačios.
- O apkaba: strypų kiekis viršuje / apačioje (≥ 2) / kiekviename šone – laukai; papildomų vidinių apkabų nėra; kablys 135°, 10·Ø.
- Kopėtėlės: išilginiai viršuje ir apačioje + vertikalūs strypeliai (iš vidinės pusės); tarpas tarp 2 kopėtėlių – laukas.
- Sandūros: didžiausias strypo ilgis ir užleidimas (×Ø) – laukai.
- Visi strypai – **atskiros strypų grupės**, priskirtos juostai; lenkimo spinduliai iš rebar katalogo.
- Visi skaičiai – dialogo laukai, išsaugomi per Tekla Save/Load.

### 3.2. Monolitiniu_Ruozu_Kampu_Armavimas – sutarta

- Įvestis – **dvi juostos**. Tipas pagal ašių susikirtimą: abiejų galai → **L**, galas + vidurys → **T**, abiejų vidurys → klaida.
- **L kampas:** variantas **A** – išorė–išorė + išorė(1)–vidus(2) + vidus(1)–išorė(2);
  variantas **B** – be išorė–išorė (tik 2 strypai).
- **T mazgas:** du L lankstiniai prie abiejų besibaigiančios juostos šonų; ištisinėje juostoje kojelės –
  prie **tolimesnio** šono, į priešingas puses.
- Kiekvienas lankstinys – **du strypai: viršuje ir apačioje** (viena grupė iš 2).
- Atitraukimas nuo paviršių = **apsauginis sluoksnis + atitraukimo Ø** (abu laukai); strypo ašis – dar + Ø/2.
- Juostos gali kirstis **ne 90°**; aukščiai gali skirtis (imama abiem bendra aukščio dalis).
- Kojelės – atskiri laukai kiekvienai juostai, matuojama nuo lenkimo išorės. „1-oji juosta“ – pirmoji parinkta.
- Numatyta: A, sluoksnis 25, atitraukimo Ø 12, kojelės 1000/1000, B500B Ø12, klasė 8, „Kampo lankstinys“, prefiksas KL.

## 4. Kur sustota (2026-12-01 vakaras)

**Įdiegta ir patikrinta Tekloje (Modelis_2026, per Open API – `tools\TeklaZvalgas`):** UA v1.8, KA v1.6.

- Dialogas: laukai susieti su Tekla (Modify / Get veikia), numatytosios užpildomos visuose skirtukuose, schemos, piktogramos.
- UA: O apkaba, 2 / 1 kopėtėlė, be C, plokštės vienoje pusėje, sandūros (užleidimas nuo vardinio Ø) ir „Nedaryti“,
  kablys – standartinis iš katalogo, abiejų pusių C nebesutampa (paslenkama per Ø).
- KA: L 90° / 60° (A, B), T (abi parinkimo tvarkos), skirtingi aukščiai, kojelių apkirpimas, strypai nebesutampa.
- Bandomieji elementai modelyje (žemiau viso modelio, Y < −45 m): `TEST_KA_*` (X ≈ 338–342 m) ir `TEST_UA_*` (X ≈ 346–394 m).
  Jonas paprašė kol kas palikti.
- GitHub: https://github.com/JonasVasiliauskas/Ziedo_Armavimas (privatus, kolegė ej912 pakviesta).

**Liko:**
1. C strypų palyginimas su HC_Diafragma_C – reikia kolegės `HcDiafragmaC.dll`.
2. Sandūros dedamos toje pačioje vietoje visiems strypams (8 skyrius – ar išskėsti).
3. Siaurose (≈20 mm) siūlėse paslinktas antros pusės C įlenda į plokštės kraštą (sutarta – priimtina).
4. Ištrinti `TEST_*` elementus, kai Jonas pasakys.

### Ankstesnė eiga (2026-12-01, diegimo žingsniai)

Diegiama **v1.3** (UA v1.3, KA v1.2 – nauja išvaizda):

1. ✅ Išarchyvuota (failai perkelti iš per klaidą sukurto dvigubo aplanko).
2. ✅ Projektas atidarytas VS – Solution Explorer šaknyje 5 `.cs` failai.
3. ✅ Sukompiliuota (`dotnet build`, tikras Tekla 2026.0.0 API, 2026-12-01): 0 klaidų, 1 įspėjimas CS0108 –
   `StructusForma.structuresExtender` slepia paveldėtą `FormBase.structuresExtender`
   → pataisyta (UA v1.2, KA v1.1): privatus laukas ištrintas, build – 0 klaidų, 0 įspėjimų.
   v1.3 (2026-12-01): išvaizda pagal STRUCTUS komponentų stilių (skirtukai su schemomis, izometrinės piktogramos);
   build 0/0; dialogo nuotraukos be Teklos – `docs\nuotraukos\` (`tools\DialogoNuotrauka`). Tekloje netikrinta.
4. ✅ Įdiegta 2026-12-01 (Diegti.cmd nesuveikė – buvo atidaryta Tekla; nukopijuota tais pačiais žingsniais, DLL sutampa su build).
5. ☐ Tekloje rasti abu komponentus (paieška `Uzpildymo` ir `Monolitiniu`), patikrinti versijas antraštėse.
6. ☐ Išbandyti modelyje (žr. 5 skyrių).
7. ☐ Piktogramos – sugeneruotos (`Piktogramos\*.bmp`), `Diegti.cmd` kopijuoja į `Bitmaps\et_element_*.bmp`; patikrinti Tekloje.

**Pirmas kompiliavimas su tikru Tekla API gali duoti klaidų** – kodas tikrintas tik su API pakaitalais (mono).
Klaidas taisyti pagal Error List.

## 5. Testavimo planas (Tekloje, bandomajame modelyje)

**Uzpildymo_Betono_Armavimas**
- Juosta su plokštėmis abiejose pusėse, plotis ≥ O ribos → O apkaba + 4 išilginiai C kampuose + C strypai.
- Siaura juosta → 2 kopėtėlės; labai siaura → 1 per vidurį.
- Plokštės tik vienoje pusėje → C tik toje pusėje, kitoje pusėje išilginiai po C kojelėmis.
- C išjungti → armatūra per sluoksnį nuo juostos paviršių.
- Ilga juosta (> did. strypo ilgio) → sandūros.
- Palyginti C strypus su HC_Diafragma_C rezultatu (turi sutapti).
- Patikrinti išskleidžiamus sąrašus (Dėti/Nedėti, būdas) – ar išsaugo reikšmes (Apply → Modify).

**Monolitiniu_Ruozu_Kampu_Armavimas**
- L kampas 90°, variantai A ir B; L ne 90° (pvz. 60°).
- T mazgas: parinkti pirmiau ištisinę, po to – atvirkščiai (tipas turi nusistatyti pats).
- Skirtingo aukščio juostos.
- Patikrinti, ar kojelės eina į teisingas puses ir ar strypai viršuje/apačioje.

## 6. Žinomos rizikos (netikrinta Tekloje)

- v1.3: mygtukai OK · Apply · Modify · Get · ☑ / ☐ · Cancel – savi (kaip etalone), ne Teklos `OkApplyModifyGetOnOffCancel`; patikrinti, ar veikia visi.
- v1.3: `AutoScaleMode.Dpi` + Dock/TableLayoutPanel – patikrinti esant 125 % (ar netrūksta vietos laukams ir schemai).
- Išskleidžiami sąrašai susieti per `SelectedIndex` (HC_Diafragma_C jų neturėjo).
- Uždara O apkaba – 5 taškų poligonas (pradžia = pabaiga) su `CUSTOM_HOOK`.
- Armavimo komponento sistema – pagal juostos ašį (HC_Diafragma_C – pagal plokščių kryptį); plokštės, pasuktos > ~18°, C strypams praleidžiamos.
- Sandūrose strypai persidengia toje pačioje vietoje.
- Įspėjimų langas rodomas kiekvieno persiskaičiavimo metu.
- Kampų komponentas: ašis/plotis iš sijos pradžios-galo ir kūno; jei juosta ne Concrete beam – gali nepavykti.

## 7. Techninės pamokos (kad nekartotume klaidų)

- Tekla 2026 **nebeskaito `bin\plugins`** – tik `environments\common\extensions\<Aplankas>\`.
- Tekla 2026 API: `IsDefaultValue()` – ne static; įvestis – `InputDefinition.GetInput()`.
- NuGet: `Tekla.Structures.Model`, `.Plugins`, `.Dialog` **2026.0.0**; `CopyLocalLockFileAssemblies=false`; x64.
- Dialogas: `PluginFormBase`, išdėstymas **tik Dock + TableLayoutPanel** (fiksuotos koordinatės griūna esant 125 %).
  GroupBox aukštis skaičiuojamas pačiam (`FitBoxes`), nes neaktyvių skirtukų AutoSize per mažas.
  „Select“ (ReinforcementCatalog) dedamas į lentelę po visų eilučių.
- `Operation.DisplayPrompt` iš komponento Tekla perrašo – nesėkmei `MessageBox` + `return false`.
- Komponentas persiskaičiuoja tik pasikeitus **įvesčiai** (pasislinkus tik plokštėms – Modify).
- Floor Layout: elementai jo viduje parenkami su „Select objects in components“; perkūrus FL komponentas gali netekti įvesties.
- Zip išarchyvuoti į `C:\TeklaKomponentai\` (ne į projekto aplanką) – kitaip atsiranda dvigubas aplankas ir VS kompiliuoja senus + naujus failus.
- Prieš Rebuild Visual Studio turi matyti naujus failus (File → Close Solution ir atidaryti iš naujo).
- Dialogo išvaizda tikrinama be Teklos: `dotnet build -c Release tools\DialogoNuotrauka`, tada `tools\DialogoNuotrauka\bin\Release\DialogoNuotrauka.exe docs\nuotraukos` – peržiūrėti PNG prieš kiekvieną diegimą.
- `Monolito_Armavimas.csproj` – SDK stiliaus, kompiliuoja visus `.cs` poaplankiuose; `tools\**` išskirta (`Compile Remove`).
- Versijos ir pavadinimai – `Info.cs` (be Tekla priklausomybių, kad naudotų ir nuotraukų įrankis).
- **Susieti valdikliai turi būti formos klasės LAUKAI** (Tekla `FormBase.ScanTaggedControls` – `GetType().GetFields(NonPublic | Instance)`); `StructusForma` – protected b00…b79 per `Keep()`. Kitaip Apply / Modify / Get reikšmių neperduoda.
- **Dialoge `structuresExtender` NEKURTI** (`= new StructuresExtender()`), naudoti FormBase sukurtą. Naujas objektas atjungia visus laukus: Apply / Modify / Get reikšmių neperduoda, komponentas dirba su numatytosiomis (rasta 2026-12-01, v1.5).
- Modelio būsena tikrinama per Open API: `tools\TeklaZvalgas` (pažymėtų komponentų atributai ir strypų grupės; `set Vardas=n` – testui). Tekla paketai – `ExcludeAssets="runtime"`, bibliotekos iš Teklos `bin`, `SESSIONNAME=Console`.

## 8. Atviri klausimai / vėlesni darbai

- HC_Diafragma_C pašalinimas: patikrinus naująjį – modeliuose pakeisti, parametrų variantus susikurti iš naujo, ištrinti `HcDiafragmaC.dll`.
- Ar sandūrų strypus reikia išskėsti (ne vienoje vietoje)?
- Ar kampų lankstinius reikia derinti su juostos išilginiais automatiškai (dabar – tik per „atitraukimo Ø“)?
- Vėliau: „pažymėk visas juostas – išdėliok komponentus automatiškai“.
- Piktogramų raidės UA ir KA patikrintos STRUCTUS lentelėje (MK užimta – todėl KA).

## 9. Komandų žurnalas (tęsti čia, jei lenta nepasiekiama)

| Data | Nr. | Komanda | Rezultatas |
|---|---|---|---|
| 2026-12-01 | 118 | Padaryk failą, kuriuo kolega galėtų tęsti darbą | Sukurtas šis failas |
| 2026-12-01 | 119 | Kolegės darbo tęsimas | Failai – `C:\Dev\Monolito_Armavimas`, šis failas – `CLAUDE.md`; build OK, 1 įspėjimas CS0108 |
| 2026-12-01 | 120 | Taisyk CS0108 | Ištrintas `StructusForma.structuresExtender`; UA v1.2, KA v1.1, csproj 1.2.0; build 0/0. Tekloje netikrinta |
| 2026-12-01 | 121 | Atnaujink išvaizdą pagal STRUCTUS_Komponentu_stilius_2026-12-01.zip | Paketas – `C:\Dev\_ui_pack\STRUCTUS_Komponentu_stilius`; eskizas patvirtintas |
| 2026-12-01 | 122 | Taip, tvirtinu (išvaizda) | `StructusForma` – naujas rėmas, `Schemes.cs`, skirtukai UA (7) ir KA (4), `Info.cs`, `tools\DialogoNuotrauka`, piktogramos; UA v1.3, KA v1.2; build 0/0. Tekloje netikrinta |
| 2026-12-01 | 123 | Įdiegiau, tikrinam | Extensions aplanke DLL nebuvo (Diegti.cmd sustojo – Tekla atidaryta); Teklai užsidarius nukopijuota DLL + 2 piktogramos |
| 2026-12-01 | 124 | Laukai tušti – užpildyk; kablys per ilgas – pagal rebar rules, B500B; piktograma ir schema pagal modelį | Dialoge numatytosios (Tag + FillDefaults, kaip etalone); O apkabos kablys – standartinis Teklos (katalogas), savas tik įrašius l_k; UA piktograma ir Bendra / C schemos – HC plokštės skersai juostos; UA v1.4. Neįdiegta – Tekla atidaryta |
| 2026-12-01 | 125 | Modelyje L kampo strypai lipa vienas ant kito | A variante 2 ir 3 strypų išorinės kojelės – per Ø nuo išorė–išorė (šalia, liečiasi); KA v1.3; build 0/0. Neįdiegta |
| 2026-12-01 | 126 | Piktogramą daryk pagal eskizą (viena HC plokštė + C) | UA piktograma: viena HC plokštė, tuštumos gale, C lankstinys siūlėje išilgai plokštės, nugarėlė už galo. Neįdiegta – Tekla atidaryta |
| 2026-12-01 | 127 | Uždariau, diek | Įdiegta UA v1.4 / KA v1.3 + abi piktogramos; DLL sutampa su build. Tekloje netikrinta |
| 2026-12-01 | 128 | Kodėl išilginių kiekis nesikeičia (n_v = 4) | Kode klaidos nerasta (EXACT_NUMBER = n_v). Parašytas `tools\TeklaZvalgas` (tik skaito atributus), bet prie Teklos API neprisijungia – kanalo „Console“ nėra. Laukiama Get testo |
| 2026-12-01 | 129 | Get rodo 2; „pats modelyje tikrinkis“ | Per API (tools\TeklaZvalgas): komponentas 7060489 neturėjo NĖ VIENO atributo – dialogas jų neperduodavo. Priežastis – `structuresExtender = new …` atjungdavo laukus. Pataisyta (StructusForma v1.5, UA v1.5, KA v1.4). Per API nustačius NTop=NBot=4 + Modify – modelyje 4 + 4 išilginiai (komponento kodas veikia). Neįdiegta – Tekla atidaryta |
| 2026-12-01 | 130 | Uždariau, diek | Įdiegta UA v1.5 / KA v1.4; DLL sutampa su build. Laukiama dialogo testo (pakeisti lauką + Modify), rezultatas – per API |
| 2026-12-01 | 131 | Padariau (n_š = 1 + Modify), tikrink | Per API: UA 6719977 – NSide nėra, t. y. Modify vis dar neperduoda. Dekompiliavus Tekla FormBase: ScanTaggedControls ieško susietų valdiklių TIK tarp formos klasės laukų – mūsų laukai buvo vietiniai kintamieji. Pataisyta: protected laukai b00…b79 (Keep); patikrinta – UA 45, KA 10 laukų matomi. Neįdiegta |
| 2026-12-01 | 132 | Uždariau, diek | Įdiegta pataisa (laukai b00…b79), DLL sutampa su build. Laukiama n_š = 1 + Modify, tikrinsiu per API |
| 2026-12-01 | 133 | Padariau, tikrink | Per API: UA 6719977 NTop = 5 (atėjo iš dialogo Modify) – dialogo ir Teklos jungtis VEIKIA; modelyje 5 + 4 išilginiai. NSide neįrašytas |
| 2026-12-01 | 134 | Keičiau n_v į 5 | Dialogo jungtis patvirtinta. KA 6720349 (A) per API: 2 ir 3 strypų išorinės kojelės 14 mm (katalogo Ø12 faktinis D) nuo išorė–išorė – liečiasi, nebesutampa. UA: kabliai standartiniai, n_v = 5 |
| 2026-12-01 | 135 | Taip, tęsiam (testai) | Per API ant UA 6719977 (juosta 220 aukščio × 500 pločio, 6000, plokštės vienoje pusėje): T1 b_O=600 → 2 kopėtėlės ✅; T2 „Tik kopėtėlės“ ✅; T3 L_max=2500 → 3 strypai sluoksnyje ✅, bet užleidimas 700 vietoj 600 (faktinis Ø14) – pataisyta UA v1.6 (vardinis Ø), neįdiegta; T4 be C ✅; plokštės vienoje pusėje ✅. Parametrai grąžinti. KA: T, ne 90°, skirtingi aukščiai – modelyje nėra tokių atvejų |
| 2026-12-01 | 136 | Taip, kurk (KA bandomieji) | Sukurta Modelis_2026, 30 m į +X nuo esamų: juostos TEST_KA_T1/T2/L60/LH + 4 KA (6722441, 6722586, 6722732, 6722914). T1/T2 ✅ (tolimesnis šonas, priešingos pusės, tipas nepriklauso nuo tvarkos); LH ✅ (bendra aukščio dalis 0…−220). L60 (pirmoji juosta pratęsta 450 mm per kampą) ❌: 1) atpažįstama kaip T – galo tolerancija halfW + 50 tinka tik 90°; 2) kojelė išlenda ~900 mm už juostos galo – kojelės neapkerpamos. Laukia sprendimo |
| 2026-12-01 | 137 | Sumodeliavai ant plokščių – lipa | TEST_KA_* juostos buvo padėtos ant esamų HC plokščių (30 m į +X nebuvo tuščia). Perkeltos žemiau viso modelio: Y −68690…−47440 (modelio Y min −37440), X ta pati; KA persiskaičiavo, rezultatai tie patys. Pamoka: tuščią vietą rinktis pagal viso modelio ribas |
| 2026-12-01 | 138 | Taip, taisyk abi (KA) | KA v1.5: EndAt tolerancija pagal kampą (halfW_kitos / sin θ + halfW_savo · cos θ / sin θ + 50); kojelės apkerpamos iki juostos galo − c − Ø/2, pranešime – kiek. Įdiegta kartu su UA v1.6 (Tekla buvo uždaryta). Laukiama Teklos – patikra per API |
| 2026-12-01 | 139 | Sukurk GitHub projektą, dalintis su kolege (GitHub ej912) | `git init` + `.gitignore` (bin/obj). gh CLI neįdiegtas, git autorius nenustatytas – laukiama sprendimo; kolegė bus pakviesta kaip ej912 |
| 2026-12-01 | 140 | Push į https://github.com/JonasVasiliauskas/Ziedo_Armavimas | Pirmas commit (33 failai) įkeltas, main seka origin/main. Kolegė ej912 – pakviečia Jonas: Settings → Collaborators |
| 2026-12-01 | 141 | Pakviečiau | Kolegė ej912 pakviesta į Ziedo_Armavimas (Write) |
| 2026-12-01 | 142 | Paleidau Teklą, tikrink | Per API (ID po perkrovimo nauji): KA v1.5 – L60 atpažįstamas kaip L, 3 strypai, lenkimai betone ✅; T1/T2/LH nepakito ✅; T1 su a₁ = 3000 – kojelės apkirptos 32 mm (c + Ø/2) nuo juostos galų ✅, grąžinta 1000. UA v1.6 – L_max = 2500: užleidimas 600 (= 50·Ø12) ✅, grąžinta 12000 |
| 2026-12-01 | 143 | Pratestuok UA su modeliuotais atvejais | Sukurta X 346,5–393,5 m, Y −60…−45 m (žemiau modelio): TEST_UA_O2 / K2 / K1 / SAND / BE (juostos + HCS200 plokščių kopijos, siūlės 20 mm). O2 ✅ (O C viduje, C abiejose pusėse); K2 (140) ✅ 1 kopėtėlė per vidurį; SAND (15000) ✅ 2 strypai, užleidimas 600; BE ✅ be C. K1 (80) – tik C + langas „netelpa nė viena kopėtėlė“ (kaip suplanuota). ❌ Kai siūlės abiejose pusėse sutampa – abiejų pusių C kojelės juostoje sutampa (ta pati y, z). Laukia sprendimo |
| 2026-12-01 | 144 | C sutapimas – šalia per Ø | UA v1.7: ShiftOpposingC – − pusės C, kurio siūlė sutampa su + pusės (|Δy| < Ø), paslenkamas per faktinį Ø išilgai juostos (prie galo – į kitą pusę); pranešime – kiek. Build 0/0. Neįdiegta – Tekla atidaryta |
| 2026-12-01 | 145 | Uždariau, diek | Įdiegta UA v1.7, DLL sutampa su build. Laukiama Teklos – patikra per API (O2, K2, K1) |
| 2026-12-01 | 146 | Atidarytas, tikrink (UA v1.7) | Per API: O2, K2, K1 – − pusės C paslinkti per 14 mm (−58776 vs −58790), nebesutampa ✅. Pastaba: 20 mm bandomojoje siūlėje paslinktas strypas ~11 mm įlenda į plokštės kraštą (sutarta – ne per vidurį) |
| 2026-12-01 | 147 | Palik galimybę nedaryti sandūrų | UA v1.8: „Sandūros: Daryti / Nedaryti“ (NoLap, numatyta Daryti) – nedarant išilginiai vientisi; schema rodo vientisą strypą. Tušti laukai dialoge: neaktyvaus skirtuko laukus Tekla užpildo (tuščiais) tik jį atidarius – numatytosios dabar įrašomos ir perjungus skirtuką (KA v1.6). Build 0/0, neįdiegta |
| 2026-12-01 | 148 | Uždariau, diek | Įdiegta UA v1.8 / KA v1.6, DLL sutampa su build. Laukiama Teklos – NoLap patikra per API |
| 2026-12-01 | 149 | Atidarytas, tikrink (NoLap) | Per API TEST_UA_SAND: NoLap=1 – išilginiai vientisi 14950 mm (−59975…−45025) ✅; NoLap=0 – vėl 2 strypai su 600 užleidimu ✅ (grąžinta) |
| 2026-12-01 | 150 | Taip, užpildyti | Dialogo laukai užpildyti visuose skirtukuose (patvirtino Jonas Tekloje) – UA v1.8 / KA v1.6 patikrinta |
| 2026-12-01 | 151 | Pushink į GitHub, šiandien baigiam | 4 skyrius – dienos santrauka ir likę darbai; viskas įkelta |
| 2026-12-01 | 152 | (Emilija) Tęsiu, failai iš GitHub; viską daryk tik bandomajame modelyje | Emilijos kompiuteryje projektas – `C:\TeklaKomponentai\Ziedo_Armavimas_git` (git klonas; git 2.56 įdiegtas). Bandomasis modelis – `C:\TEST_TEKLA_MODEL\TEST_EJ`. `TeklaZvalgas`: rašoma tik į TEST_EJ arba Modelis_2026 (`Bandomasis()`); nauji režimai `kurtika 0` (juostos iš naujo, 10 m už modelio), `deiua <juostos id>`, `detales`, `setid … s:Vardas=tekstas` |
| 2026-12-01 | 153 | (Emilija) KA / UA testai TEST_EJ (UA v1.6 / KA v1.5) | KA: T1/T2, L60 (L, A), kojelių apkirpimas, LH, B variantas ✅; UA ant tikrų juostų (HC prefiksas modelyje – `HC`, SlabPrefix=HC): O, 2 kopėtėlės, sandūra 600 ✅ |
| 2026-12-01 | 154 | (Emilija) Pastabos: laukai užpildyti, nenaudojamų – pilki; „Armatūros klasė“ / „Teklos klasė“; numatytosios pagal mano rankinius karkasus TEST_EJ; prefiksai tušti; kablys – katalogas; C kl. 336, kojelės 1700, vienas sluoksnis; numeracija nuo 1; galų lankstinių nereikia | UA v1.9 / KA v1.7, StructusForma v1.9 (`ActiveWhen` – ReadOnly, ne Enabled, kad Tekla susiejimas liktų), csproj 1.9.0; numatytosios: OL/KL Ø12 kl. 193 „Armatūra“, OS Ø6 kl. 350 „Lankstinys“ @250, KR Ø6 kl. 194 „Armatūra“ @150, C Ø12 kl. 336, L_v = L_a = 1700, prefiksai tušti. Build 0/0; nuotraukos (`tools\DialogoNuotrauka` – „Tik O“ + C „Nedėti“) – pilki laukai ✅ |
| 2026-12-01 | 155 | (Emilija) Uždariau, diek → atsidariau test modelį | Įdiegta (DLL 1.9.0 sutampa). Per API TEST_EJ: naujas UA 1757987 (170 juosta, tušti laukai) – C kl. 336, kojelė ~1700, apkaba Ø6 kl. 350 @250 kablys 135° iš katalogo, išilginiai Ø12 kl. 193 „Armatūra“, prefiksai tušti ✅; Emilijos UA 1722350 po Modify – strypeliai Ø6 kl. 194 @150, įrašyti Ø10 / kl. 1000 išliko ✅. **Pastaba:** seni komponentai su tuščiais laukais persiskaičiavę gauna naujas numatytąsias. Dialogo pilki laukai Tekloje – dar neperžiūrėti |
| 2026-12-02 | 156 | (Emilija) KA numatytosios kaip nuotraukoje (kojelės 480, kl. 352, prefiksas tuščias, nr. nuo 1); strypai nesikerta – skirtingi lygiai: 1-asis c + 2·Ø, kiti kas Ø. Atsakymai: Ø faktinis, matuojama iki strypo paviršiaus, A šoninį poslinkį palikti | KA v1.8: `LevelZ` – ašis per c + 2·D + k·D + D/2 nuo viršaus / apačios (D – katalogo faktinis); L A – lygiai 0/1/2, L B – 0/1, T – 0; netelpa – klaida. Numatytosios 480 / 480, kl. 352, prefiksas "". Schema – 3 lygiai. csproj 1.9.1, build 0/0 |
| 2026-12-02 | 157 | (Emilija) Uždariau, diek → atidariau TEST_EJ | Įdiegta (DLL 1.9.1 sutampa). Per API visi 5 KA (Modify): 220 juostose ašys 60 / 74 / 88 nuo viršaus ir apačios (A), 60 / 74 (B), T – 60 ✅; kojelės 480 nuo lenkimo išorės, kl. 352, prefiksas tuščias ✅; Emilijos KA 1748981 ant tikrų juostų – 3 lygiai ✅ |
| 2026-12-03 | 158 | (Emilija) O apkaba – tas pats apsauginis kaip C; išilginiai nesikerta su C; su C sutampanti apkaba – šalia C (sutinku); kopėtėlių strypeliai – išorėje, išilginiai – viduje | UA v1.10: išorinis rėmas `fo` (tik c) apkabai, vidinis `fr` (be C) – išilginiams (`LongBounds`: max(fo + Ø_A, fr) + Ø/2); `StirrupYs` – tolygiai ≤ s_A, zonose aplink C (±(Ø_C + Ø_A)/2) paslenkama; 2 kopėtėlės – strypeliai prie fr šonų, išilginiai už jų. csproj 1.10.0, build 0/0 |
| 2026-12-03 | 159 | (Emilija) L jungtyse – nuo kokio atstumo pradėti dėlioti L strypus (kertasi su kito ruožo išilginiais) → „užtektų tik a“ | KA v1.9: laukas a₀ (`FirstDist`, Atitraukimai) – nuo paviršiaus iki 1-ojo lygio strypo paviršiaus viršuje ir apačioje, kiti kas Ø; tuščia – c + 2·Ø. Įdiegta; per API TEST_EJ (L mazgas 220): tuščia – 60 iki ašies ✅, a₀ = 80 – 87 / 101 ✅, a₀ = 300 – klaida ✅, atstatyta tuščia. UA v1.10 per API: naujos bandomosios juostos (`kurtiua 1677839 1601785`, x ≈ 350–390 m; `kurtiua` dabar atpažįsta „plotis*aukštis“ profilius), SlabPrefix=HC: apkaba 29 mm nuo paviršių / plokštės apačios iki ašies (kaip C) ✅, išilginiai liečia C iš vidaus ✅, Mode=2 – strypeliai prie C, išilginiai viduje ✅. **Rasta:** abiejų pusių C tik 14 mm vienas nuo kito – apkaba nustumta nuo vieno atsidurdavo ant kito |
| 2026-12-03 | 160 | (Emilija) Uždariau, diek → atidariau TEST_EJ | `StirrupYs`: zonos aplink C sujungiamos, apkaba stumiama už visos zonos. Įdiegta (hash sutampa). Per API (UA 1735532, s_A = 1200 – apkaba pataiko į C): apkaba −58764,5, C −58776 / −58790 – 11,5 mm (liečiasi) ✅; grąžinta s_A = 250 |
| 2026-12-03 | 161 | (Emilija) Kopėtėlių išilginius įleisti į vidų, strypeliai išlindę iki apsauginio (nesikirs su C ir L) → a_K tuščia = c + Ø_C + Ø_S; O + C – išilginius atitraukti, kad nesikirstų su C lenkimu; pirmąsias O apkabas – toliau nuo galo → 2·c | UA v1.11: laukas a_K (`KDist`, Kopėtėlės) – išilginiai nuo paviršiaus / plokštės apačios iki strypo paviršiaus; strypeliai fo.ZB..fo.ZT (iki c), y – `StirrupYs(…, s_S)` (paslenkami prie C, EXACT_SPACINGS); `LongBounds` su C – kampinis centras t = R_C − (R_C − Ø/2)/√2 nuo C vidinių paviršių; laukas e_A (`EDist`, Bendra) – 1-oji / paskutinė apkaba ir strypelis nuo galo iki paviršiaus, tuščia – 2·c. Schema – strypeliai išorėje, a_K. csproj 1.11.0, build 0/0 |
| 2026-12-03 | 162 | (Emilija) Uždariau, diek → atidariau TEST_EJ | Įdiegta (DLL 1.11.0 sutampa). Per API (SlabPrefix=HC): O2 1681484 – 1-oji apkaba ašis −59946 (paviršius 50 nuo galo) ✅, kampiniai išilginiai 5 mm toliau nuo C (x 349551, z 5979 / 5881) ✅; K2 1681902 (1 kopėtėlė) – išilginiai 54 iki ašies nuo viršaus / plokštės apačios (a_K = 47) ✅, strypeliai 29 iki ašies (iki c) ✅, prie C paslinkti (150,4 / 144,2) ✅, 1-asis 50 nuo galo ✅ |
| 2026-12-03 | 163 | (Emilija) Kopėtėlės turi išlaikyti apsauginį sluoksnį (nuotrauka – kopėtėlė toli nuo šono) → variantas A: strypelis liečia išilginį | UA v1.12: 2 kopėtėlės su C – išilginis x = max(fo + Ø_S, fr + t_K) + …, t_K – `BendClear` (išilginis ne į C lenkimo lanką prie a_K aukščio), strypelis jį liečia iš išorės (C nugarėlės plokštumoje, prie C paslenkamas). Be C – kaip anksčiau. csproj 1.12.0, build 0/0 |
| 2026-12-03 | 164 | (Emilija) Uždariau, diek → atidariau TEST_EJ | Įdiegta (DLL 1.12.0 sutampa). Per API (SlabPrefix=HC): K2 140 – dabar 2 kopėtėlės (anksčiau 1): išilginiai 10 mm nuo C nugarėlės vidaus (lenkimas), strypelių išorė 34 mm nuo šono (buvo 39) ✅, strypeliai prie C paslinkti ✅; O2 500 Mode=2 – tas pats 34 mm ✅, grąžinta Mode=0 |
| 2026-12-03 | 165 | (Emilija) L lankstiniai kertasi su kopėtėlių išilginiais (nuotrauka) – reikia vertikaliai reguliuoti kiekvieno L lankstinio padėtį; b₀ (šonu) netinka → 3 laukai, kiekviename „viršus apačia“ | KA v1.10: laukai H1–H3 (String, Atitraukimai) – lankstinio k atstumai nuo paviršiaus iki strypo paviršiaus „viršus apačia“ (vienas skaičius – abu; tuščia / ne skaičius – a₀ + k·Ø); `LevelDist`, `ParseH`; tikrinama tik ≥ c ir kad viršus / apačia telpa. A: h₁ OO, h₂ OI, h₃ IO; B: h₁ OI, h₂ IO; T: h₁. Schema – h žymės. csproj 1.13.0, build 0/0 |
| 2026-12-03 | 166 | (Emilija) Uždariau, diek → atidariau TEST_EJ | Įdiegta (DLL 1.13.0 sutampa). Per API L mazgas 1626441 (B, bendras aukštis ±110): tuščia – ±50 / ±36 ✅; h₁ = „40 50“ – 63 / −53 ✅; h₂ = „60“ – ±43 ✅; h₂ = „20“ – klaida (< c), strypai nepakito ✅; atstatyta tuščia ✅ |
| 2026-12-03 | 167 | (Emilija) T jungtyje L lankstiniai tame pačiame lygyje ir kertasi (nuotraukos); KA pavadinimo negalima palikti tuščio | Priežastis (per API, T 1739006): besibaigianti juosta – kontūrinė plokštė 1601865, 88 mm pločio → abu lankstiniai per c + Ø_a + Ø/2 = 44 nuo šonų = ašyje, sutapo. KA v1.11: T mazge antrasis lankstinys – 2-asis lygis (h₂, tuščia – a₀ + Ø), visada; maxLevel T = 1. Pavadinimas: numatytasis tuščias (komponente ir dialoge – nebeužpildomas). csproj 1.14.0, build 0/0 |
| 2026-12-03 | 168 | (Emilija) Uždariau, diek → atidariau TEST_EJ | Įdiegta (DLL 1.14.0 sutampa). Per API: Emilijos T 1691326 – lankstiniai ašimis 57 ir 72 nuo paviršių (skirtingi lygiai, nebesikerta) ✅, pavadinimas „Kampo“ (įrašytas) ✅; TEST_KA_T1 – ±50 / ±36 ✅, pavadinimas tuščias ✅ |
| 2026-12-03 | 169 | (Emilija) Taip, ir UA (pavadinimas gali būti tuščias); patikrinti ar veikia kiekvienas laukas po Modify, ar nedingsta info, ar leidžia tuščius – abiejų komponentų | UA v1.13: pavadinimų numatytosios tuščios (komponente ir dialoge – nebeužpildomi). csproj 1.15.0. Statinis palyginimas: dialogo laukų vardai ir tipai = komponento StructuresField – UA 48/48, KA 14/14 ✅. `TeklaZvalgas laukai <id> <failas>` – įrašo visus laukus, Modify, perskaito iš naujo ir lygina, išveda grupių savybes; rinkiniai – `tools\TeklaZvalgas\laukai\*.txt` |
| 2026-12-03 | 170 | (Emilija) Uždariau → atidariau TEST_EJ | Įdiegta (DLL 1.15.0 sutampa). Per API: UA 1686796 (TEST_UA_O2) – 48 laukai ne numatytosios, O režimas ir kopėtėlės: išliko 48/48 ✅, grupės – įrašyti pavadinimai / Ø / klasės / prefiksai ✅; pavadinimai ir prefiksai ištrinti – strypai be jų ✅ (Tekla tuščią tekstą saugo kaip „nenurodyta“ – normalu). KA 1626441 – 14 laukų, A: išliko ✅, h₁ „40 50“ → 64 / −54, h₂ tuščias → a₀ + Ø, h₃ „70“ → ±34 ✅; tušti pavadinimas / prefiksas ✅. **Neištestuota:** pats Teklos dialogas (Modify / Get iš dialogo) – tik ranka. Bandomieji komponentai palikti su testo reikšmėmis |
| 2026-12-03 | 171 | (Emilija) Pradinis numeris – visiems strypams; C – laukas atstumui nuo viršaus (tuščia – c); kodėl strypeliai apačioje ne per apsauginį → iki juostos apačios | Per API: UA ant 1623108 – dar v1.10 (nebuvo Modify), strypeliai iki išilginių (~51 mm); be to su C apačia buvo nuo HC plokštės apačios (+10). StructusForma v1.10: „Pradinis numeris“ (<p>Start, numatytoji 1). UA v1.14 – OL/OS/KL/KR/CStart → NumberingSeries; v1.15 – CTop (c_v, tuščia – c): C viršus, fr.ZT, a_K numatytoji nuo c_v; v1.16 – su C fo.ZB = juostos apačia + c (apkaba, strypeliai), išilginiai / a_K apačioje – kaip anksčiau. KA v1.12 – KStart. csproj 1.18.0, build 0/0; laukai UA 54, KA 15 |
| 2026-12-03 | 172 | (Emilija) Uždariau, diek → atidariau TEST_EJ | Įdiegta (DLL 1.18.0 sutampa). Per API `laukai`: UA 1762668 – 54/54 išliko (O ir kopėtėlės), pradiniai nr. 22 / 33 / 40 / 51 / 26 strypuose ✅, C viršus 40 nuo paviršiaus (c_v = 40) ✅, strypeliai / apkaba apačioje c = 30 nuo juostos apačios (ne plokštės) ✅, 1-oji apkaba 60 nuo galo ✅. Bandomųjų KA juostų nebebuvo – sukurtos iš naujo (`kurtika 0`); KA 1783363 – 15 laukų išliko, nr. nuo 17 ✅, tušti pavadinimas / prefiksas ✅; T1 – 2 lygiai ±50 / ±36 ✅ |
| 2026-12-03 | 173 | (Emilija) C atstumą – vienoje eilutėje viršus ir apačia (kaip KA h), tuščia – c | UA v1.17: CTop (double) → CDist (String) „viršus apačia“ – viršutinė kojelė nuo juostos viršaus, apatinė nuo plokštės apačios iki strypo paviršiaus (`ParseTB`; vienas skaičius – abu; tuščia – c); fr.ZB, C zb ir kopėtėlių botRef – nuo CBot(). Seni c_v (CTop) nebegalioja. csproj 1.19.0, build 0/0; laukai UA 54 |
| 2026-12-03 | 174 | (Emilija) Uždariau, diek → atidariau TEST_EJ | Įdiegta (DLL 1.19.0 sutampa). Per API `laukai` UA 1749260 (CDist = „40 35“): 54/54 išliko ✅; C viršus 40 nuo juostos viršaus, apačia 35 nuo plokštės apačios (Ø10 faktinis 12) ✅ |
| 2026-12-03 | 175 | (Emilija) a_K 60 → 50 – iš 2 kopėtėlių lieka 1; strypelis apačioje vis tiek ne per apsauginį | Per API: UA 1766866 (c_C „42 41“) – a_K 50 < c_C viršus + Ø_C = 56 → išilginis C kojelėje, BendClear stumia į vidų → 2 netelpa → 1 (60 / 70 – 2); grąžinta a_K = 70. Perspėjimo nereikia (Emilija). Strypeliai: UA 1751789 ir 1746781 – neperskaičiuoti po v1.16 / v1.10 (35 / ~51 mm) → reikia Modify; 1766866 – 25 ✅. `TeklaZvalgas id` – išveda ir KGap, KDist, EDist, CDist, H1–H3 ir kt. |
| 2026-12-03 | 176 | (Emilija) Kada susitvarkys apsauginis nuo kopėtėlių strypelių? | Per API `mod` (Modify be reikšmių keitimo): UA 1751789 ir 1746781 – strypelių apačia ašis 5849 = juostos apačia 5820 + 25 + Ø/2 ✅ (anksčiau 35 / ~51 mm) |
| 2026-12-03 | 177 | (Emilija) Strypelio galas iki juostos apačios turi būti lygiai apsauginis (nuotrauka) | UA v1.18 (DLL 1.20.0): strypelio galas buvo c + Ø/2 (5849, t. y. 29 mm) → dabar `ra = fo.ZB`, `rb = fo.ZT`. Įdiegta (maiša sutampa), visi 10 UA TEST_EJ perskaičiuoti per `mod`: 1713586, 1679309, 1674301 – strypeliai 5845..6005 (juosta 5820..6030) = 25 / 25 ✅; 1675565 (88 mm juosta 1601865, apačia 5830) – 5855 = 25 ✅ |
| 2026-12-03 | 178 | (Emilija) L lankstinio atstumus nuo juostos šono norėčiau pasirinkti (nuotrauka) → eskizas → „taip, jeigu neužpildyti – kaip dabar“ | KA v1.13 (DLL 1.21.0): laukai B1–B3 „1-oje 2-oje juostoje“ (T – ištisinėje, besibaigiančioje), iki strypo paviršiaus; tuščia – c + Ø_a (A 2-ojo / 3-iojo išorė + Ø). Tikrinama ≥ c ir telpa. Per API TEST_EJ: L 1704003 b₁ „60 45“, b₂ 70, b₃ „40 80“ – visi 6 atstumai ✅; T 1703540 b₁ „50 70“, b₂ 60 ✅; b₁ 20 ir „50 450“ – klaidos langas (Emilija paspaudė OK); išvalius – taškai kaip prieš (✅). DialogoNuotrauka reikia perkompiliuoti (įtraukia šaltinius); TeklaZvalgas `id` išveda B1–B3 |
| 2026-12-03 | 179 | (Emilija) Tikrajame modelyje: ar galima C dėti ir prie kraštinių plokščių, kai už jų kitos nebėra (nuotrauka) → eskizas → „taip“ | UA v1.19 (DLL 1.22.0): laukas EdgeDist (e_kr; „e_K“ pakeista, kad nesipainiotų su kopėtėlių a_K) – prie plokštės šono be kaimynės per t_max C už krašto, e_kr iki strypo paviršiaus; tuščia – nededa; netilpę juostoje – praleidžiami (pranešime). Per API TEST_EJ UA 1679309: tuščia – 4 C (1757…5357); e_kr 25 – 5 C, kraštinis y 658 = plokštės kraštas 690 − 25 − Ø/2 ✅ (viršutinės plokštės kraštas 6557 už juostos – nededa ✅); 120 – netelpa, 4 C ✅; išvalyta (d:-2147483648 – per API tuščia eilutė dvigubo lauko neišvalo) – 4 C ✅. TeklaZvalgas id – išveda EdgeDist |
| 2026-12-03 | 180 | (Emilija) Tikrajame modelyje kraštuose nededa; „net jei yra mon. ruožas, užpildymo betonas – vis tiek įdėk“ (nuotrauka – C išilgai kraštinės plokštės krašto, šoniniame ruože) | Priežastis: kraštinis C – už UA juostos ribų → v1.19 praleisdavo („netilpo“). UA v1.20 (DLL 1.23.0): tikrinimas pašalintas – dedama visada. Per API TEST_EJ UA 1679309: e_kr 200 – C y 483 (juosta nuo 550) – sudėta ✅, 5 C; išvalyta – 4 C ✅ |
| 2026-12-03 | 181 | (Emilija) Kai turim angą – kad C nedėtų (Concrete slab cut „Opening“; gali būti ir paprasti cut'ai) → siūliau automatinį → eskizas → „taip“ | UA v1.21 (DLL 1.24.0): CutAcross – plokštės GetBooleans() BooleanPart operatyvinės detalės ribos kerta siūlę ± Ø/2 ruože nuo plokštės galo per max(L_v, L_a) → C nededamas (ir kraštinis); laukas CutC Nedėti (numatytasis) / Dėti; pranešime – „praleista dėl angų“. Per API TEST_EJ UA 1679309 (TeklaZvalgas `kirpti` / `nekirpti` – tik bandomajame): iškirpimas per siūlę 2957 – C 4 → 3 ✅; iškirpimas plokštės viduryje (3300…3700) – C lieka ✅; CutC = 1 – 4 ✅, 0 – 3 ✅; iškirpimai pašalinti – 4 C ✅. Tikrajame modelyje „Concrete slab cut“ nepatikrinta (tikėtina – tas pats BooleanPart) |
| 2026-12-03 | 182 | (Emilija) Tikrajame modelyje po v1.21 C siūlėse nebededa, tik kraštuose | Tikėtina: plokščių galų iškirpimai iki krašto – v1.21 laikė anga (± Ø/2). Laikinai – „Dėti“. UA v1.22 (DLL 1.25.0): siūlėje C praleidžiamas tik jei iškirpimas uždengia nuo A.Y1 − 50 iki B.Y0 + 50 (CUT_IN); kraštinis – y ± Ø/2. Per API TEST_EJ UA 1679309: iškirpimas per visą plokštės plotį +20 mm C kelyje – 4 C lieka ✅; anga per siūlę 4157 – 3 C ✅; iškirpimai pašalinti – 4 C ✅. Pastaba: iškirpus visą plokštės galą (> r nuo juostos) plokštė neberandama – didinti r. Tikrajame – nepatikrinta |
| 2026-12-03 | 183 | (Emilija) Dialoge nėra varnelių prie laukų – kaip pakeisti tik kai kuriuos nustatymus? → „Taip, pridėk“ | StructusForma v1.11: prie kiekvieno lauko Teklos filtro CheckBox (SetAttributeName + SetIsFilter(true), protected laukai f00…f79 – ScanTaggedControls), lentelė 4 stulpeliai. UA v1.23, KA v1.14 (DLL 1.26.0). Anksčiau ☑ / ☐ nieko nedarė, Modify perduodavo visus laukus. Tekloje TEST_EJ UA 1698202 (Emilija): ☑ / ☐, tik s_A = 200 su varnele, c = 99 be – Modify → OSpacing 200 ✅, Cover neįrašytas ✅, OStep išliko ✅. TeklaZvalgas `zymeti <id>` – pažymi objektą Teklos lange |
| 2026-12-03 | 184 | (Emilija) Žingsnis – ne 249 249 249, o tikslus (Teklos „exact spacing value with flexible first and last space“), ir O, ir kopėtėlių strypeliams | UA v1.24 (DLL 1.27.0): OStep, KRStep (0 – tolygiai ≤ s, numatytasis; 1 – tiksliai s, likutis per pusę pirmame ir paskutiniame tarpe; tarpas < Ø – šalinamas); StirrupYs(exact). Per API TEST_EJ: UA 1698202 O 6750 – 71 · 250×27 · 71 ✅; UA 1679309 kopėtėlės – 36 · 150×34 · 36 ✅ (abiem palikta „Tiksliai“) |
| | | | |
