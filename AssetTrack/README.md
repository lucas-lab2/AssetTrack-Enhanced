# AssetTrack
IT inventory management for small companies. Blazor Interactive Server, .NET 10, SQLite and ASP.NET Core Identity. No external API or public registration.

## Run on macOS
Install .NET 10 SDK and VS Code with C# support. Open this folder in VS Code. In the terminal:
```sh
export ADMIN_EMAIL=admin@example.test
read -s 'ADMIN_PASSWORD?Choose a strong local password: '
export ADMIN_PASSWORD
dotnet restore
dotnet run --urls http://localhost:5000
```
Open http://localhost:5000 and sign in with the values you entered. The first run creates the database and sample inventory. The password must satisfy Identity complexity requirements. Do not commit credentials. Confirm NuGet package versions on nuget.org; Microsoft packages are pinned to 10.0.16. Test packages are pinned in the test project.

## Use guide
Devices: search, filter, page, add, edit, view details or delete unused devices. Assigned status is controlled by assignment operations. Employees: add, edit, deactivate or delete employees without history. Assignments: select available equipment and an active employee, assign, then return when finished. History is accessible from device details and employee directory. Users: admins create accounts with Admin or User role; Users have read-only access. Sign out from the navigation.

## Render deployment
Push the extracted project to a GitHub repository. In Render create a Blueprint from that repository using render.yaml. Set ADMIN_EMAIL and a unique strong ADMIN_PASSWORD in the secret settings. The Docker service listens on port 10000; the persistent disk holds SQLite and data protection keys. Use a single instance. Persistent disks and starter plans may cost money; verify current pricing and dashboard options. Free ephemeral storage is not suitable for durable SQLite. Deploy, open the URL, sign in, create a device, restart the service and verify it remains. Back up the disk regularly.

## Tests
`dotnet test tests/AssetTrack.Tests.csproj` runs the included rule tests. See docs/QA.md for manual checks. This source has not been compiled or run in the delivery environment. Database initialization currently uses EnsureCreated rather than EF migrations; do not switch an existing database to migrations without a migration plan. Custom local CSS is used instead of Bootstrap. These are deviations from the requested technology details.

## QR labels and warranty notifications
Open a device's details to see its locally generated QR code; open Print inventory label and press Cmd+P. The QR encodes the asset tag, not a URL. QRCoder 1.6.0 is the only additional application package; confirm availability on nuget.org.
Admins can open Notifications, run a check and preview the generated emails. The background worker checks at startup and every 24 hours. Set WARRANTY_DAYS (default 30) to change the window. Messages are simulated .eml files in DATA_DIR/outbox (data/outbox locally), with example.test addresses; no SMTP, API keys or actual delivery. Keep the outbox on the Render persistent disk: its files also prevent repeat alerts for the same asset tag. Changing an asset tag creates a new notification identity; deleting an outbox file allows another alert. No public access to the files is provided.

Deployment: for a repository containing the AssetTrack folder, set Render Root Directory to AssetTrack. Never upload runtime databases or keys.
