# Smart Queue API

Kiçik xidmət mərkəzi üçün sadə növbə idarəetmə API-si. Müştəri növbəyə əlavə olunur, növbəti müştəri çağırılır, istənilən müştəri növbədən silinə bilər və hər kəs növbədə neçənci olduğunu görə bilir.

## Texnologiyalar

- C# / .NET 9
- ASP.NET Core Web API
- Entity Framework Core
- Microsoft SQL Server
- Swagger

## Müştəri statusları

Status mətn kimi qaytarılır:

| Status      | Mənası                |
|-------------|-----------------------|
| `Waiting`   | Növbədə gözləyir      |
| `Serving`   | Hazırda xidmət alır   |
| `Completed` | Xidmət tamamlanıb     |

Hər müştərinin `id`, `name`, `createdAt` və `status` sahələri var.

## Endpoint-lər

| Method | Endpoint          | Nə edir                                      |
|--------|-------------------|----------------------------------------------|
| POST   | `/api/queue`      | Yeni müştəri əlavə edir                      |
| GET    | `/api/queue`      | Gözləyən müştərilərin siyahısını qaytarır    |
| GET    | `/api/queue/{id}` | Müştərini və növbədəki yerini qaytarır       |
| POST   | `/api/queue/next` | Növbəti müştərini çağırır                    |
| DELETE | `/api/queue/{id}` | Müştərini növbədən silir                     |

Nümunə (`POST /api/queue`):

```json
{ "name": "Rasul Sabziyev" }
```

Cavab:

```json
{
  "id": 1,
  "name": "Rasul Sabziyev",
  "createdAt": "Yaranma tarixi cari olaraq",
  "status": "Waiting"
}
```

## Database

Microsoft SQL Server istifadə etdim, Entity Framework Core ilə Code First yanaşması ilə. Connection string `appsettings.json` faylındadır, onu öz mühitinizə görə dəyişmək lazımdır.

## `/next` üçün həll

Əgər iki nəfər eyni anda /next çağırsa, hər ikisi eyni müştərini oxuyub çağıra bilər. Bunun qarşısını almaq üçün /next məntiqini SemaphoreSlim ilə qoruyuram: eyni anda yalnız bir sorğu növbəti müştərini seçib statusunu Serving-ə dəyişə bilir, qalanları öz növbəsini gözləyir. Beləliklə, eyni müştəri iki dəfə çağırılmır.
Bu həll bir server instance-ı üçün işləyir. Bir neçə serverdə işləməli olsa, database səviyyəsində kilid (UPDLOCK, READPAST) və ya RowVersion istifadə etmək lazım olardı.
