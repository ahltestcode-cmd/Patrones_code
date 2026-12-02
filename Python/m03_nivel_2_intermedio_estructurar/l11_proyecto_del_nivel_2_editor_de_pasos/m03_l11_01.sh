cd editor-documentos\python
python main.py
python -m pytest -q
cd ..\csharp
dotnet test EditorDocumentos.Tests
dotnet run
dotnet run -- pruebas
