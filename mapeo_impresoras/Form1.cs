using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ToolTip;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Window;

namespace mapeo_impresoras
{
    public partial class Form1 : Form
    {
        private readonly List<Printer> printers = ListaImpresoras.Obtener();
        private readonly HashSet<string> instaladas = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        private readonly float escala = ObtenerEscala();
        private bool ocupado;

        private StatCard tarjetaDisponibles;
        private StatCard tarjetaInstaladas;
        private ListBox lstImpresoras;
        private BotonAccion btnInstalar;
        private FlowLayoutPanel flujoLog;
        private StatusBarPanel barraEstado;
        private System.Windows.Forms.Timer reloj;

        public Form1()
        {
            InitializeComponent();
            ConstruirInterfaz();
            Load += Form1_Load;
            FormClosed += delegate { if (reloj != null) reloj.Dispose(); };
        }

        // ------------------------------------------------------------------
        // Utilidades
        // ------------------------------------------------------------------
        private static float ObtenerEscala()
        {
            using (Graphics g = Graphics.FromHwnd(IntPtr.Zero))
                return g.DpiX / 96f;
        }

        private int Esc(int valor)
        {
            return (int)Math.Round(valor * escala);
        }

        private static bool EsAdministrador()
        {
            using (System.Security.Principal.WindowsIdentity id = System.Security.Principal.WindowsIdentity.GetCurrent())
            {
                System.Security.Principal.WindowsPrincipal principal = new System.Security.Principal.WindowsPrincipal(id);
                return principal.IsInRole(System.Security.Principal.WindowsBuiltInRole.Administrator);
            }
        }

        private static TableLayoutPanel Tabla(int columnas, int filas)
        {
            TableLayoutPanel t = new TableLayoutPanel();
            t.Dock = DockStyle.Fill;
            t.ColumnCount = columnas;
            t.RowCount = filas;
            t.BackColor = Color.Transparent;
            t.Margin = Padding.Empty;
            t.Padding = Padding.Empty;
            return t;
        }

