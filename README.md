# backend-its

SmartDiningSystem backend — ASP.NET Core 8 (Clean Architecture: Api / Application / Domain / Infrastructure) + PostgreSQL (EF Core / Npgsql).

## Run

```bash
dotnet run --project backend/SmartDiningSystem.Api
```

Swagger UI متاح على `/swagger`.

## Deploy (Render / Docker)

الـ `Dockerfile` بالجذر يبني وينشر مشروع الـ API ويستمع على المنفذ `10000`.
عند الإقلاع يشغّل الـ migrations تلقائياً ويزرع البيانات التجريبية بشكل idempotent
(بدون مسح أي بيانات حقيقية).

### Configuration

القيم الافتراضية موجودة في `appsettings.json`، وتكدر تتجاوزها بمتغيرات البيئة:

| Env var | الوصف |
|---|---|
| `ConnectionStrings__DefaultConnection` | سلسلة اتصال PostgreSQL |
| `Jwt__SecretKey` | مفتاح توقيع JWT (لازم يكون 32+ حرف — التطبيق يرفض الإقلاع بمفتاح ضعيف خارج بيئة Development) |
| `Seeding__ResetOnStartup` | `true` = مسح وإعادة زرع كامل عند الإقلاع (افتراضياً `false` — لا تفعّلها على بيانات حقيقية) |
| `PORT` | منفذ الاستماع (يضبطه Render تلقائياً) |
