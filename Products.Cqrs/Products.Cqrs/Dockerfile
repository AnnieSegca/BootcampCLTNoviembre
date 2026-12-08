# Etapa 1: restaura dependencias y publica la API.
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Se copian primero los archivos de proyecto para aprovechar la cache de Docker.
COPY ["Directory.Build.props", "."]
COPY ["Directory.Packages.props", "."]
COPY ["src/Products.Cqrs.Domain/Products.Cqrs.Domain.csproj", "src/Products.Cqrs.Domain/"]
COPY ["src/Products.Cqrs.Application/Products.Cqrs.Application.csproj", "src/Products.Cqrs.Application/"]
COPY ["src/Products.Cqrs.Infraestructure/Products.Cqrs.Infraestructure.csproj", "src/Products.Cqrs.Infraestructure/"]
COPY ["src/Products.Cqrs.Api/Products.Cqrs.Api.csproj", "src/Products.Cqrs.Api/"]

RUN dotnet restore "src/Products.Cqrs.Api/Products.Cqrs.Api.csproj"

# Se copia el codigo fuente despues del restore para reutilizar esa capa mientras
# no cambien los archivos de proyecto o las versiones de los paquetes.
COPY . .

RUN dotnet publish "src/Products.Cqrs.Api/Products.Cqrs.Api.csproj" \
    --configuration Release \
    --output /app/publish \
    --no-restore \
    /p:UseAppHost=false

# Etapa 2: imagen final. Solo contiene el runtime y los archivos publicados.
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app

ENV ASPNETCORE_HTTP_PORTS=9090
EXPOSE 9090

COPY --from=build /app/publish .

# Usuario sin privilegios incluido en las imagenes oficiales de .NET.
USER $APP_UID

ENTRYPOINT ["dotnet", "Products.Cqrs.Api.dll"]
