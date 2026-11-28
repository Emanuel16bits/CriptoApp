# CriptoApp - Gestor de cartera de criptomonedas

Trabajo final de Programación III. Frontend en Vue 3 (Vite), backend en ASP.NET (C#) y base de datos SQL Server.

## Requisitos
- .NET SDK (el proyecto apunta a net10.0)
- Node.js 18 o superior
- SQL Server (por defecto usa LocalDB, que viene con Visual Studio)

## Backend
1. Si no usás LocalDB, cambiá la cadena `DefaultConnection` en `CriptoBackend/appsettings.json` por la de tu servidor SQL.
2. Desde la carpeta `CriptoBackend`: `dotnet run`
3. La API queda en `http://localhost:5277`. Al iniciar, crea la base `CriptoPortfolioDB` y la tabla `Transactions` si no existen.

## Frontend
1. Desde la carpeta `CriptoFrontend`: `npm install`
2. `npm run dev` y abrir la URL que muestra Vite (normalmente `http://localhost:5173`).

## Endpoints
| Método | Ruta | Descripción |
|--------|------|-------------|
| POST | /api/transactions | Crea una compra o venta (calcula el monto con el precio de CriptoYa) |
| GET | /api/transactions | Lista todas las transacciones |
| GET | /api/transactions/{id} | Obtiene una transacción |
| PATCH | /api/transactions/{id} | Edita los campos enviados (edición manual, sin recalcular) |
| DELETE | /api/transactions/{id} | Elimina una transacción |
| GET | /api/portfolio | Cartera actual: cantidad y valor por cripto, y total |


## Tecnologías
- Frontend: Vue 3, Vite y axios (cliente HTTP)
- Backend: ASP.NET Core (.NET 10), Entity Framework Core y SQL Server
- API externa: CriptoYa (precios de las criptomonedas)

## Estructura del proyecto
- `CriptoBackend/Models`: entidad `Transaction` y `AppDbContext`
- `CriptoBackend/Services`: `CriptoYaService` (consulta de precios)
- `CriptoBackend/Controllers`: `TransactionsController` y `PortfolioController`
- `CriptoFrontend/src/components`: `TransactionForm`, `TransactionList`, `TransactionDetail` y `CarteraActual`
- `CriptoFrontend/src/services/api.js`: llamadas HTTP con axios