        // ------------------------------------------------------------------
        // Construccion de la interfaz
        // ------------------------------------------------------------------
        private void ConstruirInterfaz()
        {
            SuspendLayout();

            Font = new Font("Segoe UI", 9F);
            BackColor = Tema.Fondo;
            DoubleBuffered = true;
            ClientSize = new Size(Esc(1100), Esc(700));
            MinimumSize = new Size(Esc(960), Esc(660));

            // ----- contenido principal -----
            Panel principal = new Panel();
            principal.Dock = DockStyle.Fill;
            principal.BackColor = Tema.Fondo;
            principal.Padding = new Padding(Esc(14));

            TableLayoutPanel raiz = Tabla(1, 3);
            raiz.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            raiz.RowStyles.Add(new RowStyle(SizeType.Absolute, Esc(112)));
            raiz.RowStyles.Add(new RowStyle(SizeType.Absolute, Esc(108)));
            raiz.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            // banner
            BannerPanel banner = new BannerPanel();
            banner.Dock = DockStyle.Fill;
            banner.Margin = new Padding(0, 0, 0, Esc(12));
            raiz.Controls.Add(banner, 0, 0);

            // tarjetas de numeros
            TableLayoutPanel filaTarjetas = Tabla(2, 1);
            filaTarjetas.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            filaTarjetas.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            filaTarjetas.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            tarjetaDisponibles = new StatCard();
            tarjetaDisponibles.Dock = DockStyle.Fill;
            tarjetaDisponibles.Margin = new Padding(0, 0, Esc(8), Esc(12));
            tarjetaDisponibles.Caption = "Impresoras Disponibles";
            tarjetaDisponibles.Glifo = Tema.Impresora;
            tarjetaDisponibles.Relleno = Tema.AzulSuave;
            tarjetaDisponibles.Borde = Tema.AzulBorde;
            tarjetaDisponibles.ColorCirculo = Tema.Azul;

            tarjetaInstaladas = new StatCard();
            tarjetaInstaladas.Dock = DockStyle.Fill;
            tarjetaInstaladas.Margin = new Padding(Esc(8), 0, 0, Esc(12));
            tarjetaInstaladas.Caption = "Impresoras Instaladas";
            tarjetaInstaladas.Glifo = Tema.Tilde;
            tarjetaInstaladas.Relleno = Tema.VerdeSuave;
            tarjetaInstaladas.Borde = Tema.VerdeBorde;
            tarjetaInstaladas.ColorCirculo = Tema.Verde;

            filaTarjetas.Controls.Add(tarjetaDisponibles, 0, 0);
            filaTarjetas.Controls.Add(tarjetaInstaladas, 1, 0);
            raiz.Controls.Add(filaTarjetas, 0, 1);

            // lista (izquierda) + registro (derecha)
            TableLayoutPanel contenido = Tabla(2, 1);
            contenido.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            contenido.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            contenido.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            contenido.Controls.Add(CrearTarjetaLista(), 0, 0);
            contenido.Controls.Add(CrearColumnaDerecha(), 1, 0);
            raiz.Controls.Add(contenido, 0, 2);

            principal.Controls.Add(raiz);

            // ----- barra de estado -----
            barraEstado = new StatusBarPanel();
            barraEstado.Dock = DockStyle.Bottom;
            barraEstado.Height = Esc(36);
            barraEstado.Estado = "Sistema listo";
            barraEstado.ColorEstado = Tema.Verde;
            barraEstado.Usuario = EsAdministrador() ? "Administrador" : Environment.UserName;
            barraEstado.Fecha = DateTime.Now.ToString("dd/MM/yyyy HH:mm");

            reloj = new System.Windows.Forms.Timer();
            reloj.Interval = 15000;
            reloj.Tick += delegate { barraEstado.Fecha = DateTime.Now.ToString("dd/MM/yyyy HH:mm"); };
            reloj.Start();

            // ----- menu lateral -----
            SidebarPanel sidebar = new SidebarPanel();
            sidebar.Dock = DockStyle.Left;
            sidebar.Width = Esc(232);

            NavButton navInicio = CrearNav(sidebar, "Inicio", Tema.Casa, 0);
            navInicio.Seleccionado = true;
            NavButton navInstaladas = CrearNav(sidebar, "Ver instaladas", Tema.Lista, 1);
            NavButton navQuitar = CrearNav(sidebar, "Quitar todas", Tema.Papelera, 2);
            NavButton navAcerca = CrearNav(sidebar, "Acerca de", Tema.Info, 3);

            navInicio.Click += NavInicio_Click;
            navInstaladas.Click += NavInstaladas_Click;
            navQuitar.Click += NavQuitar_Click;
            navAcerca.Click += NavAcerca_Click;

            // El orden importa: el ultimo control agregado se acopla primero.
            Controls.Add(principal);
            Controls.Add(barraEstado);
            Controls.Add(sidebar);

            ActualizarContadores();
            ResumeLayout(true);
        }

        private NavButton CrearNav(Control padre, string texto, string glifo, int indice)
        {
            NavButton b = new NavButton();
            b.Etiqueta = texto;
            b.Glifo = glifo;
            b.Left = Esc(12);
            b.Width = Esc(232) - Esc(24);
            b.Height = Esc(48);
            b.Top = Esc(252) + indice * Esc(56);
            padre.Controls.Add(b);
            return b;
        }

