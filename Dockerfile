# Build stage
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY telegram-cli-bot.csproj .
RUN dotnet restore

COPY Program.cs .
COPY CommandModule.cs .
COPY Commands/ Commands/
RUN dotnet publish -c Release -o /app/publish

# Runtime stage
FROM mcr.microsoft.com/dotnet/runtime:10.0 AS runtime
WORKDIR /app

COPY --from=build /app/publish .

ENTRYPOINT ["dotnet", "telegram-cli-bot.dll"]
