# Regression tests

From the repository root, using .NET 10 and Node.js 24:
- `dotnet build -c Release`
- `dotnet run --project Tests/ContractTests.csproj -c Release`
- `npm ci --prefix Tests`
- `npm test --prefix Tests`

These tests simulate HSS registration and browser DOM/API responses. They do not replace validation on Jellyfin 12.4 with HSS 3.0.4.0.
