using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Windows.Forms;

namespace mapeo_impresoras
{
    // ------------------------------------------------------------------
    // Colores, iconos y utilidades de dibujo compartidas
    // ------------------------------------------------------------------
    internal static class Tema
    {
        public static readonly Color Navy = ColorTranslator.FromHtml("#0B2C6F");
        public static readonly Color Azul = ColorTranslator.FromHtml("#0B63CE");
        public static readonly Color AzulHover = ColorTranslator.FromHtml("#0A56B5");
        public static readonly Color AzulSuave = ColorTranslator.FromHtml("#E3EEFC");
        public static readonly Color AzulBorde = ColorTranslator.FromHtml("#BCD3F2");
        public static readonly Color VerdeSuave = ColorTranslator.FromHtml("#E4F5EA");
        public static readonly Color VerdeBorde = ColorTranslator.FromHtml("#B7E0C4");
        public static readonly Color Verde = ColorTranslator.FromHtml("#1E8E3E");
        public static readonly Color Fondo = ColorTranslator.FromHtml("#F3F6FB");
        public static readonly Color BordeTarjeta = ColorTranslator.FromHtml("#C9D8EE");
        public static readonly Color Tinta = ColorTranslator.FromHtml("#1B2A41");
        public static readonly Color Gris = ColorTranslator.FromHtml("#5B6B82");
        public static readonly Color Rojo = ColorTranslator.FromHtml("#C62828");
        public static readonly Color Naranja = ColorTranslator.FromHtml("#E08A00");
        public static readonly Color NaranjaOscuro = ColorTranslator.FromHtml("#A66200");
        public static readonly Color SidebarArriba = ColorTranslator.FromHtml("#0C3A8C");
        public static readonly Color SidebarAbajo = ColorTranslator.FromHtml("#09214F");
        public static readonly Color BannerIzq = ColorTranslator.FromHtml("#0A3380");
        public static readonly Color BannerDer = ColorTranslator.FromHtml("#2569D9");

        // Iconos de la fuente "Segoe MDL2 Assets" (incluida en Windows 10/11)
        public const string FuenteIconos = "Segoe MDL2 Assets";
        public const string Impresora = "\uE749";
        public const string Casa = "\uE80F";
        public const string Lista = "\uE8FD";
        public const string Papelera = "\uE74D";
        public const string Info = "\uE946";
        public const string Tilde = "\uE73E";
        public const string Descarga = "\uE896";
        public const string Reloj = "\uE121";
        public const string Usuario = "\uE77B";
        public const string Calendario = "\uE787";
        public const string Candado = "\uE72E";
        public const string Cancelar = "\uE711";

        public static GraphicsPath Redondeado(RectangleF r, float radio)
        {
            float d = radio * 2f;
            GraphicsPath p = new GraphicsPath();
            p.AddArc(r.X, r.Y, d, d, 180, 90);
            p.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            p.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            p.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            p.CloseFigure();
            return p;
        }

        public static GraphicsPath RedondeadoArriba(RectangleF r, float radio)
        {
            float d = radio * 2f;
            GraphicsPath p = new GraphicsPath();
            p.AddArc(r.X, r.Y, d, d, 180, 90);
            p.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            p.AddLine(r.Right, r.Bottom, r.X, r.Bottom);
            p.CloseFigure();
            return p;
        }

        public static void DibujarTexto(Graphics g, string texto, float px, FontStyle estilo,
            Color color, RectangleF area,
            StringAlignment horizontal = StringAlignment.Near,
            StringAlignment vertical = StringAlignment.Near,
            bool envolver = false)
        {
            if (string.IsNullOrEmpty(texto) || px < 1f) return;

            using (Font fuente = new Font("Segoe UI", px, estilo, GraphicsUnit.Pixel))
            using (SolidBrush pincel = new SolidBrush(color))
            using (StringFormat formato = new StringFormat())
            {
                formato.Alignment = horizontal;
                formato.LineAlignment = vertical;
                formato.Trimming = StringTrimming.EllipsisCharacter;
                if (!envolver) formato.FormatFlags = StringFormatFlags.NoWrap;
                g.DrawString(texto, fuente, pincel, area, formato);
            }
        }

