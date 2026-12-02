using AventStack.ExtentReports;
using AventStack.ExtentReports.Reporter;

namespace GymSelenium;

[SetUpFixture]
public class Reporte
{
    public static ExtentReports Extent;
    public static string CarpetaReportes;
    public static string CarpetaCapturas;

    [OneTimeSetUp]
    public void Inicio()
    {
        CarpetaReportes = Path.GetFullPath(Path.Combine(TestContext.CurrentContext.TestDirectory, "..", "..", "..", "Reportes"));
        CarpetaCapturas = Path.Combine(CarpetaReportes, "capturas");
        Directory.CreateDirectory(CarpetaCapturas);

        var html = new ExtentSparkReporter(Path.Combine(CarpetaReportes, "reporte.html"));
        html.Config.DocumentTitle = "Pruebas automatizadas - Itla Gym";
        html.Config.ReportName = "Resultados de Selenium";

        Extent = new ExtentReports();
        Extent.AttachReporter(html);
        Extent.AddSystemInfo("Aplicación", "Itla Gym");
        Extent.AddSystemInfo("Herramienta", "Selenium WebDriver + NUnit (C#)");
        Extent.AddSystemInfo("Fecha", DateTime.Now.ToString("dd/MM/yyyy HH:mm"));

        try
        {
            using var http = new HttpClient { Timeout = TimeSpan.FromSeconds(5) };
            http.GetAsync(PruebaBase.Base + "/api/membresias").Result.EnsureSuccessStatusCode();
        }
        catch
        {
            Assert.Fail("No se pudo conectar con el sistema en " + PruebaBase.Base +
                ". Inicia el backend (dotnet run --launch-profile http) y vuelve a ejecutar las pruebas.");
        }
    }

    [OneTimeTearDown]
    public void Fin() => Extent?.Flush();
}
