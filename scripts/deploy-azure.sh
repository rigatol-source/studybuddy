#!/usr/bin/env bash
# Pubblica StudyBuddy su Azure App Service (F1, gratuito) + Azure SQL (free tier).
# Fa tutto: risorse, database, impostazioni, publish e deploy.
#
# Uso:
#   az login
#   ./scripts/deploy-azure.sh
#
# Variabili opzionali:
#   APP=...            nome dell'app (default: studybuddy-<casuale>)
#   SQLSERVER=...      nome del server SQL (default: studybuddy-sql-<casuale>)
#   RG=...             resource group (default: studybuddy-rg)
#   LOCATION=...       regione (default: westeurope)
#   ADMIN_KEY=...      chiave admin (default: generata)
#   SKIP_NETLIFY=1     non tocca netlify.toml

set -euo pipefail

RG="${RG:-studybuddy-rg}"
LOCATION="${LOCATION:-westeurope}"
SUFFISSO="$(openssl rand -hex 3 2>/dev/null || echo $RANDOM)"
APP="${APP:-studybuddy-$SUFFISSO}"
SQLSERVER="${SQLSERVER:-studybuddy-sql-$SUFFISSO}"
SQLDB="studybuddy"
SQLUSER="studyadmin"
SQLPASS="$(openssl rand -base64 24 | tr -d '/+=' | cut -c1-24)Aa1!"
ADMIN_KEY="${ADMIN_KEY:-$(openssl rand -hex 24 2>/dev/null || echo $RANDOM$RANDOM)}"

RADICE="$(cd "$(dirname "$0")/.." && pwd)"
PROGETTO="$RADICE/src/StudyBuddy.Web"

echo "== Controllo prerequisiti"
command -v az >/dev/null || { echo "Manca Azure CLI: https://learn.microsoft.com/cli/azure/install-azure-cli"; exit 1; }
command -v dotnet >/dev/null || { echo "Manca .NET SDK 10"; exit 1; }
command -v zip >/dev/null || { echo "Manca 'zip' (apt install zip)"; exit 1; }
az account show >/dev/null 2>&1 || { echo "Non sei autenticato: lancia prima 'az login'"; exit 1; }

echo "== Gruppo di risorse ($RG, $LOCATION)"
az group create --name "$RG" --location "$LOCATION" --output none

echo "== Piano App Service F1 (Linux)"
az appservice plan create --name "$APP-plan" --resource-group "$RG" --sku F1 --is-linux --output none

echo "== Web app .NET 10"
az webapp create --name "$APP" --resource-group "$RG" --plan "$APP-plan" --runtime "DOTNETCORE:10.0" --output none

echo "== Azure SQL (server + database free tier)"
az sql server create --name "$SQLSERVER" --resource-group "$RG" --location "$LOCATION" \
  --admin-user "$SQLUSER" --admin-password "$SQLPASS" --output none

az sql db create --name "$SQLDB" --server "$SQLSERVER" --resource-group "$RG" \
  --edition GeneralPurpose --family Gen5 --capacity 2 --compute-model Serverless \
  --use-free-limit true --free-limit-exhaustion-behavior AutoPause --output none

az sql server firewall-rule create --server "$SQLSERVER" --resource-group "$RG" \
  --name AllowAzureServices --start-ip-address 0.0.0.0 --end-ip-address 0.0.0.0 --output none

echo "== Impostazioni dell'app"
CONN="Server=tcp:$SQLSERVER.database.windows.net,1433;Initial Catalog=$SQLDB;Persist Security Info=False;User ID=$SQLUSER;Password=$SQLPASS;MultipleActiveResultSets=False;Encrypt=True;TrustServerCertificate=False;Connection Timeout=30;"

az webapp config appsettings set --name "$APP" --resource-group "$RG" --settings \
  ASPNETCORE_ENVIRONMENT=Production \
  ASPNETCORE_FORWARDEDHEADERS_ENABLED=true \
  AdminKey="$ADMIN_KEY" \
  ConnectionStrings__Default="$CONN" --output none

echo "== Publish e deploy del codice"
cd "$PROGETTO"
rm -rf publish app.zip
dotnet publish -c Release -o publish --nologo -v q
(cd publish && zip -rq ../app.zip .)
az webapp deploy --resource-group "$RG" --name "$APP" --src-path app.zip --type zip --output none
rm -rf publish app.zip

BACKEND="https://$APP.azurewebsites.net"

if [ "${SKIP_NETLIFY:-0}" != "1" ] && [ -f "$RADICE/netlify.toml" ]; then
  echo "== Aggiorno netlify.toml con l'indirizzo del backend"
  perl -0pi -e "s#to = \"https://[^\"]*/api/:splat\"#to = \"$BACKEND/api/:splat\"#" "$RADICE/netlify.toml"
fi

echo
echo "=================================================="
echo " Backend pubblicato: $BACKEND"
echo " Chiave admin:       $ADMIN_KEY"
echo " Database:           $SQLSERVER.database.windows.net / $SQLDB"
echo " Utente SQL:         $SQLUSER"
echo " Password SQL:       $SQLPASS"
echo "=================================================="
echo
echo "Salva questi valori: la password SQL non e' recuperabile."
echo "Verifica: curl -s $BACKEND/api/decks"
echo
echo "Su Netlify importa il repo GitHub con:"
echo "  Build command:     (vuoto)"
echo "  Publish directory: src/StudyBuddy.Web/wwwroot"
