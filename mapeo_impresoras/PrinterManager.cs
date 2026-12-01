using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Diagnostics;




namespace mapeo_impresoras
{
    public class PrinterManager
    {
        public static string InstalarImpresora(Printer impresora)
        {
            if (impresora == null)
                return "No se seleccionó ninguna impresora.";

            if (!System.Net.IPAddress.TryParse(impresora.IP, out _))
                return "La dirección IP no es válida.";

            if (string.IsNullOrWhiteSpace(impresora.Nombre) ||
                string.IsNullOrWhiteSpace(impresora.Driver))
                return "Faltan datos de la impresora o del controlador.";

            string nombre = impresora.Nombre;
            string ip = impresora.IP;
            string driver = impresora.Driver;

            string script = $@" $ErrorActionPreference = 'Stop'

try {{
    $nombre = '{nombre.Replace("'", "''")}'
    $ip = '{ip}'
    $driver = '{driver.Replace("'", "''")}'
    $puerto = 'IP_' + $ip

    # Comprobar si la impresora ya existe
    $existente = Get-Printer -Name $nombre -ErrorAction SilentlyContinue

    if ($existente) {{
        Write-Output 'La impresora ya está instalada.'
        exit 0
    }}

    # Crear el puerto TCP/IP si no existe
    $puertoExistente = Get-PrinterPort -Name $puerto -ErrorAction SilentlyContinue

    if (-not $puertoExistente) {{
        Add-PrinterPort -Name $puerto -PrinterHostAddress $ip
    }}

    # Elegir el controlador: el indicado si existe; si no, uno generico de Windows
    $driverUsar = $driver
    $usoRespaldo = $false

    if (-not (Get-PrinterDriver -Name $driver -ErrorAction SilentlyContinue)) {{
        $usoRespaldo = $true
        $driverUsar = $null

        foreach ($candidato in @('Microsoft PS Class Driver', 'Microsoft IPP Class Driver', 'Generic / Text Only')) {{
            if (-not (Get-PrinterDriver -Name $candidato -ErrorAction SilentlyContinue)) {{
                Add-PrinterDriver -Name $candidato -ErrorAction SilentlyContinue
            }}

            if (Get-PrinterDriver -Name $candidato -ErrorAction SilentlyContinue) {{
                $driverUsar = $candidato
                break
            }}
        }}

        if (-not $driverUsar) {{
            throw 'No se encontro ningun controlador generico en Windows.'
        }}
    }}

    # Instalar impresora
    Add-Printer -Name $nombre -DriverName $driverUsar -PortName $puerto

    if ($usoRespaldo) {{
        Write-Output ('Impresora instalada con el controlador generico ' + $driverUsar + ' porque no se encontro ' + $driver + '. Instale el controlador correcto y cambielo en Propiedades de la impresora.')
    }} else {{
        Write-Output 'Impresora instalada correctamente.'
    }}
}}
catch {{
    Write-Error $_
    exit 1
}}
";

            ProcessStartInfo inicio = new ProcessStartInfo
            {
                FileName = "powershell.exe",
                Arguments = "-NoProfile -NonInteractive -ExecutionPolicy RemoteSigned -Command \"" +
                            script.Replace("\"", "\\\"") + "\"",
                UseShellExecute = false,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                CreateNoWindow = true
            };

            using (Process proceso = new Process())
            {
                proceso.StartInfo = inicio;

                try
                {
                    proceso.Start();

                    string salida = proceso.StandardOutput.ReadToEnd();
                    string error = proceso.StandardError.ReadToEnd();

                    proceso.WaitForExit();

                    if (proceso.ExitCode == 0)
                        return salida.Trim();

                    return "Error al instalar la impresora:\r\n" + error;
                }
                catch (Exception ex)
                {
                    return "No se pudo ejecutar PowerShell: " + ex.Message;
                }
            }
        }
    }
}