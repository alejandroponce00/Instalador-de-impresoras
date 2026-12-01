# 🖨️ Mapeador de Impresoras

Aplicación de escritorio desarrollada en **C# (.NET Framework 4.8.1)** con interfaz moderna en **Windows Forms**, diseñada para agilizar y estandarizar el despliegue e instalación de impresoras de red por dirección IP en entornos corporativos desde el área de **Soporte IT**.

![Captura de pantalla de Mapeador de Impresoras](./mapeador_img.png)

---

## 📋 Características principales

- **Catálogo centralizado de impresoras:** Listado preconfigurado con nombre de equipo (ej. `IMP026`), dirección IP, nombre exacto del controlador y enlace directo de descarga oficial.
- **Asistente de descarga e instalación:** Al seleccionar una impresora, la herramienta abre automáticamente el enlace oficial del fabricante para descargar el driver y luego ejecuta el aprovisionamiento en Windows.
- **Automatización vía PowerShell:** Crea de forma transparente el puerto TCP/IP (`IP_x.x.x.x`), valida si la impresora ya existe en el sistema y la vincula al controlador correspondiente mediante cmdlets nativos (`Add-PrinterPort`, `Add-Printer`, `Get-Printer`).
- **Mecanismo de respaldo (Fallback):** Si el controlador específico del fabricante aún no está instalado en el almacén de drivers de Windows, el sistema instala la impresora utilizando un controlador genérico (`Microsoft PS Class Driver`, `Microsoft IPP Class Driver` o `Generic / Text Only`) y notifica al técnico para su posterior actualización.
- **Panel de control y auditoría en tiempo real:**
  - Tarjetas dinámicas con el conteo de impresoras **Disponibles** vs. **Instaladas**.
  - **Registro de Actividad** con marca de tiempo, estado visual (éxito, advertencia, error, información) y detalle técnico de cada operación.
  - Consulta rápida de todas las impresoras instaladas localmente (nombre, driver y puerto).
  - Limpieza masiva con un clic para desinstalar impresoras físicas conservando las virtuales del sistema (`Microsoft Print to PDF`, `XPS`, `Fax`, `OneNote`).
- **Interfaz escalable (High-DPI):** Controles personalizados dibujados con GDI+ que se adaptan automáticamente a la escala de pantalla de Windows.

---

## 🛠️ Requisitos del sistema

- **Sistema Operativo:** Windows 10 / Windows 11 (x64).
- **Runtime:** .NET Framework 4.8.1 o superior.
- **Permisos:** Se recomienda ejecutar la aplicación como **Administrador** para permitir la creación de puertos TCP/IP, la instalación de controladores y la eliminación de impresoras.
- **PowerShell:** PowerShell 5.1 o superior con módulo `PrintManagement` disponible (incluido por defecto en Windows).

---

## 📁 Estructura del proyecto

```text
mapeo_impresoras/
├── Program.cs             # Punto de entrada de la aplicación
├── Form1.cs               # Lógica principal de UI, eventos, consultas y ejecución asíncrona de PowerShell
├── Form1.Designer.cs      # Configuración base del formulario principal
├── ControlesUI.cs         # Componentes visuales personalizados, paleta de colores y glifos (Tema, StatCard, LogEntry, etc.)
├── Printer.cs             # Modelo de datos de impresora (Nombre, IP, Driver, DriverUrl)
├── ListaImpresoras.cs     # Repositorio estático con el inventario de impresoras de la empresa
├── PrinterManager.cs      # Motor de instalación y gestión de puertos/drivers mediante scripts de PowerShell
└── mapeador_img.png       # Captura de pantalla de la interfaz
```

---

## 🚀 Cómo agregar o modificar impresoras

Para dar de alta una nueva impresora o actualizar una IP/driver existente, no es necesario modificar la lógica del programa; basta con editar el archivo **`ListaImpresoras.cs`**:

```csharp
// Ejemplo de registro en ListaImpresoras.cs
new Printer(
    "IMP080",                                      // Nombre identificatorio en red
    "192.168.243.220",                             // Dirección IP estática
    "HP Universal Printing PCL 6",                 // Nombre EXACTO del driver en Windows
    "https://ftp.hp.com/pub/softlib/.../driver.zip"// URL oficial de descarga del controlador
),
```

> **Nota para Soporte IT:** El tercer parámetro (`Driver`) debe coincidir exactamente con el nombre con el que el controlador queda registrado en el *Administrador de impresión* de Windows (`Get-PrinterDriver`).

---

## 📦 Compilación e instalación

1. Clonar o descargar el repositorio en una máquina con **Visual Studio 2019 / 2022**.
2. Abrir la solución (`mapeo_impresoras.csproj`) y verificar que el *Target Framework* sea **.NET Framework 4.8.1**.
3. Compilar en modo **Release** (`Ctrl + Shift + B`).
4. El ejecutable autónomo quedará generado en `bin\Release\mapeo_impresoras.exe`, listo para distribuirse o ejecutarse desde un recurso compartido de red para el equipo de soporte.

---

## 📄 Licencia

Proyecto desarrollado para uso interno de infraestructura y **Soporte IT**.