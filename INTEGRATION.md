# Интеграционные швы Template Service

## Обзор

Template Service интегрируется с другими микросервисами WorkTrack Platform через:
- **gRPC** - для синхронной внутренней коммуникации
- **Kafka/CAP** - для асинхронных интеграционных событий

---

## 🔌 gRPC API

### Сервис: `TemplateRegistry`

**Proto файл**: `Template.Contracts/Protos/template.proto`

#### Методы:

##### 1. `GetTemplate`
Получает информацию о шаблоне по ID.

**Запрос:**
```protobuf
message GetTemplateRequest {
  string template_id = 1;
  bool include_versions = 2; // Включать ли версии в ответ
}
```

**Использование:**
- Onboarding Service - для получения preset шаблонов
- Core Service - для применения шаблонов при создании workspace/project

##### 2. `GetPublishedTemplate`
Получает опубликованную версию шаблона с проверкой доступа по tenant_id.

**Запрос:**
```protobuf
message GetPublishedTemplateRequest {
  string template_id = 1;
  string tenant_id = 2; // Для проверки доступа
}
```

**Использование:**
- Onboarding Service - для применения опубликованных шаблонов
- Frontend - для отображения доступных шаблонов

##### 3. `ListTemplates`
Получает список шаблонов с фильтрацией и пагинацией.

**Запрос:**
```protobuf
message ListTemplatesRequest {
  string tenant_id = 1; // Опционально
  string type = 2; // Опционально (Workspace, Project и т.д.)
  string status = 3; // Опционально (published, draft и т.д.)
  int32 skip = 4;
  int32 take = 5;
}
```

**Использование:**
- Frontend - для отображения каталога шаблонов
- Onboarding Service - для выбора шаблонов

##### 4. `TemplateExists`
Проверяет существование шаблона.

**Использование:**
- Валидация в других сервисах перед применением шаблона

##### 5. `GetTemplateContent`
Получает контент шаблона по версии.

**Запрос:**
```protobuf
message GetTemplateContentRequest {
  string template_id = 1;
  int32 version_number = 2; // 0 для последней опубликованной
}
```

**Использование:**
- Core Service - для применения контента шаблона при создании workspace/project
- Onboarding Service - для применения preset шаблонов

---

## 📨 Интеграционные события (Kafka/CAP)

### Входящие события (Consume)

#### 1. `identity.tenant.created.v1`
**Источник**: Identity Service  
**Обработчик**: `TenantCreatedIntegrationEventHandler`

**Описание:**
Автоматически создает preset шаблоны для нового арендатора при его регистрации.

**Действия:**
- Создает default workspace template
- Устанавливает метаданные: `preset: true`, `auto_created: true`
- Позволяет новым арендаторам сразу начать работу с базовыми шаблонами

**Пример:**
```csharp
[CapSubscribe("identity.tenant.created.v1")]
public async Task HandleAsync(TenantCreatedIntegrationEvent @event, CancellationToken cancellationToken)
{
    // Создает preset шаблон для нового арендатора
    var createCommand = new CreateTemplateCommand(
        @event.TenantId,
        "TenantPreset",
        "Default Workspace Template",
        ...);
    
    await _sender.Send(createCommand, cancellationToken);
}
```

---

### Исходящие события (Publish)

#### 1. `template.created.v1`
**Событие**: `TemplateCreatedIntegrationEvent`

**Публикуется при:**
- Создании нового шаблона через `CreateTemplateCommand`

**Подписчики:**
- Metrics Service - для отслеживания статистики
- Analytics Service - для аналитики использования шаблонов

#### 2. `template.updated.v1`
**Событие**: `TemplateUpdatedIntegrationEvent`

**Публикуется при:**
- Обновлении метаданных шаблона через `UpdateTemplateCommand`

**Подписчики:**
- Search Service - для обновления индекса поиска
- Cache Service - для инвалидации кэша

#### 3. `template.published.v1`
**Событие**: `TemplatePublishedIntegrationEvent`

**Публикуется при:**
- Публикации версии шаблона через `PublishTemplateCommand`

