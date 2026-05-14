# Відповідність критеріям оцінювання

| Критерій | Реалізація в Corason |
|---|---|
| Розділення на шари | UI, Logic, DataAccess, Models |
| ООП | User, JsonDocument, JsonAnalysisResult, сервіси, репозиторії |
| CRUD | Add, Edit, Delete, Read JSON-документів |
| JSON/XML | JSON: DataFiles/data.json, DataFiles/users.json |
| Array/List/Stack/Dictionary/HashSet | масиви в алгоритмі Левенштейна, List для документів, Stack історії, Dictionary авторизації, HashSet категорій/дублікатів |
| Сортування | власний QuickSort за Category + Priority |
| Пошук | Binary Search по ID + Fuzzy Search Левенштейна |
| Авторизація | LoginForm + AuthService |
| Ролі | Admin може редагувати/видаляти, User — ні |
| Валідація | ValidationService |
| Обробка помилок | try-catch у репозиторіях, аналізі та звітах |
| Логування | Logs/log.txt |
| Експорт звіту | report.txt |
| Бізнес-логіка | JsonAnalysisService аналізує структуру JSON і формує рекомендації |
