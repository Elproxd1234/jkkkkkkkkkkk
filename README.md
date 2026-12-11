# Ignis Optimizer — base WPF 0.1

Proyecto de escritorio para Windows 10/11, .NET 8, WPF y C#. La interfaz replica la estructura visual solicitada: sidebar vertical, filtros, niveles por secciones, tarjetas de dos filas con desplazamiento horizontal, insignias, información y toggles.

## Qué está operativo en esta entrega

Cada toggle visible ejecuta una acción real. El motor:

- detecta los valores actuales del Registro antes de mostrar el interruptor;
- usa `RegistryView.Registry64`;
- resuelve el SID del usuario dueño de `explorer.exe` y trabaja sobre `HKEY_USERS\<SID>` para los cambios de HKCU;
- guarda el estado y los backups originales en `%ProgramData%\IgnisOptimizer\state.json`, separados por SID para no mezclar perfiles de Windows;
- verifica por relectura después de cada escritura;
- antes del primer cambio de cada sesión intenta habilitar Restaurar sistema en C:, crea un punto `MODIFY_SETTINGS` y verifica que aparece en `Get-ComputerRestorePoint`; si falla, pide autorización antes de continuar;
- restaura el valor original de `SystemRestorePointCreationFrequency` tras el intento;
- aplica las acciones secuencialmente y hace rollback de las acciones del tweak si falla una verificación;
- revierte al valor y tipo originales, o elimina el valor si no existía;
- mantiene un log por sesión en `%ProgramData%\IgnisOptimizer\logs\`.

Toggles actualmente implementados:

| Nivel | Ajuste | Acciones |
|---|---|---|
| Recomendado | Activar Modo Juego de Windows | `AutoGameModeEnabled=1`, `AllowAutoGameMode=1` |
| Gratis | Quitar sufijo de accesos directos | `ShortcutNameTemplate` |
| Gratis | Deshabilitar transparencia | `EnableTransparency=0` |
| Gratis | Fondo JPEG al 100% | `JPEGImportQuality=100` y reaplicación del fondo actual con `SystemParametersInfo` cuando la ruta está disponible |
| Intermedio | Deshabilitar Xbox Game Bar y capturas | Los cinco valores definidos en el prompt |
| Intermedio | Optimizar ratón | Registro + `SystemParametersInfo`, con snapshot para restaurar el estado original |

El botón `+` guarda o quita el tweak del perfil Personalizado persistido. El botón `ⓘ` muestra la descripción, riesgos y cambios definidos para el tweak. La confirmación previa muestra cada ruta con valor anterior y valor objetivo; en la reversión muestra el valor original guardado. La ventana de progreso lista cada acción y el resultado de su verificación. La navegación lateral está activa; los módulos que todavía no están implementados muestran una pantalla informativa y no exponen controles ficticios. Mientras se detecta el sistema, los toggles permanecen bloqueados; si no puede leerse el backup, la página de optimizaciones queda deshabilitada. Solo se permite una operación a la vez y la app evita cerrarse a mitad de una aplicación o reversión.

## Compilar el EXE en Windows

1. Instala el **SDK de .NET 8** (no solamente el Runtime).
2. Extrae esta carpeta en Windows.
3. Haz doble clic en `build.bat`, o ejecuta `powershell -ExecutionPolicy Bypass -File .\publish.ps1`.
4. El ejecutable queda en `dist\IgnisOptimizer.exe`.
5. Al abrirlo, Windows solicita elevación de administrador por el `app.manifest`.

La publicación usa `win-x64`, self-contained y single-file. La primera compilación necesita conexión a Internet para restaurar los paquetes NuGet. El entorno donde se generó este paquete no tenía instalado `dotnet` ni acceso de red, así que aquí se entrega el código fuente y el publicador, no un binario compilado que no se pudo verificar. El checklist de pruebas está en `TEST_PLAN.md`.

## Datos y seguridad

- Datos: `%ProgramData%\IgnisOptimizer\`
- Backups originales de los tweaks: `%ProgramData%\IgnisOptimizer\state.json`, agrupados por SID de usuario interactivo. La carpeta `backups` queda reservada para futuras exportaciones.
- Logs: `%ProgramData%\IgnisOptimizer\logs\`
- Herramientas: `%ProgramData%\IgnisOptimizer\tools\`

No se implementan técnicas para eludir Tamper Protection, ocultar cambios ni debilitar Defender/UAC/SmartScreen. Los ajustes de alto riesgo del documento original se mantienen fuera del catálogo hasta tener validación específica, confirmación explícita y reversión probada.

## Alcance pendiente

Esta es la base de las fases 1 y 2 más un pequeño catálogo inicial. Aún no están incluidos el catálogo completo, NVIDIA NVAPI, servicios y tareas programadas, perfiles Game Mode de tres niveles, Boost, detección de bibliotecas de juegos, periféricos completos, limpieza, hardware monitor ni el panel de administración de copias y restauración. La creación del punto de restauración previo a la primera modificación de cada sesión sí está implementada. Los nombres de páginas están presentes para fijar la navegación y el diseño, pero no simulan esas capacidades.
