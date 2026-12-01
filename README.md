<p align="center">
  <img src="src/BS-Connect/balkan-school.ico" width="96" alt="Balkan School" />
</p>

<h1 align="center">BS-Connect</h1>

<p align="center">
  Brzo povezivanje na <b>Balkan School Roleplay</b> FiveM server, jednim klikom.
</p>

---

## O čemu je reč?

**BS-Connect** je mali, potpuno open source alat koji Vas jednim duplim klikom povezuje na naš FiveM server:

```
fivem.balkan-school.com
```

Nema potrebe da otvarate FiveM, tražite server u listi ili ručno kucate adresu u konzoli (F8). Alat samo otvori FiveM i odmah krene sa povezivanjem na server.

Ceo izvorni kod je javan kako bi svako mogao da proveri šta tačno program radi. Nema skrivenih stvari, ne prikuplja nikakve podatke i ne menja ništa na Vašem računaru.

## Dve opcije za igrače

Možete izabrati šta Vam više odgovara. Obe opcije rade isto: povezuju Vas na server.

### Opcija 1: `BS-Connect.exe`

1. Preuzmite `BS-Connect.exe` sa stranice [Releases](../../releases).
2. Stavite ga gde želite (npr. na Desktop).
3. Pokrenite ga duplim klikom.

Ako FiveM nije instaliran, program će Vas obavestiti i ponuditi da otvorite stranicu za preuzimanje FiveM-a.

> Windows SmartScreen može prikazati upozorenje jer exe nije digitalno potpisan. Kliknite **More info → Run anyway**. Ako želite da budete sigurni, pogledajte izvorni kod ili sami napravite exe (uputstvo je ispod).

### Opcija 2: `Balkan School Roleplay.url`

1. Preuzmite fajl [`url/Balkan School Roleplay.url`](url/Balkan%20School%20Roleplay.url) (ili iz [Releases](../../releases)).
2. Stavite ga na Desktop.
3. Pokrenite ga duplim klikom.

Ovo je obična Windows prečica (isti tip fajla kao prečice ka sajtovima) koja otvara adresu `fivem://connect/fivem.balkan-school.com:30120`. Ne pokreće nikakav program osim samog FiveM-a i možete je otvoriti u Notepad-u da vidite sadržaj.

## Zahtevi

- Windows 10 ili 11
- Instaliran [FiveM](https://fivem.net)
- Za exe: .NET Framework 4.8 (već je instaliran na Windows 10/11)

## Za programere

Projekat je namerno minimalan: ceo program je jedan fajl, [`src/BS-Connect/Program.cs`](src/BS-Connect/Program.cs), koji otvara `fivem://connect/` link preko Windows-a.

### Build

Potreban je [.NET SDK](https://dotnet.microsoft.com/download) (6 ili noviji).

```bash
git clone https://github.com/DusanInfinity/BS-Connect.git
cd BS-Connect
dotnet build src/BS-Connect -c Release
```

Gotov exe se nalazi u `src/BS-Connect/bin/Release/net48/BS-Connect.exe`.

### Struktura

```
BS-Connect/
├── src/BS-Connect/
│   ├── Program.cs            # ceo program
│   ├── BS-Connect.csproj
│   └── balkan-school.ico
└── url/
    └── Balkan School Roleplay.url
```

Pull request-ovi i predlozi su dobrodošli.

## Licenca

[MIT](LICENSE)
