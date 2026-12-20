# E-Commerce API – pregled aplikacije

ASP.NET Core Web API (.NET 8) + EF Core Code First + SQL Server, JWT autentikacija, WPF klijent.
Arhitektura je ista kao u projektu Kuharica.

## 1. Slojevi i ovisnosti

```mermaid
flowchart TD
    WPF["WPF klijent"] -- "HTTP / JSON + JWT" --> API["E-Commerce-ASP.NET (API)<br/>Controllers, Middleware, Auth"]
    API --> BLL["E-Commerce.BLL<br/>Services, DTOs, AutoMapper"]
    API --> DAL["E-Commerce.DAL<br/>AppDbContext, Repo"]
    API --> DOM
    BLL --> DOM["E-Commerce.Domain<br/>Entities, Enums, Interfaces"]
    DAL --> DOM
    DAL -- "EF Core" --> DB[("SQL Server")]
    TEST["Unit-Tests<br/>xUnit + Moq"] --> BLL
    TEST --> DOM
```

Strelica znači "referencira". Domain ne ovisi ni o čemu; BLL i DAL se međusobno ne znaju – spaja ih API kroz DI u `Program.cs`.

| Sloj | Što sadrži | Smije znati za |
|---|---|---|
| **Domain** | `Entities`, `Enums`, `Interfaces` (repozitoriji, `ICrud<T>`) | ništa |
| **DAL** | `AppDbContext`, `Configurations` (Fluent API), `Migrations`, `Repo` (implementacije repozitorija), `AddDalServices()` | Domain |
| **BLL** | `DTOs`, `Interface` (servisi), `Services`, `Exceptions`, `Mappings` (AutoMapper), `Security/PasswordHasher`, `AddBllServices()` | Domain |
| **API** | `Controllers`, `Auth/TokenService`, `Extensions` (JWT, Swagger), `Middleware/GlobalExceptionMiddleware`, Serilog, `Program.cs` | BLL, DAL, Domain |
| **Unit-Tests** | xUnit + Moq testovi servisa (repozitoriji se mockaju) | BLL, Domain |

**Ključna ideja:** BLL radi s *interfejsima* repozitorija iz Domaina (`IProductRepository`), a ne zna za EF Core. DAL ih implementira. API u `Program.cs` sve spoji kroz Dependency Injection.

## 2. Tok jednog zahtjeva

```mermaid
sequenceDiagram
    participant W as WPF klijent
    participant M as Middleware<br/>(Serilog, Exception, JWT)
    participant C as ProductController
    participant S as ProductService (BLL)
    participant R as ProductRepository (DAL)
    participant D as AppDbContext / SQL Server
    W->>M: GET /api/products/5 + Bearer token
    M->>C: zahtjev prošao autentikaciju
    C->>S: GetById(5)
    S->>R: GetById(5) preko IProductRepository
    R->>D: LINQ upit
    D-->>R: Product
    R-->>S: Product (entitet)
    S-->>C: ProductDto (AutoMapper)
    C-->>W: 200 OK + JSON
    Note over S,M: ako proizvod ne postoji: NotFoundException → middleware → 404
```

Isto, korak po korak:
```
1. WPF šalje  GET /api/products/5   (Header: Authorization: Bearer <token>)
2. Serilog request logging  → zapisuje zahtjev
3. GlobalExceptionMiddleware → omata sve ispod u try/catch
4. Authentication/Authorization → provjeri JWT i [Authorize(Roles="Admin")]
5. ProductController.GetById(5)
6.   → IProductService.GetById(5)            (BLL)
7.       → IProductRepository.GetById(5)     (interfejs u Domainu)
8.           → ProductRepository             (DAL) → AppDbContext → SQL Server
9.       ← Product (entitet)
10.  ← AutoMapper: Product → ProductDto
11. ← 200 OK + JSON
```

Greške: servis baci `NotFoundException` → middleware je uhvati → `404` + `ErrorResponse` JSON.
`ConflictException` → `409`, sve ostalo → `500`.

## 3. Entiteti i veze

