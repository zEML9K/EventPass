## Результат статичного аналізу

- **Початковий коміт:** `3e2ead8575ffe9774dbb033792c457d3199f5332`
- **Проєкт і початковий аналіз:** `http://localhost:9000/dashboard?id=eventpass` (ключ проєкту `eventpass`, гілка `main`, Quality Gate: `Passed`; загалом 14 повідомлень: Security — 1, Reliability — 10, Maintainability — 8, технічний борг — 1h 8min)
- **Версії сервера та сканера:** SonarQube Community Build `26.11.0.134175` (Docker-контейнер `trpz-sonar`), SonarScanner for .NET `12.1` (Roslyn `5.3.0.0`, C# 14)
- **Профіль правил і область аналізу:** `Sonar way core` (C#, JS, CSS, HTML, XML) та `Sonar way comprehensive` (JSON, YAML); область аналізу — `Overall Code` (3.3k рядків коду, 98 індексованих файлів рішення `backend/EventPass.slnx` та `frontend`)
- **Правило та повідомлення:** `csharpsquid:S6966` — *«Await RunAsync instead.»* (`Reliability: Medium`)
- **Розташування в коді:** `backend/src/EventPass.Api/Program.cs`, рядок 44 (`app.Run();`)
- **Можлива проблема та її наслідок:** використання синхронного методу `app.Run()` у середовищі з підтримкою асинхронного виконання може блокувати потік під час запуску або коректного завершення вебзастосунку замість неблокуючого очікування `await app.RunAsync()`
- **Рішення та пов’язана задача:** у гілці `fix/sonarqube-s6966` (картка стабілізації статичного аналізу на дошці Канбан) виклик `app.Run();` замінено на `await app.RunAsync();`, після чого перевірено збірку та проходження всіх 46 регресійних тестів
- **Коміт після зміни:** `08da2cc0904922cbf77c6706d0389aea1fd25f44`
- **Повторний аналіз:** `http://localhost:9000/dashboard?id=eventpass` (послідовність `dotnet sonarscanner begin -> build -> test -> end` на коміті `08da2cc0904922cbf77c6706d0389aea1fd25f44`; у `New Code` — 0 нових зауважень)
- **Стан повідомлення та висновок:** повідомлення `csharpsquid:S6966` у `Program.cs:44` перейшло у стан `Fixed` (загальна кількість відкритих повідомлень зменшилася з 14 до 13, у категорії `Reliability` — з 10 до 9, технічний борг — з 1h 8min до 1h 3min). Критерій супроводжуваності виконано.

### Відомі невирішені повідомлення та їхній вплив

- **`secrets:S6437` (`Security: Blocker`) у `backend/src/EventPass.Api/appsettings.json` (рядок 11):** пароль `Password=eventpass;` у рядку підключення `DefaultConnection` використовується виключно для локального розгортання навчальної БД MySQL у Docker (`docker-compose.yml`). Для локальної перевірки ризик є прийнятним і не блокує випуск кандидата `v2.1.0-rc.2`, проте перед розгортанням у робочому середовищі секрети мають бути винесені у змінні середовища або менеджер секретів.