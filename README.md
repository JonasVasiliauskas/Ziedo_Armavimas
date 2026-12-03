# Monolito_Armavimas – du Tekla Structures 2026 komponentai

Viename `Monolito_Armavimas.dll`:

| Komponentas | Versija | Įvestis | Žymė | Raidės |
|---|---|---|---|---|
| `Uzpildymo_Betono_Armavimas` | v1.24 | 1 juosta | `STRUCTUS_UB_ARMAV` | UA |
| `Monolitiniu_Ruozu_Kampu_Armavimas` | v1.14 | 2 juostos | `STRUCTUS_MR_KAMPAI` | KA |

**Abu patikrinti Tekloje per Open API** (žr. `CLAUDE.md`, 3 ir 9 skyriai).

## Pakeitimai

UA v1.24 (2026-12-03): apkabų ir kopėtėlių strypelių žingsnis – „Tiksliai s, likutis galuose“ (vidiniai tarpai lygiai s, likutis per pusę pirmame ir paskutiniame); numatytasis – tolygiai ≤ s.

UA v1.23, KA v1.14 (2026-12-03): prie kiekvieno dialogo lauko varnelė – Modify keičia tik pažymėtus laukus, ☑ / ☐ – visas.

UA v1.22 (2026-12-03): anga praleidžia C tik kai kerta siūlę ir įlenda ≥ 50 mm į abi plokštes (plokštės galo iškirpimai C nebetrukdo).

UA v1.21 (2026-12-03): C nededami siūlėse, kurias kerta plokštės anga (slab cut, part / polygon cut); laukas „C siūlėse su anga“ – Nedėti / Dėti.

UA v1.20 (2026-12-03): kraštinis C dedamas visada – ir už juostos ribų (gretimame ruože / užpildymo betone).

UA v1.19 (2026-12-03): laukas e_kr – C lankstiniai ir prie kraštinių plokščių (kai šalia nėra kitos plokštės), už plokštės krašto; tuščia – nededa.

KA v1.13 (2026-12-03): laukai b₁, b₂, b₃ – kiekvieno lankstinio atstumai nuo juostos šono iki strypo paviršiaus „1-oje 2-oje juostoje“ (tuščia – c + Ø_a, kaip anksčiau).

UA v1.18 (2026-12-03): kopėtėlių strypelių galai – lygiai c nuo juostos apačios ir viršaus (anksčiau c + Ø/2).

UA v1.17 (2026-12-03): C kojelių atstumai – viename lauke c_C „viršus apačia“ (viršus nuo juostos viršaus, apačia nuo
plokštės apačios iki strypo paviršiaus; vienas skaičius – abu; tuščia – c). Pakeičia v1.15 lauką c_v.

UA v1.14–v1.16, KA v1.12 (2026-12-03): kiekvienam strypų tipui – „Pradinis numeris“ (tuščia – 1); C strypams – c_v,
viršutinės kojelės atstumas nuo juostos viršaus (tuščia – c); su C O apkaba ir kopėtėlių strypeliai apačioje – iki c nuo
juostos apačios (anksčiau nuo HC plokštės apačios).

UA v1.13 (2026-12-03): strypų pavadinimus galima palikti tuščius (numatytasis tuščias). Abiejų komponentų visi laukai
patikrinti per API (`TeklaZvalgas laukai`): po Modify reikšmės išlieka ir patenka į strypus.

KA v1.11 (2026-12-03): T mazge antrasis lankstinys – kitame lygyje (h₂), kad nesikirstų su pirmuoju; lankstinių
pavadinimą galima palikti tuščią (numatytasis tuščias).

KA v1.10 (2026-12-03): laukai h₁, h₂, h₃ – kiekvieno L lankstinio aukštis „viršus apačia“ (mm iki strypo paviršiaus,
vienas skaičius – abu; tuščia – a₀ + (n−1)·Ø). Tikrinama tik, ar telpa juostoje.

