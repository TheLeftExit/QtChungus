#!/usr/bin/bash
set -e
dotnet clean ./src/QtChungus.Demo/QtChungus.Demo.csproj
dotnet build ./src/QtChungus.Demo/QtChungus.Demo.csproj -v:diag
echo "Launching DEBUG"
dotnet run --project ./src/QtChungus.Demo/QtChungus.Demo.csproj
dotnet publish ./src/QtChungus.Demo/QtChungus.Demo.csproj -o ./bin
echo "Launching RELEASE"
./bin/QtChungus.Demo
rm -rf ./bin