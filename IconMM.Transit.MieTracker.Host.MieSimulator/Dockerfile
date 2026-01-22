FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS base
USER $APP_UID
WORKDIR /app
EXPOSE 8080
EXPOSE 8081
EXPOSE 4047

FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["IconMM.Transit.MieTracker.MieSimulator/IconMM.Transit.MieTracker.MieSimulator.csproj", "IconMM.Transit.MieTracker.MieSimulator/"]
RUN dotnet restore "IconMM.Transit.MieTracker.MieSimulator/IconMM.Transit.MieTracker.MieSimulator.csproj"
COPY . .
WORKDIR "/src/IconMM.Transit.MieTracker.MieSimulator"
RUN dotnet build "./IconMM.Transit.MieTracker.MieSimulator.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./IconMM.Transit.MieTracker.MieSimulator.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "IconMM.Transit.MieTracker.MieSimulator.dll"]
