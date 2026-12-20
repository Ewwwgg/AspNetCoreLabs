# AspNetCoreLabs

Навчальні лабораторні IT STEP з ASP.NET Core: п’ять незалежних застосунків в одному рішенні. Інтерфейси та інструкції українською. Призначено для локальної демонстрації, не для публічного розгортання.

| Проєкт | Що демонструє | Локальна адреса |
|---|---|---|
| MyEmptyApp | Маршрути, JSON echo, middleware, CORS, калькулятор | http://localhost:5171/calculator |
| LibraryManagement | DI, життєві цикли сервісів, CRUD у пам’яті | http://localhost:5172 |
| CustomersMvc | MVC, Razor Views, CRUD, EF Core та SQL Server | http://localhost:5173 |
| RazorContacts | Razor Pages, форма й CRUD контактів, авторизація, layouts | http://localhost:5174 |
| MoviesApi | REST, Swagger, EF Core Code First та SQL Server | http://localhost:5175/swagger |

Для здачі див. [SUBMISSION.md](SUBMISSION.md), для Razor Pages — [інструкцію користувача](docs/razor-pages.md).

## Запуск

Встановіть SDK .NET 8 для сумісності з методичкою. Для нових виробничих застосунків використовуйте підтримувану версію .NET. Щоб одержати всі етапи, виконайте `git clone https://github.com/Ewwwgg/AspNetCoreLabs.git` і `git fetch --tags`.

```sh
dotnet restore
dotnet build -c Release
dotnet test -c Release --no-build
dotnet run --project MyEmptyApp -- --urls http://localhost:5171
dotnet run --project LibraryManagement -- --urls http://localhost:5172
dotnet run --project LibraryManagement -- --demo
```

Для CORS додайте власні точні джерела в конфігурацію MyEmptyApp; без налаштувань діє обмежений список з демонстраційними локальними адресами. Для бібліотеки перезапуск відновлює демонстраційний стан у пам’яті. Для RazorContacts задайте `Contacts__AdminPassword` локально та запустіть `dotnet run --project RazorContacts -- --urls http://localhost:5174`. Контакти зберігаються в локальному JSON; режим навчальний і розрахований на один процес.

### SQL Server і Swagger

Для CustomersMvc і MoviesApi потрібен справжній Microsoft SQL Server. Використайте дві окремі бази, `CustomersLab` і `MoviesLab`. У кожному терміналі встановіть змінну **ConnectionStrings__Lab** зі своїм рядком підключення: вкажіть відповідну базу, дозвіл на створення/міграції (лише для локальної демонстрації) та шифрування з довіреним сертифікатом. Не записуйте рядок у репозиторій.

```sh
# У терміналі з ConnectionStrings__Lab для CustomersLab:
dotnet run --project CustomersMvc -- --urls http://localhost:5173
# В іншому терміналі, з ConnectionStrings__Lab для MoviesLab:
dotnet tool restore
dotnet run --project MoviesApi -- --migrate
ASPNETCORE_ENVIRONMENT=Development dotnet run --project MoviesApi -- --urls http://localhost:5175
python3 scripts/check-movies.py http://localhost:5175
```

Swagger активний лише в Development. У PowerShell задайте режим командою `$env:ASPNETCORE_ENVIRONMENT = 'Development'` перед запуском. MoviesApi має стартову міграцію; CustomersMvc мігрує навчальну БД при запуску. У не-локальних середовищах використовуйте окремого користувача для міграцій і користувача з мінімальними правами для самого API.

Документація: [EF Core: міграції](https://learn.microsoft.com/ef/core/managing-schemas/migrations/), [Swagger для ASP.NET Core 8](https://learn.microsoft.com/aspnet/core/tutorials/getting-started-with-swashbuckle?view=aspnetcore-8.0).
