# Blazor / Academy (P_421)

Два проекта ASP.NET Core 8 (Blazor Server).

- `Blazor/` - Numerics, Power, Fibonacci. База не нужна.
- `Academy/` - студенты, группы, направления, дисциплины, преподаватели, расписание. Нужен SQL Server.

## Blazor

```bash
cd Blazor
dotnet run
```

## Academy

1. Создать базу `P_421_Academy` и данные:

   ```bash
   sqlcmd -S localhost\SQLEXPRESS -E -i Academy/Database/create_academy.sql
   sqlcmd -S localhost\SQLEXPRESS -E -i Academy/Database/sp_InsertSchedule.sql
   ```

2. Если сервер у вас другой, задайте строку подключения (по умолчанию в `appsettings.json` стоит `DESKTOP-QHG18FL\SQLEXPRESS`):

   ```powershell
   $env:ConnectionStrings__AcademyContext = "Data Source=localhost\SQLEXPRESS;Initial Catalog=P_421_Academy;Integrated Security=True;Encrypt=True;Trust Server Certificate=True"
   ```

3. Запустить:

   ```bash
   cd Academy
   dotnet run
   ```

`sp_InsertSchedule` нужна для страницы расписания (`/lessons/create`). В репозитории преподавателя её нет, поэтому она написана по схеме из `create_academy.sql`.