        private Control CrearTarjetaLista()
        {
            RoundedPanel tarjeta = new RoundedPanel();
            tarjeta.Dock = DockStyle.Fill;
            tarjeta.Margin = new Padding(0, 0, Esc(8), 0);
            tarjeta.Padding = new Padding(2);

            TableLayoutPanel t = Tabla(1, 4);
            t.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            t.RowStyles.Add(new RowStyle(SizeType.Absolute, Esc(44)));
            t.RowStyles.Add(new RowStyle(SizeType.Absolute, Esc(40)));
            t.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            t.RowStyles.Add(new RowStyle(SizeType.Absolute, Esc(74)));

            HeaderBar encabezado = new HeaderBar();
            encabezado.Dock = DockStyle.Fill;
            encabezado.Margin = Padding.Empty;
            encabezado.Titulo = "Impresoras Disponibles para Instalar";
            encabezado.Glifo = Tema.Lista;
            t.Controls.Add(encabezado, 0, 0);

            Label indicacion = new Label();
            indicacion.Dock = DockStyle.Fill;
            indicacion.Text = "Seleccione una impresora de la lista:";
            indicacion.Font = new Font("Segoe UI", 10F);
            indicacion.ForeColor = Tema.Tinta;
            indicacion.BackColor = Color.Transparent;
            indicacion.TextAlign = ContentAlignment.MiddleLeft;
            indicacion.Margin = new Padding(Esc(12), 0, Esc(12), 0);
            t.Controls.Add(indicacion, 0, 1);

            Panel marcoLista = new Panel();
            marcoLista.Dock = DockStyle.Fill;
            marcoLista.BackColor = Tema.BordeTarjeta;
            marcoLista.Padding = new Padding(1);
            marcoLista.Margin = new Padding(Esc(12), 0, Esc(12), 0);

            lstImpresoras = new ListBox();
            lstImpresoras.Dock = DockStyle.Fill;
            lstImpresoras.BorderStyle = BorderStyle.None;
            lstImpresoras.DrawMode = DrawMode.OwnerDrawFixed;
            lstImpresoras.Font = new Font("Segoe UI", 11F);
            lstImpresoras.BackColor = Color.White;
            lstImpresoras.IntegralHeight = false;
            lstImpresoras.ItemHeight = (int)(lstImpresoras.Font.Height * 1.7);
            lstImpresoras.DrawItem += DibujarItem;
            lstImpresoras.DataSource = printers;
            lstImpresoras.DisplayMember = "Nombre";
            marcoLista.Controls.Add(lstImpresoras);
            t.Controls.Add(marcoLista, 0, 2);

            btnInstalar = new BotonAccion();
            btnInstalar.Dock = DockStyle.Fill;
            btnInstalar.Margin = new Padding(Esc(12), Esc(10), Esc(12), Esc(12));
            btnInstalar.Texto = "Instalar Impresora";
            btnInstalar.Glifo = Tema.Descarga;
            btnInstalar.Click += BtnInstalar_Click;
            t.Controls.Add(btnInstalar, 0, 3);

            tarjeta.Controls.Add(t);
            return tarjeta;
        }

        private Control CrearColumnaDerecha()
        {
            TableLayoutPanel derecha = Tabla(1, 2);
            derecha.Margin = new Padding(Esc(8), 0, 0, 0);
            derecha.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            derecha.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            derecha.RowStyles.Add(new RowStyle(SizeType.Absolute, Esc(118)));

            // --- tarjeta de registro ---
            RoundedPanel tarjeta = new RoundedPanel();
            tarjeta.Dock = DockStyle.Fill;
            tarjeta.Margin = new Padding(0, 0, 0, Esc(12));
            tarjeta.Padding = new Padding(2);

            TableLayoutPanel t = Tabla(1, 2);
            t.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            t.RowStyles.Add(new RowStyle(SizeType.Absolute, Esc(44)));
            t.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            HeaderBar encabezado = new HeaderBar();
            encabezado.Dock = DockStyle.Fill;
            encabezado.Margin = Padding.Empty;
            encabezado.Titulo = "Registro de Actividad";
            encabezado.Glifo = Tema.Lista;
            t.Controls.Add(encabezado, 0, 0);

            flujoLog = new FlowLayoutPanel();
            flujoLog.Dock = DockStyle.Fill;
            flujoLog.FlowDirection = FlowDirection.TopDown;
            flujoLog.WrapContents = false;
            flujoLog.AutoScroll = true;
            flujoLog.BackColor = Color.White;
            flujoLog.Margin = Padding.Empty;
            flujoLog.Padding = new Padding(Esc(12), Esc(8), Esc(6), Esc(8));
            flujoLog.ClientSizeChanged += delegate { AjustarAnchoLog(); };
            t.Controls.Add(flujoLog, 0, 1);

            tarjeta.Controls.Add(t);
            derecha.Controls.Add(tarjeta, 0, 0);

            // --- cuadro de informacion ---
            InfoBox info = new InfoBox();
            info.Dock = DockStyle.Fill;
            info.Margin = Padding.Empty;
            info.Titulo = "Información";
            info.Mensaje = "Seleccioná una impresora de la lista y presioná Instalar Impresora.";
            derecha.Controls.Add(info, 0, 1);

            return derecha;
        }

