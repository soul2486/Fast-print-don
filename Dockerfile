# Image pour Render (offre gratuite : 512 Mo de RAM).
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY . .
RUN dotnet publish src/ImpressionsEcole.Api/ImpressionsEcole.Api.csproj -c Release -o /app

FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=build /app .
# Mode « serveur à faible mémoire » : adapté à 512 Mo.
ENV DOTNET_GCHeapHardLimitPercent=70 \
    DOTNET_gcServer=0
USER app
ENTRYPOINT ["dotnet", "ImpressionsEcole.Api.dll"]
