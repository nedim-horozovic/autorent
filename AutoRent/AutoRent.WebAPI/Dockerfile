FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src
COPY AutoRent/AutoRent.Model/AutoRent.Model.csproj AutoRent/AutoRent.Model/
COPY AutoRent/AutoRent.Common.Services/AutoRent.Common.Services.csproj AutoRent/AutoRent.Common.Services/
COPY AutoRent/AutoRent.Services/AutoRent.Services.csproj AutoRent/AutoRent.Services/
COPY AutoRent/AutoRent.WebAPI/AutoRent.WebAPI.csproj AutoRent/AutoRent.WebAPI/
RUN dotnet restore AutoRent/AutoRent.WebAPI/AutoRent.WebAPI.csproj
COPY AutoRent/AutoRent.Model/ AutoRent/AutoRent.Model/
COPY AutoRent/AutoRent.Common.Services/ AutoRent/AutoRent.Common.Services/
COPY AutoRent/AutoRent.Services/ AutoRent/AutoRent.Services/
COPY AutoRent/AutoRent.WebAPI/ AutoRent/AutoRent.WebAPI/
RUN dotnet publish AutoRent/AutoRent.WebAPI/AutoRent.WebAPI.csproj -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:9.0
WORKDIR /app
COPY --from=build /app/publish .
ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080
ENTRYPOINT ["dotnet", "AutoRent.WebAPI.dll"]
