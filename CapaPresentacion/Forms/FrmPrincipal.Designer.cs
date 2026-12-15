namespace CapaPresentacion.Forms
{
    partial class FrmPrincipal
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
            menuPrincipal = new MenuStrip();
            mnuClientes = new ToolStripMenuItem();
            mnuRegistrarCliente = new ToolStripMenuItem();
            mnuModificarCliente = new ToolStripMenuItem();
            mnuEliminarCliente = new ToolStripMenuItem();
            mnuConsultarCliente = new ToolStripMenuItem();
            mnuCuentas = new ToolStripMenuItem();
            mnuCrearCuenta = new ToolStripMenuItem();
            mnuConsultarSaldo = new ToolStripMenuItem();
            mnuBloquearCuenta = new ToolStripMenuItem();
            mnuTransacciones = new ToolStripMenuItem();
            mnuDeposito = new ToolStripMenuItem();
            mnuRetiro = new ToolStripMenuItem();
            mnuTransferencia = new ToolStripMenuItem();
            mnuHistorial = new ToolStripMenuItem();
            mnuCreditos = new ToolStripMenuItem();
            mnuSolicitarCredito = new ToolStripMenuItem();
            mnuTablaCuotas = new ToolStripMenuItem();
            mnuReportes = new ToolStripMenuItem();
            mnuRepClientesMovimientos = new ToolStripMenuItem();
            mnuRepCuentasSaldo = new ToolStripMenuItem();
            mnuRepCreditosAprobados = new ToolStripMenuItem();
            mnuRepTransferencias = new ToolStripMenuItem();
            mnuRepMovimientosFecha = new ToolStripMenuItem();
            mnuSalir = new ToolStripMenuItem();
            stsEstado = new StatusStrip();
            lblPerfil = new ToolStripStatusLabel();
            menuPrincipal.SuspendLayout();
            stsEstado.SuspendLayout();
            SuspendLayout();
            //
            // menuPrincipal
            //
            menuPrincipal.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            menuPrincipal.Items.AddRange(new ToolStripItem[] { mnuClientes, mnuCuentas, mnuTransacciones, mnuCreditos, mnuReportes, mnuSalir });
            menuPrincipal.Location = new Point(0, 0);
            menuPrincipal.Name = "menuPrincipal";
            menuPrincipal.Padding = new Padding(8, 4, 0, 4);
            menuPrincipal.Size = new Size(1000, 33);
            menuPrincipal.TabIndex = 0;
            //
            // mnuClientes
            //
            mnuClientes.DropDownItems.AddRange(new ToolStripItem[] { mnuRegistrarCliente, mnuModificarCliente, mnuEliminarCliente, mnuConsultarCliente });
            mnuClientes.Name = "mnuClientes";
            mnuClientes.Padding = new Padding(14, 0, 14, 0);
            mnuClientes.Size = new Size(110, 25);
            mnuClientes.Text = "Clientes";
            //
            // mnuRegistrarCliente
            //
            mnuRegistrarCliente.Font = new Font("Segoe UI", 10F);
            mnuRegistrarCliente.Name = "mnuRegistrarCliente";
            mnuRegistrarCliente.Size = new Size(260, 26);
            mnuRegistrarCliente.Text = "Registrar cliente";
            mnuRegistrarCliente.Click += mnuRegistrarCliente_Click;
            //
            // mnuModificarCliente
            //
            mnuModificarCliente.Font = new Font("Segoe UI", 10F);
            mnuModificarCliente.Name = "mnuModificarCliente";
            mnuModificarCliente.Size = new Size(260, 26);
            mnuModificarCliente.Text = "Modificar cliente";
            mnuModificarCliente.Click += mnuModificarCliente_Click;
            //
            // mnuEliminarCliente
            //
            mnuEliminarCliente.Font = new Font("Segoe UI", 10F);
            mnuEliminarCliente.Name = "mnuEliminarCliente";
            mnuEliminarCliente.Size = new Size(260, 26);
            mnuEliminarCliente.Text = "Eliminar cliente";
            mnuEliminarCliente.Click += mnuEliminarCliente_Click;
            //
            // mnuConsultarCliente
            //
            mnuConsultarCliente.Font = new Font("Segoe UI", 10F);
            mnuConsultarCliente.Name = "mnuConsultarCliente";
            mnuConsultarCliente.Size = new Size(260, 26);
            mnuConsultarCliente.Text = "Consultar cliente";
            mnuConsultarCliente.Click += mnuConsultarCliente_Click;
            //
            // mnuCuentas
            //
            mnuCuentas.DropDownItems.AddRange(new ToolStripItem[] { mnuCrearCuenta, mnuConsultarSaldo, mnuBloquearCuenta });
            mnuCuentas.Name = "mnuCuentas";
            mnuCuentas.Padding = new Padding(14, 0, 14, 0);
            mnuCuentas.Size = new Size(110, 25);
            mnuCuentas.Text = "Cuentas";
            //
            // mnuCrearCuenta
            //
            mnuCrearCuenta.Font = new Font("Segoe UI", 10F);
            mnuCrearCuenta.Name = "mnuCrearCuenta";
            mnuCrearCuenta.Size = new Size(260, 26);
            mnuCrearCuenta.Text = "Crear cuenta";
            mnuCrearCuenta.Click += mnuCrearCuenta_Click;
            //
            // mnuConsultarSaldo
            //
            mnuConsultarSaldo.Font = new Font("Segoe UI", 10F);
            mnuConsultarSaldo.Name = "mnuConsultarSaldo";
            mnuConsultarSaldo.Size = new Size(260, 26);
            mnuConsultarSaldo.Text = "Consultar saldo";
            mnuConsultarSaldo.Click += mnuConsultarSaldo_Click;
            //
            // mnuBloquearCuenta
            //
            mnuBloquearCuenta.Font = new Font("Segoe UI", 10F);
            mnuBloquearCuenta.Name = "mnuBloquearCuenta";
            mnuBloquearCuenta.Size = new Size(260, 26);
            mnuBloquearCuenta.Text = "Bloquear cuenta";
            mnuBloquearCuenta.Click += mnuBloquearCuenta_Click;
            //
            // mnuTransacciones
            //
            mnuTransacciones.DropDownItems.AddRange(new ToolStripItem[] { mnuDeposito, mnuRetiro, mnuTransferencia, mnuHistorial });
            mnuTransacciones.Name = "mnuTransacciones";
            mnuTransacciones.Padding = new Padding(14, 0, 14, 0);
            mnuTransacciones.Size = new Size(110, 25);
            mnuTransacciones.Text = "Transacciones";
            //
            // mnuDeposito
            //
            mnuDeposito.Font = new Font("Segoe UI", 10F);
            mnuDeposito.Name = "mnuDeposito";
            mnuDeposito.Size = new Size(260, 26);
            mnuDeposito.Text = "Depósito";
            mnuDeposito.Click += ModuloEnDesarrollo_Click;
            //
            // mnuRetiro
            //
            mnuRetiro.Font = new Font("Segoe UI", 10F);
            mnuRetiro.Name = "mnuRetiro";
            mnuRetiro.Size = new Size(260, 26);
            mnuRetiro.Text = "Retiro";
            mnuRetiro.Click += ModuloEnDesarrollo_Click;
            //
            // mnuTransferencia
            //
            mnuTransferencia.Font = new Font("Segoe UI", 10F);
            mnuTransferencia.Name = "mnuTransferencia";
            mnuTransferencia.Size = new Size(260, 26);
            mnuTransferencia.Text = "Transferencia";
            mnuTransferencia.Click += ModuloEnDesarrollo_Click;
            //
            // mnuHistorial
            //
            mnuHistorial.Font = new Font("Segoe UI", 10F);
            mnuHistorial.Name = "mnuHistorial";
            mnuHistorial.Size = new Size(260, 26);
            mnuHistorial.Text = "Historial";
            mnuHistorial.Click += ModuloEnDesarrollo_Click;
            //
            // mnuCreditos
            //
            mnuCreditos.DropDownItems.AddRange(new ToolStripItem[] { mnuSolicitarCredito, mnuTablaCuotas });
            mnuCreditos.Name = "mnuCreditos";
            mnuCreditos.Padding = new Padding(14, 0, 14, 0);
            mnuCreditos.Size = new Size(110, 25);
            mnuCreditos.Text = "Créditos";
            //
            // mnuSolicitarCredito
            //
            mnuSolicitarCredito.Font = new Font("Segoe UI", 10F);
            mnuSolicitarCredito.Name = "mnuSolicitarCredito";
            mnuSolicitarCredito.Size = new Size(260, 26);
            mnuSolicitarCredito.Text = "Solicitar crédito";
            mnuSolicitarCredito.Click += ModuloEnDesarrollo_Click;
            //
            // mnuTablaCuotas
            //
            mnuTablaCuotas.Font = new Font("Segoe UI", 10F);
            mnuTablaCuotas.Name = "mnuTablaCuotas";
            mnuTablaCuotas.Size = new Size(260, 26);
            mnuTablaCuotas.Text = "Tabla de cuotas";
            mnuTablaCuotas.Click += ModuloEnDesarrollo_Click;
            //
            // mnuReportes
            //
            mnuReportes.DropDownItems.AddRange(new ToolStripItem[] { mnuRepClientesMovimientos, mnuRepCuentasSaldo, mnuRepCreditosAprobados, mnuRepTransferencias, mnuRepMovimientosFecha });
            mnuReportes.Name = "mnuReportes";
            mnuReportes.Padding = new Padding(14, 0, 14, 0);
            mnuReportes.Size = new Size(110, 25);
            mnuReportes.Text = "Reportes";
            //
            // mnuRepClientesMovimientos
            //
            mnuRepClientesMovimientos.Font = new Font("Segoe UI", 10F);
            mnuRepClientesMovimientos.Name = "mnuRepClientesMovimientos";
            mnuRepClientesMovimientos.Size = new Size(260, 26);
            mnuRepClientesMovimientos.Text = "Clientes con más movimientos";
            mnuRepClientesMovimientos.Click += ModuloEnDesarrollo_Click;
            //
            // mnuRepCuentasSaldo
            //
            mnuRepCuentasSaldo.Font = new Font("Segoe UI", 10F);
            mnuRepCuentasSaldo.Name = "mnuRepCuentasSaldo";
            mnuRepCuentasSaldo.Size = new Size(260, 26);
            mnuRepCuentasSaldo.Text = "Cuentas con mayor saldo";
            mnuRepCuentasSaldo.Click += ModuloEnDesarrollo_Click;
            //
            // mnuRepCreditosAprobados
            //
            mnuRepCreditosAprobados.Font = new Font("Segoe UI", 10F);
            mnuRepCreditosAprobados.Name = "mnuRepCreditosAprobados";
            mnuRepCreditosAprobados.Size = new Size(260, 26);
            mnuRepCreditosAprobados.Text = "Créditos aprobados";
            mnuRepCreditosAprobados.Click += ModuloEnDesarrollo_Click;
            //
            // mnuRepTransferencias
            //
            mnuRepTransferencias.Font = new Font("Segoe UI", 10F);
            mnuRepTransferencias.Name = "mnuRepTransferencias";
            mnuRepTransferencias.Size = new Size(260, 26);
            mnuRepTransferencias.Text = "Transferencias";
            mnuRepTransferencias.Click += ModuloEnDesarrollo_Click;
            //
            // mnuRepMovimientosFecha
            //
            mnuRepMovimientosFecha.Font = new Font("Segoe UI", 10F);
            mnuRepMovimientosFecha.Name = "mnuRepMovimientosFecha";
            mnuRepMovimientosFecha.Size = new Size(260, 26);
            mnuRepMovimientosFecha.Text = "Movimientos por fecha";
            mnuRepMovimientosFecha.Click += ModuloEnDesarrollo_Click;
            //
            // mnuSalir
            //
            mnuSalir.Name = "mnuSalir";
            mnuSalir.Padding = new Padding(14, 0, 14, 0);
            mnuSalir.Size = new Size(110, 25);
            mnuSalir.Text = "Salir";
            mnuSalir.Click += mnuSalir_Click;
            //
            // stsEstado
            //
            stsEstado.Font = new Font("Segoe UI", 10F);
            stsEstado.Items.AddRange(new ToolStripItem[] { lblPerfil });
            stsEstado.Location = new Point(0, 574);
            stsEstado.Name = "stsEstado";
            stsEstado.Size = new Size(1000, 26);
            stsEstado.TabIndex = 1;
            //
            // lblPerfil
            //
            lblPerfil.Name = "lblPerfil";
            lblPerfil.Size = new Size(120, 21);
            lblPerfil.Text = "Perfil:";
            //
            // FrmPrincipal
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1000, 600);
            Controls.Add(stsEstado);
            Controls.Add(menuPrincipal);
            MainMenuStrip = menuPrincipal;
            Name = "FrmPrincipal";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Sistema Bancario Inteligente";
            Load += FrmPrincipal_Load;
            menuPrincipal.ResumeLayout(false);
            menuPrincipal.PerformLayout();
            stsEstado.ResumeLayout(false);
            stsEstado.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuPrincipal;
        private ToolStripMenuItem mnuClientes;
        private ToolStripMenuItem mnuRegistrarCliente;
        private ToolStripMenuItem mnuModificarCliente;
        private ToolStripMenuItem mnuEliminarCliente;
        private ToolStripMenuItem mnuConsultarCliente;
        private ToolStripMenuItem mnuCuentas;
        private ToolStripMenuItem mnuCrearCuenta;
        private ToolStripMenuItem mnuConsultarSaldo;
        private ToolStripMenuItem mnuBloquearCuenta;
        private ToolStripMenuItem mnuTransacciones;
        private ToolStripMenuItem mnuDeposito;
        private ToolStripMenuItem mnuRetiro;
        private ToolStripMenuItem mnuTransferencia;
        private ToolStripMenuItem mnuHistorial;
        private ToolStripMenuItem mnuCreditos;
        private ToolStripMenuItem mnuSolicitarCredito;
        private ToolStripMenuItem mnuTablaCuotas;
        private ToolStripMenuItem mnuReportes;
        private ToolStripMenuItem mnuRepClientesMovimientos;
        private ToolStripMenuItem mnuRepCuentasSaldo;
        private ToolStripMenuItem mnuRepCreditosAprobados;
        private ToolStripMenuItem mnuRepTransferencias;
        private ToolStripMenuItem mnuRepMovimientosFecha;
        private ToolStripMenuItem mnuSalir;
        private StatusStrip stsEstado;
        private ToolStripStatusLabel lblPerfil;
    }
}
