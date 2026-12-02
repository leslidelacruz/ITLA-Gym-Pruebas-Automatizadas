# Itla Gym – Pruebas automatizadas con Selenium

Sistema de gestión de gimnasio (C# ASP.NET Core + HTML/CSS/JS) con inicio de sesión y
pruebas automatizadas con Selenium WebDriver y NUnit (C#).

## Estructura
- `Backend/GymApi`: API en C# (.NET) con SQLite. También sirve el frontend.
- `Frontend`: pantallas web (login y CRUD).
- `Pruebas/GymSelenium`: pruebas de Selenium y carpeta `Reportes` (reporte HTML y capturas).

## Cómo ejecutarlo
1. Borra `Backend/GymApi/gimnasio.db` si existe (para que se cree con la tabla de usuarios).
2. Terminal 1:
   ```
   cd Backend/GymApi
   dotnet run --launch-profile http
   ```
3. Abre `http://localhost:5000` (usuario `admin`, contraseña `Admin123*`).

## Cómo ejecutar las pruebas (con el backend corriendo)
Terminal 2:
```
cd Pruebas/GymSelenium
dotnet test
```
Requiere Google Chrome instalado. Al terminar se genera `Pruebas/GymSelenium/Reportes/reporte.html`
y las capturas en `Reportes/capturas`.
