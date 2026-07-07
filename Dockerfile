FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["PeloPicoData.API/PeloPicoData.API.csproj", "PeloPicoData.API/"]
COPY ["PeloPicoData.Core/PeloPicoData.Core.csproj", "PeloPicoData.Core/"]
COPY ["PeloPicoData.Logica/PeloPicoData.Logica.csproj", "PeloPicoData.Logica/"]
COPY ["PeloPicoData.Persistencia/PeloPicoData.Persistencia.csproj", "PeloPicoData.Persistencia/"]
RUN dotnet restore "PeloPicoData.API/PeloPicoData.API.csproj"
COPY . .
WORKDIR "/src/PeloPicoData.API"
RUN dotnet build "PeloPicoData.API.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "PeloPicoData.API.csproj" -c Release -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
EXPOSE 8080
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "PeloPicoData.API.dll"]