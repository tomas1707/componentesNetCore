namespace cllogin
{
    partial class IedepLogin
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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

        #region Component Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            btnTexto = new Button();
            lblValor = new Label();
            textBox1 = new TextBox();
            btnIngresar = new Button();
            pictureBox1 = new PictureBox();
            btnFoto = new Button();
            ofd = new OpenFileDialog();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // btnTexto
            // 
            btnTexto.Location = new Point(72, 14);
            btnTexto.Name = "btnTexto";
            btnTexto.Size = new Size(137, 32);
            btnTexto.TabIndex = 0;
            btnTexto.Text = "Texto";
            btnTexto.UseVisualStyleBackColor = true;
            btnTexto.Click += BtnTexto_Click;
            // 
            // lblValor
            // 
            lblValor.AutoSize = true;
            lblValor.Font = new Font("Segoe UI", 12F);
            lblValor.ForeColor = Color.White;
            lblValor.Location = new Point(36, 55);
            lblValor.Name = "lblValor";
            lblValor.Size = new Size(19, 21);
            lblValor.TabIndex = 1;
            lblValor.Text = "...";
            // 
            // textBox1
            // 
            textBox1.Font = new Font("Segoe UI", 15F);
            textBox1.Location = new Point(20, 98);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(162, 34);
            textBox1.TabIndex = 2;
            // 
            // btnIngresar
            // 
            btnIngresar.Font = new Font("Segoe UI", 10F);
            btnIngresar.Location = new Point(188, 98);
            btnIngresar.Name = "btnIngresar";
            btnIngresar.Size = new Size(75, 34);
            btnIngresar.TabIndex = 3;
            btnIngresar.Text = "Validar";
            btnIngresar.UseVisualStyleBackColor = true;
            btnIngresar.Click += btnIngresar_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.Location = new Point(63, 149);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(162, 174);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 4;
            pictureBox1.TabStop = false;
            // 
            // btnFoto
            // 
            btnFoto.BackColor = SystemColors.Control;
            btnFoto.Font = new Font("Segoe UI", 10F);
            btnFoto.Location = new Point(114, 339);
            btnFoto.Name = "btnFoto";
            btnFoto.Size = new Size(75, 34);
            btnFoto.TabIndex = 5;
            btnFoto.Text = "Foto";
            btnFoto.UseVisualStyleBackColor = false;
            btnFoto.Click += BtnFoto_Click;
            // 
            // ofd
            // 
            ofd.Filter = "Archivos de imagen|*.jpg;*.jpeg;*.png;*.bmp";
            ofd.Title = "Seleccionar Foto";
            // 
            // IedepLogin
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ControlDarkDark;
            Controls.Add(btnFoto);
            Controls.Add(pictureBox1);
            Controls.Add(btnIngresar);
            Controls.Add(textBox1);
            Controls.Add(lblValor);
            Controls.Add(btnTexto);
            Name = "IedepLogin";
            Size = new Size(281, 382);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnTexto;
        private Label lblValor;
        private TextBox textBox1;
        private Button btnIngresar;
        private PictureBox pictureBox1;
        private Button btnFoto;
        private OpenFileDialog ofd;
    }
}
