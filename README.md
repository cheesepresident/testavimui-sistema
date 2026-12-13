# Akademinė informacinė sistema (AIS)

Akademinės informacinės sistemos (.NET / C# su MySQL duomenų baze ir xUnit testais) paleidimo bei testavimo instrukcija.

Dirbo dvi testuotojos, pasiskirstėme darbą testuojomamomis klasėmis (abi po 4 klases).

Austėja - `Pazymys.cs`, `Prisijungimas.cs`, `Roles.cs`, `Studentas.cs`.

Agnė - `Grupe.cs`, `Destytojas.cs`, `Administratorius.cs`, `Dalykas.cs`.


## 1. Reikalingos aplinkos ir įrankių versijos

Norint lokaliai paleisti projektą ir testus, kompiuteryje turi būti įdiegta:

* **.NET SDK:** 8.0 arba naujesnė versija (tikrinama komanda dotnet --version).
* **Duomenų bazė:** MySQL Server 8.0 arba MariaDB 10.4+ (pvz., per XAMPP, WAMP arba atskirą MySQL Server diegimą).
* **Testavimo karkasas ir paketai (jau aprašyti .csproj failuose):**
  * `xunit` (2.x) ir `xunit.runner.visualstudio`
  * `Microsoft.NET.Test.Sdk`
  * `MySql.Data`
  * `coverlet.collector` (kodo padengimo rinkimui)

## 2. Duomenų bazės paruošimas (reikalinga programai ir Integration testams)

1. Paleiskite lokalų MySQL serverį (`localhost`, prievadas `3306`).
2. Sukurkite duomenų bazę pavadinimu `ais` ir importuokite jos struktūrą (`ais(2).sql`)
3. Patikrinkite, ar prisijungimo duomenys atitinka projekte naudojamą konfigūraciją:
   `server=localhost;port=3306;database=ais;username=root;password=;`

## 3. Priklausomybių įdiegimas ir projekto kompiliavimas

Atsidarykite terminalą pagrindiniame projekto aplanke (kur yra `.sln` failas) ir įvykdykite šias komandas:

```bash
# 1. Atsisiųsti ir įdiegti visas NuGet priklausomybes
dotnet restore

# 2. Sukompiliuoti visą sprendimą (pagrindinį projektą ir testų projektus)
dotnet build --no-restore
```

## 4. Pagrindinio projekto paleidimas

Norėdami paleisti pačią AIS programą (nurodant pagrindinio projekto aplanką, pvz., `Sistema`):

```bash
dotnet run --project Sistema.WinForms\Sistema.WinForms.csproj
```

## 5. Testų paleidimas lokaliai

### Visų testų paleidimas (Unit + Integration)

Prieš paleisdami visus testus, įsitikinkite, kad veikia lokalus MySQL serveris su `ais` duomenų baze:

```bash
dotnet test
```

## 6. Kodo padengimo (Code Coverage) ataskaitos generavimas

### 1 būdas. Surinkti padengimo duomenis su standartiniu .NET įrankiu

Paleiskite testus su padengimo rinkikliu (`XPlat Code Coverage`):

```bash
dotnet test --collect:"XPlat Code Coverage"
```

Po šios komandos kiekvieno testų projekto aplanke `TestResults/<GUID>/coverage.cobertura.xml` bus sugeneruotas XML padengimo failas.

### 2 būdas. Sugeneruoti patogią HTML padengimo ataskaitą naršyklei

Jei norite matyti vaizdinę ataskaitą su procentais ir padengtomis kodo eilutėmis:

1. Vieną kartą įdiekite globalų ataskaitų generavimo įrankį:

```bash
dotnet tool install -g dotnet-reportgenerator-globaltool
```

2. Paleiskite testus ir sugeneruokite HTML ataskaitą į aplanką `coveragereport`:

```bash
dotnet test --collect:"XPlat Code Coverage"
reportgenerator -reports:"$latestXml" -targetdir:"coveragereport" -reporttypes:Html -assemblyfilters:"-Sistema.WinForms"
```

3. Atidarykite sugeneruotą failą `coveragereport/index.html` bet kurioje interneto naršyklėje.