# Template Service

Микросервис для управления шаблонами в экосистеме WorkTrack Platform.

## Описание

Template Service отвечает за:
- Управление шаблонами (Template Bundles) и их версиями (Template Versions)
- Жизненный цикл шаблонов: создание, версионирование, утверждение, публикация
- Поддержка различных типов шаблонов (Workspace, Project, Workflow, Board и др.)
- Approval workflow для контроля качества шаблонов
- Интеграция с другими сервисами через события (Kafka/CAP)

## Архитектура

Сервис построен на основе Clean Architecture и DDD принципов:

```
src/
├── Template.Api/              # API слой (FastEndpoints, gRPC)
├── Template.Application/      # Слой приложения (Use Cases, Commands, Queries)
├── Template.Domain/           # Доменный слой (Entities, Value Objects, Domain Events)
├── Template.Infrastructure/  # Инфраструктурный слой (EF Core, Repositories)
└── Template.Contracts/       # Контракты (Integration Events, gRPC proto)
```

## Основные компоненты

### Доменная модель

- **TemplateBundle** - агрегат шаблона с метаданными
- **TemplateVersion** - версия шаблона с контентом (immutable после публикации)
- **TemplateType** - типы шаблонов (Workspace, Project, Workflow, Board и др.)
- **TemplateStatus** - статусы жизненного цикла (Draft, PendingReview, Approved, Published, Rejected)

### Use Cases

#### Реализованные:
- ✅ **CreateTemplate** - создание нового шаблона с первой версией
- ✅ **GetTemplate** - получение шаблона по ID
- ✅ **ListTemplates** - получение списка шаблонов с пагинацией

#### В разработке:
- ⏳ **UpdateTemplate** - обновление метаданных шаблона
- ⏳ **SubmitForApproval** - отправка версии на ревью
- ⏳ **ApproveTemplate** - утверждение версии
- ⏳ **PublishTemplate** - публикация версии
- ⏳ **DeleteTemplate** - мягкое удаление шаблона

### API Endpoints

#### Templates
- `POST /api/v1/templates` - создание шаблона
- `GET /api/v1/templates/{id}` - получение шаблона по ID
- `GET /api/v1/templates` - получение списка шаблонов (с пагинацией)

## Технологический стек

- **.NET 10.0** - основная платформа
- **ASP.NET Core** - веб-фреймворк
- **FastEndpoints** - для REST API
- **Entity Framework Core 9** - ORM
- **PostgreSQL 16+** - основная БД
- **Redis 7+** - кэширование
- **Kafka** - события (через DotNetCore.CAP)
- **MediatR** - CQRS паттерн
- **Ardalis.Result** - обработка результатов
- **Mapster** - маппинг объектов

## Интеграция с WorkTrack Platform

Сервис использует следующие пакеты платформы:

- **WorkTrack.ServiceFoundation** - базовая инфраструктура
- **WorkTrack.Data** - работа с данными, репозитории, UnitOfWork
- **WorkTrack.Security** - аутентификация и авторизация
- **WorkTrack.Events** - интеграционные события
- **WorkTrack.Monitoring** - метрики и мониторинг
- **WorkTrack.Metrics** - бизнес-метрики
- **WorkTrack.Localization** - локализация

## Запуск локально

### Предварительные требования

- .NET 10.0 SDK
- Docker Desktop
- PostgreSQL 16+ (или через Docker)
- Redis 7+ (или через Docker)
- Kafka (или через Docker)

### Через Docker Compose

```bash
cd docker
docker-compose up -d
```

### Вручную

1. Запустите зависимости (PostgreSQL, Redis, Kafka)
2. Настройте connection strings в `appsettings.Development.json`
3. Примените миграции:
   ```bash
   dotnet ef database update --project src/Template.Infrastructure --startup-project src/Template.Api
   ```
4. Запустите API:
   ```bash
   dotnet run --project src/Template.Api
   ```

## Конфигурация

Основные настройки в `appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Port=5432;Database=TemplateDb;Username=postgres;Password=password"
  },
  "WorkTrack": {
    "Events": {
      "Broker": "Kafka",
      "Storage": "PostgreSql",
      "Kafka": {
        "BootstrapServers": "localhost:29092"
      }
    }
  }
}
```

## Тестирование

### Unit тесты

```bash
dotnet test tests/Template.UnitTests
```

### Integration тесты

```bash
dotnet test tests/Template.IntegrationTests
```

## Миграции БД

### Создание миграции

```bash
dotnet ef migrations add MigrationName --project src/Template.Infrastructure --startup-project src/Template.Api
```

### Применение миграций

```bash
dotnet ef database update --project src/Template.Infrastructure --startup-project src/Template.Api
```

## Интеграционные события

Сервис публикует следующие события:

- **TemplateCreatedIntegrationEvent** - при создании шаблона
- **TemplatePublishedIntegrationEvent** - при публикации версии (планируется)
- **TemplateUpdatedIntegrationEvent** - при обновлении шаблона (планируется)

## Health Checks

- `/health/live` - проверка жизнеспособности
- `/health/ready` - проверка готовности (включая зависимости)
- `/health/startup` - проверка инициализации

## Документация API

Swagger UI доступен по адресу:
- Development: `https://localhost:5001/swagger`
- Production: `/swagger` (если включено)

## Авторизация

Все endpoints защищены авторизацией через разрешения (permissions). Подробнее см. [AUTHORIZATION.md](./AUTHORIZATION.md).

### Требуемые разрешения:
- `templates.create` - создание шаблонов
- `templates.read` - чтение шаблонов
- `templates.update` - обновление шаблонов
- `templates.delete` - удаление шаблонов
- `templates.submit` - отправка на ревью
- `templates.approve` - утверждение версий
- `templates.reject` - отклонение версий
- `templates.publish` - публикация версий

## TODO

### Высокий приоритет
- [x] Реализовать оставшиеся команды (Update, SubmitForApproval, Approve, Publish, Delete) ✅
- [x] Добавить авторизацию в endpoints ✅
- [ ] Реализовать gRPC сервис для внутренней коммуникации
- [ ] Добавить валидацию контента шаблонов по JSON Schema
- [ ] Реализовать поиск шаблонов (full-text search)

### Средний приоритет
- [ ] Добавить кэширование для часто запрашиваемых шаблонов
- [ ] Реализовать версионирование с Semantic Versioning
- [ ] Добавить метрики использования шаблонов
- [ ] Реализовать экспорт/импорт шаблонов

### Низкий приоритет
- [ ] Добавить GraphQL endpoint
- [ ] Реализовать WebSocket для real-time updates
- [ ] Добавить поддержку тегов и категорий
- [ ] Реализовать рекомендации шаблонов

## Лицензия

Copyright (c) WorkTrack Team. All rights reserved.

