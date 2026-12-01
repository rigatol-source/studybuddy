# Deploy su Azure App Service (F1) + Azure SQL Database (free tier)

Questa guida pubblica StudyBuddy su **Azure App Service Linux, piano F1 (gratuito)** usando
**Azure SQL Database free tier** come database.

> **Perché non SQLite su App Service?** Su App Service Linux la cartella `/home` è una share di
> rete (CIFS/SMB): SQLite ha bisogno di lock sul file che lì non funzionano e il database può
> corrompersi. Per questo in produzione l'app usa SQL Server; in locale continua a usare SQLite.
> Il provider si scegli con la chiave di configurazione `DatabaseProvider` (`Sqlite` o `SqlServer`).

## Limiti del piano gratuito (da conoscere prima di iniziare)

| Risorsa | Limite F1 |
|---|---|
| CPU | 60 minuti al giorno per app (esauriti → HTTP 403 fino a mezzanotte UTC) |
| RAM / storage | 1 GB / 1 GB |
| Traffico in uscita | 165 MB al giorno |
| Always On | non disponibile → cold start dopo ~20 min di inattività |
| Dominio personalizzato / SSL | non disponibili: si usa `https://<nome>.azurewebsites.net` |
| SLA | nessuno (Microsoft sconsiglia il free tier in produzione) |

Azure SQL free tier: 100.000 vCore-secondi e 32 GB al mese per database, con **auto-pausa dopo 15
minuti** di inattività (la prima query dopo la pausa può richiedere 30-60 secondi).

Se il sito inizia ad avere traffico vero, il passo successivo è il piano **B1** (~13 $/mese) e un
dominio personalizzato.

## Prerequisiti

- Account Azure con una sottoscrizione attiva.
- [Azure CLI](https://learn.microsoft.com/cli/azure/install-azure-cli) installata (`az --version`).
- .NET 10 SDK in locale (`dotnet --version`).

Tutti i comandi usano tre nomi da scegliere una volta e riusare:

```bash
RG="studybuddy-rg"
APP="studybuddy-web"          # deve essere unico in tutto Azure
SQLSERVER="studybuddy-sql"    # deve essere unico in tutto Azure
SQLDB="studybuddy"
```

## 1. Gruppo di risorse e App Service

```bash
az login

az group create --name "$RG" --location westeurope

# piano gratuito F1 su Linux
az appservice plan create --name studybuddy-plan --resource-group "$RG" --sku F1 --is-linux

# app con runtime .NET 10
az webapp create --name "$APP" --resource-group "$RG" --plan studybuddy-plan --runtime "DOTNETCORE:10.0"
```

## 2. Azure SQL Database (free tier)

```bash
# server logico (non ha un costo di per sé)
az sql server create \
  --name "$SQLSERVER" --resource-group "$RG" --location westeurope \
  --admin-user studyadmin --admin-password '<PasswordLungaECasuale!>'

# database nel free tier, con auto-pausa al raggiungimento del limite mensile
az sql db create \
  --name "$SQLDB" --server "$SQLSERVER" --resource-group "$RG" \
  --edition GeneralPurpose --family Gen5 --capacity 2 --compute-model Serverless \
  --use-free-limit true --free-limit-exhaustion-behavior AutoPause

# consenti l'accesso ai servizi Azure (App Service)
az sql server firewall-rule create \
  --server "$SQLSERVER" --resource-group "$RG" --name AllowAzureServices \
  --start-ip-address 0.0.0.0 --end-ip-address 0.0.0.0
```

Annota host del server (`<SQLSERVER>.database.windows.net`), utente e password: servono per la
connection string.

## 3. Impostazioni dell'app (segreti fuori dal repository)

```bash
CONN="Server=tcp:$SQLSERVER.database.windows.net,1433;Initial Catalog=$SQLDB;Persist Security Info=False;User ID=studyadmin;Password=<PasswordLungaECasuale!>;MultipleActiveResultSets=False;Encrypt=True;TrustServerCertificate=False;Connection Timeout=30;"

az webapp config appsettings set --name "$APP" --resource-group "$RG" --settings \
  ASPNETCORE_ENVIRONMENT=Production \
  ASPNETCORE_FORWARDEDHEADERS_ENABLED=true \
  AdminKey='<ChiaveAdminLungaECasuale>' \
  ConnectionStrings__Default="$CONN"
```

- `AdminKey` sostituisce la vecchia chiave `admin123` scritta nel codice. Senza questa impostazione
  gli endpoint `/api/admin/*` rispondono 401.
- `ASPNETCORE_FORWARDEDHEADERS_ENABLED=true` fa sì che l'app veda l'IP reale del client e lo schema
  HTTPS (dietro il proxy di App Service). **Nota:** questa variabile accetta header `X-Forwarded-*`
  da qualunque proxy; è il compromesso documentato da Microsoft per App Service. Serve anche perché
  il rate limit del login sia per-IP e non un unico contatore condiviso.
- La connection string è un segreto: **non va mai committata** in `appsettings.json`.

## 4. Pubblica e carica il codice

```bash
cd src/StudyBuddy.Web
dotnet publish -c Release -o publish

cd publish
zip -r ../app.zip .
cd ..

az webapp deploy --resource-group "$RG" --name "$APP" --src-path app.zip --type zip
```

Al primo avvio l'app crea lo schema con `EnsureCreated()` e inserisce i dati di esempio
(`Seed.Init`): i due utenti demo restano `mario` / `password123` e `giulia` / `giulia2008`
(le password vengono salvate solo come hash).

## 5. Verifica

```bash
curl -s -o /dev/null -w "%{http_code}\n" "https://$APP.azurewebsites.net/"
curl -s -X POST "https://$APP.azurewebsites.net/api/login" \
  -H "Content-Type: application/json" \
  -d '{"username":"mario","password":"password123"}'
curl -s "https://$APP.azurewebsites.net/api/search?q=Italia"
```

Poi apri `https://<APP>.azurewebsites.net` nel browser e prova login, creazione mazzo, quiz e
statistiche.

## Aggiornare il sito

```bash
cd src/StudyBuddy.Web
dotnet publish -c Release -o publish
cd publish && zip -r ../app.zip . && cd ..
az webapp deploy --resource-group "$RG" --name "$APP" --src-path app.zip --type zip
```

## Note e problemi comuni

- **Prima richiesta lenta (30-60 s):** è l'auto-risveglio di Azure SQL dopo la pausa. È normale sul
  free tier.
- **Database non raggiungibile:** se il limite mensile gratuito è esaurito con `AutoPause`, Azure SQL
  resta spento fino al mese successivo e l'app non riesce a partire. Si può cambiare il
  comportamento (`--free-limit-exhaustion-behavior BillOverUsage`) accettando addebiti.
- **HTTP 403 dopo qualche ora:** quota CPU giornaliera di F1 esaurita. Passa a B1 o aspetta
  mezzanotte UTC.
- **Cambiare lo schema (modelli EF):** `EnsureCreated()` non aggiorna un database esistente. In
  produzione bisogna migrare a mano o introdurre le migration EF (finora il progetto non le usa).
- **Reset dei dati:**
  `curl -X POST "https://<APP>.azurewebsites.net/api/admin/reset" -H "X-Admin-Key: <ChiaveAdminLungaECasuale>"`
- **La guida vecchia non vale:** `src/StudyBuddy.Web/README.md` e `docs/architettura.md` descrivono
  un'app diversa da quella reale.
