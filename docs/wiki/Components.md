Components are functions that return markup. The ones in `Components/Ui.vb` are:

| Function | Result |
| --- | --- |
| `Ui.SubmitButton("Save")` | A button that submits its form |
| `Ui.LinkButton("Home", "/")` | A link that looks like a button |
| `Ui.Field("Email", "Email", value, errorText, type:="email")` | A labelled input with an optional error |
| `Ui.Field("Message", "Message", value, rows:=6)` | The same, as a text area |
| `Ui.Notice("Saved.")` | A confirmation box |
| `Ui.Window("Title", content)` | A window with a title bar |

`Layout.Page(title, currentPath, content)` in `Components/Layout.vb` adds the head, navigation and footer. The site name is the constant `Layout.SiteName`.

## Write your own

Add a function to `Ui.vb`, or a new module in `Components/`:

```vb
Public Function Badge(text As String, good As Boolean) As XElement
    Dim look = If(good, "bg-green-100 text-green-900", "bg-red-100 text-red-900")
    Return <span class=<%= "rounded px-2 py-0.5 text-sm " & look %>><%= text %></span>
End Function
```

Take `ParamArray content As Object()` when a component should wrap other markup, as `Notice` and `Window` do.
