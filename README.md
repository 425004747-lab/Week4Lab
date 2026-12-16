# Week 4 - Queue Management System with CRUD

Needs Windows, .NET 8 SDK and SQL Server Express LocalDB.

Run: `dotnet run` in this folder (or open the .csproj in Visual Studio and press F5).

Connection failure test (PowerShell):

    $env:LAB_DB="Server=(localdb)\NoSuchInstance;Database=Week4Lab;Integrated Security=true;Connect Timeout=5"
    dotnet run
    Remove-Item Env:LAB_DB
