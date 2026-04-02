FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY ["src/AssetBorrowingSystem.Api/AssetBorrowingSystem.Api.csproj", "src/AssetBorrowingSystem.Api/"]
COPY ["src/AssetBorrowingSystem.Application/AssetBorrowingSystem.Application.csproj", "src/AssetBorrowingSystem.Application/"]
COPY ["src/AssetBorrowingSystem.Domain/AssetBorrowingSystem.Domain.csproj", "src/AssetBorrowingSystem.Domain/"]
COPY ["src/AssetBorrowingSystem.Infrastructure/AssetBorrowingSystem.Infrastructure.csproj", "src/AssetBorrowingSystem.Infrastructure/"]
RUN dotnet restore "src/AssetBorrowingSystem.Api/AssetBorrowingSystem.Api.csproj"

COPY src/ .
WORKDIR "/src/AssetBorrowingSystem.Api"
RUN dotnet build "AssetBorrowingSystem.Api.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "AssetBorrowingSystem.Api.csproj" -c Release -o /app/publish

# Build React UI
FROM node:22-alpine AS ui-build
WORKDIR /ui
COPY frontend/package.json frontend/package-lock.json* ./
RUN npm install
COPY frontend/ ./
RUN npm run build

# Final Stage
FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
# Copy UI dist to wwwroot of the API
COPY --from=ui-build /ui/dist ./wwwroot
ENTRYPOINT ["dotnet", "AssetBorrowingSystem.Api.dll"]
