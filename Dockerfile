FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY Demo.OrderProcessing.sln .
COPY src/Demo.OrderProcessing.Domain/Demo.OrderProcessing.Domain.csproj src/Demo.OrderProcessing.Domain/
COPY src/Demo.OrderProcessing.Application/Demo.OrderProcessing.Application.csproj src/Demo.OrderProcessing.Application/
COPY src/Demo.OrderProcessing.Infrastructure/Demo.OrderProcessing.Infrastructure.csproj src/Demo.OrderProcessing.Infrastructure/
COPY src/Demo.OrderProcessing.Api/Demo.OrderProcessing.Api.csproj src/Demo.OrderProcessing.Api/
COPY tests/Demo.OrderProcessing.UnitTests/Demo.OrderProcessing.UnitTests.csproj tests/Demo.OrderProcessing.UnitTests/

RUN dotnet restore

COPY . .

RUN dotnet publish src/Demo.OrderProcessing.Api/Demo.OrderProcessing.Api.csproj -c Release -o /app/publish --no-restore

FROM base AS final
WORKDIR /app
RUN apt-get update && apt-get install -y --no-install-recommends curl && rm -rf /var/lib/apt/lists/*
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "Demo.OrderProcessing.Api.dll"]
