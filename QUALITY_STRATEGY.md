# Kokybės ir testavimo strategija

## 1. Rizika remtas testavimas (Risk-Based Testing)

Daugiausia dėmesio skiriame toms sistemos vietoms, kur gedimas pridarytų daugiausia žalos duomenims arba saugumui. Mūsų sistemoje išskiriame 3 kritines dalis:

### 1. Prisijungimas (Prisijungimas, PrisijungimasRules)

Jei neveiks, žmogus nepateks į sistemą. Tikriname normalius duomenis, slaptažodžio ilgio ribas (4–20 simbolių) ir blogas įvestis (null, tušti laukai, per trumpas/ilgas slaptažodis).

### 2. Rolės (Roles)

Jei suveiks blogai, žmogus gaus ne savo teises. Tikriname Administratorius, Dėstytojas, Studentas, atvejį be rolės (null) ir klaidingas reikšmes.

### 3. Pažymiai (Pazymys, PazymysRules)

Klaida tiesiogiai sugadina studento rezultatą. Tikriname įprastus pažymius, ribas (1 ir 10), vieno iš kelių vienodų pažymių ištrynimą bei klaidingus skaičius.

## 5. Testų piramidė

### **Unit testai (Sistema.Tests.Unit Tests)** – tikrina taisykles be duomenų bazės:

**PrisijungimasTests** – tikrina prisijungimo taisykles (PrisijungimasRules): ID ribas, vardo tuštumą, slaptažodžio ilgį (4–20 simbolių), leistinas roles (Studentas, Destytojas, Administratorius) ir viso Prisijungimas objekto validaciją.

**PazymysRulesTests** – tikrina pažymių taisykles (PazymysRules): ar pažymys telpa į ribas (1–10), ar teisingi studento ir dalyko ID, ir ar SQL užklausa paveikė lygiai vieną eilutę.

**StudentasRulesTests** – tikrina studento duomenų taisykles (StudentasRules): vardo ir el. pašto normalizavimą (tarpų nuėmimą, mažąsias raides), el. pašto formato teisingumą bei laukų validaciją prieš įrašant, atnaujinant ar trinant.

**DestytojasRulesTest** - tikrina destytojo taisykle (DestytojasRules): ar visos dėstytojo savybės yra teisingai išsaugomos, ar leidžiama išsaugoti tuščius tekstinius laukus.

**GrupeTest** - tikrina grupės taisykles: ar sukurtos grupės visos savybės yra teisingai išsaugomos, ar leidžiama išsaugoti grupės pavadinimą tuščiu tekstiniu lauku.

### **Integration testai (Sistema.Tests.Integration Tests)** – tikrina darbą su MySQL baze:

**RolesTests** – tikrina Roles.GetRole: ar teisingai grąžina Administratorius, Dėstytojas, Studentas, o jei rolės nėra – null.

**PazymysTests** – tikrina Pazymys: pažymio įrašymą (InsertPazymys), kelių pažymių nuskaitymą (GetPazymiai), vieno iš kelių identiškų pažymių ištrynimą (DeletePazymys) ir atvejį, kai tokio pažymio nėra.

**StudentasTests** – tikrina Studentas: studento įrašymą ir nuskaitymą (insertStudentas, getStudentas), dubliuoto el. pašto klaidą, duomenų atnaujinimą (updateStudentas), ištrynimą (deleteStudentas) bei bandymą ištrinti neegzistuojantį ID.

**AdministratoriusTest** - tikrina Administratorius: administratoriaus įrašymą ir nuskaitymą (insertAdministratorius, getAdministratorius), duomenų atnaujinimą (Administratorius\_GalimaAtnaujintiDuomenis), ištrynimą (Administratorius\_GalimaIstrintiIsDuomenuBazes), lietuviškų simbolių išsaugojimą (Administratorius\_GaliTurėtiLietuviskusSimbolius),

NULL reikšmės neprivalomiems laukams (Administratorius\_LeidziaTusciasNeprivalomasReiksmes), tuščio el. pašto negalėjimas įrašyti (Administratorius\_NeleidziaTuscioElektroninioPasto), savybių reikšmių išsaugojimą (Administratorius\_GaliIsaugotiSavybiuReiksmes).

**DalykasTest** - tikrina Dalykas: dalyko įrašymą ir nuskaitymą (Dalykas\_Sukurimas\_TuriIssaugotiDuomenis, Dalykas\_GalimaKeistiSavybes), lietuviškų simbolių išsaugojimą (Dalykas\_GaliTurėtiLietuviskusSimbolius), įrašymo klaidą (Dalykas\_GalimaIsaugotiIDuomenuBaze), gavimą iš duomenų bazės (Dalykas\_GalimaGautiIsDuomenuBazės), duomenų atnaujinimą (Dalykas\_GalimaAtnaujintiDuomenis), ištrynimą (Dalykas\_GalimaIstrintiIsDuomenuBazes) bei įrašo egzistavimo patikrinimą.

**DestytojasTest** - tikrina Destytojas: dėstytojo įrašymą (InsertDestytojas\_TuriIdetiDestytojaIDuomenuBaze), duomenų nuskaitymą (GetDestytojas\_TuriGrazintiDestytojuSarasa), duomenų atnaujinimą (UpdateDestytojas\_TuriAtnaujintiDestytojoDuomenis), ištrynimą (DeleteDestytojas\_TuriIstrintiDestytoja) bei įrašo egzistavimo patikrinimą.

**Grupe.test** - tikrina Grupe: grupės įrašymą (InsertGrupe\_TuriIdetiGrupeIDuomenuBaze), nuskaitymą.
