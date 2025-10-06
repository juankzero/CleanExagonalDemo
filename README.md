# HexClothing — API RESTful con Arquitectura Hexagonal (.NET 8)

## Estructura (Dominio / Aplicación / Adaptadores)
```
HexClothing/
├─ src/
│  ├─ Domain/                     # Dominio: Entidades y Puertos
│  │  ├─ Entities/Product.cs
│  │  └─ Ports/IProductRepository.cs
│  ├─ Application/                # Aplicación: Casos de uso / Servicios
│  │  └─ Services/ProductService.cs
│  └─ Adapters/
│     ├─ Outbound.InMemory/       # Adaptador de salida (implementa puertos)
│     │  └─ InMemoryProductRepository.cs
│     └─ Inbound.WebApi/          # Adaptador de entrada (API REST)
│        ├─ Program.cs
│        ├─ Controllers/ProductsController.cs
│        └─ DTOs/DTOs.cs
└─ tests/
   ├─ Application.Tests/
   │  └─ ProductServiceTests.cs
   └─ WebApi.Tests/
      └─ ProductsEndpointTests.cs
```

### Referencias entre proyectos
- `Application -> Domain`
- `Adapters.Outbound.InMemory -> Domain`
- `Adapters.Inbound.WebApi -> Application` **y** `Adapters.Outbound.InMemory`

## Cómo ejecutar
Requisitos: .NET SDK 8.0+

```bash
cd src/Adapters/Inbound.WebApi
dotnet run
```

La API expondrá Swagger en `http://localhost:5000/swagger` (o puerto asignado por Kestrel).

## Endpoints (GET/POST)
### Crear (POST)
```bash
curl -X POST http://localhost:5000/api/products  -H "Content-Type: application/json"  -d '{"sku":"SKU-001","name":"Camisa Niño","category":"Ropa Niño","price":399,"stock":10}'
```

Respuesta 201:
```json
{
  "id": "GUID",
  "sku": "SKU-001",
  "name": "Camisa Niño",
  "category": "Ropa Niño",
  "price": 399,
  "stock": 10
}
```

### Obtener todos (GET)
```bash
curl http://localhost:5000/api/products
```

### Obtener por Id (GET)
```bash
curl http://localhost:5000/api/products/{id}
```

## Pruebas
Desde la raíz:

```bash
dotnet test
```

- **Application.Tests** valida reglas del servicio (casos de uso).
- **WebApi.Tests** realiza una prueba end‑to‑end de POST y luego GET.

## Justificación Hexagonal
- **Dominio**: Modelo `Product` y **puerto** `IProductRepository`.
- **Aplicación**: **Servicio** `ProductService` (caso de uso) depende del puerto.
- **Adaptadores**:
  - **Outbound**: `InMemoryProductRepository` implementa `IProductRepository`.
  - **Inbound**: `ProductsController` traduce HTTP ↔ use cases (DTOs).
- **Inversión de dependencias**: la app conoce **interfaces** del Dominio; los adaptadores conocen **implementaciones**.
