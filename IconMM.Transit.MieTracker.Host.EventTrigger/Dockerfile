FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS base
USER $APP_UID
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["IconMM.Transit.MieTracker.Host.EventTrigger/IconMM.Transit.MieTracker.Host.EventTrigger.csproj", "IconMM.Transit.MieTracker.Host.EventTrigger/"]
RUN dotnet restore "IconMM.Transit.MieTracker.Host.EventTrigger/IconMM.Transit.MieTracker.Host.EventTrigger.csproj"
COPY . .
WORKDIR "/src/IconMM.Transit.MieTracker.Host.EventTrigger"
RUN dotnet build "./IconMM.Transit.MieTracker.Host.EventTrigger.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./IconMM.Transit.MieTracker.Host.EventTrigger.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "IconMM.Transit.MieTracker.Host.EventTrigger.dll"]
