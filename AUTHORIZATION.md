# Авторизация в Template Service

## Обзор

Все endpoints Template Service теперь защищены авторизацией через WorkTrack.Security. Используется система разрешений (permissions) для контроля доступа к операциям.

## Политики авторизации

Политики определены в `Template.Api.Authorization.AuthorizationPolicies`:

| Политика | Разрешение | Описание |
|----------|------------|----------|
| `CreateTemplate` | `templates.create` | Создание новых шаблонов |
| `ReadTemplate` | `templates.read` | Чтение шаблонов (GET операции) |
| `UpdateTemplate` | `templates.update` | Обновление метаданных шаблонов |
| `DeleteTemplate` | `templates.delete` | Удаление шаблонов |
| `SubmitForApproval` | `templates.submit` | Отправка версии на ревью |
| `ApproveTemplate` | `templates.approve` | Утверждение версий |
| `RejectTemplate` | `templates.reject` | Отклонение версий |
| `PublishTemplate` | `templates.publish` | Публикация версий |
| `TemplateAdmin` | `templates.admin` | Полный доступ (все операции) |

## Endpoints и требуемые разрешения

### CRUD операции

- `POST /api/v1/templates` → `templates.create`
- `GET /api/v1/templates/{id}` → `templates.read`
- `GET /api/v1/templates` → `templates.read`
- `PUT /api/v1/templates/{id}` → `templates.update`
- `DELETE /api/v1/templates/{id}` → `templates.delete`

### Workflow операции

- `POST /api/v1/templates/{templateId}/versions/{versionNumber}/submit-for-approval` → `templates.submit`
- `POST /api/v1/templates/{templateId}/versions/{versionNumber}/approve` → `templates.approve`
- `POST /api/v1/templates/{templateId}/versions/{versionNumber}/reject` → `templates.reject`
- `POST /api/v1/templates/{templateId}/versions/{versionNumber}/publish` → `templates.publish`

## Настройка разрешений

Разрешения должны быть созданы в Identity Service и назначены пользователям через роли.

### Рекомендуемые роли

### TemplateAuthor
- `templates.create`
- `templates.read`
- `templates.update`
- `templates.submit`

### TemplateReviewer
- `templates.read`
- `templates.approve`
- `templates.reject`

### TemplatePublisher
- `templates.read`
- `templates.publish`

### TemplateAdmin
- `templates.admin` (включает все разрешения)

## Как это работает

1. **JWT токен** содержит claims с разрешениями пользователя
2. **WorkTrack.Security** проверяет наличие требуемого разрешения в токене
3. **PermissionPolicyProvider** создает политики динамически на основе разрешений
4. **FastEndpoints** применяет политики через метод `Policies()`

## Пример использования

```csharp
public override void Configure()
{
    Post("/api/v1/templates");
    Policies(AuthorizationPolicies.CreateTemplate); // Требует разрешение templates.create
    // ...
}
```

## Тестирование

Для тестирования в Development окружении можно временно использовать `AllowAnonymous()`, но в Production все endpoints должны быть защищены.

## Миграция

Если у вас уже есть пользователи, убедитесь, что им назначены соответствующие разрешения через Identity Service.

