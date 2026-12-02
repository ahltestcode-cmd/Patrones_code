cd agenda-python
python -m pytest -q
cd ..
cd agenda-csharp
dotnet run -- --probar
cd ..
dotnet test agenda-csharp.tests
