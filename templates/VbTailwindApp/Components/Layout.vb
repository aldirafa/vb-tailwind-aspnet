Namespace Components

    ''' <summary>The document around every page: head, navigation and footer.</summary>
    Public Module Layout

        Public Const SiteName As String = "VB Tailwind App"

        Public Function Page(title As String, currentPath As String, ParamArray content As Object()) As XElement
            Return <html lang="en">
                       <head>
                           <meta charset="utf-8"/>
                           <meta name="viewport" content="width=device-width, initial-scale=1"/>
                           <title><%= title %></title>
                           <link rel="icon" href="/favicon.svg" type="image/svg+xml"/>
                           <link rel="stylesheet" href="/css/app.css"/>
                       </head>
                       <body class="flex min-h-dvh flex-col bg-white font-sans text-ink antialiased">
                           <%= Navbar(currentPath) %>
                           <main class="mx-auto w-full max-w-6xl flex-1 px-5 sm:px-8"><%= content %></main>
                           <footer class="mx-auto w-full max-w-6xl px-5 py-10 text-sm text-ink/70 sm:px-8">
                               Built with Visual Basic, ASP.NET Core and Tailwind CSS.
                           </footer>
                       </body>
                   </html>
        End Function

        Private Function Navbar(currentPath As String) As XElement
            Return <header class="bg-navy text-white">
                       <nav class="mx-auto flex max-w-6xl items-center justify-between px-5 sm:px-8" aria-label="Main">
                           <a href="/" class="py-4 font-bold focus-visible:outline-2 focus-visible:outline-white"><%= SiteName %></a>
                           <div class="flex">
                               <%= NavLink("Home", "/", currentPath) %>
                               <%= NavLink("Contact", "/contact", currentPath) %>
                           </div>
                       </nav>
                   </header>
        End Function

        Private Function NavLink(text As String, path As String, currentPath As String) As XElement
            Dim active = path = currentPath
            ' Write class names in full. Tailwind reads this file as text and cannot
            ' see names that are put together at run time, such as "bg-" & color.
            Dim state = If(active, "bg-white text-navy", "hover:bg-navy-deep")

            ' An attribute whose value is Nothing is left out.
            Return <a href=<%= path %>
                       aria-current=<%= If(active, "page", Nothing) %>
                       class=<%= "px-4 py-4 focus-visible:outline-2 focus-visible:-outline-offset-4 focus-visible:outline-current " & state %>><%= text %></a>
        End Function

    End Module

End Namespace
