# PP_Project

WPF-приложение для учёта сборки котлов.

## Возможности

- авторизация и регистрация сотрудников (пароль хранится в виде SHA-256 хэша);
- справочники: котлы, модели котлов, комплектующие, склады, сотрудники;
- журнал сборки котлов;
- экспорт отчётов в Excel (EPPlus).

## Стек

- .NET Framework 4.7.2, WPF;
- Entity Framework 6 (Database First, `AppData/Model1.edmx`);
- SQL Server LocalDB, база `BoilerAssemblyDB` (`PP_Project/Bd`).

## Запуск

1. Открыть `PP_Project/PP_Project.sln` в Visual Studio 2022.
2. Восстановить NuGet-пакеты из `packages.config`.
3. Проверить строку подключения `BoilerAssemblyDBEntities` в `App.config`.
4. Запустить проект (F5).

## Экспорт в Excel

- выгрузка журнала сборки, комплектующих и котлов.

