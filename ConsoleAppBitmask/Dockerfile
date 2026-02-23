FROM mcr.microsoft.com/dotnet/runtime:10.0 AS base
USER $APP_UID
WORKDIR /app

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["ConsoleAppBitmask/ConsoleAppBitmask.csproj", "ConsoleAppBitmask/"]
RUN dotnet restore "ConsoleAppBitmask/ConsoleAppBitmask.csproj"
COPY . .
WORKDIR "/src/ConsoleAppBitmask"
RUN dotnet build "./ConsoleAppBitmask.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./ConsoleAppBitmask.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "ConsoleAppBitmask.dll"]
