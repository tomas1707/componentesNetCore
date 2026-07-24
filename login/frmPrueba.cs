namespace login
{
    public partial class frmPrueba : Form
    {
        public frmPrueba()
        {
            InitializeComponent();
        }

        private void btnPrueba_Click(object sender, EventArgs e)
        {
            //iedepMiLogin.EstadoTexto = "Jajajajaaj";
            MessageBox.Show(iedepLogin1.TextoIngresado);
            //Image= iedepMiLogin.FotoPerfil;
        }

        private void iedepLogin1_ValidarTexto(object sender, string e)
        {
            MessageBox.Show($"Validando el campo: {e}");
        }

        private void btnTema_Click(object sender, EventArgs e)
        {
            misColores.ShowDialog(this);
            iedepLogin1.ColorFondo = misColores.Color;
            this.BackColor = misColores.Color;
        }

        private void iedepLogin1_ValidarTexto_1(object sender, string e)
        {
            MessageBox.Show($"Validando el campo: {e}");
        }

        private void iedepLogin1_CargarFoto(object sender, string e)
        {
            MessageBox.Show($"Este es el archivo de la foto: {e}");
        }
    }
}