```mermaid
classDiagram
    direction LR
    class User {
        Id
        UserName
        Email
        PasswordHash
        PasswordSalt
        Role
    }
    class Address {
        Id
        Street
        City
        PostalCode
        Country
        AddressType
        UserId
    }
    class Category {
        Id
        Name
        Description
    }
    class Product {
        Id
        Name
        Description
        Price
        BasePrice
        LowestPrice30Days
        StockQuantity
        CategoryId
    }
    class Cart {
        Id
        UserId
    }
    class CartItem {
        CartId
        ProductId
        Quantity
    }
    class Order {
        Id
        OrderDate
        Status
        TotalAmount
        UserId
        AddressId
    }
    class OrderItem {
        OrderId
        ProductId
        Quantity
        UnitPrice
    }
    User "1" -- "1" Cart : ima
    User "1" -- "N" Address : ima
    User "1" -- "N" Order : naručuje
    Category "1" -- "N" Product : sadrži
    Address "1" -- "N" Order : adresa dostave
    Cart "1" -- "N" CartItem
    Product "1" -- "N" CartItem
    Order "1" -- "N" OrderItem
    Product "1" -- "N" OrderItem
```

Veze M:N: **Cart ↔ Product** (preko `CartItem`) i **Order ↔ Product** (preko `OrderItem`).

| Entitet | Važna polja | Napomena |
|---|---|---|
| `User` | UserName, Email, PasswordHash, PasswordSalt, Role | `Role` je enum (User / Admin) |
| `Address` | Street, City, PostalCode, Country, AddressType, UserId | `AddressType` je enum (Private / Business) |
| `Category` | Name, Description | |
| `Product` | Name, Description, Price, BasePrice, LowestPrice30Days, StockQuantity, CategoryId | `BasePrice` = bazna cijena (10.9.2026.), `LowestPrice30Days` = najniža cijena 30 dana prije sniženja; obje opcionalne, postavlja admin |
| `Cart` | UserId | jedna košarica po korisniku |
| `CartItem` | CartId, ProductId, Quantity | **M:N** Cart ↔ Product, kompozitni ključ |
| `Order` | OrderDate, Status, TotalAmount, UserId, AddressId | `Status` je enum `OrderStatus` |
| `OrderItem` | OrderId, ProductId, Quantity, UnitPrice | **M:N** Order ↔ Product, kompozitni ključ; `UnitPrice` = cijena u trenutku kupnje |

Enumi: `Role { User, Admin }`, `OrderStatus { Created, Paid, Sent, Delivered, Canceled }`, `AddressType { Private, Business }`.

## 4. Glavni scenariji (flow)

**Registracija / prijava**
```
POST /api/auth/register → AuthService: provjeri postoji li UserName (ConflictException)
                         → PasswordHasher: hash + salt → UserRepository.Create → (kreira i praznu Cart)
POST /api/auth/login    → AuthService: dohvati usera, provjeri hash
                         → TokenService: JWT s claimovima (Id, UserName, Role) → vrati token
```

**Katalog**
```
GET  /api/categories, /api/products?categoryId=   → svi (i anonimni)
POST/PUT/DELETE /api/products, /api/categories     → samo Admin
```

**Košarica**
```
GET    /api/cart                → košarica prijavljenog korisnika (UserId iz tokena)
POST   /api/cart/items          → { productId, quantity }; provjeri zalihu; ako stavka postoji → poveća količinu
PUT    /api/cart/items/{productId}
DELETE /api/cart/items/{productId}
```

**Checkout / narudžba**

```mermaid
flowchart LR
    A["POST /api/orders"] --> B{"Košarica prazna?"}
    B -- da --> X["400 greška"]
    B -- ne --> C{"Ima dovoljno<br/>na zalihi?"}
    C -- ne --> Y["409 Conflict"]
    C -- da --> D["Umanji zalihu"] --> E["Kreiraj Order + OrderItems<br/>UnitPrice = trenutna cijena"] --> F["TotalAmount = Σ"] --> G["Isprazni košaricu"] --> H["201 Created"]
```

```
POST /api/orders { addressId }
  1. dohvati Cart + CartItems (prazna → greška)
  2. za svaku stavku: provjeri StockQuantity, umanji zalihu
  3. kreiraj Order (Status = Created) + OrderItems (UnitPrice = trenutna Price)
  4. TotalAmount = Σ Quantity × UnitPrice
  5. isprazni košaricu
GET  /api/orders                  → moje narudžbe
GET  /api/orders/all              → Admin: sve narudžbe
PUT  /api/orders/{id}/status      → Admin: promjena statusa
```

**Admin – korisnici**
```
GET /api/users, PUT /api/users/{id}/role, DELETE /api/users/{id}
```

## 5. Redoslijed izrade
1. Domain → 2. DAL (DbContext, Configurations, migracija + seed) → 3. BLL → 4. API → 5. testovi → 6. WPF → 7. IIS.
Detaljan napredak: `plan.md`.
