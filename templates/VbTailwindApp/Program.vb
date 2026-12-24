Module Program

    Sub Main(args As String())
        Dim builder = WebApplication.CreateBuilder(args)
        builder.Services.AddAntiforgery()

        Dim app = builder.Build()

        If Not app.Environment.IsDevelopment() Then
            app.UseExceptionHandler(Sub(branch) branch.Run(AddressOf ErrorPage.WriteAsync))
            app.UseHsts()
            app.UseHttpsRedirection()
        End If

        app.UseAntiforgery()
        app.MapStaticAssets()

        app.MapPage("/", AddressOf HomePage.Render)
        app.MapPage("/contact", AddressOf ContactPage.Render)
        app.MapPost("/contact", New Func(Of HttpContext, ContactForm, IResult)(AddressOf ContactPage.Submit))
        app.MapFallback(New Func(Of IResult)(AddressOf NotFoundPage.Render))

        app.Run()
    End Sub

End Module
