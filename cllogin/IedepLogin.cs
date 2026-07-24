using System.ComponentModel;

namespace cllogin
{
    public partial class IedepLogin : UserControl
    {
        // Evento público para notificar al formulario contenedor cuando se intenta iniciar sesión
        [Category("IEDEP")]
        [Description("Se dispara cuando el usuario presiona el botón validar.")]
        public event EventHandler<string>? ValidarTexto;

        [Category("IEDEP")]
        [Description("Se dispara cuando se carga una foto")]
        public event EventHandler<string>? CargarFoto;

        public IedepLogin()
        {
            InitializeComponent();
        }

        [Category("IEDEP")]
        [Description("Obtiene o establece el texto ingresado en el campo de entrada.")]
        public string TextoIngresado
        {
            get => textBox1.Text;
            set => textBox1.Text = value;
        }

        [Category("IEDEP")]
        [Description("Texto descriptivo en el Label de estado.")]
        public string EstadoTexto
        {
            get => lblValor.Text;
            set => lblValor.Text = value;
        }

        [Category("IEDEP")]
        [Description("Imagen de perfil o fotografía cargada.")]
        public Image? FotoPerfil
        {
            get => pictureBox1.Image;
            set => pictureBox1.Image = value;
        }

        [Category("IEDEP")]
        [Description("Cambia el color del componente")]
        public Color ColorFondo
        {
            get => this.BackColor;
            set => this.BackColor = value;
        }

        private void btnIngresar_Click(object sender, EventArgs e)
        {
            string usuario = textBox1.Text.Trim();

            if (string.IsNullOrEmpty(usuario))
            {
                lblValor.Text = "Por favor ingrese un valor";
                lblValor.ForeColor = Color.Yellow;
                return;
            }

            lblValor.Text = "Procesando...";
            lblValor.ForeColor = Color.LightGreen;

            // Notificamos al proyecto principal enviando el texto ingresado
            ValidarTexto?.Invoke(this, usuario);
        }

        private void BtnFoto_Click(object? sender, EventArgs e)
        { 
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                // sa línea sirve para abrir el archivo de imagen en modo de solo lectura
                // mediante un flujo de datos (Stream), liberando el archivo del disco
                // inmediatamente al terminar la operación.
                using var stream = new FileStream(ofd.FileName, FileMode.Open, FileAccess.Read);
                pictureBox1.Image = Image.FromStream(stream);
                CargarFoto?.Invoke(this, ofd.FileName);
            }
        }

        private void BtnTexto_Click(object? sender, EventArgs e)
        {
            // Limpia el campo de texto y resetea el estado
            textBox1.Clear();
            lblValor.Text = "...";
            lblValor.ForeColor = Color.White;
            textBox1.Focus();
        }
  
        public void Limpiar()
        {
            textBox1.Clear();
            lblValor.Text = "...";
            lblValor.ForeColor = Color.White;
            pictureBox1.Image?.Dispose();
            pictureBox1.Image = null;
        }

    
    }
}