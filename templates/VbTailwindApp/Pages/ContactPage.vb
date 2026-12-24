Imports System.ComponentModel.DataAnnotations
Imports Microsoft.AspNetCore.Mvc

Namespace Pages

    Public Class ContactForm
        <Required(ErrorMessage:="Enter your name.")>
        <StringLength(100, ErrorMessage:="Use 100 characters or fewer.")>
        Public Property Name As String = ""

        <Required(ErrorMessage:="Enter your email address.")>
        <EmailAddress(ErrorMessage:="Enter an email address like name@example.com.")>
        Public Property Email As String = ""

        <Required(ErrorMessage:="Write a message.")>
        <StringLength(2000, ErrorMessage:="Use 2,000 characters or fewer.")>
        Public Property Message As String = ""
    End Class

    Public Module ContactPage

        Public Function Render(context As HttpContext) As XElement
            Return View(context, New ContactForm(), New Dictionary(Of String, String)(),
                        sent:=context.Request.Query.ContainsKey("sent"))
        End Function

        ' <FromForm> also makes ASP.NET Core check the antiforgery token.
        Public Function Submit(context As HttpContext, <FromForm> form As ContactForm) As IResult
            ' A post without any of the fields arrives as Nothing.
            form = If(form, New ContactForm())

            Dim errors = Validate(form)
            If errors.Count > 0 Then
                Return Html.Page(View(context, form, errors, sent:=False), StatusCodes.Status400BadRequest)
            End If

            ' TODO: save or send the message here.

            ' Redirecting means that reloading the page does not send the form again.
            Return Results.LocalRedirect("/contact?sent=1")
        End Function

        Private Function Validate(form As ContactForm) As Dictionary(Of String, String)
            Dim found As New List(Of ValidationResult)
            Validator.TryValidateObject(form, New ValidationContext(form), found, validateAllProperties:=True)
            Return found.
                GroupBy(Function(result) result.MemberNames.First()).
                ToDictionary(Function(group) group.Key, Function(group) group.First().ErrorMessage)
        End Function

        Private Function View(context As HttpContext, form As ContactForm,
                              errors As Dictionary(Of String, String), sent As Boolean) As XElement

            Return Layout.Page("Contact - " & Layout.SiteName, "/contact",
                <section class="max-w-xl py-14">
                    <h1 class="text-4xl font-bold tracking-tight">Contact</h1>
                    <%= If(sent, <div class="mt-6"><%= Ui.Notice("Message sent.") %></div>, Nothing) %>
                    <form method="post" action="/contact" novalidate="novalidate" class="mt-8 space-y-6">
                        <%= Html.AntiforgeryToken(context) %>
                        <%= Ui.Field("Name", "Name", form.Name, errors.GetValueOrDefault("Name"), autocomplete:="name") %>
                        <%= Ui.Field("Email", "Email", form.Email, errors.GetValueOrDefault("Email"), type:="email", autocomplete:="email") %>
                        <%= Ui.Field("Message", "Message", form.Message, errors.GetValueOrDefault("Message"), rows:=6) %>
                        <%= Ui.SubmitButton("Send message") %>
                    </form>
                </section>)
        End Function

    End Module

End Namespace
