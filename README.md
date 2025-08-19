# Paltrack Assessment — Angular + .NET 8

This monorepo contains both the **Angular frontend** and the **.NET 8 Web API** backend.

```
paltrack-assessment/
├─ backend/    # .NET 8 Web API (JWT, EF Core/SQLite, Swagger)
└─ frontend/   # Angular app (Login + DevExtreme DataGrid + Excel export)
```

---

## Prerequisites

- **.NET 8 SDK**
- **Node.js 18+** (LTS recommended)
- **Angular CLI** (global): `npm i -g @angular/cli`
- (Optional) **EF Core CLI**: `dotnet tool install --global dotnet-ef`

---

## Backend — .NET 8 Web API

### Restore, Build & Run
```bash
cd backend
dotnet restore App.sln
dotnet build App.sln
dotnet run --project Api/Api.csproj
```

- Swagger: open the URL shown in the console (e.g., `https://localhost:53308/swagger`)
- Seeded demo user: `demo@demo.com` / `Demo@123`

### Database (SQLite) & Migrations
```bash
# from the backend folder
dotnet ef migrations add Initial -p Infrastructure/Infrastructure.csproj -s Api/Api.csproj
dotnet ef database update -s Api/Api.csproj
```
- SQLite file location (example): `Api/app.db`

### Tests (if included)
```bash
cd backend/tests/Application.Tests
dotnet test
```

---

## Frontend — Angular (DevExtreme)

### Dev Setup
```bash
cd frontend
npm install
npm run start
# open http://localhost:4200
```
This runs the Angular dev server **with the proxy**, so requests to `/api/*` are forwarded to the backend.

### API Proxy (dev)
Check `frontend/proxy.conf.json` and set the backend port:
```json
{
  "/api": {
    "target": "https://localhost:53308",
    "secure": false,
    "changeOrigin": true,
    "logLevel": "debug"
  }
}
```
> Replace **53308** with your API’s HTTPS port shown by the backend.

`package.json` scripts should include:
```json
{
  "scripts": {
    "start": "ng serve --proxy-config proxy.conf.json",
    "build": "ng build --configuration production"
  }
}
```

### Direct API Calls (no proxy) – optional
If you don’t use the proxy, point your services at the full API URL and **enable CORS** on the backend.
```ts
@Injectable({ providedIn: 'root' })
export class RecordsService {
  private base = 'https://localhost:53308/api/records';
  constructor(private http: HttpClient) {}
  load(loadOptions: any) {
    return this.http.post<any>(`${this.base}/load`, loadOptions);
  }
}
```

### Auth & Grid Notes
- Login posts to `/api/auth/login`; JWT is stored in **`localStorage['paltrack.jwt']`** and sent via `Authorization: Bearer <token>`.
- Grid calls `/api/records/load` (server paging/sorting), with client-side grouping and **Excel export** (ExcelJS + native Save dialog with FileSaver fallback).

### Build (Production)
```bash
cd frontend
npm run build
```
Output goes to `dist/<app-name>/browser/`. To serve the Angular build from the API:

1. Copy `dist/<app-name>/browser/*` → `backend/Api/wwwroot/`  
2. In the backend `Program.cs`, ensure:
```csharp
app.UseDefaultFiles();
app.UseStaticFiles();
```
3. Run the API and browse its base URL.

---

## Troubleshooting

- **401 Unauthorized** → Make sure you’re logged in and the JWT is included on requests.  
- **CORS errors in dev** → Use the Angular proxy or enable CORS on the API.  
- **Pager buttons disappear** → Ensure the backend returns `totalCount` (set `RequireTotalCount = true` when using DevExtreme `DataSourceLoader`).  
- **Grouping errors (E1037)** → Keep grouping client-side unless your backend returns grouped structures.

---

## Nice to have (scripts to run both)

From two terminals:

**Terminal A (backend)**
```bash
cd backend
dotnet run --project Api/Api.csproj
```

**Terminal B (frontend)**
```bash
cd frontend
npm run start
```

> Or create a convenience script using `concurrently` from the `frontend` side if you like:
```bash
cd frontend
npm i -D concurrently
# in package.json add:
# "dev:all": "concurrently \"dotnet run --project ../backend/Api/Api.csproj\" \"ng serve --proxy-config proxy.conf.json\""
npm run dev:all
```

---

## License

MIT (or your choice)

