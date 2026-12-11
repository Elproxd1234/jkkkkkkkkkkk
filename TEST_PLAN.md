# Plan de prueba de Ignis Optimizer 0.1

Realizar estas pruebas en una máquina virtual o con un punto de restauración propio antes de usarlo en el equipo principal.

## Inicio y detección

1. Iniciar Windows con un usuario estándar y elevar Ignis con las credenciales del administrador. Confirmar en el log que el SID interactivo corresponde al usuario de Explorer y que sus backups quedan bajo ese SID en `state.json`.
2. Abrir Ignis dos veces. Verificar que cada tarjeta representa el estado real y que el segundo inicio no cambia ningún valor.
3. Comprobar que un ajuste ya activo antes de Ignis aparece activo pero bloqueado si la app no tiene un backup original.

## Punto de restauración previo

1. En una VM de prueba con Protección del sistema desactivada, activar el primer tweak.
2. Confirmar que Ignis intenta habilitar Restaurar sistema en `C:\`, crea un punto `MODIFY_SETTINGS` y lo encuentra en `Get-ComputerRestorePoint`.
3. Revisar que `SystemRestorePointCreationFrequency` vuelve exactamente a su estado anterior (incluyendo que se elimine si no existía).
4. Repetir con Restaurar sistema bloqueado o sin espacio: Ignis debe preguntar antes de continuar. Elegir No y confirmar que no se aplicó ningún tweak; repetir y elegir Sí solo en VM.

## Activación y reversión

1. En una VM limpia, activar `Activar Modo Juego de Windows`.
2. Verificar que `AutoGameModeEnabled` y `AllowAutoGameMode` quedan en DWORD 1.
3. Cerrar y volver a abrir Ignis; la tarjeta debe aparecer activa y reversible.
4. Desactivar y comprobar que los valores originales vuelven a su estado anterior, incluyendo la eliminación de los que no existían.
5. Repetir para `Deshabilitar Xbox Game Bar y capturas`; comprobar cada una de las cinco ubicaciones y confirmar el badge de reinicio pendiente.
6. Repetir para `Deshabilitar transparencia`; comprobar el valor anterior y posterior en el perfil interactivo.
7. Repetir para `Fondo JPEG al 100%`; comprobar que el valor original vuelve y que el fondo actual se reaplica si la ruta existe.
8. Repetir para `Optimizar ratón`; comparar `SPI_GETMOUSE`, `SPI_GETMOUSESPEED` y los cuatro valores del Registro antes de activar, después de activar y después de revertir.

## Fallos y rollback

1. En una VM de prueba, denegar temporalmente escritura a una clave de prueba para forzar un error de verificación.
2. Confirmar que las acciones anteriores de ese tweak se restauran y que el log registra el fallo.
3. Interrumpir una reversión de prueba y verificar que el motor intenta volver al estado que había justo antes de esa reversión.
4. Simular el cierre forzado de la app después de guardar el backup previo y durante la operación. Al volver a abrir, la tarjeta debe indicar `Recuperación pendiente`; al desactivarla debe restaurar el estado original.
5. Revisar `%ProgramData%\IgnisOptimizer\state.json` y los logs después de cada caso. Confirmar que los estados dentro del JSON están separados por SID y no se mezclan entre perfiles de Windows.

## Interfaz

1. Iniciar una operación y comprobar que los demás toggles quedan bloqueados y que no se puede cerrar la app hasta terminar.
2. Comprobar filtros, búsqueda, flechas ‹ ›, `Ver todo`, botón `ⓘ`, botón `+` y navegación lateral.
3. Verificar que los módulos aún no implementados muestran un aviso y no ofrecen interruptores operativos.
4. Comprobar la ventana de progreso en activación, reversión y rollback.
