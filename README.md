# Mascotas Costa Rica - Caso practico #2 (SC-701 Programacion Avanzada)

Aplicacion MVC + API REST para la clinica veterinaria: dueños, mascotas y citas medicas.
.NET 10, Entity Framework Core, SQL Server (LocalDB), patron Repository e inyeccion de dependencias.

## Proyectos (arquitectura por capas, como el repo del profesor)

| Proyecto | Responsabilidad |
| --- | --- |
| `MascotasCostaRica.Domain` | Entidades `Duenno`, `Mascota`, `Cita` |
| `MascotasCostaRica.Infrastructure` | `ApplicationDbContext`, migraciones, `IRepository<T>` generico y repositorios especificos |
| `MascotasCostaRica.Application` | Servicios con las reglas de negocio, DTOs, AutoMapper, `Respuesta<T>` |
| `MascotasCostaRica.Api` | API REST (controladores, middleware global de excepciones) |
| `MascotasCostaRica` | Aplicacion MVC: solo la parte visual, consume la API con un `HttpClient` tipado |
| `MascotasCostaRica.test` | Pruebas xUnit de los servicios (SQLite en memoria) |

## Como ejecutar en Visual Studio

1. Abrir `MascotasCostaRica.slnx`.
2. Clic derecho en la solucion > **Configurar proyectos de inicio** > **Varios proyectos** y poner **Iniciar** en
   `MascotasCostaRica.Api` y en `MascotasCostaRica` (el MVC).
3. Ejecutar (F5). La API crea sola la base de datos `MascotasCostaRicaDb` en LocalDB al iniciar (aplica las migraciones).

La API escucha en `http://localhost:5159` (ajustable en `MascotasCostaRica/appsettings.json`, clave `ApiUrl`).
La cadena de conexion esta en `MascotasCostaRica.Api/appsettings.json`.

## Endpoints de la API

| Metodo | Ruta | Descripcion |
| --- | --- | --- |
| GET/POST | `/api/duennos` | Listar / registrar dueño |
| GET/PUT/DELETE | `/api/duennos/{id}` | Consultar / editar / eliminar (solo si no tiene mascotas) |
| GET/POST | `/api/mascotas?duennoId=` | Listar (opcional por dueño) / registrar mascota |
| GET/PUT/DELETE | `/api/mascotas/{id}` | Consultar / editar / eliminar (solo si no tiene citas) |
| GET | `/api/mascotas/{id}/citas` | Historial de citas de la mascota |
| GET | `/api/citas/futuras` | Citas futuras ordenadas por fecha |
| POST | `/api/citas` | Agendar cita |

## Validaciones

- Telefono del dueño: exactamente 8 digitos.
- Edad de la mascota >= 0 (servicio, DTO y `CHECK` en la base de datos).
- Una mascota no puede tener dos citas a la misma fecha y hora (servicio + indice unico `IX_Cita_Mascota_Fecha`).
- La cita debe ser a futuro.
- Un dueño solo se elimina si no tiene mascotas; una mascota solo si no tiene historial de citas.
- Los ids los asigna la base de datos (IDENTITY), nunca se repiten.

## Pruebas

```powershell
dotnet test
```
