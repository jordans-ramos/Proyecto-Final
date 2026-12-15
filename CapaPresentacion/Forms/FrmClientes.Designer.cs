namespace CapaPresentacion.Forms
{
    partial class FrmClientes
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
            lblIdentificacion = new Label();
            txtIdentificacion = new TextBox();
            lblNombre = new Label();
            txtNombre = new TextBox();
            lblCorreo = new Label();
            txtCorreo = new TextBox();
            lblTelefono = new Label();
            txtTelefono = new TextBox();
            lblDireccion = new Label();
            txtDireccion = new TextBox();
            btnRegistrar = new Button();
            btnModificar = new Button();
            btnEliminar = new Button();
            btnBuscar = new Button();
            dgvClientes = new DataGridView();
            colIdentificacion = new DataGridViewTextBoxColumn();
            colNombre = new DataGridViewTextBoxColumn();
            colCorreo = new DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)dgvClientes).BeginInit();
            SuspendLayout();
            //
            // lblIdentificacion
            //
            lblIdentificacion.AutoSize = true;
            lblIdentificacion.Font = new Font("Segoe UI", 10F);
            lblIdentificacion.Location = new Point(20, 20);
            lblIdentificacion.Name = "lblIdentificacion";
            lblIdentificacion.Size = new Size(100, 19);
            lblIdentificacion.TabIndex = 0;
            lblIdentificacion.Text = "Identificación";
            //
            // txtIdentificacion
            //
            txtIdentificacion.MaxLength = 10;
            txtIdentificacion.Font = new Font("Segoe UI", 10F);
            txtIdentificacion.Location = new Point(20, 42);
            txtIdentificacion.Name = "txtIdentificacion";
            txtIdentificacion.Size = new Size(300, 25);
            txtIdentificacion.TabIndex = 1;
            //
            // lblNombre
            //
            lblNombre.AutoSize = true;
            lblNombre.Font = new Font("Segoe UI", 10F);
            lblNombre.Location = new Point(20, 82);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new Size(100, 19);
            lblNombre.TabIndex = 2;
            lblNombre.Text = "Nombre";
            //
            // txtNombre
            //
            txtNombre.MaxLength = 100;
            txtNombre.Font = new Font("Segoe UI", 10F);
            txtNombre.Location = new Point(20, 104);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(300, 25);
            txtNombre.TabIndex = 3;
            //
            // lblCorreo
            //
            lblCorreo.AutoSize = true;
            lblCorreo.Font = new Font("Segoe UI", 10F);
            lblCorreo.Location = new Point(20, 144);
            lblCorreo.Name = "lblCorreo";
            lblCorreo.Size = new Size(100, 19);
            lblCorreo.TabIndex = 4;
            lblCorreo.Text = "Correo";
            //
            // txtCorreo
            //
            txtCorreo.MaxLength = 100;
            txtCorreo.Font = new Font("Segoe UI", 10F);
            txtCorreo.Location = new Point(20, 166);
            txtCorreo.Name = "txtCorreo";
            txtCorreo.Size = new Size(300, 25);
            txtCorreo.TabIndex = 5;
            //
            // lblTelefono
            //
            lblTelefono.AutoSize = true;
            lblTelefono.Font = new Font("Segoe UI", 10F);
            lblTelefono.Location = new Point(20, 206);
            lblTelefono.Name = "lblTelefono";
            lblTelefono.Size = new Size(100, 19);
            lblTelefono.TabIndex = 6;
            lblTelefono.Text = "Teléfono";
            //
            // txtTelefono
            //
            txtTelefono.MaxLength = 10;
            txtTelefono.Font = new Font("Segoe UI", 10F);
            txtTelefono.Location = new Point(20, 228);
            txtTelefono.Name = "txtTelefono";
            txtTelefono.Size = new Size(300, 25);
            txtTelefono.TabIndex = 7;
            //
            // lblDireccion
            //
            lblDireccion.AutoSize = true;
            lblDireccion.Font = new Font("Segoe UI", 10F);
            lblDireccion.Location = new Point(20, 268);
            lblDireccion.Name = "lblDireccion";
            lblDireccion.Size = new Size(100, 19);
            lblDireccion.TabIndex = 8;
            lblDireccion.Text = "Dirección";
            //
            // txtDireccion
            //
            txtDireccion.MaxLength = 150;
            txtDireccion.Font = new Font("Segoe UI", 10F);
            txtDireccion.Location = new Point(20, 290);
            txtDireccion.Name = "txtDireccion";
            txtDireccion.Size = new Size(300, 25);
            txtDireccion.TabIndex = 9;
            //
            // btnRegistrar
            //
            btnRegistrar.Font = new Font("Segoe UI", 10F);
            btnRegistrar.Location = new Point(20, 336);
            btnRegistrar.Name = "btnRegistrar";
            btnRegistrar.Size = new Size(140, 38);
            btnRegistrar.TabIndex = 10;
            btnRegistrar.Text = "Registrar";
            btnRegistrar.UseVisualStyleBackColor = true;
            btnRegistrar.Click += btnRegistrar_Click;
            //
            // btnModificar
            //
            btnModificar.Font = new Font("Segoe UI", 10F);
            btnModificar.Location = new Point(180, 336);
            btnModificar.Name = "btnModificar";
            btnModificar.Size = new Size(140, 38);
            btnModificar.TabIndex = 11;
            btnModificar.Text = "Modificar";
            btnModificar.UseVisualStyleBackColor = true;
            btnModificar.Click += btnModificar_Click;
            //
            // btnEliminar
            //
            btnEliminar.Font = new Font("Segoe UI", 10F);
            btnEliminar.Location = new Point(20, 384);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(140, 38);
            btnEliminar.TabIndex = 12;
            btnEliminar.Text = "Eliminar";
            btnEliminar.UseVisualStyleBackColor = true;
            btnEliminar.Click += btnEliminar_Click;
            //
            // btnBuscar
            //
            btnBuscar.Font = new Font("Segoe UI", 10F);
            btnBuscar.Location = new Point(180, 384);
            btnBuscar.Name = "btnBuscar";
            btnBuscar.Size = new Size(140, 38);
            btnBuscar.TabIndex = 13;
            btnBuscar.Text = "Buscar";
            btnBuscar.UseVisualStyleBackColor = true;
            btnBuscar.Click += btnBuscar_Click;
            //
            // dgvClientes
            //
            dgvClientes.AllowUserToAddRows = false;
            dgvClientes.AllowUserToDeleteRows = false;
            dgvClientes.AutoGenerateColumns = false;
            dgvClientes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvClientes.BackgroundColor = Color.White;
            dgvClientes.Columns.AddRange(new DataGridViewColumn[] { colIdentificacion, colNombre, colCorreo });
            dgvClientes.Location = new Point(345, 20);
            dgvClientes.MultiSelect = false;
            dgvClientes.Name = "dgvClientes";
            dgvClientes.ReadOnly = true;
            dgvClientes.RowHeadersVisible = false;
            dgvClientes.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvClientes.Size = new Size(535, 520);
            dgvClientes.TabIndex = 14;
            dgvClientes.CellClick += dgvClientes_CellClick;
            //
            // colIdentificacion
            //
            colIdentificacion.DataPropertyName = "Identificacion";
            colIdentificacion.HeaderText = "Identificación";
            colIdentificacion.Name = "colIdentificacion";
            colIdentificacion.ReadOnly = true;
            //
            // colNombre
            //
            colNombre.DataPropertyName = "Nombre";
            colNombre.HeaderText = "Nombre";
            colNombre.Name = "colNombre";
            colNombre.ReadOnly = true;
            //
            // colCorreo
            //
            colCorreo.DataPropertyName = "Correo";
            colCorreo.HeaderText = "Correo";
            colCorreo.Name = "colCorreo";
            colCorreo.ReadOnly = true;
            //
            // FrmClientes
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(900, 560);
            Controls.Add(lblIdentificacion);
            Controls.Add(txtIdentificacion);
            Controls.Add(lblNombre);
            Controls.Add(txtNombre);
            Controls.Add(lblCorreo);
            Controls.Add(txtCorreo);
            Controls.Add(lblTelefono);
            Controls.Add(txtTelefono);
            Controls.Add(lblDireccion);
            Controls.Add(txtDireccion);
            Controls.Add(btnRegistrar);
            Controls.Add(btnModificar);
            Controls.Add(btnEliminar);
            Controls.Add(btnBuscar);
            Controls.Add(dgvClientes);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FrmClientes";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Gestión de Clientes";
            Load += FrmClientes_Load;
            ((System.ComponentModel.ISupportInitialize)dgvClientes).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblIdentificacion;
        private TextBox txtIdentificacion;
        private Label lblNombre;
        private TextBox txtNombre;
        private Label lblCorreo;
        private TextBox txtCorreo;
        private Label lblTelefono;
        private TextBox txtTelefono;
        private Label lblDireccion;
        private TextBox txtDireccion;
        private Button btnRegistrar;
        private Button btnModificar;
        private Button btnEliminar;
        private Button btnBuscar;
        private DataGridView dgvClientes;
        private DataGridViewTextBoxColumn colIdentificacion;
        private DataGridViewTextBoxColumn colNombre;
        private DataGridViewTextBoxColumn colCorreo;
    }
}
