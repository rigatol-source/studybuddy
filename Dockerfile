# Immagine per il deploy su Render (o qualunque host Docker).
# Build:
#   docker build -t studybuddy .
# Run (con un database PostgreSQL):
#   docker run -p 8080:8080 -e DatabaseProvider=Postgres \
#     -e DATABASE_URL_UNPOOLED="postgresql://utente:password@host/db?sslmode=require" \
#     -e AdminKey="..." studybuddy

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY src/StudyBuddy.Web/StudyBuddy.Web.csproj src/StudyBuddy.Web/
RUN dotnet restore src/StudyBuddy.Web/StudyBuddy.Web.csproj

COPY src/ src/
RUN dotnet publish src/StudyBuddy.Web/StudyBuddy.Web.csproj -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
COPY --from=build /app/publish .

# Render assegna la porta con la variabile PORT: l'app la legge all'avvio.
EXPOSE 8080
ENTRYPOINT ["dotnet", "StudyBuddy.Web.dll"]
