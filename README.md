# LabExamen — instrucciones para Rider

1. Abre Rider y selecciona "Open" -> abre la carpeta C:\DesarrolloAPPS\labexamen (Rider carga el .sln).
2. Para compilar todos los proyectos desde la consola integrada (PowerShell):
   - Desde la carpeta raíz de la solución:
     powershell -ExecutionPolicy Bypass -File .\scripts\build-all.ps1 -Configuration Debug
3. Para publicar todos los proyectos (Release):
   - Desde la carpeta raíz de la solución:
     powershell -ExecutionPolicy Bypass -File .\scripts\publish-all.ps1 -Configuration Release
4. Los artefactos de publicación se colocan en la carpeta `publish\<NombreProyecto>` por defecto.
5. Si quieres, Rider puede ejecutar estos scripts como External Tools o configurando una Run Configuration que ejecute PowerShell con los parámetros anteriores.

Nota: los scripts detectan automáticamente los proyectos (.csproj) bajo la carpeta de la solución. Para pasar una lista personalizada, usa el parámetro -Projects.
