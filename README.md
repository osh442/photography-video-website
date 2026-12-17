# PhotoNetwork

Уеб социална мрежа за фотографи. Дипломен проект.

## Цел на проекта

Фотографите качват снимки, подреждат ги в албуми, следват други автори и коментират снимките им. Достъпът до всяка снимка и албум се определя от видимостта им: за всички, само за последователите или само за собственика.

## Основни функционалности

Готови:

- Регистрация, вход и изход (ASP.NET Core Identity). Новият потребител получава роля Photographer и профил.
- Профил: показвано име, биография, редактиране, страница с неговите снимки и албуми.
- Качване на снимка (JPG или PNG до 10 MB, проверява се и съдържанието на файла), редактиране и изтриване. Снимките се пазят извън `wwwroot` и се връщат през контролер.
- Жанр към всяка снимка (10 жанра, създават се с миграцията).
- Видимост на снимките и албумите: за всички, само за последователите, само аз.
- Галерия с публичните снимки и страница на отделна снимка.
- Албуми: създаване, редактиране, изтриване, избор на албум при качване.
- Следване и отследване на автори, лична лента със снимки на следваните.
- Коментари под снимките: добавяне и изтриване.
- Защита: anti-forgery токен на всички POST заявки, защитни заглавки, HttpOnly и Secure бисквитка.

Предстои:

- Колекции, реакции (харесвания), тагове.
- Съобщения между потребители и известия.
- Сигнали и модерация на съдържание, блокиране на потребители.
- Администраторски панел (потребители, жанрове, статистика).
- Търсене и филтри в галерията.
- Реални unit тестове (засега в проекта има само празен тест).

Таблиците за част от предстоящото вече са в базата (виж по-долу), но няма контролери и изгледи за тях.

## Структура на базата данни

Code First с Entity Framework Core. Една миграция създава всички таблици.

Използвани от приложението:

| Таблица | Какво пази | Връзки |
|---|---|---|
| AspNetUsers, AspNetRoles и др. | Потребители и роли (Identity). Към потребителя има `IsBlocked` и `CreatedOn` | |
| PhotographerProfiles | Показвано име, биография, аватар | 1:1 към потребител |
| Photos | Заглавие, описание, файл, видимост, дата | много към 1 потребител, по желание жанр и албум |
| Albums | Заглавие, описание, видимост | много към 1 потребител, 1 към много снимки |
| Genres | Име на жанр | 1 към много снимки |
| Follows | Кой кого следва | много към много между потребители (съставен ключ) |
| Comments | Текст, дата, `IsHidden` | много към 1 снимка и 1 автор |

Създадени в схемата, но още неизползвани: Collections, CollectionPhotos, Tags, PhotoTags, Reactions, Messages, Reports, Notifications.

Изтриването на потребител не трие автоматично снимките, албумите и коментарите му (`Restrict`). Изтриването на снимка трие коментарите ѝ. Изтриването на албум или жанр оставя снимките без албум или жанр (`SetNull`).

## Технологии

- C#, ASP.NET Core MVC на .NET 10, Razor
- MS SQL Server и Entity Framework Core
- ASP.NET Core Identity
- HTML5, CSS3, Bootstrap, JavaScript
- xUnit за тестовете

## Как се стартира

Нужни са .NET SDK 10 и SQL Server (подходящ е LocalDB от Visual Studio).

1. Задайте настройките в User Secrets. Те не се пазят в репото.

   ```
   cd src/PhotoNetwork.Web
   dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=(localdb)\MSSQLLocalDB;Database=PhotoNetworkDb;Trusted_Connection=True;TrustServerCertificate=True"
   dotnet user-secrets set "Seed:DemoPassword" "<парола за демо акаунтите>"
   ```

2. Доверете се на dev сертификата (еднократно), защото бисквитката е само за HTTPS:

   ```
   dotnet dev-certs https --trust
   ```

3. Стартирайте с https профила:

   ```
   dotnet run --project src/PhotoNetwork.Web --launch-profile https
   ```

   Адрес: https://localhost:7086

Миграциите се прилагат автоматично при старт. Няма нужда от `dotnet ef database update`.
Ако `Seed:DemoPassword` не е зададена, демо акаунтите не се създават, а ролите се създават винаги.

Тестовете се пускат с `dotnet test`.

### Демо акаунти

Паролата е стойността на `Seed:DemoPassword`.

| Имейл | Роля |
|---|---|
| admin@photonetwork.test | Administrator |
| moderator@photonetwork.test | Moderator |
| anna@photonetwork.test | Photographer |
| boris@photonetwork.test | Photographer |

Ролите Administrator и Moderator засега нямат собствени възможности в приложението.

## Структура на решението

```
src/
  PhotoNetwork.Web        контролери, изгледи, wwwroot, Program.cs
  PhotoNetwork.Services   бизнес логика (Photos, Albums, Follows, Comments, Profiles, Storage)
  PhotoNetwork.Data       entities, DbContext, конфигурации, миграции, seeder
  PhotoNetwork.Models     ViewModels
tests/
  PhotoNetwork.Tests      xUnit тестове
```

Зависимости: Web към Services към Data. Models се ползва от Web и Services.
Всяка заявка минава през Controller, после Service, после DbContext. Контролерите остават тънки.

## Автор

Виторио Чорапинов, 12Г
