```
git clone https://github.com/aldirafa/vb-tailwind-aspnet.git
```

`templates/VbTailwindApp` is a normal project and also the source of the template. Open `VbTailwindApp.vbproj`, run it and edit it.

## Try your changes as a template

```
dotnet pack
dotnet new uninstall aldirafa.VbTailwind
dotnet new install artifacts/aldirafa.VbTailwind.0.1.1.nupkg
```

Uninstall first. Installing the same version over itself with `--force` can register the template twice.

## Text that is replaced in new projects

| In the source | In a new project |
| --- | --- |
| `VbTailwindApp` | The project name |
| `VbTailwindRootNamespace` | The project name as a valid namespace |
| `VB Tailwind App` | The project name, as the site name |
| `5080`, `7080` | Random ports |

The rules are in `.template.config/template.json`.

## Tests

`.github/scripts/smoke-test.sh artifacts/*.nupkg` installs the package, creates a site, runs it and checks its pages. CI runs it on Windows and Linux.

## Documentation

These wiki pages live in `docs/wiki`. A push to `main` copies them here.