**Подписчики:**
- Onboarding Service - для уведомления о новых доступных шаблонах
- Notification Service - для уведомления подписчиков
- Search Service - для индексации опубликованных шаблонов

#### 4. `template.deleted.v1`
**Событие**: `TemplateDeletedIntegrationEvent`

**Публикуется при:**
- Мягком удалении шаблона через `DeleteTemplateCommand`

**Подписчики:**
- Search Service - для удаления из индекса
- Cache Service - для инвалидации кэша
- Analytics Service - для статистики удалений

---

## 🔄 Схема взаимодействия

### Сценарий 1: Создание нового арендатора

```
Identity Service
    │
    │ publishes: identity.tenant.created.v1
    ▼
Template Service
    │
    │ TenantCreatedIntegrationEventHandler
    │
    │ creates: preset template
    ▼
Template Service DB
```

### Сценарий 2: Применение шаблона в Onboarding

```
Onboarding Service
    │
    │ gRPC: GetPublishedTemplate(template_id, tenant_id)
    ▼
Template Service
    │
    │ returns: TemplateResponse with content
    ▼
Onboarding Service
    │
    │ applies template content
    ▼
Core Service (creates workspace/project)
```

### Сценарий 3: Публикация шаблона

```
Template Service
    │
    │ PublishTemplateCommand
    │
    │ publishes: template.published.v1
    ▼
Kafka
    │
    ├─► Onboarding Service (notification)
    ├─► Search Service (indexing)
    └─► Notification Service (subscribers)
```

---

## 📋 Конфигурация

### gRPC

gRPC сервис автоматически регистрируется в `Program.cs`:

```csharp
builder.Services.AddGrpc(options =>
{
    options.EnableDetailedErrors = builder.Environment.IsDevelopment();
});

// ...

app.MapGrpcService<TemplateGrpcService>();
```

### Kafka/CAP

Настройки событий в `appsettings.json`:

```json
{
  "WorkTrack": {
    "Events": {
      "Broker": "Kafka",
      "Storage": "PostgreSql",
      "Kafka": {
        "BootstrapServers": "kafka:29092"
      }
    }
  }
}
```

Обработчики событий регистрируются автоматически:

```csharp
builder.Services.AddWorkTrackEvents(
    builder.Configuration,
    events =>
    {
        events.HandlerAssemblies =
        [
            typeof(TenantCreatedIntegrationEventHandler).Assembly
        ];
    });
```

---

## 🔐 Безопасность

### gRPC
- Все gRPC вызовы требуют аутентификации через JWT
- Проверка доступа по `tenant_id` для мультитенантности
- Валидация формата UUID для всех ID параметров

### События
- События публикуются только после успешного сохранения в БД (транзакционный outbox)
- Retry механизм через CAP для надежности
- Идемпотентность обработчиков для предотвращения дублирования

---

## 📊 Мониторинг

- **gRPC метрики**: количество запросов, latency, ошибки
- **События метрики**: количество опубликованных/обработанных событий
- **Health checks**: проверка доступности gRPC и Kafka

---

## 🚀 Разработка

### Тестирование gRPC

```csharp
// Пример вызова gRPC из другого сервиса
var client = channel.CreateGrpcService<ITemplateRegistryClient>();
var response = await client.GetTemplateAsync(new GetTemplateRequest
{
    TemplateId = templateId.ToString(),
    IncludeVersions = true
});
```

### Тестирование событий

```csharp
// Публикация события для тестирования
await eventPublisher.PublishAsync(new TemplateCreatedIntegrationEvent(
    templateId,
    tenantId,
    type,
    name,
    version,
    createdAt));
```

---

## 📝 TODO

- [ ] Добавить версионирование gRPC API (v1, v2)
- [ ] Реализовать кэширование для часто запрашиваемых шаблонов
- [ ] Добавить rate limiting для gRPC методов
- [ ] Реализовать batch операции для массового получения шаблонов
- [ ] Добавить метрики и трейсинг для всех интеграционных точек

