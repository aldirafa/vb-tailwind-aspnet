# vb-tailwind-aspnet

A `dotnet new` and Visual Studio template for ASP.NET Core websites written in Visual Basic, styled with Tailwind CSS. It needs the .NET 10 SDK and no Node.js.

## Install

```
git clone https://github.com/aldirafa/vb-tailwind-aspnet.git
cd vb-tailwind-aspnet
dotnet pack
dotnet new install artifacts/VbTailwind.Templates.0.1.0.nupkg
```

Restart Visual Studio, choose **Create a new project** and search for "Tailwind". Or, in a terminal:

```
dotnet new vbtailwind -lang VB -o MySite
cd MySite
dotnet watch --no-hot-reload
```

Each save rebuilds the CSS and restarts the site. Without `--no-hot-reload`, edits to `Styles/app.css` alone are not picked up. In Visual Studio, build or run again after an edit.

The first build downloads the Tailwind CLI (over 100 MB) from GitHub, checks its SHA-256 and caches it for later projects.

## Work on the template

`templates/VbTailwindApp` is a normal project. Open `VbTailwindApp.vbproj`, run it and edit it; the same files are what the template ships. Then package it:

```
dotnet pack
dotnet new uninstall VbTailwind.Templates
dotnet new install artifacts/VbTailwind.Templates.0.1.0.nupkg
```

Uninstall first when the version number is unchanged. Installing over it with `--force` can register the template twice, and `dotnet new` then fails.

## Writing pages

- **Class names must appear in full.** Tailwind reads `.vb` files as text. `If(ok, "bg-green-600", "bg-red-600")` works; `"bg-" & color` does not.
- **XML literals are XML.** Close every tag (`<br/>`), quote every attribute, and give every attribute a value (`required="required"`).
- **Use numeric entities.** `&#160;` works; `&nbsp;` does not.
- **Whitespace between two tags is dropped.** Write `<%= " " %>` where a space matters.
- **Omit an attribute** by giving it the value `Nothing`: `disabled=<%= If(locked, "disabled", Nothing) %>`.
- **Text is always encoded.** For trusted markup or inline scripts use `<![CDATA[...]]>` or `Html.Raw`, never with user input.
- **Every POST form needs** `<%= Html.AntiforgeryToken(context) %>`.
