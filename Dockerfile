# ---------- Étape 1 : compilation ----------
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /source

# Copier d'abord les .csproj pour profiter du cache Docker lors du restore
COPY src/API_Produits/API_Produits.csproj src/API_Produits/
RUN dotnet restore src/API_Produits/API_Produits.csproj

# Copier le reste du code et publier
COPY src/ src/
RUN dotnet publish src/API_Produits/API_Produits.csproj -c Release -o /app/publish --no-restore

# ---------- Étape 2 : exécution ----------
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app

# Version de l'image (fournie par le pipeline, "dev" par défaut)
ARG APP_VERSION=dev
ENV APP_VERSION=$APP_VERSION

# L'API écoute sur le port 8080 dans le conteneur
ENV ASPNETCORE_HTTP_PORTS=8080
EXPOSE 8080

COPY --from=build /app/publish .

# Utilisateur non-root fourni par l'image Microsoft
USER app

ENTRYPOINT ["dotnet", "API_Produits.dll"]
