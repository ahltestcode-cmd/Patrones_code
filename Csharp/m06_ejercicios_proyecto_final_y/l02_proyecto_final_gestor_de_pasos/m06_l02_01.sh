cd gestor-tareas/python
python -m gestor.main
python -m pytest -q
cd ../csharp
dotnet run --project Gestor
dotnet test Gestor.Tests
