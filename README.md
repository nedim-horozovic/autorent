# AutoRent

Seminar project for course Software development II.

## Run

1. Copy `.env.example` to `.env` and set the database password, JWT key, RabbitMQ password and PayPal sandbox credentials.

2. Start SQL Server, RabbitMQ, Mailpit, the API and the worker:

```
docker compose up --build -d
```

The API reads the connection string and JWT key from the environment and applies the database migration on startup. Mailpit keeps outgoing email. Open `http://localhost:8025` to read a password reset message.

3. Start the desktop client from `AutoRent/UI/autorent_desktop`:

```
flutter run -d windows
```

4. Start the mobile client from `AutoRent/UI/autorent_mobile`:

```
flutter run
```

Both clients read the API address from `API_BASE_URL`. Desktop defaults to `http://localhost:5126`. Android emulator defaults to `http://10.0.2.2:5126`.

```
flutter run --dart-define=API_BASE_URL=http://localhost:5126
```

## Release builds

```
flutter build windows --release
```

```
flutter build apk --release
```

The Windows build is written to `AutoRent/UI/autorent_desktop/build/windows/x64/runner/Release`. The APK is written to `AutoRent/UI/autorent_mobile/build/app/outputs/flutter-apk/app-release.apk`.

## Test accounts

| Username | Password | Role |
| --- | --- | --- |
| desktop | test | Admin |
| mobile | test | Customer |
