Udemy: Neil Cummings

## How to build a microservices based app using .Net, NextJS, IdentityServer, RabbitMQ running on Docker and Kubernetes

Course Assets:

https://github.com/TryCatchLearn/Carsties-2025

## VS Code Config
Extensions used
```Code
bradlc.vscode-tailwindcss
ckolkman.vscode-postgres
dsznajder.es7-react-js-snippets
formulahendry.auto-close-tag
github.vscode-github-actions
mongodb.mongodb-vscode
ms-azuretools.vscode-docker
ms-dotnettools.csdevkit
ms-dotnettools.csharp
ms-dotnettools.vscode-dotnet-runtime
ms-dotnettools.vscodeintellicode-csharp
ms-kubernetes-tools.vscode-kubernetes-tools
patcx.vscode-nuget-gallery
PKief.material-icon-theme
redhat.vscode-yaml
zxh404.vscode-proto3
```
json settings
```json
{
"editor.fontSize": 17,
"terminal.integrated.fontSize": 17,
"files.autoSave": "afterDelay",
"explorer.compactFolders": false,
"editor.guides.bracketPairs": true,
"editor.autoClosingBrackets": "always",
"editor.autoClosingQuotes": "always",
"git.confirmSync": false,
"workbench.startupEditor": "none",
"workbench.iconTheme": "material-icon-theme",
"css.lint.unknownAtRules": "ignore",
"vs-kubernetes": {
"vs-kubernetes.minikube-show-information-expiration": "2024-01-13T07:11:28.636Z",
"disable-linters": ["resource-limits"]
},
}
```
![](images/image001.png)

Nachbildung von: https://www.christies.com/ 


# Code ausführen:
```bash
# Doker Compose: aus Verzeichnis CARSTIES
PS C:\BCS-NetxtJs\Carsties> docker compose up -d  

# Github  aus Verzeichnis CARSTIES
PS C:\BCS-NetxtJs\Carsties> git init
Initialized empty Git repository in C:/BCS-NetxtJs/Carsties/.git/

```

Erstellen mit VsCode
```Bash
# im Ordner Carties:
dotnet new sln
dotnet new webapi -o src/AuctionService
dotnet sln add src/AuctionService/
code .
```


# Migration
```bash
PS C:\BCS-NetxtJs\Carsties\src\auctionservice> dotnet tool list -g
Paket-ID      Version      Befehle
----------------------------------
PS C:\BCS-NetxtJs\Carsties\src\auctionservice> 
```
Wenn dotnet-ef nicht angezeigt istr, dann installieren:
```bash
dotnet tool install dotnet-ef -g

Sie können das Tool über den folgenden Befehl aufrufen: dotnet-ef
Das Tool "dotnet-ef" (Version 10.0.7) wurde erfolgreich installiert.
PS C:\BCS-NetxtJs\Carsties\src\auctionservice> 
```

Neue Migration:
```bash
dotnet ef migrations add "InitialCreate" -o Data/Migrations

Build started...
Build succeeded.
Done. To undo this action, use 'ef migrations remove'
```

. . . 
## docker-compose.yml für Postgres
```Docker
services:
  postgres:
    image: postgres
    environment:
      # POSTGRES_USER: auctionuser
      POSTGRES_PASSWORD: postgrespw
      # POSTGRES_DB: auctiondb
    ports:
      - "5432:5432"
    volumes:
      - pgdata:/var/lib/postgresql
volumes:
  pgdata:
```
### Docker compose ausführen im Verzeichnis Carsties
```bash
PS C:\BCS-NetxtJs\Carsties> docker compose up -d 

[+] up 19/19
 ✔ Image postgres:latest  Pulled                                                                                                                                  22.8s ✔ Network carsties_default      Created                                                                                                                                  0.1s ✔ Volume carsties_pgdata        Created                                                                                                                                  0.0s ✔ Container carsties-postgres-1 Started                                                                                                                                  5.0sPS C:\BCS-NetxtJs\Carsties> 
```
![](images/image002.png)

Log Files:
![](images/image003.png)

appsetings.Developement.json:
```Json
{
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Information"
      }
    },
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost:5432;User Id=postgres;Password=postgrespw;Database=auctions"
  }
}
```
Gehe wieder in das Verzeichniss: 
PS C:\BCS-NetxtJs\Carsties\src\auctionservice> und führe die fiolgende Migration aus:
```bash
PS C:\BCS-NetxtJs\Carsties\src\auctionservice> PS C:\BCS-NetxtJs\Carsties\src\AuctionService> dotnet ef database update
>> 
Build started...
Build succeeded.
info: Microsoft.EntityFrameworkCore.Database.Command[20101]
      Executed DbCommand (15ms) [Parameters=[], CommandType='Text', CommandTimeout='30']
      SELECT "MigrationId", "ProductVersion"
      FROM "__EFMigrationsHistory"
      ORDER BY "MigrationId";
info: Microsoft.EntityFrameworkCore.Database.Command[20101]
      Executed DbCommand (3ms) [Parameters=[], CommandType='Text', CommandTimeout='30']
      SELECT 1
info: Microsoft.EntityFrameworkCore.Database.Command[20101]
      Executed DbCommand (7ms) [Parameters=[], CommandType='Text', CommandTimeout='30']
      CREATE TABLE IF NOT EXISTS "__EFMigrationsHistory" (
          "MigrationId" character varying(150) NOT NULL,
          "ProductVersion" character varying(32) NOT NULL,
          CONSTRAINT "PK___EFMigrationsHistory" PRIMARY KEY ("MigrationId")
      );
info: Microsoft.EntityFrameworkCore.Migrations[20411]
      Acquiring an exclusive lock for migration application. See https://aka.ms/efcore-docs-migrations-lock for more information if this takes too long.
Acquiring an exclusive lock for migration application. See https://aka.ms/efcore-docs-migrations-lock for more information if this takes too long.
info: Microsoft.EntityFrameworkCore.Database.Command[20101]
      Executed DbCommand (1ms) [Parameters=[], CommandType='Text', CommandTimeout='30']
      LOCK TABLE "__EFMigrationsHistory" IN ACCESS EXCLUSIVE MODE
info: Microsoft.EntityFrameworkCore.Database.Command[20101]
      Executed DbCommand (1ms) [Parameters=[], CommandType='Text', CommandTimeout='30']
      SELECT "MigrationId", "ProductVersion"
      FROM "__EFMigrationsHistory"
      ORDER BY "MigrationId";
info: Microsoft.EntityFrameworkCore.Migrations[20405]
      No migrations were applied. The database is already up to date.
No migrations were applied. The database is already up to date.
Done.
```




