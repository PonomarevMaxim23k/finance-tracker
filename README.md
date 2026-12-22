# FinanceTracker — учёт личных финансов и бюджетирование

Веб-сервис для учёта личных расходов: категории с месячным бюджетом, статьи расходов,
транзакции с дневным лимитом и визуализацией трат дня (стикер).

## Стек
- ASP.NET Core Web API (.NET 8), REST
- Entity Framework Core + SQLite (миграции)
- Swagger / Swashbuckle — автодокументация всех контроллеров
- Vue 3 + Vite + TypeScript — веб-интерфейс (опциональная часть)

## Структура
```
FinanceTracker.Api/      # веб-сервис
finance-tracker-ui/      # Vue-интерфейс
postman/                 # коллекция Postman
docs/screenshots/        # скриншоты вызовов API
```

## Запуск API
https://localhost:5090/api/categories — пример запроса к API (порт — из Properties/launchSettings.json)
Swagger: https://localhost:5090/swagger (порт — из Properties/launchSettings.json)

## Запуск веб-интерфейса

http://localhost:5090/categories — запросы к API идут через dev-прокси Vite (vite.config.ts),
поэтому CORS и dev-сертификат не мешают. API должен быть запущен.

## Эндпоинты
| Метод | Маршрут | Назначение |
|---|---|---|
| GET / POST | /api/categories | список (?isActive=) / создание |
| GET / PUT / DELETE | /api/categories/{id} | чтение / изменение / удаление |
| GET / POST | /api/expense-items | список (?categoryId=, ?isActive=) / создание |
| GET / PUT / DELETE | /api/expense-items/{id} | чтение / изменение / удаление |
| GET / POST | /api/transactions | список (?date=yyyy-MM-dd или ?year=&month=) / создание |
| GET / PUT / DELETE | /api/transactions/{id} | чтение / изменение / удаление |
| GET | /api/transactions/daily-summary?date= | итог дня + стикер (green/yellow/red) |

## Бизнес-правила
- Сумма транзакций за день ≤ 1 000 000 ₽ — проверяется при создании и редактировании
  (ровно 1 000 000 допустимо).
- При создании нельзя выбрать неактивную статью расхода.
- Если статья стала неактивной после заведения транзакции, поле «Статья расхода»
  у этой транзакции менять запрещено; дату, сумму и комментарий — можно.
- Несколько транзакций по одной статье в один день — разрешено.
- Стикер дня: < 500 ₽ — green, 500–2000 ₽ (включительно) — yellow, > 2000 ₽ — red.
  Пустой день: total = 0, green.
- Удаление категории со статьями и статьи с транзакциями запрещено (409).
  Вместо удаления — деактивация (isActive = false).

## Принятые решения по неоднозначностям ТЗ
- Статья расхода в транзакции обязательна.
- Активность категории — флаг бюджетирования; выбор статьи ограничивается
  только активностью самой статьи (буквально по ТЗ).
- Политика удаления — Restrict с подсказкой деактивировать.
- Границы стикера включительные: ровно 500 и 2000 — yellow.

## Postman
Коллекция: `postman/FinanceTracker.postman_collection.json`
Отчет тестов: `postman/FinanceTracker.postman_test_run.json`
1. Импортировать коллекцию, проверить переменную `baseUrl` (порт API).
2. Settings → SSL certificate verification: OFF.
3. Run collection — сценарий проходит сверху вниз, Id подставляются скриптами.

Скриншоты вызовов: `Итоги сценария.Docx`.
## Деплой (один хост)
API раздаёт собранный Vue из wwwroot — UI, API и Swagger на одном порту.

Локально:
```bash
cd finance-tracker-ui && npm run build
xcopy /E /I /Y dist ..\FinanceTracker.Api\wwwroot
cd ..\FinanceTracker.Api && dotnet run
```
Docker: Dockerfile в корне сам собирает Vue и кладёт в wwwroot.
БД: SQLite, миграции применяются при старте (`Database.Migrate()`).