        // ------------------------------------------------------------------
        // Lista de impresoras (dibujo de cada fila)
        // ------------------------------------------------------------------
        private void DibujarItem(object sender, DrawItemEventArgs e)
        {
            if (e.Index < 0 || e.Index >= lstImpresoras.Items.Count) return;

            Printer p = lstImpresoras.Items[e.Index] as Printer;
            if (p == null) return;

            bool seleccionada = (e.State & DrawItemState.Selected) == DrawItemState.Selected;
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

            Rectangle r = e.Bounds;
            float h = r.Height;

            using (SolidBrush fondo = new SolidBrush(seleccionada ? Tema.Azul : Color.White))
                g.FillRectangle(fondo, r);

            Color texto = seleccionada ? Color.White : Tema.Tinta;
            Tema.DibujarGlifo(g, Tema.Impresora, h * 0.5f, texto, new RectangleF(r.X + h * 0.2f, r.Y, h * 0.8f, h));
            Tema.DibujarTexto(g, p.Nombre, h * 0.5f, FontStyle.Regular, texto,
                new RectangleF(r.X + h * 1.2f, r.Y, r.Width / 2f, h), StringAlignment.Near, StringAlignment.Center);

            bool instalada = instaladas.Contains(p.Nombre);
            if (seleccionada || instalada)
            {
                string etiqueta = seleccionada ? "Seleccionada" : "Instalada";
                float px = h * 0.40f;
                float ancho = Tema.Medir(g, etiqueta, px, FontStyle.Regular);
                float x = r.Right - ancho - h * 0.45f;
                Color col = seleccionada ? Color.White : Tema.Verde;

                Tema.DibujarTexto(g, etiqueta, px, FontStyle.Regular, col,
                    new RectangleF(x, r.Y, ancho + 8f, h), StringAlignment.Near, StringAlignment.Center);

                float d = h * 0.5f;
                RectangleF c = new RectangleF(x - d - h * 0.15f, r.Y + (h - d) / 2f, d, d);
                using (SolidBrush b = new SolidBrush(seleccionada ? Color.White : Tema.Verde))
                    g.FillEllipse(b, c);
                Tema.DibujarGlifo(g, Tema.Tilde, d * 0.6f, seleccionada ? Tema.Azul : Color.White, c);
            }
        }

        // ------------------------------------------------------------------
        // Registro de actividad
        // ------------------------------------------------------------------
        private void Registrar(TipoLog tipo, string mensaje, string detalle)
        {
            string titulo = DateTime.Now.ToString("dd/MM/yyyy HH:mm") + " - " + mensaje;
            LogEntry entrada = new LogEntry(tipo, titulo, detalle);
            entrada.Margin = Padding.Empty;

            flujoLog.SuspendLayout();
            flujoLog.Controls.Add(entrada);
            flujoLog.Controls.SetChildIndex(entrada, 0);

            while (flujoLog.Controls.Count > 60)
            {
                Control viejo = flujoLog.Controls[flujoLog.Controls.Count - 1];
                flujoLog.Controls.Remove(viejo);
                viejo.Dispose();
            }

            AjustarAnchoLog();
            flujoLog.ResumeLayout(true);
            flujoLog.AutoScrollPosition = new Point(0, 0);
        }

        private void AjustarAnchoLog()
        {
            if (flujoLog == null) return;
            int ancho = flujoLog.ClientSize.Width - flujoLog.Padding.Horizontal;
            if (ancho < 50) ancho = 50;
            foreach (Control c in flujoLog.Controls)
            {
                if (c.Width != ancho) c.Width = ancho;
            }
        }

        // ------------------------------------------------------------------
        // Estado y contadores
        // ------------------------------------------------------------------
        private void EstablecerOcupado(bool valor, string estado)
        {
            ocupado = valor;
            btnInstalar.Enabled = !valor;
            barraEstado.Estado = estado;
            barraEstado.ColorEstado = valor ? Tema.Naranja : Tema.Verde;
        }

