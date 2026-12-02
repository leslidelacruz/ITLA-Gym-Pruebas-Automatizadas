using OpenQA.Selenium;

namespace GymSelenium;

[TestFixture]
public class HU01_InicioDeSesion : PruebaBase
{
    protected override bool RequiereSesion => false;

    [Test, Description("HU-01 Camino feliz: credenciales válidas llevan al panel principal.")]
    public void CaminoFeliz()
    {
        IniciarSesion();
        Esperar(() => Driver.Url.Contains("index.html"));
        Assert.That(Esperar(() => El(By.Id("titulo")).Text == "Panel"), Is.True);
    }

    [Test, Description("HU-01 Prueba negativa: una contraseña incorrecta muestra un error y no deja entrar.")]
    public void PruebaNegativa()
    {
        IniciarSesion(UsuarioValido, "clave-incorrecta");
        var mensaje = Esperar(() => { var t = El(By.Id("error-login")).Text; return t.Length > 0 ? t : null; });
        Assert.That(mensaje, Does.Contain("incorrectos"));
        Assert.That(Driver.Url, Does.Contain("login.html"));
    }

    [Test, Description("HU-01 Prueba de límites: usuario de 30 y contraseña de 100 caracteres como máximo.")]
    public void PruebaDeLimites()
    {
        Driver.Navigate().GoToUrl(Base + "/login.html");
        Escribir(By.Id("usuario"), new string('u', 40));
        Escribir(By.Id("clave"), new string('c', 120));
        Assert.That(Valor(By.Id("usuario")).Length, Is.EqualTo(30));
        Assert.That(Valor(By.Id("clave")).Length, Is.EqualTo(100));
        Clic(By.Id("btn-entrar"));
        var mensaje = Esperar(() => { var t = El(By.Id("error-login")).Text; return t.Length > 0 ? t : null; });
        Assert.That(mensaje, Is.Not.Empty);
        Assert.That(Driver.Url, Does.Contain("login.html"));
    }
}

[TestFixture]
public class HU02_CrearCliente : PruebaBase
{
    [Test, Description("HU-02 Camino feliz: crear un cliente con datos válidos lo muestra en la tabla.")]
    public void CaminoFeliz()
    {
        var id = Unico();
        CrearCliente("Prueba" + id, "Selenium", "001" + id);
        Buscar("Prueba" + id);
        Assert.That(Esperar(() => HayFila("Prueba" + id)), Is.True);
    }

    [Test, Description("HU-02 Prueba negativa: sin la cédula obligatoria el formulario no guarda.")]
    public void PruebaNegativa()
    {
        AbrirNuevoCliente();
        Escribir(By.Id("f_nombre"), "SinCedula");
        Escribir(By.Id("f_apellido"), "Selenium");
        Clic(By.Id("guardar"));
        Thread.Sleep(500);
        Assert.That(FormularioAbierto(), Is.True);
        Assert.That(CantidadAvisos(), Is.EqualTo(0));
        Assert.That(El(By.Id("f_cedula")).GetDomProperty("validationMessage"), Is.Not.Empty);
    }

    [Test, Description("HU-02 Prueba de límites: el nombre admite 60 caracteres como máximo.")]
    public void PruebaDeLimites()
    {
        var id = Unico();
        AbrirNuevoCliente();
        Escribir(By.Id("f_nombre"), new string('A', 61));
        Assert.That(Valor(By.Id("f_nombre")).Length, Is.EqualTo(60));
        Escribir(By.Id("f_apellido"), "Limite");
        Escribir(By.Id("f_cedula"), "002" + id);
        Guardar("Registro creado");
        Buscar("002" + id);
        Assert.That(Esperar(() => HayFila("002" + id)), Is.True);
    }
}

[TestFixture]
public class HU03_BuscarClientes : PruebaBase
{
    [Test, Description("HU-03 Camino feliz: buscar por nombre muestra el cliente.")]
    public void CaminoFeliz()
    {
        var id = Unico();
        CrearCliente("Buscar" + id, "Selenium", "003" + id);
        Buscar("Buscar" + id);
        Assert.That(Esperar(() => HayFila("Buscar" + id)), Is.True);
    }

