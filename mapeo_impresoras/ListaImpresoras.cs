using System.Collections.Generic;

namespace mapeo_impresoras
{
    // Lista de impresoras disponibles.
    // Para agregar o corregir una impresora, editá solo este archivo:
    //   new Printer(nombre, ip, nombre exacto del controlador, url de descarga)
    internal static class ListaImpresoras
    {
        public static List<Printer> Obtener()
        {
            return new List<Printer>
            {
            // IMP026 - COMERCIAL
            new Printer(
                "IMP026",
                "192.168.243.200",
                "HP Universal Printing PCL 6",
                "https://ftp.hp.com/pub/softlib/software13/printers/UPD/upd-pcl6-win11-x64-8.2.0.26819.zip"
            ),

            // IMP067 - OPI EJECUCION (plotter)  >>> VERIFICAR nombre del driver
            new Printer(
                "IMP067",
                "192.168.243.201",
                "Plotter",
                "https://ftp.hp.com/pub/softlib/software13/printers/COL93203/IntegratedInstaller.exe"
            ),

            // IMP066 - RRHH
            new Printer(
                "IMP066",
                "192.168.243.202",
                "HP LaserJet Pro MFP 4101 4102 4103 4104 PCL 6 (V3)",
                "https://ftp.hp.com/pub/softlib/software13/printers/LJ4101-4104/HPEasyStart-16.2.1-LJ4101-4104_UWWL_4_1_54_4_5330_Webpack.exe"
            ),

            // IMP063 - CALIDAD
            new Printer(
                "IMP063",
                "192.168.243.203",
                "HP LaserJet Pro M428f-M429f PCL 6 (V3)",
                "https://ftp.hp.com/pub/softlib/software13/printers/LJ/M428-M429/Basic_Webpack_x64-48.6.4638-LJM428f-M429f_UWWL_Basicx64_Webpack.exe"
            ),

            // IMP035 - METALURGIA FRIOLATINA
            new Printer(
                "IMP035",
                "192.168.243.204",
                "HP LaserJet Pro M428f-M429f PCL 6 (V3)",
                "https://ftp.hp.com/pub/softlib/software13/printers/LJ/M428-M429/Basic_Webpack_x64-48.6.4638-LJM428f-M429f_UWWL_Basicx64_Webpack.exe"
            ),

            // IMP030 - COMERCIAL
            new Printer(
                "IMP030",
                "192.168.243.205",
                "Laser Color CP1025nw",
                "https://ftp.hp.com/pub/softlib/software12/COL34891/lj-86479-9/LJCP1025_Series_Full_Solution_Ver4.exe"
            ),

            // IMP069 - DEP FRIOLATINA ETIQUETAS (TSC)  >>> VERIFICAR nombre del driver
            new Printer(
                "IMP069",
                "192.168.243.206",
                "TSC TTP-244CE",
                "https://fs.tscprinters.com/es/dl/1/8139"
            ),

            // IMP076 - (TSC)  >>> VERIFICAR nombre del driver
            new Printer(
                "IMP076",
                "192.168.243.207",
                "TSC TTP-244CE",
                "https://fs.tscprinters.com/es/dl/1/8139"
            ),

            // IMP079 - VERIFICAR NOMBRE (duplicado en planilla) (TSC)  >>> VERIFICAR nombre del driver
            new Printer(
                "IMP079",
                "192.168.243.208",
                "TSC TTP-244CE",
                "https://fs.tscprinters.com/es/dl/1/8139"
            ),

            // IMP078 - LEAN MANUFACTURING (Brother)  >>> VERIFICAR nombre del driver
            new Printer(
                "IMP078",
                "192.168.243.209",
                "Brother MFC-L8900CDW series",
                "https://support.brother.com/g/b/downloadtop.aspx?c=us&lang=es&prod=mfcl8900cdw_all"
            ),

            // IMP034 - LOGISTICA
            new Printer(
                "IMP034",
                "192.168.243.210",
                "HP Universal Printing PCL 6",
                "https://ftp.hp.com/pub/softlib/software13/printers/UPD/upd-pcl6-win11-x64-8.2.0.26819.zip"
            ),

            // IMP065 - LOGISTICA PLANTA ALTA
            new Printer(
                "IMP065",
                "192.168.243.211",
                "HP Universal Printing PCL 6",
                "https://ftp.hp.com/pub/softlib/software13/printers/UPD/upd-pcl6-win11-x64-8.2.0.26819.zip"
            ),

            // IMP070 - SUPPLY CHAIN (Xerox)  >>> VERIFICAR nombre del driver
            new Printer(
                "IMP070",
                "192.168.243.212",
                "Xerox Phaser 6510 PCL6",
                "https://download.support.xerox.com/pub/drivers/6510/drivers/win10/ar/XeroxSmartStart_2.5.10.0.exe"
            ),

            // IMP064 - PRODUCCION
            new Printer(
                "IMP064",
                "192.168.243.213",
                "HP LaserJet Pro M428f-M429f PCL 6 (V3)",
                "https://ftp.hp.com/pub/softlib/software13/printers/LJ/M428-M429/Basic_Webpack_x64-48.6.4638-LJM428f-M429f_UWWL_Basicx64_Webpack.exe"
            ),

            // IMP068 - MANTENIMIENTO
            new Printer(
                "IMP068",
                "192.168.243.214",
                "HP Universal Printing PCL 6",
                "https://ftp.hp.com/pub/softlib/software13/printers/UPD/upd-pcl6-win11-x64-8.2.0.26819.zip"
            ),

            // IMP075 - LOGISTICA PLANTA BAJA (Xerox)  >>> VERIFICAR nombre del driver
            new Printer(
                "IMP075",
                "192.168.243.215",
                "Xerox Phaser 6510 PCL6",
                "https://download.support.xerox.com/pub/drivers/6510/drivers/win10/ar/XeroxSmartStart_2.5.10.0.exe"
            ),

            // IMP077 - DEPOSITO D3 (Xerox)  >>> VERIFICAR nombre del driver
            new Printer(
                "IMP077",
                "192.168.243.216",
                "Xerox Phaser 6510 PCL6",
                "https://download.support.xerox.com/pub/drivers/6510/drivers/win10/ar/XeroxSmartStart_2.5.10.0.exe"
            ),

            // IMP027 - HIGIENE Y SEGURIDAD
            new Printer(
                "IMP027",
                "192.168.243.217",
                "HP Universal Printing PCL 6",
                "https://ftp.hp.com/pub/softlib/software13/printers/UPD/upd-pcl6-win11-x64-8.2.0.26819.zip"
            ),

            // IMP028 - OPI EJECUCION (Xerox B210)  >>> VERIFICAR nombre del driver
            new Printer(
                "IMP028",
                "192.168.243.218",
                "Xerox B210 PCL6",
                "https://download.support.xerox.com/pub/drivers/B210/drivers/win10/ar/Xerox_B210_Windows_Print_Drivers_Utilities_V1.12.exe"
            ),

            // IMP072 - ABASTECIMIENTO / DIR IND (Xerox)  >>> VERIFICAR nombre del driver
            new Printer(
                "IMP072",
                "192.168.243.5",
                "Xerox Phaser 6510 PCL6",
                "https://download.support.xerox.com/pub/drivers/6510/drivers/win10/ar/XeroxSmartStart_2.5.10.0.exe"
            )
            };
        }
    }
}
