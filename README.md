# Fracture Corp

<div align="center">
  <img src="fracturecorp/wwwroot/images/logo.png" alt="Fracture Corp" width="160"/>
</div>

Plataforma de trazabilidad y almacenamiento de datos de productos utilizados en cirugías óseas: solicitudes de material, tarjetas de implante, hojas de gasto y demás tareas.

## Características

- Posibilidad de crear etiquetas independientes para cada producto
- Base de datos con productos previamente registrados (y posibilidad de modificación)
- Multioperatividad por roles: Administrador, Calidad y Comercial
- Tarjetas de implante con adjuntos, firmas digitales y generación de PDF
- Registro de usuarios con **bootstrap de primera ejecución**: el primer usuario se crea sin sesión y, al existir, el endpoint se cierra solo y exige rol Administrador

## Ficha técnica

| Capa | Tecnología |
|---|---|
| Backend | ASP.NET Core 10 |
| ORM | Entity Framework Core 10 |
| Base de datos | SQL Server |
| Autenticación | Cookies + Claims |
| Hashing | BCrypt.Net-Next |

## Setup local

- `git clone https://github.com/arevalocamacholuisantonio-hash/fracturecorp.git`
- `cd fracturecorp`
- `dotnet ef database update --project fracturecorp`
- `dotnet run --project fracturecorp`

# Logo creado por David Felipe Hernández

<img width="810" height="812" alt="image" src="https://github.com/user-attachments/assets/17cc6358-154b-49a1-9593-b2c9baf5d230" />
