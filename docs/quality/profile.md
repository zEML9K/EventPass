@'
# Профіль якості продукту EventPass (ЛР №9)

- **Базова версія кандидата:** `v2.1.0-rc.1` (коміт `3e2ead8575ffe9774dbb033792c457d3199f5332`)
- **Перевірена версія кандидата:** `v2.1.0-rc.2` (коміт `08da2cc0904922cbf77c6706d0389aea1fd25f44`)
- **Діаграма компонентів досліджуваної операції:** `docs/images/component-diagram.png`

## Критерії оцінювання якості (ISO/IEC 25010:2023)

| Характеристика | Ризик | Умови перевірки | Критерій | Спосіб перевірки | Відповідальний | Результат і посилання |
| :--- | :--- | :--- | :--- | :--- | :--- | :--- |
| **Супроводжуваність** (*Maintainability*) | Накопичення складного коду, невикористаних ресурсів або блокувальних викликів у C#-коді | Рішення `backend/EventPass.slnx` та `frontend` (98 файлів, 3.3k LOC), профіль правил `Sonar way core` / `comprehensive`, область `Overall Code` | Відсутність блокувальних дефектів логіки, критичні зауваження досліджені та усунені | Статичний аналіз у SonarQube Community Build `26.11.0.134175` (`SonarScanner for .NET 12.1`) | Компанієць Артем (`riyacursedova`) | **Виконано.** Усунуто `csharpsquid:S6966` (`await app.RunAsync()` у `Program.cs:44`), Quality Gate: `Passed`, кількість зауважень зменшено з 14 до 13 (`Reliability`: 10 -> 9). Деталі: `docs/quality/evidence/static-results.md` |
| **Ефективність виконання** (*Performance efficiency*) | Повільне завантаження списку подій при повторних зверненнях користувачів (`NFR-01`) | Сервер `EventPass.Api` (`http://localhost:5276`, Kestrel, .NET 10), окрема тестова БД MySQL `eventpass_test_db` (3 події в категорії «Концерт», локація «Палац Спорту»), 1 потік, прогрівання 20 запитів + основна серія 200 послідовних запитів `GET /api/events` | `Error % = 0%`, 95-й процентиль часу відповіді `95% Line (p95) <= 500 мс` (посилений поріг відносно `NFR-01 <= 1000 мс`) | Навантажувальне вимірювання в Apache JMeter `5.6.3` (`docs/quality/jmeter/events-load.jmx`) | Лобуренко Вікторія (`ViktoriaLobrenko`) / Коляда Анастасія (`itsstacyy`) | **Виконано.** Серія 1 (`events-run1.jtl`): `# Samples = 200`, `Average = 2 мс`, `95% Line = 3 мс`, `Error % = 0.00%`. Серія 2 (`events-run2.jtl`): `# Samples = 200`, `Average = 2 мс`, `95% Line = 3 мс`, `Error % = 0.00%` |
| **Функціональна придатність та надійність** | Порушення наявної бізнес-логіки (бронювання, рейтинг, скарги) після стабілізаційних змін | Ізольована тестова БД SQLite in-memory, запуск усіх модульних та інтеграційних тестів `EventPass.Tests` | 100% проходження регресійних тестів (`46/46 passed`), збірка без помилок | Автоматизований прогін `dotnet test backend/EventPass.slnx` та `Backend CI` | Мельник Олександр (`zEML9K`) | **Виконано.** Збірка успішна, пройдено `46/46` тестів (`0` збоїв), підготовлено кандидата `v2.1.0-rc.2` |
'@ | Set-Content -Path docs/quality/profile.md -Encoding UTF8

@'
2026-12-03 17:05,#23 Профіль якості та діаграма компонентів GET /api/events,Todo,In progress,Лобуренко Вікторія,docs/quality/profile.md
2026-12-03 17:10,#24 Статичний аналіз коду в SonarQube та усунення S6966,Todo,In progress,Компанієць Артем,http://localhost:9000/dashboard?id=eventpass
2026-12-03 17:16,#24 Статичний аналіз коду в SonarQube та усунення S6966,In progress,In review,Компанієць Артем,гілка fix/sonarqube-s6966 / коміт 08da2cc
2026-12-03 17:20,#23 Профіль якості та діаграма компонентів GET /api/events,In progress,In review,Лобуренко Вікторія,docs/images/component-diagram.png
2026-12-03 17:24,#24 Статичний аналіз коду в SonarQube та усунення S6966,In review,Done,Коляда Анастасія,docs/quality/evidence/static-results.md
2026-12-03 17:26,#23 Профіль якості та діаграма компонентів GET /api/events,In review,Done,Мельник Олександр,PR merged
2026-12-03 17:28,#25 Навантажувальна перевірка GET /api/events у JMeter,Todo,In progress,Лобуренко Вікторія,docs/quality/jmeter/events-load.jmx
2026-12-03 17:32,#25 Навантажувальна перевірка GET /api/events у JMeter,In progress,In review,Коляда Анастасія,events-run1.jtl та events-run2.jtl
2026-12-03 17:35,#25 Навантажувальна перевірка GET /api/events у JMeter,In review,Done,Мельник Олександр,docs/quality/profile.md
2026-12-03 17:36,#26 Регресійна перевірка та випуск кандидата v2.1.0-rc.2,Todo,In progress,Мельник Олександр,dotnet test (46/46)
2026-12-03 17:40,#26 Регресійна перевірка та випуск кандидата v2.1.0-rc.2,In progress,Done,Мельник Олександр,тег v2.1.0-rc.2
'@ | Add-Content -Path docs/process/flow-events.csv -Encoding UTF8