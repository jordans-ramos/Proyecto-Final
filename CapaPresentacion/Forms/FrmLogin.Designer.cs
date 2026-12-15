namespace CapaPresentacion.Forms
{
    partial class FrmLogin
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        private void InitializeComponent()
        {
            lblTitulo = new Label();
            lblClave = new Label();
            txtClave = new TextBox();
            btnContinuar = new Button();
            lblUsuario = new Label();
            txtUsuario = new TextBox();
            SuspendLayout();
            // 
            // lblTitulo
            // 
            lblTitulo.Font = new Font("Segoe UI", 16F);
            lblTitulo.Location = new Point(33, 43);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(560, 40);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "Inicio de Sesion";
            lblTitulo.TextAlign = ContentAlignment.MiddleCenter;
            lblTitulo.Click += lblTitulo_Click;
            // 
            // lblClave
            // 
            lblClave.AutoSize = true;
            lblClave.Location = new Point(269, 233);
            lblClave.Name = "lblClave";
            lblClave.Size = new Size(67, 15);
            lblClave.TabIndex = 4;
            lblClave.Text = "Contraseña";
            // 
            // txtClave
            // 
            txtClave.Location = new Point(146, 207);
            txtClave.MaxLength = 50;
            txtClave.Name = "txtClave";
            txtClave.Size = new Size(300, 23);
            txtClave.TabIndex = 5;
            txtClave.UseSystemPasswordChar = true;
            // 
            // btnContinuar
            // 
            btnContinuar.Font = new Font("Segoe UI", 11F);
            btnContinuar.Location = new Point(227, 274);
            btnContinuar.Name = "btnContinuar";
            btnContinuar.Size = new Size(150, 40);
            btnContinuar.TabIndex = 6;
            btnContinuar.Text = "Iniciar Sesion";
            btnContinuar.UseVisualStyleBackColor = true;
            btnContinuar.Click += btnContinuar_Click;
            // 
            // lblUsuario
            // 
            lblUsuario.AutoSize = true;
            lblUsuario.Location = new Point(280, 171);
            lblUsuario.Name = "lblUsuario";
            lblUsuario.Size = new Size(47, 15);
            lblUsuario.TabIndex = 7;
            lblUsuario.Text = "Usuario";
            // 
            // txtUsuario
            // 
            txtUsuario.Location = new Point(146, 145);
            txtUsuario.MaxLength = 50;
            txtUsuario.Name = "txtUsuario";
            txtUsuario.Size = new Size(300, 23);
            txtUsuario.TabIndex = 8;
            txtUsuario.UseSystemPasswordChar = true;
            // 
            // FrmLogin
            // 
            AcceptButton = btnContinuar;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(617, 400);
            Controls.Add(txtUsuario);
            Controls.Add(lblUsuario);
            Controls.Add(lblTitulo);
            Controls.Add(lblClave);
            Controls.Add(txtClave);
            Controls.Add(btnContinuar);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "FrmLogin";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Tipo de usuario";
            Load += FrmLogin_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitulo;
        private Label lblClave;
        private TextBox txtClave;
        private Button btnContinuar;
        private Label lblUsuario;
        private TextBox txtUsuario;
    }
}
