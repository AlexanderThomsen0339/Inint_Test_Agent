# Inint_Test_Agent

Dummy-projekt til AI POC'en. Her ligger den kode, agenten holder op imod kravene.

Projektet er **ikke** rigtigt. Det findes kun for at vise, at agenten opdager forskelle mellem
kode, kravspec og signalliste, og at en rettelse i koden ændrer dommen.

## Hvad det forestiller

`SignalExchange` henter måleværdier fra et opdigtet anlægs styresystem (Varmecentral Nord, Anlæg 2)
og udstiller dem til et driftsbillede.

```
SignalExchange/
├── Controllers/SignalController.cs           Indgangen. Kalder en service, intet andet.
├── Core/Signals/Services/SignalService.cs    Logikken: henter, validerer og klargør værdierne.
├── Core/Signals/Models/                      Signalets definition og en måleværdi.
├── Managers/ControlSystemManager.cs          Forbindelsen til styresystemet, med faste værdier.
└── Program.cs                                Registrerer services og managers.
```

Kravene, acceptkriterierne og signallisten ligger i POC'en, ikke her:
`AIPlatform/RAG/data/kravspec/` og `AIPlatform/RAG/data/test-protocols/`.

## Sådan bruges det i en demo

Spørg POC'en, om koden løser en user story, fx *US-103 Marker forældede værdier*.
Ret derefter én ting i koden, push, og stil det samme spørgsmål igen. Dommen ændrer sig,
fordi POC'en henter branchen på ny og ser, at filen er ændret.
