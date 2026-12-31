FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src
COPY AutoRent/AutoRent.Model/AutoRent.Model.csproj AutoRent/AutoRent.Model/
COPY AutoRent/AutoRent.Common.Services/AutoRent.Common.Services.csproj AutoRent/AutoRent.Common.Services/
COPY AutoRent/AutoRent.Services/AutoRent.Services.csproj AutoRent/AutoRent.Services/
COPY AutoRent/AutoRent.Worker/AutoRent.Worker.csproj AutoRent/AutoRent.Worker/
RUN dotnet restore AutoRent/AutoRent.Worker/AutoRent.Worker.csproj
COPY AutoRent/AutoRent.Model/ AutoRent/AutoRent.Model/
COPY AutoRent/AutoRent.Common.Services/ AutoRent/AutoRent.Common.Services/
COPY AutoRent/AutoRent.Services/ AutoRent/AutoRent.Services/
COPY AutoRent/AutoRent.Worker/ AutoRent/AutoRent.Worker/
RUN dotnet publish AutoRent/AutoRent.Worker/AutoRent.Worker.csproj -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/runtime:9.0
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "AutoRent.Worker.dll"]
