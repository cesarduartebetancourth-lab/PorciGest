
# Etapa 1: construir la aplicación
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY ["PorciGest.csproj", "./"]
RUN dotnet restore "PorciGest.csproj"

COPY . .
RUN dotnet publish "PorciGest.csproj" -c Release -o /app/publish

# Etapa 2: ejecutar la aplicación
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app

COPY --from=build /app/publish .

ENV ASPNETCORE_URLS=http://+:10000

EXPOSE 10000

ENTRYPOINT ["dotnet", "PorciGest.dll"]
