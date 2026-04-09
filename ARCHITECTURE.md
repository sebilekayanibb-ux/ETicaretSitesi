# ETicaretSitesi — Proje Mimarisi Rehberi

## İçindekiler
1. [Genel Yapı](#1-genel-yapı)
2. [Katman Sorumlulukları](#2-katman-sorumlulukları)
3. [Domain Katmanı](#3-domain-katmanı)
4. [Application Katmanı](#4-application-katmanı)
5. [Infrastructure Katmanı](#5-infrastructure-katmanı)
6. [API Katmanı](#6-api-katmanı)
7. [Sepet (Cart) Mimarisi](#7-sepet-cart-mimarisi)
8. [Misafir / Kullanıcı Sepet Akışı](#8-misafir--kullanıcı-sepet-akışı)
9. [Kural Koyma Yeri — Domain mi, Application mı, API mi?](#9-kural-koyma-yeri)
10. [Veritabanı Bağlantısı](#10-veritabanı-bağlantısı)
11. [Yeni Özellik Ekleme Kontrol Listesi](#11-yeni-özellik-ekleme-kontrol-listesi)

---

## 1. Genel Yapı

```
ETicaretSitesi/
├── ETicaretSitesi.Domain/          ← İş kuralları, entity'ler, enum'lar
├── ETicaretSitesi.Application/     ← CQRS, use case'ler, DTO'lar, arayüzler
├── ETicaretSitesi.Infrastructure/  ← EF Core, repository impl., DB bağlantısı
└── ETicaretSitesi.API/             ← Controller'lar, Program.cs, servisler
```

**Bağımlılık yönü (tek yönlü, içe doğru):**
```
API  →  Application  →  Domain
         ↑
   Infrastructure
```
> Infrastructure, Application arayüzlerini uygular; API her ikisini de referans alır.

---

## 2. Katman Sorumlulukları

| Katman | Ne yapar | Ne yapmaz |
|---|---|---|
| **Domain** | Entity, Value Object, enum, domain kuralı | DB, HTTP, DI bilmez |
| **Application** | Command/Query, Handler, Validator, DTO, Interface | Concrete sınıf bilmez |
| **Infrastructure** | EF Core DbContext, Repository impl., UoW | İş kuralı barındırmaz |
| **API** | Controller, Program.cs wire-up, HTTP servisleri | İş mantığı barındırmaz |

---

## 3. Domain Katmanı

### Entity Kuralları
- Tüm setter'lar `private` — dış dünya entity'yi doğrudan mutate edemez.
- Constructor domain kurallarını enforce eder (`ArgumentException`, `InvalidOperationException`).
- `Id`, `CreatedAt` constructor'da set edilir; dışarıdan verilmez.

### Aggregate Root
`Cart` bir Aggregate Root'tur. `CartItem`'lar sadece `Cart` üzerinden yönetilir:
```csharp
cart.AddItem(item);
cart.RemoveItem(cartItemId);
cart.UpdateItemQuantity(cartItemId, newQty);
cart.Clear();
```

### Mevcut Entity'ler
```
Domain/Entities/
├── Cart/
│   ├── Cart.cs             ← Aggregate Root
│   ├── CartItem.cs
│   └── CartOwnerType.cs    ← enum: Guest | User
├── Order/
│   ├── Order.cs
│   ├── OrderItem.cs
│   └── OrderStatus.cs
├── Product/
│   └── Product.cs
└── Category/
    └── Category.cs
```

### Domain Kuralı vs Erişim Kuralı
| Soru | Cevap | Koyulacağı yer |
|---|---|---|
| "Sepet öğesi miktarı 0 olamaz" | Domain kuralı | `CartItem.UpdateQuantity()` |
| "Ödeme yapmak için giriş gerekli" | **Erişim kuralı** | API katmanı `[Authorize]` |
| "Sepet en az 1 ürün içermeli" | Domain kuralı | `Cart.Checkout()` metodu |

> **Neden "checkout auth gerektirir" domain kuralı değil?**
> Domain entity'si HTTP, JWT, cookie kavramı bilmez. Yarın "misafir checkout" açılsa
> sadece API'daki `[Authorize]` kaldırılır; `Cart` entity'si hiç değişmez.
> Kural kaldırılınca entity bozuluyorsa → domain kuralıdır.
> Kural kaldırılınca sadece politika değişiyorsa → erişim kuralıdır.

---

## 4. Application Katmanı

### CQRS Yapısı (MediatR)
Her özellik kendi klasöründe yaşar:
```
Features/Carts/
├── Commands/
│   ├── AddToCart/
│   │   ├── AddToCartCommand.cs       ← IRequest<Guid>
│   │   ├── AddToCartHandler.cs       ← IRequestHandler
│   │   └── AddToCartCommandValidator.cs ← AbstractValidator
│   ├── UpdateCartItem/
│   ├── RemoveFromCart/
│   └── ClearCart/
└── Queries/
    ├── GetCart/
    └── GetUserCart/
```

### MediatR Pipeline
```
Controller → IMediator.Send(command)
               ↓
         ValidationBehaviour   ← FluentValidation otomatik çalışır
               ↓
           Handler              ← İş mantığı
               ↓
          Repository / UoW
```

**`ValidationBehaviour`** (`Common/Behaviours/ValidationBehaviour.cs`):
- Her command/query için kayıtlı validator'ı bulur.
- Hata varsa `ValidationException` fırlatır; handler çalışmaz.
- Yeni validator eklenince pipeline otomatik çalışır, handler değişmez.

### Arayüzler
```
Common/Interfaces/
├── IRepository<T>        ← Generic CRUD
├── ICartRepository       ← GetByOwnerAsync, GetWithItemsAsync, CartExistsAsync
├── IOrderRepository
├── IProductRepository
├── ICategoryRepository
└── IUnitOfWork           ← SaveChanges, Transaction yönetimi
```

### DTO Kuralı
- `Command` DTO'lar input'u taşır; domain entity içermez.
- `CartDto`, `OrderDto` vb. output'tur; client bu tipleri görür.
- `MappingProfile` (`Common/Mappings/`) entity → DTO dönüşümünü yönetir.

---

## 5. Infrastructure Katmanı

### EF Core
- `AppDbContext` tüm `DbSet`'leri ve entity konfigürasyonlarını içerir.
- Her entity için `modelBuilder.Entity<T>()` bloğu vardır.

### Repository Pattern
```
Repository<T>          ← Generic: Add, GetById, GetAll, Update, Delete
  ├── CartRepository   ← + GetByOwnerAsync(ownerType, ownerId)
  ├── OrderRepository
  ├── ProductRepository
  └── CategoryRepository
```

### Unit of Work
`UnitOfWork` tek bir `DbContext` üzerinde tüm repository'leri lazy init eder.
Transaction yönetimi `BeginTransactionAsync` / `CommitTransactionAsync` ile yapılır.

### DI Kaydı
`InfrastructureServiceExtension.AddInfrastructureServices(connectionString)`:
```csharp
services.AddDbContext<AppDbContext>(...);
services.AddScoped<IUnitOfWork, UnitOfWork>();
services.AddScoped<ICartRepository, CartRepository>();
services.AddScoped<IOrderRepository, OrderRepository>();
services.AddScoped<IProductRepository, ProductRepository>();
services.AddScoped<ICategoryRepository, CategoryRepository>();
```

---

## 6. API Katmanı

### Program.cs Kayıt Sırası
```csharp
// 1. MediatR — tüm handler'ları tara + ValidationBehaviour pipeline
builder.Services.AddMediatR(cfg => {
    cfg.RegisterServicesFromAssembly(typeof(AddToCartHandler).Assembly);
    cfg.AddOpenBehavior(typeof(ValidationBehaviour<,>));
});

// 2. AutoMapper — MappingProfile
builder.Services.AddAutoMapper(cfg => cfg.AddProfile<MappingProfile>());

// 3. FluentValidation — tüm validator'ları tara
builder.Services.AddValidatorsFromAssembly(typeof(AddToCartCommandValidator).Assembly);

// 4. Infrastructure (DbContext + Repos + UoW)
builder.Services.AddInfrastructureServices(connectionString);

// 5. Cookie tabanlı misafir kimliği
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<IGuestIdService, GuestIdService>();
```

### Mevcut Controller'lar
| Controller | Route | Açıklama |
|---|---|---|
| `CartController` | `GET /api/cart` | Sepeti getir (Guest veya User) |
| | `POST /api/cart/items` | Ürün ekle |
| | `PUT /api/cart/items/{itemId}` | Miktar güncelle |
| | `DELETE /api/cart/items/{itemId}` | Ürün kaldır |
| | `DELETE /api/cart` | Sepeti temizle |

### Base Controller
```
API/Controllers/
├── Base/
│   └── ApiControllerBase.cs   ← Tüm controller'ların türetileceği temel sınıf
├── CartController.cs
└── (OrderController.cs, vb.)
```

`ApiControllerBase` (`Controllers/Base/ApiControllerBase.cs`):
- `[ApiController]` attribute'unu merkezi taşır.
- `ResolveOwner()` → JWT varsa `User`, yoksa cookie'den `Guest` döner.
- Tüm controller'lar buradan türer: `class XyzController : ApiControllerBase`

**Kural:** Controller'a özel helper'lar (ör. `ResolveCartAsync`) ilgili controller'da kalır.
Birden fazla controller'ın kullanacağı helper'lar `ApiControllerBase`'e taşınır.

---

## 7. Sepet (Cart) Mimarisi

### OwnerType + OwnerId Deseni
Hem misafir hem kayıtlı kullanıcı aynı `Cart` entity'si ile temsil edilir:

```csharp
public enum CartOwnerType { Guest, User }

public class Cart
{
    public CartOwnerType OwnerType { get; private set; }  // Guest | User
    public Guid OwnerId { get; private set; }             // guestId | userId
}
```

**Avantaj:** "UserId dolu mu, GuestId dolu mu?" karmaşası yok.
Tek alan seti, composite unique index: `(OwnerType, OwnerId)`.

### Neden Bu Tasarım?
| Alternatif | Sorun |
|---|---|
| `UserId?` + `GuestId?` | İkisi de dolu olabilir mi? Hangisi geçerli? |
| Sadece `UserId` | Misafir sepeti desteklenemiyor |
| `OwnerType` + `OwnerId` ✅ | Temiz, tek bakışta anlaşılır, validasyon kolay |

### EF Core Index
```csharp
entity.HasIndex(e => new { e.OwnerType, e.OwnerId }).IsUnique();
```

---

## 8. Misafir / Kullanıcı Sepet Akışı

```
İstek gelir
    │
    ▼
CartController.ResolveOwner()
    ├── JWT/Cookie auth var?  → OwnerType.User  + ClaimTypes.NameIdentifier → userId
    └── Yok?                 → OwnerType.Guest + GuestIdService.GetOrCreateGuestId()
    │
    ▼
MediatR Command / Query (OwnerType, OwnerId ile)
    │
    ▼
ICartRepository.GetByOwnerAsync(ownerType, ownerId)
```

### GuestIdService
`API/Services/GuestIdService.cs`:
- `guest_id` cookie'yi okur; varsa parse eder, yoksa yeni `Guid` oluşturur.
- Cookie: `HttpOnly=true`, `Secure=true`, `SameSite=Strict`, `Expires=30 gün`.

---

## 9. Kural Koyma Yeri

```
Yeni bir kural ekleyeceksin…
    │
    ├── Entity'nin VAROLUŞ bütünlüğü mü? (miktar < 0, boş isim…)
    │       → Domain entity metoduna koy
    │
    ├── Use case akışı mı? (aynı üründen 2 sepet olmasın…)
    │       → Application Handler'a koy
    │
    ├── Input formatı / zorunlu alan mı?
    │       → FluentValidation Validator'a koy
    │
    └── Kim erişebilir? (giriş şart mı, rol var mı?)
            → API Controller [Authorize] veya Policy'e koy
```

---

## 10. Veritabanı Bağlantısı

### appsettings.json (Geliştirme)
```json
"ConnectionStrings": {
  "DefaultConnection": "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=ETicaretDb;Integrated Security=True;MultipleActiveResultSets=True;Encrypt=True;TrustServerCertificate=True;Application Name=ETicaretSitesi"
}
```

### Parametre Açıklamaları
| Parametre | Değer | Neden |
|---|---|---|
| `Data Source` | `(localdb)\MSSQLLocalDB` | LocalDB instance |
| `Initial Catalog` | `ETicaretDb` | **Zorunlu** — EF hangi DB'yi yaratacağını bilir |
| `Integrated Security` | `True` | Windows kimlik doğrulama (şifre yok) |
| `MultipleActiveResultSets` | `True` | EF Core async sorgular için gerekli |
| `Encrypt` | `True` | Bağlantı şifreli |
| `TrustServerCertificate` | `True` | LocalDB self-signed sertifika |
| `Application Name` | `ETicaretSitesi` | SSMS'te bağlantı kaynağını görmek için |

> ⚠️ `Pooling=False` ve `Command Timeout=2147483647` gibi SSMS'e özel parametreler
> uygulama bağlantı dizesine **eklenmemeli**: biri performansı, diğeri güvenilirliği etkiler.

### Migration Komutları
```powershell
# İlk migration oluştur
dotnet ef migrations add InitialCreate --project ETicaretSitesi.Infrastructure --startup-project ETicaretSitesi.API

# Veritabanını güncelle
dotnet ef database update --project ETicaretSitesi.Infrastructure --startup-project ETicaretSitesi.API
```

---

## 11. Yeni Özellik Ekleme Kontrol Listesi

```
Yeni bir özellik eklenirken izlenen sıra:

[ ] 1. Domain  — Entity metodu veya yeni entity/enum
[ ] 2. Application/Interfaces — Yeni repository metodu gerekiyorsa interface'e ekle
[ ] 3. Application/Features — Command veya Query + Handler + Validator
[ ] 4. Application/Dtos — Gerekli DTO sınıfları
[ ] 5. Application/Mappings — MappingProfile güncelle
[ ] 6. Infrastructure/Repositories — IRepository impl. güncelle
[ ] 7. Infrastructure/AppDbContext — Yeni entity varsa konfigürasyon ekle
[ ] 8. API/Controllers — Endpoint ekle
[ ] 9. dotnet ef migrations add <MigrationName>
[ ]10. Build + Test
```
