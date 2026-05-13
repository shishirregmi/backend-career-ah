FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY src/backend/Directory.Build.props src/backend/
COPY src/backend/JobPortal.sln src/backend/
COPY src/backend/JobPortal.Api/JobPortal.Api.csproj src/backend/JobPortal.Api/
COPY src/backend/JobPortal.Application/JobPortal.Application.csproj src/backend/JobPortal.Application/
COPY src/backend/JobPortal.Data/JobPortal.Data.csproj src/backend/JobPortal.Data/
COPY src/backend/JobPortal.Services/JobPortal.Services.csproj src/backend/JobPortal.Services/
RUN dotnet restore src/backend/JobPortal.Api/JobPortal.Api.csproj

COPY src/backend/. src/backend/
RUN dotnet publish src/backend/JobPortal.Api/JobPortal.Api.csproj -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app

ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080

COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "JobPortal.Api.dll"]
