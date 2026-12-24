A page is a function that returns an XML literal.

## Add a page

Create `Pages/AboutPage.vb`:

```vb
Namespace Pages

    Public Module AboutPage
        Public Function Render(context As HttpContext) As XElement
            Return Layout.Page("About", "/about",
                <section class="py-14">
                    <h1 class="text-4xl font-bold">About us</h1>
                    <p class="mt-4">Today is <%= Date.Today.ToString("d MMMM yyyy") %>.</p>
                </section>)
        End Function
    End Module

End Namespace
```

Add its route in `Program.vb`:

```vb
app.MapPage("/about", AddressOf AboutPage.Render)
```

Add a link in `Components/Layout.vb`, next to the others:

```vb
<%= NavLink("About", "/about", currentPath) %>
```

## Lists and conditions

Use LINQ to repeat markup, and `If` to choose. `Nothing` writes nothing.

```vb
<ul>
    <%= From item In items Select <li class="py-1"><%= item %></li> %>
</ul>
<%= If(items.Any(), Nothing, <p>Nothing here yet.</p>) %>
```

An attribute with the value `Nothing` is left out:

```vb
<button disabled=<%= If(locked, "disabled", Nothing) %>>Save</button>
```

## XML literals are not quite HTML

| Instead of | Write |
| --- | --- |
| `<br>` | `<br/>` |
| `<input required>` | `<input required="required"/>` |
| `&nbsp;` | `&#160;` |
| `<b>One</b> <b>Two</b>` | `<b>One</b><%= " " %><b>Two</b>` |

Visual Basic drops white space that stands alone between two tags, which is why the last row needs an explicit space.

## Raw markup and scripts

Every value is encoded, so text from a visitor cannot add markup to the page. For markup you trust, use `Html.Raw` or a CDATA section. Inline scripts and styles need one:

```vb
<script><![CDATA[ console.log("Ready"); ]]></script>
```

Never build raw markup from user input.

## Attributes with a colon

XML reads `x-on:click` as a prefix and a name, so declare the prefix at the top of the file. This works for Alpine.js, for example:

```vb
Imports <xmlns:x-on="x-on">
```

```vb
<button x-on:click="open = true">Open</button>
```

The short form `@click` is not valid XML; use `x-on:click`.
