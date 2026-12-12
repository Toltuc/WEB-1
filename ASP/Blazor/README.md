# Blazor / Academy - учебные проекты (P_421)

Два проекта ASP.NET Core 8 (Blazor Server):

| Проект | Что внутри |
|---|---|
| `Blazor/` | Numerics (Dec2Bin, Dec2Hex, Bin2Dec, Hex2Dec), Power, Fibonacci, Factorial, Crypto |
| `Academy/` | Студенты, группы, направления, дисциплины, преподаватели, расписание |

## Требования

- .NET SDK 8.0
- SQL Server (Express / LocalDB) - нужен только для `Academy/`

## Запуск `Blazor/`

```bash
cd Blazor
dotnet run
```

База не нужна. Адрес и порт выведет `dotnet run` (или см. `Properties/launchSettings.json`).

## Запуск `Academy/`

1. Создать базу и тестовые данные. Скрипт `Academy/Database/create_academy.sql` создаёт базу `P_421_Academy`:

   ```bash
   sqlcmd -S localhost\SQLEXPRESS -E -i Academy/Database/create_academy.sql
   ```

2. Указать строку подключения. В `Academy/appsettings.json` по умолчанию стоит сервер `DESKTOP-QHG18FL\SQLEXPRESS` - на своей машине задайте переменную окружения, файл менять не нужно:

   ```bash
   set ConnectionStrings__AcademyContext=Data Source=localhost\SQLEXPRESS;Initial Catalog=P_421_Academy;Integrated Security=True;Encrypt=True;Trust Server Certificate=True
   ```

   В PowerShell: `$env:ConnectionStrings__AcademyContext = "..."`.

3. Запустить:

   ```bash
   cd Academy
   dotnet run
   ```

### Хранимая процедура `sp_InsertSchedule`

Страница выставления расписания (`/lessons/create`) вызывает процедуру `sp_InsertSchedule`. Она **не входит** в `create_academy.sql`. Её определение лежит в `Academy/Database/sp_InsertSchedule.sql`; выполнить его после скрипта создания базы:

```bash
sqlcmd -S localhost\SQLEXPRESS -E -i Academy/Database/sp_InsertSchedule.sql
```

Процедура написана по схеме из `create_academy.sql` и по вызову из `Create.razor`: в репозитории преподавателя [P_421_ASP](https://github.com/okovtun/P_421_ASP) её определения нет. Без неё остальные страницы работают, а выставление расписания - нет.

## Структура

- `Academy/Models` - модели EF Core
- `Academy/Components/Pages` - страницы по разделам (`StudentPages`, `GroupPages`, `DisciplinePages`, `LessonPages` и т.д.)
- `Academy/Database/create_academy.sql` - схема и тестовые данные
- `Blazor/Components/Pages/Numerics` - перевод систем счисления (общий компонент `NumericConverter`)
