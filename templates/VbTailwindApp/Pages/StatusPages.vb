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
    End Module

    Friend Module StatusPage
        Public Function View(title As String, advice As String) As XElement
            Return Layout.Page(title, "",
                <section class="py-20">
                    <h1 class="text-4xl font-bold tracking-tight"><%= title %></h1>
                    <p class="mt-4 mb-8 text-lg"><%= advice %></p>
                    <%= Ui.LinkButton("Go to the home page", "/") %>
                </section>)
        End Function
    End Module

End Namespace
