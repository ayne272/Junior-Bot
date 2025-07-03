#See https://aka.ms/customizecontainer to learn how to customize your debug container and how Visual Studio uses this Dockerfile to build your images for faster debugging.

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
USER app
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["Junior.Api/Junior.Api.csproj", "Junior.Api/"]
COPY ["Junior.Application/Junior.Application.csproj", "Junior.Application/"]
COPY ["Junior.Domain/Junior.Domain.csproj", "Junior.Domain/"]
COPY ["Junior.Infrastructure/Junior.Infrastructure.csproj", "Junior.Infrastructure/"]
RUN dotnet restore "./Junior.Api/Junior.Api.csproj"
COPY . .
WORKDIR "/src/Junior.Api"
RUN dotnet build "./Junior.Api.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./Junior.Api.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "Junior.Api.dll"]