UA v1.12 (2026-12-03): 2 kopėtėlės su C – patrauktos prie šono: išilginis iškart už C nugarėlės (ne į C lenkimą),
strypelis jį liečia iš išorės (≈ 34 mm nuo šono vietoj 39); 140 mm juostoje su C dabar telpa 2 kopėtėlės.

UA v1.11 (2026-12-03): kopėtėlių strypeliai – per visą aukštį iki apsauginio c (prie C – paslenkami), išilginiai įleisti
per a_K (tuščia – c + Ø_C + Ø_S); O apkaba su C – kampiniai išilginiai atitraukti nuo C lenkimo; naujas laukas e_A –
pirmoji / paskutinė apkaba ir strypelis nuo juostos galo (tuščia – 2·c).

KA v1.9 (2026-12-03): naujas laukas a₀ – atstumas nuo paviršiaus iki 1-ojo L strypų lygio (viršuje ir apačioje), kad
nesikirstų su kito ruožo išilginiais; kiti lygiai – kas Ø; tuščia – c + 2·Ø.

UA v1.10 (2026-12-03): O apkaba – tame pačiame apsauginiame sluoksnyje kaip C; su C sutampanti apkaba paslenkama šalia C;
O išilginiai – po C kojelėmis / šalia C nugarėlės (nesikerta); 2 kopėtėlės – strypeliai išorėje, išilginiai viduje.

KA v1.8 (2026-12-02): lankstiniai viršuje ir apačioje skirtinguose lygiuose (nesikerta) – 1-asis per c + 2·Ø iki strypo
paviršiaus, kiekvienas kitas dar Ø (Ø – faktinis iš katalogo); numatytosios: kojelės 480 / 480, Teklos klasė 352, prefiksas tuščias.

UA v1.9 / KA v1.7 (2026-12-01): „Plieno markė“ → „Armatūros klasė“, „Klasė“ → „Teklos klasė“; nenaudojamos armatūros
laukai pilki (reikšmės lieka). UA numatytosios: išilginiai ir kopėtėlių išilginiai Ø12, Teklos klasė 193, „Armatūra“;
apkaba Ø6, kl. 350, „Lankstinys“, žingsnis 250, kablys iš katalogo; strypeliai Ø6, kl. 194, „Armatūra“, žingsnis 150;
C Ø12, kl. 336, kojelės 1700 / 1700; numeravimo prefiksai tušti. Seni komponentai su tuščiais laukais persiskaičiavę
gauna naujas numatytąsias.

UA v1.7–v1.8 / KA v1.4–v1.6: žr. `CLAUDE.md` žurnalą (C nebesutampa, sandūros Daryti / Nedaryti, laukų užpildymas).

UA v1.4 / KA v1.3 (2026-12-01): dialoge tuštiems laukams – numatytosios reikšmės (B500B, klasė 8 …, kaip komponente);
O apkabos kablys – standartinis Teklos 90 / 135 / 180° (ilgis ir spindulys iš rebar katalogo), savas ilgis tik įrašius l_k;
UA piktograma ir schemos – HC plokštės skersai juostos; KA variantas A – 2 ir 3 strypų išorinės kojelės per Ø nuo išorė–išorė (nebesutampa).

