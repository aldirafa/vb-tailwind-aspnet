Namespace Components

    ''' <summary>Small building blocks shared by the pages. Add your own here.</summary>
    Public Module Ui

        Private Const FocusRing As String =
            "focus-visible:outline-2 focus-visible:outline-offset-2 focus-visible:outline-teal"

        Private Const ButtonLook As String =
            "inline-block rounded-sm bg-navy px-5 py-2.5 font-bold text-white hover:bg-navy-deep active:translate-y-px " & FocusRing

        Public Function SubmitButton(text As String) As XElement
            Return <button type="submit" class=<%= ButtonLook %>><%= text %></button>
        End Function

        Public Function LinkButton(text As String, href As String) As XElement
            Return <a href=<%= href %> class=<%= ButtonLook %>><%= text %></a>
        End Function

        ''' <summary>A labelled input, or a textarea when rows is more than 1.</summary>
        Public Function Field(label As String, name As String, value As String,
                              Optional [error] As String = Nothing,
                              Optional type As String = "text",
                              Optional autocomplete As String = Nothing,
                              Optional rows As Integer = 1) As XElement

            Dim invalid = If([error] Is Nothing, Nothing, "true")
            Dim describedBy = If([error] Is Nothing, Nothing, name & "-error")
            Dim look = "mt-1.5 block w-full rounded-sm border bg-white px-3 py-2 " & FocusRing &
                       If([error] Is Nothing, " border-ink/50", " border-red-700")

            Dim input = If(rows > 1,
                <textarea id=<%= name %> name=<%= name %> rows=<%= rows %> class=<%= look %>
                    aria-invalid=<%= invalid %> aria-describedby=<%= describedBy %>><%= value %></textarea>,
                <input id=<%= name %> name=<%= name %> type=<%= type %> value=<%= value %> class=<%= look %>
                    autocomplete=<%= autocomplete %> aria-invalid=<%= invalid %> aria-describedby=<%= describedBy %>/>)

            Return <div>
                       <label for=<%= name %> class="font-bold"><%= label %></label>
                       <%= input %>
                       <%= If([error] Is Nothing, Nothing,
                           <p id=<%= describedBy %> class="mt-1.5 text-sm text-red-700"><%= [error] %></p>) %>
                   </div>
        End Function

        ''' <summary>The confirmation box shown after something worked.</summary>
        Public Function Notice(ParamArray content As Object()) As XElement
            Return <div role="status" class="border border-ink/40 bg-tooltip px-4 py-3"><%= content %></div>
        End Function

        ''' <summary>A window with a title bar.</summary>
        Public Function Window(title As String, ParamArray content As Object()) As XElement
            Return <div class="border border-ink/60 bg-face">
                       <p class="bg-navy px-3 py-1.5 text-sm font-bold text-white"><%= title %></p>
                       <div class="p-5"><%= content %></div>
                   </div>
        End Function

    End Module

End Namespace
