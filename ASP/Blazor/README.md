# Blazor / Academy (P_421)

- `Blazor/` - `cd Blazor` и `dotnet run`, база не нужна.
- `Academy/` - нужен SQL Server: скрипты `Academy/Database/create_academy.sql` и `sp_InsertSchedule.sql`, затем `cd Academy` и `dotnet run`. Строка подключения - переменная `ConnectionStrings__AcademyContext`.
- Пароль для сайтов - переменная `SITE_PASSWORD`.
