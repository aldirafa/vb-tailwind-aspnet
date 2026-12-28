`Pages/ContactPage.vb` is a complete example: it shows a form, checks it, shows errors next to the fields and redirects when all is well. **It does not send or save messages yet.** Add that at the `TODO` comment.

## The parts of a form

**A class** holds the fields and the rules:

```vb
Public Class ContactForm
    <Required(ErrorMessage:="Enter your name.")>
    Public Property Name As String = ""
End Class
```

**The markup** includes the antiforgery token. Without it, or when it is no longer valid, ASP.NET Core refuses the post with status 400 and the visitor sees "The form was not sent":

```vb
<form method="post" action="/contact">
    <%= Html.AntiforgeryToken(context) %>
    <%= Ui.Field("Name", "Name", form.Name, errors.GetValueOrDefault("Name")) %>
    <%= Ui.SubmitButton("Send message") %>
</form>
```

**The handler** takes the class with `<FromForm>`:

```vb
Public Function Submit(context As HttpContext, <FromForm> form As ContactForm) As IResult
```

**The route** in `Program.vb`:

```vb
app.MapPost("/contact", New Func(Of HttpContext, ContactForm, IResult)(AddressOf ContactPage.Submit))
```

## Two habits worth keeping

- Return `Html.Page(..., 400)` with the visitor's text still in the fields when something is wrong.
- Redirect after success with `Results.LocalRedirect`, so reloading the page does not send the form twice.
