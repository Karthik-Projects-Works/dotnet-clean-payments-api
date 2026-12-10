FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY PaymentLedger.sln .
COPY src/PaymentLedger.Domain/PaymentLedger.Domain.csproj src/PaymentLedger.Domain/
COPY src/PaymentLedger.Application/PaymentLedger.Application.csproj src/PaymentLedger.Application/
COPY src/PaymentLedger.Infrastructure/PaymentLedger.Infrastructure.csproj src/PaymentLedger.Infrastructure/
COPY src/PaymentLedger.Api/PaymentLedger.Api.csproj src/PaymentLedger.Api/
COPY tests/PaymentLedger.UnitTests/PaymentLedger.UnitTests.csproj tests/PaymentLedger.UnitTests/
RUN dotnet restore

COPY . .
RUN dotnet publish src/PaymentLedger.Api/PaymentLedger.Api.csproj -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app
EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "PaymentLedger.Api.dll"]
