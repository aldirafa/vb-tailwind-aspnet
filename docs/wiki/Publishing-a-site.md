```
dotnet publish -c Release -o out
```

The `out` folder holds the site with minified and compressed CSS. The server needs the ASP.NET Core 10 runtime, but neither the SDK nor Tailwind. Start the site with `dotnet MySite.dll`.

Visual Studio saves publish profiles in `My Project/PublishProfiles`. To use one in a terminal, run `dotnet publish -p:PublishProfile=ProfileName`.

The result is an ordinary ASP.NET Core app, so Microsoft's guides for [IIS](https://learn.microsoft.com/aspnet/core/host-and-deploy/iis/), [Linux with Nginx](https://learn.microsoft.com/aspnet/core/host-and-deploy/linux-nginx) and [Azure App Service](https://learn.microsoft.com/azure/app-service/quickstart-dotnetcore) apply.

## Things to check

- **HTTPS:** outside development, the site redirects to HTTPS and sends an HSTS header. For a site without HTTPS, such as on an intranet, set `RequireHttps` to `false` in `appsettings.json`, or set the environment variable `RequireHttps=false`.
- **Behind a proxy that handles HTTPS:** [forward its headers](https://learn.microsoft.com/aspnet/core/host-and-deploy/proxy-load-balancer), or turn `RequireHttps` off and let the proxy redirect.
- **More than one server:** share the [data protection keys](https://learn.microsoft.com/aspnet/core/security/data-protection/configuration/overview), or forms loaded from one server are refused by another.
- **Build servers without access to GitHub:** put the Tailwind CLI on the machine and pass `-p:TailwindCliPath=/path/to/tailwindcss`.
