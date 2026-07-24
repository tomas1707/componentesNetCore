namespace login
{
    partial class frmPrueba
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            btnPrueba = new Button();
            btnTema = new Button();
            misColores = new ColorDialog();
            iedepLogin1 = new cllogin.IedepLogin();
            SuspendLayout();
            // 
            // btnPrueba
            // 
            btnPrueba.Location = new Point(304, 15);
            btnPrueba.Name = "btnPrueba";
            btnPrueba.Size = new Size(92, 61);
            btnPrueba.TabIndex = 1;
            btnPrueba.Text = "button1";
            btnPrueba.UseVisualStyleBackColor = true;
            btnPrueba.Click += btnPrueba_Click;
            // 
            // btnTema
            // 
            btnTema.Location = new Point(304, 82);
            btnTema.Name = "btnTema";
            btnTema.Size = new Size(92, 64);
            btnTema.TabIndex = 3;
            btnTema.Text = "Tema";
            btnTema.UseVisualStyleBackColor = true;
            btnTema.Click += btnTema_Click;
            // 
            // iedepLogin1
            // 
            iedepLogin1.BackColor = SystemColors.ControlDarkDark;
            iedepLogin1.ColorFondo = SystemColors.ControlDarkDark;
            iedepLogin1.EstadoTexto = "...";
            iedepLogin1.FotoPerfil = null;
            iedepLogin1.Location = new Point(17, 15);
            iedepLogin1.Name = "iedepLogin1";
            iedepLogin1.Size = new Size(281, 382);
            iedepLogin1.TabIndex = 4;
            iedepLogin1.TextoIngresado = "";
            iedepLogin1.ValidarTexto += iedepLogin1_ValidarTexto_1;
            iedepLogin1.CargarFoto += iedepLogin1_CargarFoto;
            // 
            // frmPrueba
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(402, 406);
            Controls.Add(iedepLogin1);
            Controls.Add(btnTema);
            Controls.Add(btnPrueba);
            Name = "frmPrueba";
            Text = "Form1";
            ResumeLayout(false);
        }

        #endregion
        private Button btnPrueba;
        private Button btnTema;
        private ColorDialog misColores;
        private cllogin.IedepLogin iedepLogin1;
    }
}
