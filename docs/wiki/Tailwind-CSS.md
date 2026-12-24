The template uses Tailwind CSS 4. Its settings live in `Styles/app.css`; there is no `tailwind.config.js`.

## Write class names in full

Tailwind reads `.vb` files as plain text. It cannot see names that are put together while the site runs.

```vb
Dim good = If(ok, "bg-green-600", "bg-red-600")   ' Works
Dim bad = "bg-" & color & "-600"                  ' No CSS is made for this
```

## Colors and fonts

Each variable in `@theme` becomes a set of utilities:

```css
@theme {
  --color-brand: #0b7f7c;
}
```

This gives you `bg-brand`, `text-brand`, `border-brand` and so on.

## Which files are read

The `@source` lines in `Styles/app.css` list them: `Pages/`, `Components/`, and the HTML and JavaScript in `wwwroot/`. If you keep markup in another folder, add it:

```css
@source "../Features/**/*.vb";
```

## Build settings

Set these in the `.vbproj` file or with `-p:` on the command line.

| Property | Default |
| --- | --- |
| `TailwindVersion` | The version in `build/Tailwind.targets` |
| `TailwindInput` | `Styles/app.css` |
| `TailwindOutput` | `wwwroot/css/app.css` |
| `TailwindMinify` | `true` in Release builds |
| `TailwindCliPath` | The downloaded CLI; set it to use your own copy |

The output file is generated, so do not edit it or commit it.

## Upgrade Tailwind

1. Pick a version from the [Tailwind releases](https://github.com/tailwindlabs/tailwindcss/releases).
2. In `build/Tailwind.targets`, change `TailwindVersion`.
3. Replace the hashes with those in the release's `sha256sums.txt`. The build stops if a download does not match.
