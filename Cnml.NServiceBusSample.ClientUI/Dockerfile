# See https://aka.ms/customizecontainer to learn how to customize your debug container and how Visual Studio uses this Dockerfile to build your images for faster debugging.

# This stage is used when running from VS in fast mode (Default for Debug configuration)
FROM mcr.microsoft.com/dotnet/aspnet:9.0-alpine AS base
USER $APP_UID
WORKDIR /app
EXPOSE 8080


# This stage is used to build the service project
FROM mcr.microsoft.com/dotnet/sdk:9.0-alpine AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["Directory.Packages.props", "."]
COPY ["Directory.Build.props", "."]
COPY ["Cnml.NServiceBusSample.ClientUI/Cnml.NServiceBusSample.ClientUI.csproj", "Cnml.NServiceBusSample.ClientUI/"]
COPY ["Cnml.NServiceBusSample.Messages/Cnml.NServiceBusSample.Messages.csproj", "Cnml.NServiceBusSample.Messages/"]
RUN dotnet restore "./Cnml.NServiceBusSample.ClientUI/Cnml.NServiceBusSample.ClientUI.csproj"
COPY . .
WORKDIR "/src/Cnml.NServiceBusSample.ClientUI"
RUN dotnet build "./Cnml.NServiceBusSample.ClientUI.csproj" -c $BUILD_CONFIGURATION -o /app/build

# This stage is used to publish the service project to be copied to the final stage
FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./Cnml.NServiceBusSample.ClientUI.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

# This stage is used in production or when running from VS in regular mode (Default when not using the Debug configuration)
FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "Cnml.NServiceBusSample.ClientUI.dll"]
HEALTHCHECK --start-period=30s \
  CMD wget -q --spider http://127.0.0.1:8080/healthz || exit 1
