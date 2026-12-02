using System.Text.RegularExpressions;
using AventStack.ExtentReports;
using NUnit.Framework.Interfaces;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;

namespace GymSelenium;

public abstract class PruebaBase
{
    public const string Base = "http://localhost:5000";
    protected const string UsuarioValido = "Lesli";
    protected const string ClaveValida = "Lesli24";

    protected IWebDriver Driver;
    protected ExtentTest Prueba;

    protected virtual bool RequiereSesion => true;

    private static string NombreCompleto =>
        TestContext.CurrentContext.Test.ClassName.Split('.').Last() + "_" + TestContext.CurrentContext.Test.Name;

    [SetUp]
    public void Iniciar()
    {
        var opciones = new ChromeOptions();
        opciones.AddArgument("--window-size=1400,900");
        opciones.AddArgument("--disable-notifications");
        if (Environment.GetEnvironmentVariable("HEADLESS") == "1")
            opciones.AddArgument("--headless=new");

        Driver = new ChromeDriver(opciones);
        Prueba = Reporte.Extent.CreateTest(NombreCompleto,
            TestContext.CurrentContext.Test.Properties.Get("Description") as string);

        if (RequiereSesion)
        {
            IniciarSesion();
            Esperar(() => Driver.Url.Contains("index.html"));
            Esperar(() => El(By.Id("titulo")).Text == "Panel");
        }
    }

    [TearDown]
    public void Terminar()
    {
        try
        {
            var captura = ((ITakesScreenshot)Driver).GetScreenshot();
            var archivo = NombreCompleto + ".png";
            captura.SaveAsFile(Path.Combine(Reporte.CarpetaCapturas, archivo));
            var imagen = MediaEntityBuilder.CreateScreenCaptureFromBase64String(captura.AsBase64EncodedString, archivo).Build();

            if (TestContext.CurrentContext.Result.Outcome.Status == TestStatus.Passed)
                Prueba.Pass("La prueba terminó correctamente.", imagen);
            else
                Prueba.Fail(TestContext.CurrentContext.Result.Message, imagen);
        }
        finally
        {
            Driver.Quit();
            Driver.Dispose();
        }
    }

    protected T Esperar<T>(Func<T> condicion, int segundos = 10, string mensaje = "Se agotó el tiempo de espera.")
    {
        var limite = DateTime.UtcNow.AddSeconds(segundos);
        Exception ultimo = null;
        while (DateTime.UtcNow < limite)
        {
            try
            {
                var resultado = condicion();
                if (resultado is bool ok ? ok : resultado != null) return resultado;
            }
            catch (WebDriverException e) { ultimo = e; }
            Thread.Sleep(100);
        }
        throw new WebDriverTimeoutException(mensaje, ultimo);
    }

    protected IWebElement El(By by) =>
        Esperar(() => { var e = Driver.FindElement(by); return e.Displayed ? e : null; }, mensaje: "No apareció el elemento " + by);

    protected void Clic(By by) => Esperar(() => { El(by).Click(); return true; });

    protected void Escribir(By by, string texto) =>
        Esperar(() => { var e = Driver.FindElement(by); e.Clear(); e.SendKeys(texto); return true; });

    protected string Valor(By by) => El(by).GetDomProperty("value");

    protected static string Unico() => DateTime.Now.ToString("HHmmssfff");

    protected void IniciarSesion(string usuario = UsuarioValido, string clave = ClaveValida)
    {
        Driver.Navigate().GoToUrl(Base + "/login.html");
        Escribir(By.Id("usuario"), usuario);
        Escribir(By.Id("clave"), clave);
        Clic(By.Id("btn-entrar"));
    }

    protected void IrA(string seccion, string titulo)
    {
        Driver.Navigate().GoToUrl(Base + "/index.html#" + seccion);
        Esperar(() => El(By.Id("titulo")).Text == titulo);
        El(By.Id("contador"));
    }

    protected static string FilaXPath(string texto) =>
        "//tbody[@id='filas']/tr[contains(normalize-space(.), '" + texto + "')]";

    protected bool HayFila(string texto) => Driver.FindElements(By.XPath(FilaXPath(texto))).Count > 0;

    protected int Contador() => int.Parse(Regex.Match(El(By.Id("contador")).Text, @"\d+").Value);

    protected void Buscar(string texto) => Escribir(By.Id("buscador"), texto);

    protected void AbrirNuevoCliente()
    {
        IrA("clientes", "Clientes");
        Clic(By.Id("btn-nuevo"));
        El(By.Id("f_nombre"));
    }

    protected void LlenarCliente(string nombre, string apellido, string cedula, string telefono = "")
    {
        Escribir(By.Id("f_nombre"), nombre);
        Escribir(By.Id("f_apellido"), apellido);
        Escribir(By.Id("f_cedula"), cedula);
        if (telefono != "") Escribir(By.Id("f_telefono"), telefono);
    }

    protected void Guardar(string avisoEsperado)
    {
        Clic(By.Id("guardar"));
        Esperar(() => El(By.CssSelector(".aviso")).Text.Contains(avisoEsperado));
        Thread.Sleep(800);
    }

    protected void CrearCliente(string nombre, string apellido, string cedula, string telefono = "")
    {
        AbrirNuevoCliente();
        LlenarCliente(nombre, apellido, cedula, telefono);
        Guardar("Registro creado");
    }

    protected void AbrirEdicion(string texto)
    {
        Buscar(texto);
        Esperar(() => HayFila(texto));
        Clic(By.XPath(FilaXPath(texto) + "//button[@data-accion='editar']"));
        El(By.Id("f_telefono"));
    }

    protected void PulsarEliminar(string texto)
    {
        Buscar(texto);
        Esperar(() => HayFila(texto));
        Clic(By.XPath(FilaXPath(texto) + "//button[@data-accion='borrar']"));
        El(By.Id("si-borrar"));
    }

    protected bool FormularioAbierto() => Driver.FindElement(By.Id("form")).Displayed;

    protected int CantidadAvisos() => Driver.FindElements(By.CssSelector(".aviso")).Count;
}