        public static void DibujarGlifo(Graphics g, string glifo, float px, Color color, RectangleF area)
        {
            if (string.IsNullOrEmpty(glifo) || px < 1f) return;

            using (Font fuente = new Font(FuenteIconos, px, FontStyle.Regular, GraphicsUnit.Pixel))
            using (SolidBrush pincel = new SolidBrush(color))
            using (StringFormat formato = new StringFormat())
            {
                formato.Alignment = StringAlignment.Center;
                formato.LineAlignment = StringAlignment.Center;
                formato.FormatFlags = StringFormatFlags.NoWrap;
                g.DrawString(glifo, fuente, pincel, area, formato);
            }
        }

        public static float Medir(Graphics g, string texto, float px, FontStyle estilo)
        {
            using (Font fuente = new Font("Segoe UI", px, estilo, GraphicsUnit.Pixel))
                return g.MeasureString(texto, fuente, PointF.Empty, StringFormat.GenericTypographic).Width;
        }
    }

    internal enum TipoLog
    {
        Info,
        Ok,
        Error,
        Aviso,
        Reloj
    }

    // ------------------------------------------------------------------
    // Base de los controles dibujados a mano (sin parpadeo)
    // ------------------------------------------------------------------
    internal class ControlBase : Control
    {
        public ControlBase()
        {
            SetStyle(ControlStyles.UserPaint |
                     ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.ResizeRedraw |
                     ControlStyles.SupportsTransparentBackColor, true);
            BackColor = Tema.Fondo;
            TabStop = false;
        }

