Imports Microsoft.AspNetCore.Diagnostics

Namespace Pages

    Public Module NotFoundPage
        Public Function Render() As IResult
            Return Html.Page(StatusPage.View("Page not found", "Check the address, or start again from the home page."),
                             StatusCodes.Status404NotFound)
        End Function
    End Module

    Public Module ErrorPage
        Public Function WriteAsync(context As HttpContext) As Task
            Return Html.Page(StatusPage.View("This page could not be shown", "Something failed on the server. Try again in a moment."),
                             StatusCodes.Status500InternalServerError).ExecuteAsync(context)
        End Function

        ''' <summary>Writes a page for an error status that has no content yet.</summary>
        Public Function WriteStatusAsync(status As StatusCodeContext) As Task
            Dim context = status.HttpContext
            Dim code = context.Response.StatusCode

            Select Case code
                Case StatusCodes.Status404NotFound
                    Return NotFoundPage.Render().ExecuteAsync(context)

                Case StatusCodes.Status400BadRequest
                    ' An empty href links to the address of the form itself.
                    Return Html.Page(StatusPage.View("The form was not sent",
                                                     "The page may have been open for too long. Open the form again and fill it in once more.",
                                                     "Open the form again", ""), code).ExecuteAsync(context)

                Case Else
                    Return Html.Page(StatusPage.View("This page could not be shown",
                                                     "Go back and try again, or start from the home page."), code).ExecuteAsync(context)
            End Select
        End Function
    End Module

    Friend Module StatusPage
        Public Function View(title As String, advice As String,
                             Optional linkText As String = "Go to the home page",
                             Optional href As String = "/") As XElement
            Return Layout.Page(title, "",
                <section class="py-20">
                    <h1 class="text-4xl font-bold tracking-tight"><%= title %></h1>
                    <p class="mt-4 mb-8 text-lg"><%= advice %></p>
                    <%= Ui.LinkButton(linkText, href) %>
                </section>)
        End Function
    End Module

End Namespace
