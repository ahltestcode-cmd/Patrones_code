cd python
python -m venv .venv
./.venv/Scripts/Activate.ps1
pip install pytest
python main.py
python -m pytest -q
cd ../csharp
dotnet run --project Notificaciones
dotnet test Notificaciones.Tests
