# Corason

**Corason** — навчальний C# WinForms застосунок для аналізу та обробки JSON-даних.

Тема курсової роботи: **«Розробка програмного застосунку “Corason” для аналізу та обробки JSON-даних»**.

## Можливості

- Авторизація користувачів
- Ролі Admin та User
- CRUD для JSON-документів
- Збереження даних у JSON-файли
- Власна реалізація QuickSort
- Binary Search по ID
- Fuzzy Search за назвою через алгоритм Левенштейна
- Валідація вводу
- Обробка помилок через try-catch
- Логування дій у `Logs/log.txt`
- Експорт аналітичного звіту в `report.txt`
- Аналіз JSON-структури: глибина, кількість об'єктів, масивів, властивостей, рекомендації

## Тестові користувачі

| Логін | Пароль | Роль |
|---|---|---|
| admin | admin123 | Admin |
| user | user123 | User |

## Структура проєкту

```text
Corason/
├── UI/             # WinForms-форми
├── Logic/          # бізнес-логіка, алгоритми, аналіз
├── DataAccess/     # робота з JSON-файлами та логами
├── Models/         # моделі даних
├── DataFiles/      # data.json, users.json
├── Logs/           # log.txt
└── Docs/           # матеріали для курсової
```

## Як запустити

1. Встановити Visual Studio 2022.
2. Встановити .NET 8 SDK.
3. Відкрити `Corason.csproj`.
4. Запустити проєкт.

## Команди для GitHub

```bash
git init
git add .
git commit -m "Initial Corason course project"
git branch -M main
git remote add origin https://github.com/USERNAME/Corason.git
git push -u origin main
```

Замініть `USERNAME` на свій GitHub-логін.
