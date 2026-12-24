# aldirafa.VbTailwind

A project template for ASP.NET Core websites written in Visual Basic and styled with Tailwind CSS. Pages are XML literals inside VB functions, and Tailwind is compiled on every build without Node.js. Requires the .NET 10 SDK.

```
dotnet new install aldirafa.VbTailwind
dotnet new vbtailwind -lang VB -o MySite
cd MySite
dotnet watch --no-hot-reload
```

In Visual Studio 2026, restart after installing, choose **Create a new project** and search for "Tailwind".

The first build downloads the Tailwind CLI (over 100 MB) from GitHub and checks its SHA-256.

Documentation and source: https://github.com/aldirafa/vb-tailwind-aspnet
