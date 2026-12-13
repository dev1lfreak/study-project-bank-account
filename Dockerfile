FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /source
COPY Directory.Build.props Directory.Packages.props ./
COPY src/BankAccount.Api/BankAccount.Api.csproj src/BankAccount.Api/
COPY src/BankAccount.Application/BankAccount.Application.csproj src/BankAccount.Application/
COPY src/BankAccount.Infrastructure/BankAccount.Infrastructure.csproj src/BankAccount.Infrastructure/
RUN ["dotnet", "restore", "src/BankAccount.Api/BankAccount.Api.csproj"]

COPY .editorconfig ./
COPY src/ src/
RUN ["dotnet", "publish", "src/BankAccount.Api/BankAccount.Api.csproj", "-c", "Release", "--no-restore", "-o", "/app", "/p:UseAppHost=false"]

FROM mcr.microsoft.com/dotnet/aspnet:8.0-alpine AS runtime
WORKDIR /app
COPY --from=build /app/ ./
USER $APP_UID
EXPOSE 8080
ENTRYPOINT ["dotnet", "BankAccount.Api.dll"]
