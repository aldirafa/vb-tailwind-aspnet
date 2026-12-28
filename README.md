<p align="center">
  <img src="./assets/readme/hero.svg" width="100%" alt="vb-tailwind-aspnet: websites in Visual Basic, styled with Tailwind CSS, without Node.js. A VB function returns an XML literal, and the message box it renders is shown below it.">
</p>

[![CI](https://github.com/aldirafa/vb-tailwind-aspnet/actions/workflows/ci.yml/badge.svg)](https://github.com/aldirafa/vb-tailwind-aspnet/actions/workflows/ci.yml)
[![NuGet](https://img.shields.io/nuget/v/aldirafa.VbTailwind)](https://www.nuget.org/packages/aldirafa.VbTailwind)

A project template for Visual Studio and `dotnet new`. It creates an ASP.NET Core website where every page is a Visual Basic function, and Tailwind CSS is compiled as part of the normal build.

<p align="center">
  <img src="./assets/readme/home.png" width="100%" alt="The home page of a new project: a heading on the left, and on the right a Form1 window on a dotted grid that has just answered Hello, Budi!">
</p>

<p align="center"><em>The home page of a new project. The form runs on the server.</em></p>

## Install

You need the [.NET 10 SDK](https://dotnet.microsoft.com/download), which comes with Visual Studio 2026.

```
dotnet new install aldirafa.VbTailwind
```

To build the template from source instead, see [Working on the template](https://github.com/aldirafa/vb-tailwind-aspnet/wiki/Working-on-the-template).

## Create a website

**In Visual Studio:** restart it, choose **Create a new project** and search for "Tailwind".

**In a terminal:**

```
dotnet new vbtailwind -lang VB -o MySite
cd MySite
dotnet watch --no-hot-reload
```

The first build downloads the Tailwind CLI (over 100 MB), checks its SHA-256 and keeps it for your other projects.

## How it works

Visual Basic can hold markup directly in code, as XML literals:

```vb
Public Function Notice(message As String) As XElement
    Return <div role="status" class="border bg-tooltip px-4 py-3"><%= message %></div>
End Function
```

1. **Tailwind reads your `.vb` files** during the build and writes only the classes it finds to `wwwroot/css/app.css`.
2. **ASP.NET Core calls your function** when someone opens the page.
3. **A small renderer writes HTML5**, and encodes every value you insert.

A new project includes a layout, buttons, form fields, a contact form with validation and antiforgery protection, and pages for 404 and server errors.

## Good to know

- Write class names in full. `If(ok, "bg-green-600", "bg-red-600")` works; `"bg-" & color` does not.
- XML literals are stricter than HTML: write `<br/>` and `&#160;`, not `<br>` and `&nbsp;`.
- ASP.NET Core has no official Visual Basic templates, and Razor (`.cshtml`) supports only C#. This template uses neither Razor nor Blazor.

- If Visual Studio puts the solution in a folder above the project, move `.gitignore` to the solution folder. Otherwise Git sees the `.vs` folder there.

## Documentation

The [wiki](https://github.com/aldirafa/vb-tailwind-aspnet/wiki) covers [writing pages](https://github.com/aldirafa/vb-tailwind-aspnet/wiki/Writing-pages), [forms](https://github.com/aldirafa/vb-tailwind-aspnet/wiki/Forms), [Tailwind](https://github.com/aldirafa/vb-tailwind-aspnet/wiki/Tailwind-CSS), [publishing](https://github.com/aldirafa/vb-tailwind-aspnet/wiki/Publishing-a-site) and [troubleshooting](https://github.com/aldirafa/vb-tailwind-aspnet/wiki/Troubleshooting). To change the template itself, see [Working on the template](https://github.com/aldirafa/vb-tailwind-aspnet/wiki/Working-on-the-template).

## License

[MIT](LICENSE)
