# Compilar Ignis Optimizer sin instalar .NET SDK en tu PC

El archivo `.github/workflows/build-windows.yml` permite compilar el proyecto en un runner Windows de GitHub Actions. El SDK se instala únicamente en ese runner temporal. El resultado usa publicación `win-x64` y `--self-contained true`, por lo que el PC donde se ejecute el EXE no necesita instalar .NET SDK ni .NET Runtime.

## Pasos

1. Crea una cuenta o inicia sesión en GitHub.
2. Crea un repositorio nuevo, por ejemplo `IgnisOptimizer`.
3. Extrae el ZIP y sube **todo el contenido de la carpeta del proyecto** al repositorio. El archivo de flujo debe quedar exactamente en `.github/workflows/build-windows.yml` y el proyecto en `IgnisOptimizer/IgnisOptimizer.csproj` o en la raíz como `IgnisOptimizer.csproj`.
4. En GitHub, abre la pestaña **Actions**.
5. Selecciona **Build Ignis Optimizer (Windows x64)** y pulsa **Run workflow**.
6. Cuando termine correctamente, abre la ejecución y descarga el artefacto `IgnisOptimizer-win-x64-self-contained`.
7. Extrae el artefacto. Ejecuta `IgnisOptimizer.exe` como administrador.

## Importante

- No instales el SDK en tu PC para ejecutar el EXE.
- La compilación remota necesita acceso a GitHub y una cuenta para subir el código.
- El artefacto solo se genera si `dotnet publish` termina sin errores. Una compilación correcta no sustituye las pruebas funcionales del programa en Windows.
