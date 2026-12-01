# CrossApp

Наскрізний проєкт з крос-платформного програмування.

## Предметна область

**Бібліотека**

### Сутності

- Book — книга
- BookCopy — примірник книги
- Reader — читач
- Loan — видача книги

### Призначення

Застосунок призначений для обліку видач примірників книг читачам і їх повернень.

## Структура рішення

```text
CrossApp/
├── CrossApp.sln
├── README.md
├── .gitignore
├── src/
│   ├── Core/
│   │   ├── Core.csproj
│   │   └── EnvironmentInfo.cs
│   ├── Cli/
│   │   ├── Cli.csproj
│   │   └── Program.cs
│   └── Api/
│       ├── Api.csproj
│       ├── Program.cs
│       ├── Properties/
│       │   └── launchSettings.json
│       ├── Contracts/
│       │   └── BookContracts.cs
│       └── Endpoints/
│           └── BookEndpoints.cs
└── tests/
    └── Core.Tests/
        └── Core.Tests.csproj
```

### Домовленість про каталоги в Core (план на семестр):
- Core/Dto/ — record-типи формату даних (тиждень 3).
- Core/Domain/ — сутності з поведінкою та інваріантами (тиждень 4).
- Core/Storage/ — реалізації сховищ (тиждень 5).

## Запуск

Для збірки проєкту:

```bash
dotnet build
dotnet run --project src/Cli
```

## Публікація та порівняння режимів

Проєкт було опубліковано у self-contained та framework-dependent режимах.

| RID | Режим | Розмір publish | Потрібен runtime |
|---|---|---:|:---:|
| win-x64 | self-contained | 77.04 MB | Ні |
| win-x64 | framework-dependent | 0.20 MB | Так (.NET) |
| linux-x64 | self-contained | 78.83 MB | Ні |

### Пояснення режимів (різниця)

- **Self-contained**: застосунок публікується разом із вбудованою копією .NET Runtime. Він займає значно більше місця (~77-78 MB), але може працювати на цільовому комп'ютері без попередньо встановленого .NET.
- **Framework-dependent**: застосунок містить виключно ваш код та залежності. Займає мінімум місця (~0.20 MB), але вимагає, щоб на комп'ютері користувача був встановлений сумісний .NET Runtime.

Команди публікації:

```bash
dotnet publish src/Cli -c Release -r win-x64 --self-contained true
dotnet publish src/Cli -c Release -r linux-x64 --self-contained true
dotnet publish src/Cli -c Release -r win-x64 --self-contained false
```

## Лабораторна робота 4: Доменна модель
**Перелік реалізованих інваріантів:**
1. **Рядковий ключ не порожній:** Id, ISBN та ідентифікатор читача є обов'язковими при створенні. Викидає `ArgumentException` у фабричних методах.
2. **Захист від подвійної видачі:** Неможливо видати примірник, який уже виданий (перевірка стану `IsIssued`). Викидає `InvalidOperationException` у методі `BookCopy.Issue()`.
3. **Захист від подвійного закриття:** Неможливо закрити видачу, яка вже має дату повернення. Викидає `InvalidOperationException` у методі `Loan.Close()`.
4. **Хронологія дат:** Дата повернення не може бути раніше дати видачі. Викидає `ArgumentOutOfRangeException` у методі `Loan.Close()`.

## Лабораторна робота 5: Сервісний шар та сховища
- **Інтерфейс сховища:** `IBookStore` (`src/Core/Abstractions/IBookStore.cs`)
- **Реалізації сховища:** `InMemoryBookStore` та `FileBookStore`
- **Сервіс:** `LendingService` (`src/Core/Services/LendingService.cs`)

## Лабораторна робота 7: Звіти та LINQ

### Відкладене виконання (Крок 3)
У демо-блоці `query = sourceList.Where(...)` запит лише описує логіку фільтрації, але не виконується відразу. Виклик `query.Count()` ітерує джерело та повертає результат. Оскільки джерело було змінено (додано нову книгу `tmp00001`), повторний виклик `Count()` заново виконав ітерацію по оновленому списку, тому повернув більше число. `ToList()` матеріалізує запит, перетворюючи його на знімок, на який подальші зміни списку вже не впливають.

## Лабораторна робота 8: Async, Exceptions, Tests
1. Проєкт покрито unit-тестами з використанням xUnit. Для запуску використовуйте `dotnet test`. Усі 6 тестів (інваріанти, події, звіти, скасування, тимчасові файли) виконуються успішно.
2. Механізм кооперативного скасування перевіряється командою `dotnet run --project src/Cli -- import`. Натискання `Ctrl+C` під час процесу генерує `OperationCanceledException` і коректно виводить "Імпорт скасовано".

## Лабораторна робота 10: Minimal API (CRUD, валідація, OpenAPI / Scalar)

### Запуск API та документація
За замовчуванням API запускається на порту **`http://localhost:5080`** (зафіксовано у `src/Api/Properties/launchSettings.json`).

```bash
dotnet run --project src/Api --urls http://localhost:5080
```

У середовищі `Development` автоматично підключаються:
- **OpenAPI-специфікація:** `http://localhost:5080/openapi/v1.json`
- **Scalar UI (інтерактивна документація):** `http://localhost:5080/scalar/v1`

### Маршрути API (`/api/books`)

| Метод | Маршрут | Опис | Коди відповідей |
| :--- | :--- | :--- | :--- |
| `GET` | `/api/books` | Отримати список книг (опційно `?author=...`) | `200 OK` |
| `GET` | `/api/books/{id}` | Отримати книгу за ідентифікатором | `200 OK`, `404 Not Found` |
| `POST` | `/api/books` | Створити нову книгу | `201 Created`, `400 Bad Request` |
| `PUT` | `/api/books/{id}` | Повністю оновити дані книги | `200 OK`, `400 Bad Request`, `404 Not Found` |
| `DELETE` | `/api/books/{id}` | Видалити книгу за ідентифікатором | `204 No Content`, `404 Not Found` |

### Приклади перевірки через `curl`

```bash
# 1. Створення книги (201 Created + заголовок Location)
curl -i -X POST http://localhost:5080/api/books \
  -H "Content-Type: application/json" \
  -d '{"isbn":"978-966-01","title":"Кобзар","author":"Тарас Шевченко","year":2020,"copies":5}'

# 2. Помилка валідації (400 Bad Request у форматі ValidationProblemDetails)
curl -i -X POST http://localhost:5080/api/books \
  -H "Content-Type: application/json" \
  -d '{"isbn":"","title":"","author":"","year":1000,"copies":0}'

# 3. Отримання списку книг (200 OK)
curl -i http://localhost:5080/api/books

# 4. Отримання однієї книги за id (200 OK або 404 Not Found)
curl -i http://localhost:5080/api/books/<ID>

# 5. Оновлення книги за id (200 OK або 404 Not Found)
curl -i -X PUT http://localhost:5080/api/books/<ID> \
  -H "Content-Type: application/json" \
  -d '{"isbn":"978-966-01","title":"Кобзар (2-ге вид.)","author":"Тарас Шевченко","year":2023,"copies":8}'

# 6. Видалення книги за id (204 No Content або 404 Not Found)
curl -i -X DELETE http://localhost:5080/api/books/<ID>
```