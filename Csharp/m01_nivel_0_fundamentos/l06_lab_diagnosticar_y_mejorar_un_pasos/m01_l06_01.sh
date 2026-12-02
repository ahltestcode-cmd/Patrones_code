cd python
python facturas.py
python -m pytest -q
cd ../csharp
dotnet run --project Facturas.csproj
dotnet test Tests/Tests.csproj
