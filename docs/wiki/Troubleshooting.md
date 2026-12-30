**The template is not in Visual Studio.** Restart Visual Studio. Check that `dotnet new list vbtailwind` shows it in a terminal, and that the language filter is not set to C#.

**`Could not find the template package containing template`.** The template is registered twice, for example after installing over it with `--force`, or because of an earlier package name. Uninstall and install again:

```
dotnet new uninstall VbTailwind.Templates
dotnet new uninstall aldirafa.VbTailwind
```

A "not found" message from one of them is fine.

**The site runs in Production, or not on the port in `launchSettings.json`.** Projects made with version 0.1.0 have this file in the wrong folder. Move `Properties/launchSettings.json` to `My Project/launchSettings.json`. .NET looks only there in Visual Basic projects.

**`Two assets found targeting the same path with incompatible asset kinds`.** Projects made with version 0.1.0 or 0.1.1 can fail like this after a CSS change. In the target `IncludeTailwindOutput`, replace the `<ItemGroup>` with [the current one](https://github.com/aldirafa/vb-tailwind-aspnet/blob/main/templates/VbTailwindApp/build/Tailwind.targets).

**`Failed to determine the https port for redirect`.** The site runs without HTTPS while `RequireHttps` is on. See [Publishing a site](Publishing-a-site#things-to-check).

**`NETSDK1198`: a publish profile was not found.** Projects made with version 0.1.2 or earlier need this line in the first `<PropertyGroup>` of the `.vbproj` file:

```xml
<AppDesignerFolder>My Project</AppDesignerFolder>
```

**Git shows a `.vs` folder.** Visual Studio put the solution in a folder above the project. Move `.gitignore` from the project folder to the solution folder.

**A class has no effect.** Check that the full name is in a `.vb` file in `Pages` or `Components`. See [Tailwind CSS](Tailwind-CSS). Then reload the page without the cache (Ctrl+F5).

**Edits to `app.css` do not show.** Use `dotnet watch --no-hot-reload`, or build again in Visual Studio.

**The first build cannot download Tailwind.** Allow `github.com` and `release-assets.githubusercontent.com` in your firewall or proxy. Or download the CLI yourself and set `TailwindCliPath`.

**The hash of the download does not match.** Do not skip the check. Build again; if it repeats, make sure that `TailwindVersion` and the hashes in `build/Tailwind.targets` belong to the same release.

**A form post returns 400.** Add `<%= Html.AntiforgeryToken(context) %>` inside the form.

**`Put the content of <script> in a CDATA section`.** See [raw markup and scripts](Writing-pages#raw-markup-and-scripts).
