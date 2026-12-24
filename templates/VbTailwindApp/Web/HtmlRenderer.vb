Imports System.IO
Imports System.Net

Namespace Web

    ''' <summary>
    ''' Writes XML literals as HTML5. XElement.ToString() is not enough: it writes
    ''' &lt;div /&gt; for an empty div, which browsers read as an unclosed tag.
    '''
    ''' Text and attribute values are always encoded. To output trusted markup as is,
    ''' put it in a CDATA section or call Html.Raw.
    ''' </summary>
    Public Module HtmlRenderer

        Private ReadOnly VoidElements As New HashSet(Of String)(StringComparer.OrdinalIgnoreCase) From {
            "area", "base", "br", "col", "embed", "hr", "img", "input",
            "link", "meta", "source", "track", "wbr"}

        Private ReadOnly RawTextElements As New HashSet(Of String)(StringComparer.OrdinalIgnoreCase) From {
            "script", "style"}

        Public Function ToHtml(root As XElement) As String
            Using writer As New StringWriter()
                WriteElement(writer, root)
                Return writer.ToString()
            End Using
        End Function

        Private Sub WriteElement(writer As TextWriter, element As XElement)
            Dim name = element.Name.LocalName

            writer.Write("<"c)
            writer.Write(name)
            For Each attribute In element.Attributes()
                If attribute.IsNamespaceDeclaration Then Continue For
                writer.Write(" "c)
                writer.Write(AttributeName(element, attribute))
                writer.Write("=""")
                writer.Write(WebUtility.HtmlEncode(attribute.Value))
                writer.Write(""""c)
            Next
            writer.Write(">"c)

            If VoidElements.Contains(name) Then Return

            For Each node In element.Nodes()
                Select Case True
                    Case TypeOf node Is XElement
                        WriteElement(writer, DirectCast(node, XElement))
                    Case TypeOf node Is XCData
                        writer.Write(DirectCast(node, XCData).Value)
                    Case TypeOf node Is XText
                        Dim text = DirectCast(node, XText).Value
                        If RawTextElements.Contains(name) Then
                            ' Encoding does not work inside script and style, so refuse to
                            ' write text there that could break out of the element.
                            Throw New InvalidOperationException(
                                $"Put the content of <{name}> in a CDATA section, and never build it from user input.")
                        End If
                        writer.Write(WebUtility.HtmlEncode(text))
                End Select
            Next

            writer.Write("</")
            writer.Write(name)
            writer.Write(">"c)
        End Sub

        ' Keeps prefixes, so that Imports <xmlns:x-on="x-on"> makes x-on:click="..." work.
        Private Function AttributeName(element As XElement, attribute As XAttribute) As String
            Dim ns = attribute.Name.Namespace
            If ns = XNamespace.None Then Return attribute.Name.LocalName
            Dim prefix = element.GetPrefixOfNamespace(ns)
            Return If(prefix Is Nothing, attribute.Name.LocalName, $"{prefix}:{attribute.Name.LocalName}")
        End Function

    End Module

End Namespace
