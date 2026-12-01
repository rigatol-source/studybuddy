# Deploy del frontend su Netlify (con backend .NET separato)

Netlify **non esegue ASP.NET Core**: ospita solo file statici. Per questo StudyBuddy su Netlify
funziona in due pezzi:

```
Browser ──► Netlify (HTML/CSS/JS) ──► proxy /api/* ──► backend .NET (Azure/Render/VPS)
```

Il `netlify.toml` nella root fa esattamente questo: pubblica `src/StudyBuddy.Web/wwwroot` e
inoltra le chiamate `/api/*` al backend. Il frontend usa URL relativi, quindi **non va modificato**
e non serve configurare il CORS.

## Cosa serve ancora

Un backend .NET raggiungibile da internet. Netlify **non lo sostituisce**. La via gratuita è
`docs/deploy-azure.md` (App Service F1 + Azure SQL free). In alternativa Render/VPS.

## Passi

1. **Pubblica il backend** seguendo `docs/deploy-azure.md` e annota l'URL, ad esempio
   `https://studybuddy-web.azurewebsites.net`.
2. Apri `netlify.toml` e sostituisci `https://SOSTITUISCI-CON-IL-TUO-BACKEND` con quell'URL.
3. Su Netlify: **Add new site → Import an existing project → GitHub**, scegli il repository.
   - **Build command:** lascia vuoto
   - **Publish directory:** `src/StudyBuddy.Web/wwwroot`
4. Deploy. Il sito sarà su `https://<nome>.netlify.app`.

Da quel momento ogni `git push` su `main` aggiorna il frontend su Netlify.

## Verifica

```bash
# la home la serve Netlify
curl -I https://<nome>.netlify.app/

# questa deve rispondere dal backend .NET (grazie al proxy)
curl -s https://<nome>.netlify.app/api/decks

# login attraverso il proxy
curl -s -X POST https://<nome>.netlify.app/api/login \
  -H "Content-Type: application/json" \
  -d '{"username":"mario","password":"password123"}'
```

Se `/api/*` restituisce 404, il proxy punta a un backend inesistente: controlla l'URL nel
`netlify.toml`.

## Limiti

- Frontend e backend sono due deploy diversi: se il backend è spento, il sito si apre ma login e
  dati non funzionano.
- Il piano gratuito Netlify ha 100 GB di banda e 300 minuti di build al mese; qui non c'è build,
  quindi il limite che conta è la banda.
- Il backend su Azure F1 ha i suoi limiti (60 CPU-minuti/giorno), ma serve solo le chiamate API,
  non i file statici.
