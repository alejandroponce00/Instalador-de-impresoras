using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace mapeo_impresoras
{
    public class Printer
    {
        public string Nombre { get; set; }
        public string IP { get; set; }
        public string Driver { get; set; }
        public string DriverUrl { get; set; }

        public Printer(string nombre, string ip, string driver, string driverUrl)
        {
            Nombre = nombre;
            IP = ip;
            Driver = driver;
            DriverUrl = driverUrl;
        }
    }
}