        private void ActualizarContadores()
        {
            int instaladasLista = printers.Count(p => instaladas.Contains(p.Nombre));
            tarjetaInstaladas.Numero = instaladasLista.ToString();
            tarjetaDisponibles.Numero = (printers.Count - instaladasLista).ToString();
            if (lstImpresoras != null) lstImpresoras.Invalidate();
        }

        private async Task ActualizarInstaladasAsync()
        {
            ResultadoPS res = await EjecutarPowerShellAsync("Get-Printer | ForEach-Object { $_.Name }");

            instaladas.Clear();
            if (res.Codigo == 0)
            {
                foreach (string linea in res.Salida.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries))
                {
                    string nombre = linea.Trim();
                    if (nombre.Length > 0) instaladas.Add(nombre);
                }
            }

            ActualizarContadores();
        }

        // ------------------------------------------------------------------
        // PowerShell
        // ------------------------------------------------------------------
        private struct ResultadoPS
        {
            public int Codigo;
            public string Salida;
            public string Error;
        }

        private static Task<ResultadoPS> EjecutarPowerShellAsync(string script)
        {
            return Task.Run(() =>
            {
                ResultadoPS resultado = new ResultadoPS();
                try
                {
                    string comando = Convert.ToBase64String(Encoding.Unicode.GetBytes(script));

                    ProcessStartInfo inicio = new ProcessStartInfo();
                    inicio.FileName = "powershell.exe";
                    inicio.Arguments = "-NoProfile -NonInteractive -EncodedCommand " + comando;
                    inicio.UseShellExecute = false;
                    inicio.RedirectStandardOutput = true;
                    inicio.RedirectStandardError = true;
                    inicio.StandardOutputEncoding = Encoding.UTF8;
                    inicio.StandardErrorEncoding = Encoding.UTF8;
                    inicio.CreateNoWindow = true;

                    using (Process proceso = Process.Start(inicio))
                    {
                        resultado.Salida = proceso.StandardOutput.ReadToEnd();
                        resultado.Error = proceso.StandardError.ReadToEnd();
                        proceso.WaitForExit();
                        resultado.Codigo = proceso.ExitCode;
                    }
                }
                catch (Exception ex)
                {
                    resultado.Codigo = -1;
                    resultado.Salida = "";
                    resultado.Error = ex.Message;
                }
                return resultado;
            });
        }

