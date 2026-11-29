# GlassFlowAyF unificado

Base principal: `GlassFlowAyF_PruebaSprint4.zip`.
Integración añadida desde `GlassFlowAyF_M21Esteban.zip`: Módulo 21 (Realidad Aumentada).

## Contenido integrado
- Se conservan los módulos, controladores, servicios, vistas, migraciones, pruebas y configuraciones de Sprint 4.
- Se incorporan `RealidadAumentadaController`, `SesionRA`, vistas de Realidad Aumentada, JavaScript, model-viewer y el modelo 3D `ventana-demo.glb`.
- Se agregan `Modelo3DUrl` a `Producto` y `PropuestaVisual`, la configuración EF del Módulo 21 y la migración `20261129003143_Modulo21RealidadAumentada`.
- Se conservan las pruebas de Sprint 4 y se agregan las pruebas C# del Módulo 21.
- Se agrega el tipo MIME `model/gltf-binary` para `.glb` y los roles `Cotizador` y `Disenador`.
- Se conserva el helper `RealidadAumentadaDemo.cs`, pero no se ejecuta automáticamente.

## Decisiones de seguridad
- No se ejecutó ninguna migración ni se modificó ninguna base de datos.
- No se activó el sembrado automático de cuentas/datos de demostración RA (`RealidadAumentadaDemo.CrearAsync`), para evitar crear usuarios y registros demo en tu entorno.
- Se conservaron los `appsettings` del ZIP principal Sprint 4; revisa y protege sus credenciales antes de compartir el proyecto.
- Los scripts `Database/m21_actualizar.sql` y `Database/m21_entorno_nuevo.sql` se incluyen solo como referencia; **no los ejecutes sin revisar el estado real de MySQL**.

## Validación pendiente en Windows
Esta integración se preparó en un entorno sin .NET SDK, por lo que no fue posible ejecutar `dotnet build` ni `dotnet test` aquí. En tu equipo, desde la carpeta `GlassFlowAyF` ejecuta:

```powershell
dotnet restore
dotnet build
```

Desde la raíz del paquete, ejecuta las pruebas:

```powershell
dotnet test .\GlassFlowAyF.Tests\GlassFlowAyF.Tests.csproj
```

Antes de aplicar migraciones, crea un respaldo de MySQL y revisa `__EFMigrationsHistory`. La migración M21 tiene fecha anterior a Sprint4B y debe comprobarse en el orden de migraciones pendientes de tu base. No borres ni recrees la base de datos.
