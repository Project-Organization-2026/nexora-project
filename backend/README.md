# Nexora Backend

## Налаштування

Скопіюйте `Nexora.API/.env.example` у `Nexora.API/.env` і вкажіть свою стрічку підключення до БД у `DB_CONNECTION_STRING`.

## Підключення сервісів

Нові сервіси додаються тільки в `AddCustomServices` (`Nexora.API/Extensions/ServicesConfiguration.cs`), а не в `Program.cs`:

```csharp
services.AddScoped<IMyService, MyService>();
```
