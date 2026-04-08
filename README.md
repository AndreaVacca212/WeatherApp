# 🌤️ WeatherApp — README

Guida completa per installare, configurare e avviare l'app meteo.
Esistono **due modalità** di utilizzo: solo HTML (più semplice) oppure ASP.NET Core Web API + HTML (architettura completa).

---

## Indice

1. [Prerequisiti](#1-prerequisiti)
2. [Modalità A — Solo file HTML (consigliata per iniziare)](#2-modalità-a--solo-file-html)
3. [Modalità B — ASP.NET Core Web API + HTML](#3-modalità-b--aspnet-core-web-api--html)
4. [Struttura del progetto (Modalità B)](#4-struttura-del-progetto-modalità-b)
5. [Uso dell'app](#5-uso-dellapp)
6. [Risoluzione problemi comuni](#6-risoluzione-problemi-comuni)

---

## 1. Prerequisiti

### Per la Modalità A (solo HTML)
- Qualsiasi browser moderno (Chrome, Firefox, Edge, Safari)
- Nessun software aggiuntivo richiesto
- Connessione internet attiva (l'app chiama API esterne)

### Per la Modalità B (ASP.NET Core)
- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) installato
- Connessione internet attiva

**Verificare che .NET sia installato correttamente:**
```bash
dotnet --version
```
Il comando deve restituire una versione che inizia per `8.` (es. `8.0.401`).
Se non è installato, scaricare l'SDK da: https://dotnet.microsoft.com/download/dotnet/8.0

---

## 2. Modalità A — Solo file HTML

Questa modalità usa un singolo file `.html` che chiama le API Open-Meteo direttamente dal browser. Non richiede alcun server o installazione.

### Passo 1 — Scaricare il file
Salvare il file `weather-app.html` in una cartella a piacere sul proprio computer.
Esempio: `C:\Users\TuoNome\Desktop\WeatherApp\weather-app.html`

### Passo 2 — Aprire nel browser
Fare doppio clic sul file `weather-app.html`.
Il browser aprirà l'app direttamente dal filesystem locale (la barra degli indirizzi mostrerà qualcosa come `file:///C:/Users/...`).

> ⚠️ **Nota Chrome:** Se Chrome blocca le richieste di rete da file locali, aprire il terminale ed eseguire:
> ```bash
> # Windows
> chrome.exe --allow-file-access-from-files
>
> # macOS
> open -a "Google Chrome" --args --allow-file-access-from-files
> ```
> In alternativa, usare Firefox che non ha questa limitazione.

### Passo 3 — Usare l'app
Vedere la sezione [Uso dell'app](#5-uso-dellapp).

---

## 3. Modalità B — ASP.NET Core Web API + HTML

Questa modalità esegue un server locale in C# che gestisce le chiamate API e serve il frontend.

### Passo 1 — Creare il progetto .NET

Aprire il Terminale (macOS/Linux) o il Prompt dei comandi / PowerShell (Windows).

Navigare nella cartella dove si vuole creare il progetto:
```bash
cd C:\Users\TuoNome\Desktop
```

Creare il progetto:
```bash
dotnet new web -n WeatherApp
```

Questo crea una cartella `WeatherApp/` con la struttura base.

### Passo 2 — Sostituire Program.cs

Aprire la cartella `WeatherApp/` che è appena stata creata.
Eliminare il file `Program.cs` esistente e sostituirlo con il file `Program.cs` fornito nel progetto.

Oppure da terminale (PowerShell Windows):
```powershell
Copy-Item "C:\percorso\al\tuo\Program.cs" -Destination "C:\Users\TuoNome\Desktop\WeatherApp\Program.cs" -Force
```

Oppure da terminale (macOS/Linux):
```bash
cp /percorso/al/tuo/Program.cs ~/Desktop/WeatherApp/Program.cs
```

### Passo 3 — Creare la cartella wwwroot

Dentro la cartella `WeatherApp/`, creare una sottocartella chiamata `wwwroot`:

```bash
# Windows (PowerShell)
mkdir C:\Users\TuoNome\Desktop\WeatherApp\wwwroot

# macOS/Linux
mkdir ~/Desktop/WeatherApp/wwwroot
```

### Passo 4 — Copiare il file HTML

Copiare il file `weather-app.html` dentro `wwwroot/` e rinominarlo in `index.html`:

```bash
# Windows (PowerShell)
Copy-Item "C:\percorso\weather-app.html" -Destination "C:\Users\TuoNome\Desktop\WeatherApp\wwwroot\index.html"

# macOS/Linux
cp /percorso/weather-app.html ~/Desktop/WeatherApp/wwwroot/index.html
```

### Passo 5 — Aggiungere il pacchetto SPA (necessario per servire file statici)

Dalla cartella `WeatherApp/`, eseguire:
```bash
cd WeatherApp
dotnet add package Microsoft.AspNetCore.SpaServices.Extensions
```

### Passo 6 — Avviare il server

Sempre dalla cartella `WeatherApp/`, eseguire:
```bash
dotnet run
```

L'output atteso nel terminale è simile a:
```
Building...
info: Microsoft.Hosting.Lifetime[14]
      Now listening on: http://localhost:5000
info: Microsoft.Hosting.Lifetime[0]
      Application started. Press Ctrl+C to shut down.
```

### Passo 7 — Aprire l'app nel browser

Aprire il browser e navigare a:
```
http://localhost:5000
```

L'app è ora in esecuzione tramite il server C# locale.

### Fermare il server

Tornare nel terminale e premere `Ctrl + C`.

---

## 4. Struttura del progetto (Modalità B)

Dopo aver completato la configurazione, la struttura delle cartelle deve essere:

```
WeatherApp/
├── Program.cs              ← logica server (endpoint /api/weather)
├── WeatherApp.csproj       ← file di progetto .NET (generato automaticamente)
├── appsettings.json        ← configurazione app (generato automaticamente)
├── appsettings.Development.json
└── wwwroot/
    └── index.html          ← frontend HTML (il file weather-app.html rinominato)
```

**Endpoint API disponibile (solo in Modalità B):**
```
GET http://localhost:5000/api/weather?city=Torino
```
Restituisce un JSON con dati meteo attuali, previsioni orarie e 7 giorni.

---

## 5. Uso dell'app

Una volta aperta l'app nel browser (in entrambe le modalità):

1. **Campo di ricerca** — Digitare il nome di una città nel campo di testo.
   Esempi validi: `Torino`, `Milano`, `Roma`, `Tokyo`, `New York`, `London`

2. **Avviare la ricerca** — Cliccare il pulsante **Cerca** oppure premere il tasto `Invio`.

3. **Attendere il caricamento** — Comparirà un indicatore di caricamento animato mentre l'app recupera i dati (di solito 1-3 secondi).

4. **Leggere i risultati** — L'app mostrerà:
   - Temperatura attuale in °C e descrizione condizioni (es. "Cielo sereno")
   - Umidità relativa (%)
   - Velocità del vento (km/h)
   - Precipitazioni attuali (mm)
   - Strip orizzontale con le prossime 12 ore (temperatura + probabilità pioggia)
   - Previsioni per i prossimi 7 giorni con barra visiva min/max

5. **Cercare un'altra città** — Modificare il testo nel campo di ricerca e premere di nuovo Cerca.

---

## 6. Risoluzione problemi comuni

### "Città non trovata"
- Verificare l'ortografia del nome della città.
- Provare a scrivere il nome in inglese (es. `Munich` invece di `Monaco`).
- Evitare caratteri speciali nella ricerca.

### L'app non carica nulla / schermata bianca
- Verificare di avere una connessione internet attiva.
- Aprire gli Strumenti per sviluppatori del browser (`F12`) → scheda **Console** per vedere eventuali errori.

### "Errore di rete" nel browser (Modalità A)
- Usare Firefox invece di Chrome.
- Oppure avviare Chrome con il flag `--allow-file-access-from-files` come descritto al Passo 2 della Modalità A.

### `dotnet: command not found` (Modalità B)
- .NET SDK non è installato o non è nel PATH di sistema.
- Scaricare e reinstallare da: https://dotnet.microsoft.com/download/dotnet/8.0
- Dopo l'installazione, aprire un nuovo terminale e riprovare.

### Porta 5000 già in uso (Modalità B)
- Un'altra applicazione sta usando la porta 5000.
- Modificare la porta in `Program.cs` aggiungendo prima di `app.Run()`:
  ```csharp
  app.Run("http://localhost:5001");
  ```
- Poi aprire il browser su `http://localhost:5001`.

### Il server si avvia ma il browser mostra pagina vuota (Modalità B)
- Verificare che il file `index.html` sia dentro `wwwroot/` e non direttamente in `WeatherApp/`.
- Verificare che il file si chiami esattamente `index.html` (non `Index.html` o `weather-app.html`).

---

## API utilizzate

| API | URL | Chiave richiesta |
|-----|-----|-----------------|
| Open-Meteo Geocoding | `https://geocoding-api.open-meteo.com/v1/search` | No |
| Open-Meteo Forecast | `https://api.open-meteo.com/v1/forecast` | No |

Entrambe le API sono gratuite e non richiedono registrazione o chiavi di accesso.
