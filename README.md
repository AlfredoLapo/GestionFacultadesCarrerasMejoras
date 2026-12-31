# Sistema Web: GestionFacultadesCarrerasMejoras (Grupo 2)

## Tema y Problema Asignado
- **Tema:** Una universidad necesita publicar su oferta académica y permitir la gestión de solicitudes de preinscripción/postulación vinculadas al usuario autenticado.
- **Entidad Principal:** `Facultad` (`Nombre`, `Decano?` — opcional).
- **Entidad Dependiente:** `Carrera` (`Nombre`, `Codigo`, `DuracionSemestres`, `FacultadId`).
- **Entidad Transaccional (en implementación):** `PreinscripcionCarrera` (vinculada a `Carrera` y al usuario autenticado).
- **Roles:** `Coordinador` (Gestión CRUD) y `Aspirante` (Consulta y preinscripción).

## Integrantes y Orden de Turnos (Nueva Entrega)
Regla obligatoria: **mínimo 2 commits propios por integrante** (sin subir `bin`, `obj` ni `.zip`), respetando el orden secuencial para evitar conflictos en Git y migraciones.

1. **Alfredo Lapo (Base lista e Integración):** Creación del repositorio `GestionFacultadesCarrerasMejoras`, subida de la versión inicial, configuración de `.gitignore` y colaboradores (`cccola@espe.edu.ec`), verificación de `Session`, `Identity` y aviso seguro con `ILogger` si falta `User Secrets`, coordinación de turnos y consolidación final del `README.md`, captura de *Insights > Contributors* y video grupal (4 a 6 minutos).
2. **Robinson Romero (Turno 1 — Entidad transaccional y `DbContext`):** Creación del modelo `PreinscripcionCarrera` usando los nombres reales de `main`, registro de su `DbSet<>` en el contexto, relación con el usuario autenticado e historial de postulaciones.
3. **Nathaly Castillo (Turno 2 — Validaciones en español):** Auditoría y completado de `DataAnnotations` (`[Required]`, `[StringLength]`, `[Range]`, `[Display]`) con mensajes en español en `Facultad` (`Nombre` obligatorio; `Decano` opcional como `string?`), `Carrera` y `PreinscripcionCarrera`.
4. **Daniel Quilca (Turno 3 — Integridad referencial y migración):** Revisión de claves foráneas y comportamientos de borrado en `Facultad`, `Carrera` y `PreinscripcionCarrera` sin romper `FK_Carrera_Facultad_FacultadId`, creación/aplicación de la migración relacional y validación en SSMS.
5. **Nancy Defaz (Turno 4 — Navegación, vistas, roles y flujo `Session` + `TempData`):** Actualización de la barra de navegación (`_Layout.cshtml`) con enlaces directos a `Facultades`, `Carreras` y `Preinscripciones`, verificación del menú desplegable legible de `Facultad`, autorización estricta por roles y flujo interactivo de selección temporal con `Session` y avisos con `TempData`.

## Pasos para ejecutar el proyecto
1. Clonar el repositorio desde GitHub (o ejecutar `Git > Extraer` en Visual Studio).
2. Ajustar la cadena de conexión en `appsettings.json` apuntando a tu SQL Server local (`.\SQLEXPRESS`, base de datos `GestionFacultadesCarrerasIdentityDb`).
3. Abrir la **Consola del Administrador de paquetes NuGet** y ejecutar:
   ```powershell
   Update-Database
   ```

> **Nota de arranque local:** Si no configuras `SeedUsers:Password` en *User Secrets* (`secrets.json`), **la aplicación igual arrancará** (solo mostrará un *warning* con `ILogger` en consola y omitirá la creación automática de los usuarios de prueba). Esto se dejó así para no exponer contraseñas en GitHub ni bloquear el arranque de quienes aún no prueban el login.

## Transacción de usuario (`Session` + `TempData`)
*En implementación por el equipo (se actualizará al cierre con las rutas, pruebas y evidencias de la funcionalidad).*

## Seguridad y control de acceso

El sistema utiliza ASP.NET Core Identity para gestionar la autenticación de usuarios y la autorización mediante roles.

### Roles implementados
- **Coordinador:** puede consultar, crear, editar y eliminar facultades y carreras.
- **Aspirante:** puede consultar el listado de facultades y carreras y visualizar sus detalles, pero no puede crear, editar ni eliminar registros.
- **Visitantes sin iniciar sesión:** pueden consultar el listado y los detalles.

### Usuarios de prueba

| Usuario | Rol |
|---|---|
| `coordinador@example.com` | Coordinador |
| `aspirante@example.com` | Aspirante |

**Contraseña:** Ambos usuarios se crean utilizando la contraseña configurada localmente en `SeedUsers:Password` mediante *User Secrets*. Por seguridad, la contraseña no se incluye en el repositorio de GitHub.

### Configuración de la contraseña de prueba
En Visual Studio:
1. Hacer clic derecho sobre el proyecto.
2. Seleccionar **Administrar secretos de usuario**.
3. Configurar el archivo `secrets.json` con la siguiente estructura:

```json
{
  "SeedUsers": {
    "Password": "CONFIGURAR_CONTRASEÑA_LOCAL"
  }
}
```

Reemplazar `CONFIGURAR_CONTRASEÑA_LOCAL` por una contraseña que cumpla con los requisitos de ASP.NET Core Identity antes de ejecutar el proyecto cuando se necesite probar o grabar los roles.

### Restricciones de seguridad
En `CarrerasController.cs` y `FacultadesController.cs` se implementaron los atributos:
- `[AllowAnonymous]` para las acciones `Index` y `Details`.
- `[Authorize(Roles = "Coordinador")]` para las acciones GET y POST de `Create`, `Edit` y `Delete`.
- `[ValidateAntiForgeryToken]` en las acciones POST para proteger los formularios.

En las vistas `Index.cshtml` y `Details.cshtml` se utiliza `User.IsInRole("Coordinador")` para mostrar los botones de modificación únicamente a los usuarios autorizados.

### Pruebas de base verificadas
- Inicio de sesión correcto con `Coordinador` y visualización de botones Crear, Editar y Eliminar.
- Inicio de sesión correcto con `Aspirante` y ocultamiento de botones de modificación.
- Acceso denegado (`/Identity/Account/AccessDenied`) al intentar abrir `/Carreras/Create` y `/Facultades/Create` con el rol `Aspirante`.
- Compilación del proyecto sin errores.

## Evidencias de entrega final
*Se completará al finalizar los turnos del equipo:*
- **Video grupal (4 a 6 minutos):** *(pendiente enlace)*
- **Captura de Insights > Contributors:** *(pendiente)*
