# Contributing

This repository is an independent Clean Architecture reference sample. Bug reports, documentation improvements, and focused code contributions are welcome.

1. Open an issue for substantial changes so the scope can be discussed.
2. Create a branch from `main` and keep the change focused.
3. Install the .NET 10 SDK and run `dotnet restore`, `dotnet build --configuration Release`, and `dotnet test --configuration Release`.
4. If changing the API or dependencies, verify `docker build -t payment-ledger-api .` as well.
5. Include tests for changed behavior, update the documentation, and describe verification in the pull request.

Use synthetic accounts and payment data only. Never commit keys, passwords, tokens, or client/employer code. Security concerns should follow [SECURITY.md](SECURITY.md), not public issues.
