cd rediseno-pedidos\python
python -m venv .venv
..\python\.venv\Scripts\Activate.ps1
pip install pytest
pytest -q
python main.py
cd ..\csharp
dotnet run -- pruebas
dotnet run
