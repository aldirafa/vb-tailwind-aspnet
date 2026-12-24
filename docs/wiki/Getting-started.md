You need the [.NET 10 SDK](https://dotnet.microsoft.com/download). Visual Studio 2026 includes it. Install the template as described in the [README](https://github.com/aldirafa/vb-tailwind-aspnet#install).

## Visual Studio

1. Restart Visual Studio after installing the template.
2. Choose **Create a new project** and search for "Tailwind".
3. Name the project and press **F5**.

After an edit, build or run again to see it.

## Terminal

```
dotnet new vbtailwind -lang VB -o MySite
cd MySite
dotnet watch --no-hot-reload
```

Each save rebuilds the CSS and restarts the site. Without `--no-hot-reload`, edits to `Styles/app.css` alone are not picked up.

## The first build

The first build downloads the Tailwind CLI (over 100 MB) from GitHub and checks its SHA-256. It is kept in your local application data folder, so other projects do not download it again. On Windows that is `%LOCALAPPDATA%\tailwindcss-cli`.

## What is in the project

| Path | Purpose |
| --- | --- |
| `Program.vb` | Starts the site and lists its routes |
| `Pages/` | One module per page |
| `Components/` | The layout and the parts that pages share |
| `My Project/launchSettings.json` | The ports and environment used while developing |
| `Styles/app.css` | Tailwind settings, colors and fonts |
| `Web/` | Turns XML literals into HTML |
| `build/Tailwind.targets` | The Tailwind version and the build step |
| `wwwroot/` | Files sent to the browser as they are |
