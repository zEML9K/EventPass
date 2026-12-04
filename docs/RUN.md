# EventPass 2.1.0: інструкція запуску

Версія: 2.1.0
Коміт: 416c1ba7a39aae23b12270650dfaa1c5787bb9bc

## Вимоги
Windows, .NET 10 Runtime, Node.js, Docker Desktop.

## Налаштування
- Адреса сервера: http://127.0.0.1:5080
- База даних: MySQL у Docker, порт 3308 (рядок підключення в server\appsettings.json)
- Клієнт звертається до API через проксі на тому ж порту (5173 до 5080)

## Запуск (з папки розпакованого архіву)
1. docker compose up -d
2. Термінал 1: dotnet server\EventPass.Api.dll --urls http://127.0.0.1:5080
3. Термінал 2: npx http-server client -p 5173 -P http://127.0.0.1:5080 -c-1
4. Відкрити http://127.0.0.1:5173

## Відомі обмеження
Локальний запуск на одному комп'ютері.