v1.3 / KA v1.2 (2026-12-01): išvaizda pagal STRUCTUS komponentų stilių (`C:\Dev\_ui_pack\STRUCTUS_Komponentu_stilius`):
900 × 640 langas; kiekviename skirtuke laukai kairėje (etiketė prasideda žymėjimu iš schemos), schema dešinėje (`Schemes.cs`,
įrašytos reikšmės rodomos prie žymėjimų ir persipiešia keičiant lauką), pilka pastaba po laukais; mygtukai OK (oranžinis) ·
Apply · Modify · Get · ☑ / ☐ · Cancel. Skirtukai: UA – Bendra · Išilginiai · O apkaba · Kopėtėlės · C strypai · Sandūros · Apie;
KA – Mazgas · Atitraukimai · Strypai · Apie. Izometrinės piktogramos (`Piktogramos\`), `Diegti.cmd` jas įdiegia.
`[StructuresField]` vardai ir skaičiavimai **nepakeisti** – senų komponentų reikšmės išlieka.
Dialogo nuotraukos be Teklos – `docs\nuotraukos\` (`tools\DialogoNuotrauka`).

v1.2 / KA v1.1 (2026-12-01): dialogų bazėje ištrintas privatus `structuresExtender` (CS0108) – naudojamas paveldėtas.

v1.1 (2026-12-01): pridėtas kampų komponentas; abiejų dialogų bendra dalis – `StructusForma.cs`
(armavimo komponento skaičiavimai nepakeisti).

---

# Užpildymo betono armavimas

**Versija:** v1.4 (2026-12-01) · **Komponentas:** `Uzpildymo_Betono_Armavimas` · **Žymė:** `STRUCTUS_UB_ARMAV` ·
**Piktogramos raidės:** UA · **Projektas / DLL:** `Monolito_Armavimas` · S T R U C T U S

Užpildymo betono juostos (`Gm.Ub`, Concrete beam) armatūra ir C lankstiniai į HC plokščių siūles.
Pakeičia `HC_Diafragma_C` (jo C strypų logika perkelta iš v2.0).

**Būsena: parašyta, Tekloje NEIŠBANDYTA.** Sukompiliuota tik su Tekla API pakaitalais (sintaksė), dialogo išdėstymas
patikrintas be Teklos (mono + Xvfb).

## Ką daro (sutarta 2026-11-30)

| # | Reikalavimas | Kaip įgyvendinta |
|---|---|---|
| 1 | Viena juosta – vienas komponentas | Įvestis – užpildymo betono juosta |
| 2 | Juostos armatūra ir C strypai – viename komponente | Skirtukai „Bendra“, „O apkaba“, „Kopėtėlės“, „C strypai“; kiekvieną galima išjungti |
| 3 | Būdas parenkamas automatiškai | Plotis ≥ „O apkaba nuo juostos pločio“ ir apkaba telpa → O; kitaip 2 kopėtėlės; kitaip 1 per vidurį; kitaip klaida |
| 4 | Plotis viršija ribą, bet O netelpa | Dedamos kopėtėlės + pranešimas |
| 5 | Rankinis būdas | „Automatinis / Tik O apkaba / Tik kopėtėlės“ |
| 6 | C strypai pagal apsauginį sluoksnį | Kaip HC_Diafragma_C v2.0 |
| 7 | Išilginiai – C kampuose | Juostos armatūra dedama C viduje (atitraukta per sluoksnį + C Ø) |
| 8 | Apačia | Su C strypais – nuo plokštės apačios (kaip C); be C – nuo juostos apačios |
| 9 | Viena kopėtėlė | Visada per vidurį |
| 10 | O apkabos strypų kiekis | Viršuje, apačioje (≥ 2) ir kiekviename šone – laukai |
| 11 | Atskiros strypų grupės | Taip, visos priskirtos juostai |
| 12 | Visi skaičiai – parametrai | Taip, išsaugomi per Tekla Save / Load |
| 13 | Lenkimo spinduliai | Iš rebar katalogo pagal markę ir dydį |
| 14 | Nesėkmė | Raudonas komponento simbolis + langas su priežastimi |
| 15 | STRUCTUS stilius | Antraštė, versija, spalvos; žymė `STRUCTUS_UB_ARMAV` |

## Laukai (numatytosios reikšmės)

**Bendra:** juostos armatūra – Dėti; C strypai – Dėti; būdas – Automatinis; sluoksnis 25; O nuo pločio 150;
didžiausias strypo ilgis 12000; užleidimas 50·Ø.

**O apkaba:** išilginiai B500B Ø12, klasė 8, „Išilginis“, prefiksas I, viršuje 2, apačioje 2, šone 0;
apkabos B500B Ø8, klasė 8, „Apkaba“, prefiksas A, žingsnis 200, kablys 135°, 10·Ø.

**Kopėtėlės:** išilginiai B500B Ø12, klasė 8, „Kopėtėlės“, prefiksas K; strypeliai B500B Ø6, klasė 8,
„Kopėtėlių strypelis“, prefiksas S, žingsnis 300; mažiausias tarpas tarp kopėtėlių 25.

**C strypai:** kaip HC_Diafragma_C v2.0 – plokščių prefiksas Gs.Pl.K, B500B Ø12, klasė 8, „Lankstinys“, prefiksas C,
kojelės 1500 / 1500, siūlė ≤ 150, paieškos atstumas 300.

Žymės reikšmė (strypų rūšis): 1 – C, 2 – O išilginiai, 3 – apkabos, 4 – kopėtėlių išilginiai, 5 – kopėtėlių strypeliai.

## Kompiliavimas

1. Atidaryti `Monolito_Armavimas.csproj` su Visual Studio 2026.
2. **Build → Rebuild Solution** → `bin\Debug\Monolito_Armavimas.dll`.

## Diegimas

1. Uždaryti Teklą.
2. Paleisti `Diegti.cmd` **arba** nukopijuoti tik `Monolito_Armavimas.dll` į
   `C:\ProgramData\Trimble\Tekla Structures\2026.0\environments\common\extensions\Monolito_Armavimas\`.
3. `HcDiafragmaC.dll` kol kas **palikti** (kol modeliuose yra senų HC_Diafragma_C komponentų).
4. Teklą paleisti → Applications & components → `Uzpildymo_Betono_Armavimas` (antraštėje v1.4) ir
   `Monolitiniu_Ruozu_Kampu_Armavimas` (antraštėje v1.3).

Piktogramos (v1.3, izometrinės): `Piktogramos\Monolito_Armavimas_piktogramos.ps1` → `Piktogramos\<Komponentas>.bmp/.png`;
`Diegti.cmd` kopijuoja į `C:\ProgramData\Trimble\Tekla Structures\2026.0\Bitmaps\et_element_<Komponentas>.bmp`
(Tekla kešuoja – matoma perkrovus; kitaip Applications & components → dešinys pelės mygtukas → **Add thumbnail**).

## Perėjimas nuo HC_Diafragma_C

1. Patikrinti šį komponentą Tekloje (C strypai turi sutapti su HC_Diafragma_C rezultatu).
2. Modeliuose senus HC_Diafragma_C ištrinti, įdėti šį (C strypai – „Dėti“).
3. Parametrų variantus susikurti iš naujo (Save as).
4. Tik tada pašalinti `HcDiafragmaC.dll` iš extensions aplanko.

## Tekloje neišbandyta – rizikingos vietos

- **Išskleidžiami sąrašai** (Dėti / Nedėti, būdas) susieti per `SelectedIndex` – HC_Diafragma_C jų neturėjo.
- **Uždara O apkaba** – 5 taškų poligonas (pradžia = pabaiga) su `CUSTOM_HOOK` kabliais abiejuose galuose.
- **Sistema pagal juostos ašį** (HC_Diafragma_C – pagal plokščių kryptį). Statmenai juostai – tas pats rezultatas;
  plokštės, pasuktos daugiau nei ~18°, C strypams praleidžiamos.
- **Sandūros**: ilgesni nei leistina strypai dalijami į kelis su užleidimu toje pačioje vietoje (persidengia modelyje).
- Įspėjimų langas (pvz. „O netelpa – sudėtos kopėtėlės“) rodomas kiekvieną kartą, kai komponentas persiskaičiuoja.

## Žinoma

- Jei juosta Floor Layout viduje: parinkti su „Select objects in components“; perkūrus Floor Layout komponentas gali
  netekti įvesties – rekomenduojama juostas modeliuoti atskirai.
- Pasislinkus tik plokštėms – pažymėti komponentą → **Modify**.

## STRUCTUS įrankių lentelės eilutė

| `Uzpildymo_Betono_Armavimas` (komponentas, `Monolito_Armavimas.dll`) | UA | `STRUCTUS_UB_ARMAV` | Tekla Save/Load | Užpildymo betono juostos armatūra (O apkaba / kopėtėlės) ir C lankstiniai į HC siūles; pakeičia HC_Diafragma_C | |

---

# Monolitinių ruožų kampų armavimas

**Versija:** v1.3 (2026-12-01) · **Komponentas:** `Monolitiniu_Ruozu_Kampu_Armavimas` · **Žymė:** `STRUCTUS_MR_KAMPAI` ·
**Piktogramos raidės:** KA

L formos lankstiniai (planas) monolitinių juostų L ir T mazguose.

## Ką daro (sutarta 2026-12-01)

| # | Reikalavimas | Kaip įgyvendinta |
|---|---|---|
| 1 | Įvestis – dvi juostos | Tipas pagal ašių susikirtimą: abiejų galai → L, galas ir vidurys → T, abiejų vidurys → klaida |
| 2 | L kampas, variantas A | išorė–išorė + išorė(1)–vidus(2) + vidus(1)–išorė(2) |
| 3 | L kampas, variantas B | tik išorė(1)–vidus(2) + vidus(1)–išorė(2) |
| 4 | T mazgas | Du lankstiniai prie besibaigiančios juostos šonų; ištisinėje – prie tolimesnio šono, į priešingas puses |
| 5 | Viršuje ir apačioje | Kiekvienas lankstinys – grupė iš 2 strypų (viršus + apačia) |
| 6 | Atitraukimas | Nuo paviršių: sluoksnis + atitraukimo Ø; strypo ašis – dar + Ø/2 |
| 7 | Ne 90° | Lenkimo kampas = kampas tarp juostų |
| 8 | Skirtingi aukščiai | Imama abiem juostoms bendra aukščio dalis |
| 9 | Kojelės | Atskirai kiekvienai juostai, nuo lenkimo išorės |
| 10 | Strypai | Markė, Ø („Select“), klasė, pavadinimas, prefiksas; spindulys – iš katalogo |

**Numatytosios reikšmės:** variantas A, sluoksnis 25, atitraukimo Ø 12, kojelės 1000 / 1000, B500B Ø12, klasė 8,
„Kampo lankstinys“, prefiksas KL. „1-oji juosta“ – pirmoji parinkta (T mazge kojelė 1 visada ištisinėje juostoje).
Lankstiniai priskiriami pirmajai (T mazge – ištisinei) juostai.

Žymės reikšmė: 1 – išorė–išorė, 2 – išorė–vidus, 3 – vidus–išorė, 4 – T mazgo lankstinys.

## Tekloje neišbandyta – rizikingos vietos

- Juostų ašis ir plotis nustatomi iš sijos pradžios/galo ir jos kūno; jei juosta – ne Concrete beam, gali nepavykti.
- Mazgo tipas nustatomas su tolerancija = kitos juostos pusė pločio + 50 mm nuo galo.
- Lankstiniai nesiderinami su C strypais / išilginiais automatiškai – tik per „atitraukimo Ø“ lauką.

## STRUCTUS įrankių lentelės eilutė

| `Monolitiniu_Ruozu_Kampu_Armavimas` (komponentas, `Monolito_Armavimas.dll`) | KA | `STRUCTUS_MR_KAMPAI` | Tekla Save/Load | L formos lankstiniai monolitinių juostų L ir T mazguose (viršuje ir apačioje) | |
