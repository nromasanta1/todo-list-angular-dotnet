# To Do List (Angular + .NET 8 Web API)

A simple TODO app. Users can view, add, and delete items. Frontend uses the latest Angular; backend is .NET 8 Web API with in-memory storage.

## Tech
- Angular (latest)
- .NET 8 Web API
- In-memory data (no database)

## Run locally

### Backend
```bash
cd TodoApi
dotnet restore
dotnet run
# default: http://localhost:5215

### Frontend
```bash
cd todo-web
npm install
ng serve
# default: http://localhost:4200

## Special Instructions
- Make sure the backend is running before starting the frontend.
- If port 4200 is in use, run frontend with: `ng serve --port 4201`
- The app uses in-memory storage — data resets on refresh.
