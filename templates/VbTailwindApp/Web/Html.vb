Imports System.Runtime.CompilerServices
Imports Microsoft.AspNetCore.Antiforgery
Imports Microsoft.AspNetCore.Routing

Namespace Web

    ''' <summary>Sends an XML literal to the browser as an HTML document.</summary>
    Public Class HtmlResult
        Implements IResult

        Private ReadOnly _page As XElement
        Private ReadOnly _statusCode As Integer

        Public Sub New(page As XElement, statusCode As Integer)
            _page = page
            _statusCode = statusCode
        End Sub

        Public Function ExecuteAsync(context As HttpContext) As Task Implements IResult.ExecuteAsync
            context.Response.StatusCode = _statusCode
            context.Response.ContentType = "text/html; charset=utf-8"
            Return context.Response.WriteAsync("<!DOCTYPE html>" & HtmlRenderer.ToHtml(_page))
        End Function
    End Class

    Public Module Html

        Public Function Page(content As XElement, Optional statusCode As Integer = 200) As IResult
            Return New HtmlResult(content, statusCode)
        End Function

        ''' <summary>Trusted markup, written without encoding. Never pass user input.</summary>
        Public Function Raw(markup As String) As XCData
            Return New XCData(markup)
        End Function

        ''' <summary>Hidden field that every POST form needs; without it the post is rejected.</summary>
        Public Function AntiforgeryToken(context As HttpContext) As XElement
            Dim tokens = context.RequestServices.GetRequiredService(Of IAntiforgery)().GetAndStoreTokens(context)
            Return <input type="hidden" name=<%= tokens.FormFieldName %> value=<%= tokens.RequestToken %>/>
        End Function

        ''' <summary>Maps GET and HEAD requests to a function that returns a page.</summary>
        <Extension>
        Public Function MapPage(routes As IEndpointRouteBuilder, pattern As String,
                                render As Func(Of HttpContext, XElement)) As IEndpointConventionBuilder
            Dim handler As RequestDelegate = Function(context) Page(render(context)).ExecuteAsync(context)
            Return routes.MapMethods(pattern, {"GET", "HEAD"}, handler)
        End Function

    End Module

End Namespace
