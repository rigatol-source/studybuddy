# Deploy gratis senza carta: Render + Neon (+ Netlify per il frontend)

Questa è la via più semplice quando Azure non è utilizzabile (tenant che blocca Azure CLI, nessuna
carta di credito). Tutti i servizi si attivano con il **login GitHub** e i piani usati sono gratuiti.

```
Browser ──► Netlify (file statici) ──► proxy /api/* ──► Render (backend .NET) ──► Neon (PostgreSQL)
```

## 1. Database: Neon (gratis)

1. Vai su https://neon.com e accedi con **GitHub**.
2. **New Project** → nome `studybuddy`, regione **AWS eu-central-1 (Francoforte)**.
3. Apri **Connection string** e copia quella **senza `-pooler`** (connessione diretta):
   all'avvio l'app crea le tabelle e le modifiche allo schema vanno fatte senza pooler.
4. **Non serve convertirla**: l'app accetta l'URL `postgresql://...` così com'è
   (`Utils/DatabaseUrl.cs` lo traduce nel formato di Npgsql).

Il piano gratuito dà 0,5 GB e sospende il database quando è inattivo (si riattiva in ~1 secondo alla
prima query). Non serve carta.

## 2. Backend: Render (gratis)

Il repository contiene già `Dockerfile` e `render.yaml`, quindi non devi configurare nulla a mano.

1. Vai su https://render.com e accedi con **GitHub**.
2. **New +** → **Blueprint**.
3. Collega il repository `davide-pi/studybuddy` (se non compare, concedi a Render l'accesso al repo).
4. Render legge `render.yaml` e chiede il valore di `DATABASE_URL_UNPOOLED`:
   incolla la stringa di Neon del punto 1 (quella senza `-pooler`).
5. **Apply / Deploy**. La prima build Docker di .NET richiede 3–6 minuti.
6. Alla fine ottieni un URL tipo `https://studybuddy-xxxx.onrender.com`.

Verifica:

```bash
curl -s -o /dev/null -w "%{http_code}\n" https://studybuddy-xxxx.onrender.com/
curl -s https://studybuddy-xxxx.onrender.com/api/decks
```

Al primo avvio l'app crea le tabelle e i dati di esempio.

## 3. Frontend: Netlify

1. Apri `netlify.toml` e sostituisci l'indirizzo del backend:

```toml
[[redirects]]
  from = "/api/*"
  to = "https://studybuddy-xxxx.onrender.com/api/:splat"
  status = 200
  force = true
```

2. Su https://app.netlify.com → **Add new site** → **Import an existing project** → **GitHub**.
3. Scegli il repository.
   - **Build command:** vuoto
   - **Publish directory:** `src/StudyBuddy.Web/wwwroot`
4. **Deploy**. Il sito sarà su `https://<nome>.netlify.app`.

Da qui in poi ogni `git push` su `main` aggiorna il frontend su Netlify; per aggiornare il backend,
Render ricostruisce da solo a ogni push.

## Verifica finale

```bash
# dal sito Netlify, il proxy deve rispondere dal backend
curl -s https://<nome>.netlify.app/api/decks

curl -s -X POST https://<nome>.netlify.app/api/login \
  -H "Content-Type: application/json" \
  -d '{"username":"mario","password":"password123"}'
```

## Limiti dei piani gratuiti

- **Render free**: il servizio si addormenta dopo 15 minuti senza traffico; la prima richiesta
  dopo la pausa può richiedere 30–60 secondi. 750 ore di istanza al mese.
- **Neon free**: 0,5 GB, sospensione dopo inattività con riattivazione rapida.
- **Netlify free**: 100 GB di banda al mese.
- La chiave `AdminKey` viene generata da Render: la trovi in **Environment** nel pannello del
  servizio, serve per `/api/admin/*`.

## Comandi utili

```bash
# reset dei dati (sostituisci URL e chiave)
curl -X POST "https://studybuddy-xxxx.onrender.com/api/admin/reset" \
  -H "X-Admin-Key: <AdminKey>"

# elenco utenti (senza password)
curl -H "X-Admin-Key: <AdminKey>" https://studybuddy-xxxx.onrender.com/api/admin/users
```
