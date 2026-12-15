namespace CapaPresentacion.Forms
{
    partial class FrmCuentas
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
            lblTipoCuenta = new Label();
            cmbTipoCuenta = new ComboBox();
            lblSaldoInicial = new Label();
            txtSaldoInicial = new TextBox();
            lblNumeroCuenta = new Label();
            txtNumeroCuenta = new TextBox();
            lblMonto = new Label();
            txtMonto = new TextBox();
            btnCrearCuenta = new Button();
            btnDepositar = new Button();
            btnRetirar = new Button();
            btnConsultarSaldo = new Button();
            btnBloquear = new Button();
            dgvCuentas = new DataGridView();
            colNumeroCuenta = new DataGridViewTextBoxColumn();
            colTipo = new DataGridViewTextBoxColumn();
            colSaldo = new DataGridViewTextBoxColumn();
            colEstado = new DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)dgvCuentas).BeginInit();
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
            lblIdentificacion.Text = "Identificación del cliente";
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
            // lblTipoCuenta
            //
            lblTipoCuenta.AutoSize = true;
            lblTipoCuenta.Font = new Font("Segoe UI", 10F);
            lblTipoCuenta.Location = new Point(20, 82);
            lblTipoCuenta.Name = "lblTipoCuenta";
            lblTipoCuenta.Size = new Size(100, 19);
            lblTipoCuenta.TabIndex = 2;
            lblTipoCuenta.Text = "Tipo de cuenta";
            //
            // cmbTipoCuenta
            //
            cmbTipoCuenta.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbTipoCuenta.Font = new Font("Segoe UI", 10F);
            cmbTipoCuenta.Location = new Point(20, 104);
            cmbTipoCuenta.Name = "cmbTipoCuenta";
            cmbTipoCuenta.Size = new Size(300, 25);
            cmbTipoCuenta.TabIndex = 3;
            //
            // lblSaldoInicial
            //
            lblSaldoInicial.AutoSize = true;
            lblSaldoInicial.Font = new Font("Segoe UI", 10F);
            lblSaldoInicial.Location = new Point(20, 144);
            lblSaldoInicial.Name = "lblSaldoInicial";
            lblSaldoInicial.Size = new Size(100, 19);
            lblSaldoInicial.TabIndex = 4;
            lblSaldoInicial.Text = "Saldo inicial";
            //
            // txtSaldoInicial
            //
            txtSaldoInicial.MaxLength = 15;
            txtSaldoInicial.Font = new Font("Segoe UI", 10F);
            txtSaldoInicial.Location = new Point(20, 166);
            txtSaldoInicial.Name = "txtSaldoInicial";
            txtSaldoInicial.Size = new Size(300, 25);
            txtSaldoInicial.TabIndex = 5;
            //
            // lblNumeroCuenta
            //
            lblNumeroCuenta.AutoSize = true;
            lblNumeroCuenta.Font = new Font("Segoe UI", 10F);
            lblNumeroCuenta.Location = new Point(20, 206);
            lblNumeroCuenta.Name = "lblNumeroCuenta";
            lblNumeroCuenta.Size = new Size(100, 19);
            lblNumeroCuenta.TabIndex = 6;
            lblNumeroCuenta.Text = "N.º de cuenta";
            //
            // txtNumeroCuenta
            //
            txtNumeroCuenta.MaxLength = 20;
            txtNumeroCuenta.Font = new Font("Segoe UI", 10F);
            txtNumeroCuenta.Location = new Point(20, 228);
            txtNumeroCuenta.Name = "txtNumeroCuenta";
            txtNumeroCuenta.Size = new Size(300, 25);
            txtNumeroCuenta.TabIndex = 7;
            //
            // lblMonto
            //
            lblMonto.AutoSize = true;
            lblMonto.Font = new Font("Segoe UI", 10F);
            lblMonto.Location = new Point(20, 268);
            lblMonto.Name = "lblMonto";
            lblMonto.Size = new Size(100, 19);
            lblMonto.TabIndex = 8;
            lblMonto.Text = "Monto";
            //
            // txtMonto
            //
            txtMonto.MaxLength = 15;
            txtMonto.Font = new Font("Segoe UI", 10F);
            txtMonto.Location = new Point(20, 290);
            txtMonto.Name = "txtMonto";
            txtMonto.Size = new Size(300, 25);
            txtMonto.TabIndex = 9;
            //
            // btnCrearCuenta
            //
            btnCrearCuenta.Font = new Font("Segoe UI", 10F);
            btnCrearCuenta.Location = new Point(20, 336);
            btnCrearCuenta.Name = "btnCrearCuenta";
            btnCrearCuenta.Size = new Size(140, 38);
            btnCrearCuenta.TabIndex = 10;
            btnCrearCuenta.Text = "Crear cuenta";
            btnCrearCuenta.UseVisualStyleBackColor = true;
            btnCrearCuenta.Click += btnCrearCuenta_Click;
            //
            // btnDepositar
            //
            btnDepositar.Font = new Font("Segoe UI", 10F);
            btnDepositar.Location = new Point(180, 336);
            btnDepositar.Name = "btnDepositar";
            btnDepositar.Size = new Size(140, 38);
            btnDepositar.TabIndex = 11;
            btnDepositar.Text = "Depositar";
            btnDepositar.UseVisualStyleBackColor = true;
            btnDepositar.Click += btnDepositar_Click;
            //
            // btnRetirar
            //
            btnRetirar.Font = new Font("Segoe UI", 10F);
            btnRetirar.Location = new Point(20, 384);
            btnRetirar.Name = "btnRetirar";
            btnRetirar.Size = new Size(140, 38);
            btnRetirar.TabIndex = 12;
            btnRetirar.Text = "Retirar";
            btnRetirar.UseVisualStyleBackColor = true;
            btnRetirar.Click += btnRetirar_Click;
            //
            // btnConsultarSaldo
            //
            btnConsultarSaldo.Font = new Font("Segoe UI", 10F);
            btnConsultarSaldo.Location = new Point(180, 384);
            btnConsultarSaldo.Name = "btnConsultarSaldo";
            btnConsultarSaldo.Size = new Size(140, 38);
            btnConsultarSaldo.TabIndex = 13;
            btnConsultarSaldo.Text = "Consultar saldo";
            btnConsultarSaldo.UseVisualStyleBackColor = true;
            btnConsultarSaldo.Click += btnConsultarSaldo_Click;
            //
            // btnBloquear
            //
            btnBloquear.Font = new Font("Segoe UI", 10F);
            btnBloquear.Location = new Point(20, 432);
            btnBloquear.Name = "btnBloquear";
            btnBloquear.Size = new Size(140, 38);
            btnBloquear.TabIndex = 14;
            btnBloquear.Text = "Bloquear";
            btnBloquear.UseVisualStyleBackColor = true;
            btnBloquear.Click += btnBloquear_Click;
            //
            // dgvCuentas
            //
            dgvCuentas.AllowUserToAddRows = false;
            dgvCuentas.AllowUserToDeleteRows = false;
            dgvCuentas.AutoGenerateColumns = false;
            dgvCuentas.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCuentas.BackgroundColor = Color.White;
            dgvCuentas.Columns.AddRange(new DataGridViewColumn[] { colNumeroCuenta, colTipo, colSaldo, colEstado });
            dgvCuentas.Location = new Point(345, 20);
            dgvCuentas.MultiSelect = false;
            dgvCuentas.Name = "dgvCuentas";
            dgvCuentas.ReadOnly = true;
            dgvCuentas.RowHeadersVisible = false;
            dgvCuentas.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCuentas.Size = new Size(535, 520);
            dgvCuentas.TabIndex = 15;
            dgvCuentas.CellClick += dgvCuentas_CellClick;
            //
            // colNumeroCuenta
            //
            colNumeroCuenta.DataPropertyName = "NumeroCuenta";
            colNumeroCuenta.HeaderText = "N.º cuenta";
            colNumeroCuenta.Name = "colNumeroCuenta";
            colNumeroCuenta.ReadOnly = true;
            //
            // colTipo
            //
            colTipo.DataPropertyName = "Tipo";
            colTipo.HeaderText = "Tipo";
            colTipo.Name = "colTipo";
            colTipo.ReadOnly = true;
            //
            // colSaldo
            //
            colSaldo.DataPropertyName = "Saldo";
            colSaldo.DefaultCellStyle.Format = "N2";
            colSaldo.HeaderText = "Saldo";
            colSaldo.Name = "colSaldo";
            colSaldo.ReadOnly = true;
            //
            // colEstado
            //
            colEstado.DataPropertyName = "Estado";
            colEstado.HeaderText = "Estado";
            colEstado.Name = "colEstado";
            colEstado.ReadOnly = true;
            //
            // FrmCuentas
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(900, 560);
            Controls.Add(lblIdentificacion);
            Controls.Add(txtIdentificacion);
            Controls.Add(lblTipoCuenta);
            Controls.Add(cmbTipoCuenta);
            Controls.Add(lblSaldoInicial);
            Controls.Add(txtSaldoInicial);
            Controls.Add(lblNumeroCuenta);
            Controls.Add(txtNumeroCuenta);
            Controls.Add(lblMonto);
            Controls.Add(txtMonto);
            Controls.Add(btnCrearCuenta);
            Controls.Add(btnDepositar);
            Controls.Add(btnRetirar);
            Controls.Add(btnConsultarSaldo);
            Controls.Add(btnBloquear);
            Controls.Add(dgvCuentas);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FrmCuentas";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Gestión de Cuentas Bancarias";
            Load += FrmCuentas_Load;
            ((System.ComponentModel.ISupportInitialize)dgvCuentas).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblIdentificacion;
        private TextBox txtIdentificacion;
        private Label lblTipoCuenta;
        private ComboBox cmbTipoCuenta;
        private Label lblSaldoInicial;
        private TextBox txtSaldoInicial;
        private Label lblNumeroCuenta;
        private TextBox txtNumeroCuenta;
        private Label lblMonto;
        private TextBox txtMonto;
        private Button btnCrearCuenta;
        private Button btnDepositar;
        private Button btnRetirar;
        private Button btnConsultarSaldo;
        private Button btnBloquear;
        private DataGridView dgvCuentas;
        private DataGridViewTextBoxColumn colNumeroCuenta;
        private DataGridViewTextBoxColumn colTipo;
        private DataGridViewTextBoxColumn colSaldo;
        private DataGridViewTextBoxColumn colEstado;
    }
}
