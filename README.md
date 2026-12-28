# AutoRent
Seminar project for course Software development II

## Run

1. Copy `.env.example` to `.env` and set the database password, JWT key and PayPal sandbox credentials.
2. Start SQL Server:

```
docker compose up -d
```

3. Start the API from `AutoRent/AutoRent.WebAPI`:

```
dotnet run
```

The API reads the connection string and JWT key from `.env` and applies the database migration on startup.

4. Start the desktop client from `AutoRent/UI/autorent_desktop`:

```
flutter run -d windows
```

5. Start the mobile client from `AutoRent/UI/autorent_mobile`:

```
flutter run
```

Both clients read the API address from `API_BASE_URL`. Desktop defaults to `http://localhost:5126`. Android emulator defaults to `http://10.0.2.2:5126`.

```
flutter run --dart-define=API_BASE_URL=http://localhost:5126
```

## Test accounts

| Username | Password | Role |
| --- | --- | --- |
| desktop | test | Admin |
| mobile | test | Customer |
