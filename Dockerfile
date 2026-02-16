# Je déclare l'image sur laquelle je me base pour créer mon image
# Je lui donnes un alias -> base
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS base

# je veux que toutes les commandes soient executées dans le dossier /app
WORKDIR /app
# J'expose le port 5184 (les ports nécéssaire à mon application)
ENV ASPNETCORE_ENVIRONMENT=Development
EXPOSE 5184


# je crée une étape de build depuis l'image de dotnet sdk.
# je la nomme build
# ici celà me permet de faire en sorte d'avoir une image de déploiement clean
# qui ne contient pas les sources de l'application (celles-ci seront contenues dans
# le build mais pas dans le base).
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# supersecuremvc/appsettings.json
# COPY [SOURCE_LOCAL, DEST_CONTAINER]
COPY ["supersecuremvc/supersecuremvc.csproj", "supersecuremvc/"]
# j'exécute la commande donet, pour restauré le projet
RUN dotnet restore "supersecuremvc/supersecuremvc.csproj"
# COPY tous les ficher dans le local vers le container (/src/)
COPY . .
ENV ASPNETCORE_ENVIRONMENT=Development
# je build le projet dotnet après avoir copié les sources.
RUN dotnet build "supersecuremvc/supersecuremvc.csproj" -c Debug -o /app/build

# depuis l'image build, je crée une nouvelle étape publish
# qui me servira à publier mes sources.
FROM build AS publish
ENV ASPNETCORE_ENVIRONMENT=Development
# je lance la commande dotnet plublish
RUN dotnet publish "supersecuremvc/supersecuremvc.csproj" -c Debug  -o /app/publish /p:UseAppHost=false

# depuis l'image "base"
FROM base AS final
# je me positionne dans WORKDIR
WORKDIR /app
# Je copie le /app/publish de l'image publish (--from=publish) vers le /app
COPY --from=publish /app/publish .
# exemple de copie de datas dans le container
COPY ./supersecuremvc/Data ./Data
COPY ./supersecuremvc/wwwroot ./wwwroot

ENV ASPNETCORE_ENVIRONMENT=Development
RUN apt update && apt install -y nodejs
RUN apt clean

# executer la commande "dotnet supersecuremvc.dll" pour lancer le serveur.
ENTRYPOINT ["dotnet", "supersecuremvc.dll"]

#FROM mcr.microsoft.com/dotnet/sdk:8.0
#
#WORKDIR /app
#
#COPY . .
#
#EXPOSE 5184
#
#RUN apt update && apt install -y nodejs
#
#WORKDIR /app/supersecuremvc
#
## dotnet restore && dotnet watch run -e RESTART_PROMPT=never
#ENTRYPOINT ["dotnet", "run"]