        // ------------------------------------------------------------------
        // Instalar impresora
        // ------------------------------------------------------------------
        private async void BtnInstalar_Click(object sender, EventArgs e)
        {
            if (ocupado) return;

            Printer p = lstImpresoras.SelectedItem as Printer;
            if (p == null)
            {
                MessageBox.Show("Seleccioná una impresora de la lista.", "Mapeador de Impresoras",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DialogResult respuesta = MessageBox.Show(
                "Se abrirá el enlace para descargar el controlador de " + p.Nombre +
                ".\n\nDescargá e instalá el controlador y luego presioná Sí para continuar.",
                "Descarga del controlador",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Information);

            if (respuesta != DialogResult.Yes) return;

            try
            {
                Process.Start(new ProcessStartInfo
                {
                    FileName = p.DriverUrl,
                    UseShellExecute = true
                });
                Registrar(TipoLog.Info, "Descarga del controlador", p.Nombre + " - se abrió el enlace de descarga");
            }
            catch (Exception ex)
            {
                Registrar(TipoLog.Error, "No se pudo abrir el enlace", ex.Message);
                MessageBox.Show("No se pudo abrir el enlace: " + ex.Message);
                return;
            }

            DialogResult instalar = MessageBox.Show(
                "¿Querés instalar la impresora " + p.Nombre + " ahora?",
                "Instalación de la impresora",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (instalar != DialogResult.Yes) return;

            EstablecerOcupado(true, "Instalando " + p.Nombre + "...");
            Registrar(TipoLog.Info, "Iniciando proceso de instalación...", "Driver: " + p.Driver);

            string resultado;
            try
            {
                resultado = await Task.Run(() => PrinterManager.InstalarImpresora(p));
            }
            catch (Exception ex)
            {
                resultado = "Error al instalar la impresora:\r\n" + ex.Message;
            }

            if (resultado == null) resultado = "";

            if (EsError(resultado))
            {
                Registrar(TipoLog.Error, "Error al instalar la impresora", p.Nombre + " - " + PrimeraLinea(resultado));
                MessageBox.Show(resultado, "Error al instalar", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else if (resultado.IndexOf("generico", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                Registrar(TipoLog.Aviso, "Instalada con controlador genérico", p.Nombre + " - cambiá el controlador cuando lo instales");
                MessageBox.Show(resultado, "Impresora instalada", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else if (resultado.IndexOf("ya está instalada", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                Registrar(TipoLog.Info, "La impresora ya estaba instalada", p.Nombre);
            }
            else
            {
                Registrar(TipoLog.Ok, "Impresora instalada correctamente", p.Nombre + " - impresora agregada (" + p.IP + ")");
            }

            EstablecerOcupado(false, "Sistema listo");
            await ActualizarInstaladasAsync();
        }

        private static bool EsError(string texto)
        {
            return texto.StartsWith("Error", StringComparison.OrdinalIgnoreCase) ||
                   texto.StartsWith("No se", StringComparison.OrdinalIgnoreCase) ||
                   texto.StartsWith("La dirección IP", StringComparison.OrdinalIgnoreCase) ||
                   texto.StartsWith("Faltan datos", StringComparison.OrdinalIgnoreCase);
        }

        private static string PrimeraLinea(string texto)
        {
            foreach (string linea in texto.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries))
            {
                string t = linea.Trim();
                if (t.Length > 0 && !t.StartsWith("Error al instalar", StringComparison.OrdinalIgnoreCase))
                    return t;
            }
            return texto.Trim();
        }

        private static string UltimaLinea(string texto)
        {
            string[] lineas = texto.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
            for (int i = lineas.Length - 1; i >= 0; i--)
            {
                string t = lineas[i].Trim();
                if (t.Length > 0) return t;
            }
            return "";
        }

        // ------------------------------------------------------------------
        // Menu lateral
        // ------------------------------------------------------------------
        private async void NavInicio_Click(object sender, EventArgs e)
        {
            if (ocupado) return;
            await ActualizarInstaladasAsync();
        }

        private async void NavInstaladas_Click(object sender, EventArgs e)
        {
            if (ocupado) return;

            EstablecerOcupado(true, "Consultando impresoras instaladas...");

            string script = @"
$ErrorActionPreference = 'Stop'
try { [Console]::OutputEncoding = [System.Text.Encoding]::UTF8 } catch { }
Get-Printer | ForEach-Object {
    'Nombre: ' + $_.Name + ' | Controlador: ' + $_.DriverName + ' | Puerto: ' + $_.PortName
}
";
            ResultadoPS res = await EjecutarPowerShellAsync(script);
            EstablecerOcupado(false, "Sistema listo");

            if (res.Codigo != 0)
            {
                Registrar(TipoLog.Error, "No se pudo consultar las impresoras", PrimeraLinea(res.Error ?? ""));
                MostrarTexto("Error de PowerShell", res.Error);
            }
            else if (string.IsNullOrWhiteSpace(res.Salida))
            {
                Registrar(TipoLog.Info, "Sin impresoras instaladas", "PowerShell no devolvió ninguna impresora.");
            }
            else
            {
                int cantidad = res.Salida.Split(new[] { '\n' }, StringSplitOptions.RemoveEmptyEntries).Length;
                Registrar(TipoLog.Info, "Impresoras instaladas consultadas", cantidad + " impresoras en este equipo");
                MostrarTexto("Impresoras instaladas", res.Salida);
            }
        }

        private async void NavQuitar_Click(object sender, EventArgs e)
        {
            if (ocupado) return;

            DialogResult confirmar = MessageBox.Show(
                "Se van a quitar TODAS las impresoras instaladas en este equipo " +
                "(excepto las virtuales de Windows: PDF, XPS, Fax y OneNote).\n\n" +
                "¿Querés continuar?",
                "Quitar todas las impresoras",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning,
                MessageBoxDefaultButton.Button2);

            if (confirmar != DialogResult.Yes) return;

            EstablecerOcupado(true, "Quitando impresoras...");
            Registrar(TipoLog.Info, "Quitando impresoras...", "Se quitan todas excepto las virtuales de Windows.");

            string script = @"
try { [Console]::OutputEncoding = [System.Text.Encoding]::UTF8 } catch { }
$excluir = @('Microsoft Print to PDF', 'Microsoft XPS Document Writer', 'Fax', 'OneNote*', 'Send to OneNote*')
$quitadas = 0
$errores = 0

Get-Printer | ForEach-Object {
    $nombre = $_.Name
    $esVirtual = $false
    foreach ($patron in $excluir) {
        if ($nombre -like $patron) { $esVirtual = $true }
    }

    if (-not $esVirtual) {
        try {
            Remove-Printer -Name $nombre -ErrorAction Stop
            'Quitada: ' + $nombre
            $quitadas++
        }
        catch {
            'ERROR al quitar ' + $nombre + ': ' + $_.Exception.Message
            $errores++
        }
    }
}

'---'
'Quitadas: ' + $quitadas + ' | Con error: ' + $errores
";
            ResultadoPS res = await EjecutarPowerShellAsync(script);
            EstablecerOcupado(false, "Sistema listo");

            if (res.Codigo != 0)
            {
                Registrar(TipoLog.Error, "Error al quitar las impresoras", PrimeraLinea(res.Error ?? ""));
                MostrarTexto("Error de PowerShell", res.Error);
            }
            else if (string.IsNullOrWhiteSpace(res.Salida))
            {
                Registrar(TipoLog.Info, "Sin impresoras para quitar", "No había impresoras para quitar.");
            }
            else
            {
                bool hayErrores = res.Salida.Contains("ERROR al quitar");
                Registrar(hayErrores ? TipoLog.Aviso : TipoLog.Ok, "Impresoras quitadas", UltimaLinea(res.Salida));
                if (hayErrores)
                    MostrarTexto("Resultado (si hay errores, ejecutá el programa como administrador)", res.Salida);
            }

            await ActualizarInstaladasAsync();
        }

        private void NavAcerca_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
                "Mapeador de Impresoras\nVersión 1.0.0\n\n" +
                "Instala impresoras de red por IP, abriendo antes la descarga del controlador.",
                "Acerca de",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private void MostrarTexto(string titulo, string texto)
        {
            using (Form dialogo = new Form())
            {
                dialogo.Text = titulo;
                dialogo.StartPosition = FormStartPosition.CenterParent;
                dialogo.ClientSize = new Size(Esc(780), Esc(420));
                dialogo.ShowIcon = false;
                dialogo.ShowInTaskbar = false;

                TextBox caja = new TextBox();
                caja.Multiline = true;
                caja.ReadOnly = true;
                caja.ScrollBars = ScrollBars.Both;
                caja.WordWrap = false;
                caja.Dock = DockStyle.Fill;
                caja.Font = new Font("Consolas", 10F);
                caja.BackColor = Color.White;
                caja.Text = (texto ?? "").Replace("\r\n", "\n").Replace("\n", "\r\n");

                Button cerrar = new Button();
                cerrar.Text = "Cerrar";
                cerrar.Dock = DockStyle.Bottom;
                cerrar.Height = Esc(38);
                cerrar.DialogResult = DialogResult.OK;

                dialogo.Controls.Add(caja);
                dialogo.Controls.Add(cerrar);
                dialogo.AcceptButton = cerrar;
                dialogo.Shown += delegate { caja.Select(0, 0); };
                dialogo.ShowDialog(this);
            }
        }

        // ------------------------------------------------------------------
        // Carga inicial
        // ------------------------------------------------------------------
        private async void Form1_Load(object sender, EventArgs e)
        {
            Registrar(TipoLog.Reloj, "Aplicación iniciada", "Listo para comenzar.");

            if (!EsAdministrador())
            {
                Registrar(TipoLog.Aviso, "Sin permisos de administrador",
                    "Algunas acciones pueden fallar. Ejecutá el programa como administrador.");
            }

            await ActualizarInstaladasAsync();
        }
    }
}