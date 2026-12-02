cd python
python main.py
pytest -q
cd ../csharp
dotnet run
cd ..
dotnet test csharp.tests
