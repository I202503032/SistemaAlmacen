# Sistema de Almacén

Aplicación .NET 9 unificada. Al iniciar `SistemaAlmacen.API` se ejecutan en un solo proyecto la API REST, la interfaz web MVC y la sesión de usuario. La interfaz consume los endpoints de la misma aplicación.

## Puesta en marcha

1. Abra `AlmacenSeguridad.sql` con SQL Server Management Studio y ejecútelo en una instancia de SQL Server. El script crea la base `AlmacenSeguridadCiudadana`, sus tablas, datos iniciales y procedimientos.
2. En `SistemaAlmacen.API/appsettings.json`, cambie `DefaultConnection` para que coincida con el nombre de su instancia de SQL Server.
3. Abra la solución `SistemaAlmacen.sln` y establezca `SistemaAlmacen.API` como proyecto de inicio, o ejecute este único comando desde la carpeta principal:

   ```powershell
   dotnet run --project SistemaAlmacen.API
   ```

4. Abra `https://localhost:7089`. Si cambia el puerto de inicio de la API, ajuste también `Api:BaseUrl` en `SistemaAlmacen.API/appsettings.json`.

## Acceso inicial

Use el usuario `admin` y contraseña `123456`. Los demás usuarios de prueba definidos por el script también usan `123456`.

## Módulos

La interfaz permite listar, crear y editar Categorías, Ubicaciones, Bienes, Movimientos, Requerimientos, Usuarios y Roles. Los identificadores relacionados (por ejemplo, categoría, ubicación, rol o usuario) se ingresan con el ID que aparece en los listados de los módulos correspondientes.

> Nota: el script de base de datos usa contraseñas de texto plano porque así está definido su procedimiento `sp_LoginUsuario`. Para un entorno real, reemplace esto por contraseñas con hash y autenticación segura.
