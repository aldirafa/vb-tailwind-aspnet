Namespace Pages

    Public Module HomePage

        Public Function Render(context As HttpContext) As XElement
            Dim name = context.Request.Query("name").ToString().Trim()

            Return Layout.Page(Layout.SiteName, "/",
                <section class="grid items-center gap-12 py-14 lg:grid-cols-2 lg:py-20">
                    <div>
                        <h1 class="text-4xl leading-tight font-bold tracking-tight text-balance sm:text-5xl">Web pages, written in Visual Basic</h1>
                        <p class="mt-6 max-w-prose text-lg leading-relaxed">
                            Markup is an XML literal inside a VB function. Tailwind reads the same file and builds only the styles you use.
                        </p>
                        <p class="mt-4 max-w-prose text-lg leading-relaxed">
                            Try the form. It runs on the server, in <code class="font-mono text-base text-navy">Pages/HomePage.vb</code>.
                        </p>
                    </div>
                    <%= Designer(name) %>
                </section>,
                <section class="grid gap-x-12 gap-y-6 border-t border-ink/20 py-14 lg:grid-cols-2">
                    <h2 class="text-2xl font-bold">Where to make changes</h2>
                    <dl class="space-y-5">
                        <%= FileNote("Pages", "One module per page. Add its route in Program.vb.") %>
                        <%= FileNote("Components", "The layout, buttons, fields and other parts that pages share.") %>
                        <%= FileNote("Styles/app.css", "Colors, fonts and your own utilities.") %>
                        <%= FileNote("build/Tailwind.targets", "The Tailwind version and the build step.") %>
                    </dl>
                </section>)
        End Function

        ' The first program everyone writes, on the grid of the form designer.
        Private Function Designer(name As String) As XElement
            Return <div class="designer-grid border border-ink/20 px-6 py-10 sm:px-12 sm:py-14">
                       <div class="relative">
                           <%= Ui.Window("Form1",
                               <form method="get" action="/" class="space-y-4">
                                   <%= Ui.Field("Your name", "name", name, autocomplete:="given-name") %>
                                   <%= Ui.SubmitButton("Say hello") %>
                               </form>,
                               If(name = "", Nothing,
                                   <div class="mt-5"><%= Ui.Notice($"Hello, {name}!") %></div>)) %>
                           <%= From position In HandlePositions
                               Select <span aria-hidden="true" class=<%= "absolute size-2 border border-white bg-navy " & position %>></span> %>
                       </div>
                   </div>
        End Function

        Private ReadOnly HandlePositions As String() = {
            "-top-1 -left-1", "-top-1 left-1/2", "-top-1 -right-1",
            "top-1/2 -left-1", "top-1/2 -right-1",
            "-bottom-1 -left-1", "-bottom-1 left-1/2", "-bottom-1 -right-1"}

        Private Function FileNote(path As String, description As String) As XElement
            Return <div>
                       <dt class="font-mono font-bold text-navy"><%= path %></dt>
                       <dd class="mt-1"><%= description %></dd>
                   </div>
        End Function

    End Module

End Namespace