    [Test, Description("HU-03 Prueba negativa: una búsqueda sin coincidencias muestra el mensaje vacío.")]
    public void PruebaNegativa()
    {
        IrA("clientes", "Clientes");
        Buscar("zzzz_no_existe_" + Unico());
        Assert.That(Esperar(() => El(By.Id("filas")).Text.Contains("coincide")), Is.True);
    }

    [Test, Description("HU-03 Prueba de límites: texto con caracteres especiales no rompe la búsqueda.")]
    public void PruebaDeLimites()
    {
        IrA("clientes", "Clientes");
        Buscar("<script>alert(1)</script>");
        Assert.That(Esperar(() => El(By.Id("filas")).Text.Contains("coincide")), Is.True);
        Assert.That(El(By.Id("buscador")).Displayed, Is.True);
    }
}

[TestFixture]
public class HU04_ActualizarCliente : PruebaBase
{
    
[Test, Description("HU-04 Camino feliz: editar el teléfono guarda el cambio.")]
public void CaminoFeliz()
{
    var id = Unico();
    CrearCliente("Editar" + id, "Selenium", "004" + id, "809-555-0000");

    AbrirEdicion("Editar" + id);
    Escribir(By.Id("f_telefono"), "809-555-9999");
    Guardar("Cambios guardados");

    Buscar("Editar" + id);
    Assert.That(Esperar(() => HayFila("809-555-9999"), 20), Is.True);
}

        [Test, Description("HU-04 Prueba negativa: un correo inválido impide guardar la edición.")]
    public void PruebaNegativa()
    {
        var id = Unico();
        CrearCliente("Correo" + id, "Selenium", "005" + id);
        AbrirEdicion("Correo" + id);
        Esperar(() => CantidadAvisos() == 0, 8);
        Escribir(By.Id("f_email"), "correo-invalido");
        Clic(By.Id("guardar"));
        Thread.Sleep(500);
        Assert.That(FormularioAbierto(), Is.True);
        Assert.That(CantidadAvisos(), Is.EqualTo(0));
        Assert.That(El(By.Id("f_email")).GetDomProperty("validationMessage"), Is.Not.Empty);
    }

    [Test, Description("HU-04 Prueba de límites: el teléfono admite 20 caracteres como máximo.")]
    public void PruebaDeLimites()
    {
        var id = Unico();
        CrearCliente("Tel" + id, "Selenium", "006" + id);
        AbrirEdicion("Tel" + id);
        Escribir(By.Id("f_telefono"), "1234567890123456789012345");
        Assert.That(Valor(By.Id("f_telefono")).Length, Is.EqualTo(20));
        Guardar("Cambios guardados");
    }
}

[TestFixture]
public class HU05_EliminarCliente : PruebaBase
{
    [Test, Description("HU-05 Camino feliz: confirmar la eliminación quita al cliente de la tabla.")]
    public void CaminoFeliz()
    {
        var id = Unico();
        CrearCliente("Borrar" + id, "Selenium", "007" + id);
        PulsarEliminar("Borrar" + id);
        Clic(By.Id("si-borrar"));
        Esperar(() => El(By.CssSelector(".aviso")).Text.Contains("eliminado"));
        Thread.Sleep(800);
        Buscar("Borrar" + id);
        Assert.That(Esperar(() => El(By.Id("filas")).Text.Contains("coincide")), Is.True);
    }

    [Test, Description("HU-05 Prueba negativa: cancelar la eliminación conserva al cliente.")]
    public void PruebaNegativa()
    {
        var id = Unico();
        CrearCliente("Conservar" + id, "Selenium", "008" + id);
        PulsarEliminar("Conservar" + id);
        Clic(By.Id("no-borrar"));
        Thread.Sleep(500);
        Assert.That(HayFila("Conservar" + id), Is.True);
    }

    [Test, Description("HU-05 Prueba de límites: tras eliminar, el total de registros baja exactamente en uno.")]
    public void PruebaDeLimites()
    {
        var id = Unico();
        CrearCliente("Total" + id, "Selenium", "009" + id);
        var antes = Contador();
        PulsarEliminar("Total" + id);
        Clic(By.Id("si-borrar"));
        Esperar(() => Contador() == antes - 1);
        Assert.That(Contador(), Is.EqualTo(antes - 1));
    }
}
