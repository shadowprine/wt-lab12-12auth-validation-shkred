# WT-12 — Music Library
Вариант 13. Развитие WT-8: Razor Pages, EF Core, PostgreSQL, Session, User, Login, Profile и серверная валидация. CRUD треков сохранён.

## Запуск
.NET 8; `dotnet tool restore`; `dotnet restore`; `dotnet build`.
В переменных окружения задайте `ConnectionStrings__DefaultConnection` (локально) или `DATABASE_URL` (PostgreSQL Render). Используется отдельная схема `wt12` и `wt12.__EFMigrationsHistory`. Не удаляйте существующие схемы. Сгенерируйте миграции по инструкции комплекта (baseline + AddUsers); при запуске применяются автоматически.

Локально в Development тестовый пользователь `student` / `1234` создаётся один раз. В Production задайте `WT12_DEMO_PASSWORD` непубличным секретом. Пароль хранится как хеш `PasswordHasher<User>` в поле `Password`. Session содержит только `UserLogin`, защищённая страница `/Profile` перенаправляет на `/Login` без входа. Защита учебная, не полноценная ASP.NET Core Identity.

`dotnet run` — локальный профиль 127.0.0.1:10112; без профиля порт `PORT` или 10000. `docker build -t wt12-music .` (после загрузки статических библиотек и генерации миграций).

GitHub: https://github.com/shadowprine/wt-lab12-12auth-validation-shkred

Проверено на существующей общей PostgreSQL Render: миграции применены в изолированной схеме `wt12`, авторизация, Session, серверная валидация и CRUD работают; временные тестовые данные удалены. Отдельный Web Service для WT-12 не создавался.