        protected void Calidad(Graphics g)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
        }
    }

    // ------------------------------------------------------------------
    // Barra superior con degradado azul
    // ------------------------------------------------------------------
    internal class BannerPanel : ControlBase
    {
        protected override void OnPaint(PaintEventArgs e)
        {
            if (Width < 4 || Height < 4) return;
            Graphics g = e.Graphics;
            Calidad(g);

            float h = Height;
            RectangleF r = new RectangleF(0.5f, 0.5f, Width - 2f, Height - 2f);

            using (GraphicsPath ruta = Tema.Redondeado(r, h * 0.12f))
            using (LinearGradientBrush pincel = new LinearGradientBrush(
                new RectangleF(0, 0, Width, Height), Tema.BannerIzq, Tema.BannerDer, LinearGradientMode.Horizontal))
            {
                g.FillPath(pincel, ruta);
            }

            Tema.DibujarGlifo(g, Tema.Impresora, h * 0.95f, Color.FromArgb(60, 255, 255, 255),
                new RectangleF(Width - h * 1.6f, 0, h * 1.4f, h));

            Tema.DibujarTexto(g, "Mapeador de Impresoras", h * 0.36f, FontStyle.Bold, Color.White,
                new RectangleF(h * 0.3f, h * 0.14f, Width - h * 2f, h * 0.46f));

            Tema.DibujarTexto(g, "Sistema de gestión e instalación de impresoras", h * 0.2f, FontStyle.Regular,
                Color.FromArgb(215, 230, 255),
                new RectangleF(h * 0.3f, h * 0.6f, Width - h * 2f, h * 0.3f));
        }
    }

    // ------------------------------------------------------------------
    // Tarjeta con numero grande (Disponibles / Instaladas)
    // ------------------------------------------------------------------
    internal class StatCard : ControlBase
    {
        private string numero = "0";

        public string Numero
        {
            get { return numero; }
            set { numero = value; Invalidate(); }
        }

        public string Caption { get; set; }
        public string Glifo { get; set; }
        public Color Relleno { get; set; }
        public Color Borde { get; set; }
        public Color ColorCirculo { get; set; }

        protected override void OnPaint(PaintEventArgs e)
        {
            if (Width < 4 || Height < 4) return;
            Graphics g = e.Graphics;
            Calidad(g);

            float h = Height;
            RectangleF r = new RectangleF(0.5f, 0.5f, Width - 2f, h - 2f);

            using (GraphicsPath ruta = Tema.Redondeado(r, h * 0.12f))
            using (SolidBrush relleno = new SolidBrush(Relleno))
            using (Pen lapiz = new Pen(Borde, 1.5f))
            {
                g.FillPath(relleno, ruta);
                g.DrawPath(lapiz, ruta);
            }

            float d = h * 0.66f;
            RectangleF circulo = new RectangleF(h * 0.2f, (h - d) / 2f, d, d);
            using (SolidBrush b = new SolidBrush(ColorCirculo))
                g.FillEllipse(b, circulo);
            Tema.DibujarGlifo(g, Glifo, d * 0.5f, Color.White, circulo);

            float x = circulo.Right + h * 0.2f;
            Tema.DibujarTexto(g, Numero, h * 0.46f, FontStyle.Bold, Tema.Navy,
                new RectangleF(x, h * 0.06f, Width - x, h * 0.55f));
            Tema.DibujarTexto(g, Caption, h * 0.22f, FontStyle.Regular, Tema.Tinta,
                new RectangleF(x, h * 0.62f, Width - x, h * 0.3f));
        }
    }

    // ------------------------------------------------------------------
    // Boton del menu lateral
    // ------------------------------------------------------------------
    internal class NavButton : ControlBase
    {
        private bool seleccionado;
        private bool hover;

        public string Glifo { get; set; }
        public string Etiqueta { get; set; }

        public bool Seleccionado
        {
            get { return seleccionado; }
            set { seleccionado = value; Invalidate(); }
        }

        public NavButton()
        {
            BackColor = Color.Transparent;
            Cursor = Cursors.Hand;
        }

        protected override void OnMouseEnter(EventArgs e)
        {
            hover = true;
            Invalidate();
            base.OnMouseEnter(e);
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            hover = false;
            Invalidate();
            base.OnMouseLeave(e);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            if (Width < 4 || Height < 4) return;
            Graphics g = e.Graphics;
            Calidad(g);

            float h = Height;

            if (seleccionado || hover)
            {
                Color relleno = seleccionado ? Tema.Azul : Color.FromArgb(45, 255, 255, 255);
                RectangleF r = new RectangleF(0.5f, 0.5f, Width - 2f, h - 2f);
                using (GraphicsPath ruta = Tema.Redondeado(r, h * 0.14f))
                using (SolidBrush b = new SolidBrush(relleno))
                    g.FillPath(b, ruta);
            }

            Tema.DibujarGlifo(g, Glifo, h * 0.38f, Color.White, new RectangleF(h * 0.2f, 0, h * 0.7f, h));
            Tema.DibujarTexto(g, Etiqueta, h * 0.32f, FontStyle.Regular, Color.White,
                new RectangleF(h * 1.0f, 0, Width - h * 1.1f, h), StringAlignment.Near, StringAlignment.Center);
        }
    }

    // ------------------------------------------------------------------
    // Panel lateral con degradado, logo y pie
    // ------------------------------------------------------------------
    internal class SidebarPanel : Panel
    {
        public SidebarPanel()
        {
            DoubleBuffered = true;
            ResizeRedraw = true;
        }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            if (Width < 2 || Height < 2) return;
            using (LinearGradientBrush b = new LinearGradientBrush(
                ClientRectangle, Tema.SidebarArriba, Tema.SidebarAbajo, LinearGradientMode.Vertical))
                e.Graphics.FillRectangle(b, ClientRectangle);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            if (Width < 10 || Height < 10) return;
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

            float w = Width;

            Tema.DibujarGlifo(g, Tema.Impresora, w * 0.40f, Color.FromArgb(120, 190, 255),
                new RectangleF(w * 0.30f, w * 0.14f, w * 0.40f, w * 0.40f));

            Tema.DibujarTexto(g, "Mapeador de\nImpresoras", w * 0.115f, FontStyle.Bold, Color.White,
                new RectangleF(0, w * 0.60f, w, w * 0.34f), StringAlignment.Center, StringAlignment.Near, true);

            using (Pen lapiz = new Pen(Color.FromArgb(80, 120, 170, 255), 1.5f))
                g.DrawLine(lapiz, w * 0.12f, w * 1.0f, w * 0.88f, w * 1.0f);

            float y = Height - w * 0.26f;
            Tema.DibujarGlifo(g, Tema.Candado, w * 0.14f, Color.FromArgb(200, 220, 255),
                new RectangleF(w * 0.07f, y, w * 0.18f, w * 0.16f));
            Tema.DibujarTexto(g, "Solo Administradores", w * 0.062f, FontStyle.Regular, Color.White,
                new RectangleF(w * 0.28f, y, w * 0.7f, w * 0.08f), StringAlignment.Near, StringAlignment.Center);
            Tema.DibujarTexto(g, "v1.0.0", w * 0.058f, FontStyle.Regular, Color.FromArgb(190, 210, 240),
                new RectangleF(w * 0.28f, y + w * 0.08f, w * 0.7f, w * 0.08f), StringAlignment.Near, StringAlignment.Center);
        }
    }

    // ------------------------------------------------------------------
    // Tarjeta blanca con borde redondeado
    // ------------------------------------------------------------------
    internal class RoundedPanel : Panel
    {
        public float Radio { get; set; }

        public RoundedPanel()
        {
            Radio = 10f;
            DoubleBuffered = true;
            ResizeRedraw = true;
            BackColor = Tema.Fondo;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            if (Width < 4 || Height < 4) return;
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            RectangleF r = new RectangleF(0.5f, 0.5f, Width - 2f, Height - 2f);
            using (GraphicsPath ruta = Tema.Redondeado(r, Radio))
            using (SolidBrush relleno = new SolidBrush(Color.White))
            using (Pen lapiz = new Pen(Tema.BordeTarjeta, 1.5f))
            {
                g.FillPath(relleno, ruta);
                g.DrawPath(lapiz, ruta);
            }
        }
    }

    // ------------------------------------------------------------------
    // Barra de titulo azul oscuro de cada tarjeta
    // ------------------------------------------------------------------
    internal class HeaderBar : ControlBase
    {
        public string Titulo { get; set; }
        public string Glifo { get; set; }

        public HeaderBar()
        {
            BackColor = Color.White;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            if (Width < 4 || Height < 4) return;
            Graphics g = e.Graphics;
            Calidad(g);

            float h = Height;
            using (GraphicsPath ruta = Tema.RedondeadoArriba(new RectangleF(0, 0, Width, h), 9f))
            using (SolidBrush b = new SolidBrush(Tema.Navy))
                g.FillPath(b, ruta);

            Tema.DibujarGlifo(g, Glifo, h * 0.42f, Color.White, new RectangleF(h * 0.2f, 0, h * 0.7f, h));
            Tema.DibujarTexto(g, Titulo, h * 0.40f, FontStyle.Bold, Color.White,
                new RectangleF(h * 1.0f, 0, Width - h * 1.1f, h), StringAlignment.Near, StringAlignment.Center);
        }
    }

    // ------------------------------------------------------------------
    // Boton azul grande "Instalar Impresora"
    // ------------------------------------------------------------------
    internal class BotonAccion : ControlBase
    {
        private bool hover;

        public string Texto { get; set; }
        public string Glifo { get; set; }

        public BotonAccion()
        {
            BackColor = Color.White;
            Cursor = Cursors.Hand;
        }

        protected override void OnEnabledChanged(EventArgs e)
        {
            base.OnEnabledChanged(e);
            Cursor = Enabled ? Cursors.Hand : Cursors.Default;
            Invalidate();
        }

        protected override void OnMouseEnter(EventArgs e)
        {
            hover = true;
            Invalidate();
            base.OnMouseEnter(e);
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            hover = false;
            Invalidate();
            base.OnMouseLeave(e);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            if (Width < 4 || Height < 4) return;
            Graphics g = e.Graphics;
            Calidad(g);

            float h = Height;
            Color relleno = !Enabled ? ColorTranslator.FromHtml("#9DB6DA") : (hover ? Tema.AzulHover : Tema.Azul);

            RectangleF r = new RectangleF(0.5f, 0.5f, Width - 2f, h - 2f);
            using (GraphicsPath ruta = Tema.Redondeado(r, h * 0.16f))
            using (SolidBrush b = new SolidBrush(relleno))
                g.FillPath(b, ruta);

            float pxTexto = h * 0.36f;
            float pxIcono = h * 0.46f;
            float anchoTexto = Tema.Medir(g, Texto, pxTexto, FontStyle.Bold);
            float total = pxIcono + h * 0.2f + anchoTexto;
            float x = (Width - total) / 2f;

            Tema.DibujarGlifo(g, Glifo, pxIcono, Color.White, new RectangleF(x, 0, pxIcono, h));
            Tema.DibujarTexto(g, Texto, pxTexto, FontStyle.Bold, Color.White,
                new RectangleF(x + pxIcono + h * 0.2f, 0, anchoTexto + 12f, h), StringAlignment.Near, StringAlignment.Center);
        }
    }

    // ------------------------------------------------------------------
    // Cuadro "Informacion"
    // ------------------------------------------------------------------
    internal class InfoBox : ControlBase
    {
        public string Titulo { get; set; }
        public string Mensaje { get; set; }

        protected override void OnPaint(PaintEventArgs e)
        {
            if (Width < 4 || Height < 4) return;
            Graphics g = e.Graphics;
            Calidad(g);

            float h = Height;
            RectangleF r = new RectangleF(0.5f, 0.5f, Width - 2f, h - 2f);
            using (GraphicsPath ruta = Tema.Redondeado(r, h * 0.12f))
            using (SolidBrush relleno = new SolidBrush(Tema.AzulSuave))
            using (Pen lapiz = new Pen(Tema.AzulBorde, 1.5f))
            {
                g.FillPath(relleno, ruta);
                g.DrawPath(lapiz, ruta);
            }

            float d = h * 0.34f;
            RectangleF circulo = new RectangleF(h * 0.2f, h * 0.2f, d, d);
            using (SolidBrush b = new SolidBrush(Tema.Azul))
                g.FillEllipse(b, circulo);
            Tema.DibujarTexto(g, "i", d * 0.75f, FontStyle.Bold, Color.White, circulo,
                StringAlignment.Center, StringAlignment.Center);

            float x = circulo.Right + h * 0.16f;
            Tema.DibujarTexto(g, Titulo, h * 0.19f, FontStyle.Bold, Tema.Navy,
                new RectangleF(x, h * 0.14f, Width - x - 8f, h * 0.26f));
            Tema.DibujarTexto(g, Mensaje, h * 0.150f, FontStyle.Regular, Tema.Tinta,
                new RectangleF(x, h * 0.40f, Width - x - 8f, h * 0.58f),
                StringAlignment.Near, StringAlignment.Near, true);
        }
    }

    // ------------------------------------------------------------------
    // Una entrada del "Registro de Actividad"
    // ------------------------------------------------------------------
    internal class LogEntry : ControlBase
    {
        private readonly TipoLog tipo;
        private readonly string titulo;
        private readonly string detalle;

        public LogEntry(TipoLog tipo, string titulo, string detalle)
        {
            this.tipo = tipo;
            this.titulo = titulo;
            this.detalle = detalle;
            BackColor = Color.White;
            Height = (int)(Font.Height * 3.8);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            if (Width < 10 || Height < 10) return;
            Graphics g = e.Graphics;
            Calidad(g);

            float h = Height;
            float d = h * 0.46f;
            RectangleF c = new RectangleF(h * 0.08f, (h - d) / 2f, d, d);

            switch (tipo)
            {
                case TipoLog.Ok:
                    using (SolidBrush b = new SolidBrush(Tema.Verde)) g.FillEllipse(b, c);
                    Tema.DibujarGlifo(g, Tema.Tilde, d * 0.55f, Color.White, c);
                    break;
                case TipoLog.Error:
                    using (SolidBrush b = new SolidBrush(Tema.Rojo)) g.FillEllipse(b, c);
                    Tema.DibujarGlifo(g, Tema.Cancelar, d * 0.5f, Color.White, c);
                    break;
                case TipoLog.Aviso:
                    using (SolidBrush b = new SolidBrush(Tema.Naranja)) g.FillEllipse(b, c);
                    Tema.DibujarTexto(g, "!", d * 0.75f, FontStyle.Bold, Color.White, c,
                        StringAlignment.Center, StringAlignment.Center);
                    break;
                case TipoLog.Info:
                    using (SolidBrush b = new SolidBrush(Tema.Azul)) g.FillEllipse(b, c);
                    Tema.DibujarTexto(g, "i", d * 0.75f, FontStyle.Bold, Color.White, c,
                        StringAlignment.Center, StringAlignment.Center);
                    break;
                default:
                    Tema.DibujarGlifo(g, Tema.Reloj, d * 1.15f, Tema.Gris, c);
                    break;
            }

            Color colorTitulo = Tema.Tinta;
            if (tipo == TipoLog.Ok) colorTitulo = Tema.Verde;
            else if (tipo == TipoLog.Error) colorTitulo = Tema.Rojo;
            else if (tipo == TipoLog.Aviso) colorTitulo = Tema.NaranjaOscuro;

            float x = h * 0.72f;
            Tema.DibujarTexto(g, titulo, h * 0.235f, FontStyle.Regular, colorTitulo,
                new RectangleF(x, h * 0.16f, Width - x - 4f, h * 0.34f));
            Tema.DibujarTexto(g, detalle, h * 0.215f, FontStyle.Regular, Tema.Tinta,
                new RectangleF(x, h * 0.50f, Width - x - 4f, h * 0.34f));

            using (Pen lapiz = new Pen(ColorTranslator.FromHtml("#DCE4F0"), 1f))
                g.DrawLine(lapiz, x, h - 1f, Width - 4f, h - 1f);
        }
    }

    // ------------------------------------------------------------------
    // Barra de estado inferior
    // ------------------------------------------------------------------
    internal class StatusBarPanel : ControlBase
    {
        private string estado = "Sistema listo";
        private Color colorEstado = Tema.Verde;
        private string usuario = "";
        private string fecha = "";

        public string Estado
        {
            get { return estado; }
            set { estado = value; Invalidate(); }
        }

        public Color ColorEstado
        {
            get { return colorEstado; }
            set { colorEstado = value; Invalidate(); }
        }

        public string Usuario
        {
            get { return usuario; }
            set { usuario = value; Invalidate(); }
        }

        public string Fecha
        {
            get { return fecha; }
            set { fecha = value; Invalidate(); }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            if (Width < 10 || Height < 10) return;
            Graphics g = e.Graphics;
            Calidad(g);

            float h = Height;
            float px = h * 0.40f;

            using (Pen lapiz = new Pen(Tema.BordeTarjeta, 1f))
                g.DrawLine(lapiz, 0, 0, Width, 0);

            float r = h * 0.15f;
            using (SolidBrush b = new SolidBrush(colorEstado))
                g.FillEllipse(b, h * 0.5f, h / 2f - r, r * 2f, r * 2f);
            Tema.DibujarTexto(g, estado, px, FontStyle.Regular, Tema.Tinta,
                new RectangleF(h * 0.5f + r * 2f + h * 0.25f, 0, Width / 2f, h), StringAlignment.Near, StringAlignment.Center);

            float derecha = Width - h * 0.6f;

            float anchoFecha = Tema.Medir(g, fecha, px, FontStyle.Regular);
            Tema.DibujarTexto(g, fecha, px, FontStyle.Regular, Tema.Tinta,
                new RectangleF(derecha - anchoFecha, 0, anchoFecha + 10f, h), StringAlignment.Near, StringAlignment.Center);
            derecha -= anchoFecha + h * 0.15f;
            Tema.DibujarGlifo(g, Tema.Calendario, px * 1.1f, Tema.Gris, new RectangleF(derecha - h * 0.5f, 0, h * 0.5f, h));
            derecha -= h * 0.5f + h * 0.3f;

            using (Pen lapiz = new Pen(Tema.BordeTarjeta, 1f))
                g.DrawLine(lapiz, derecha, h * 0.25f, derecha, h * 0.75f);
            derecha -= h * 0.3f;

            float anchoUsuario = Tema.Medir(g, usuario, px, FontStyle.Regular);
            Tema.DibujarTexto(g, usuario, px, FontStyle.Regular, Tema.Tinta,
                new RectangleF(derecha - anchoUsuario, 0, anchoUsuario + 10f, h), StringAlignment.Near, StringAlignment.Center);
            derecha -= anchoUsuario + h * 0.1f;
            Tema.DibujarGlifo(g, Tema.Usuario, px * 1.1f, Tema.Gris, new RectangleF(derecha - h * 0.5f, 0, h * 0.5f, h));
        }
    }
}
