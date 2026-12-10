namespace Pedro_Examen_Final
{
    partial class frmPrestamos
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
            this.components = new System.ComponentModel.Container();
            this.lblEstudiante = new System.Windows.Forms.Label();
            this.txtEstudiante = new System.Windows.Forms.TextBox();
            this.lblCodigo = new System.Windows.Forms.Label();
            this.txtCodigo = new System.Windows.Forms.TextBox();
            this.lblTitulo = new System.Windows.Forms.Label();
            this.txtTitulo = new System.Windows.Forms.TextBox();
            this.lblFecha = new System.Windows.Forms.Label();
            this.dtpPrestamo = new System.Windows.Forms.DateTimePicker();
            this.lblDias = new System.Windows.Forms.Label();
            this.txtDias = new System.Windows.Forms.TextBox();
            this.lblFechaLimite = new System.Windows.Forms.Label();
            this.lblDevuelto = new System.Windows.Forms.Label();
            this.dtpDevolucion = new System.Windows.Forms.DateTimePicker();
            this.lblResultado = new System.Windows.Forms.Label();
            this.btnPrestar = new System.Windows.Forms.Button();
            this.btnDevolver = new System.Windows.Forms.Button();
            this.btnSalir = new System.Windows.Forms.Button();
            this.epValidacion = new System.Windows.Forms.ErrorProvider(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.epValidacion)).BeginInit();
            this.SuspendLayout();
           
            this.lblEstudiante.AutoSize = true;
            this.lblEstudiante.Location = new System.Drawing.Point(26, 37);
            this.lblEstudiante.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblEstudiante.Name = "lblEstudiante";
            this.lblEstudiante.Size = new System.Drawing.Size(90, 20);
            this.lblEstudiante.TabIndex = 0;
            this.lblEstudiante.Text = "Estudiante:";
           
            this.txtEstudiante.Location = new System.Drawing.Point(129, 33);
            this.txtEstudiante.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtEstudiante.Name = "txtEstudiante";
            this.txtEstudiante.Size = new System.Drawing.Size(295, 26);
            this.txtEstudiante.TabIndex = 1;
            
            this.lblCodigo.AutoSize = true;
            this.lblCodigo.Location = new System.Drawing.Point(523, 43);
            this.lblCodigo.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblCodigo.Name = "lblCodigo";
            this.lblCodigo.Size = new System.Drawing.Size(63, 20);
            this.lblCodigo.TabIndex = 2;
            this.lblCodigo.Text = "Código:";
            
            this.txtCodigo.Location = new System.Drawing.Point(607, 37);
            this.txtCodigo.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtCodigo.Name = "txtCodigo";
            this.txtCodigo.Size = new System.Drawing.Size(134, 26);
            this.txtCodigo.TabIndex = 3;
            
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Location = new System.Drawing.Point(26, 91);
            this.lblTitulo.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(51, 20);
            this.lblTitulo.TabIndex = 4;
            this.lblTitulo.Text = "Título:";
           
            this.txtTitulo.Location = new System.Drawing.Point(129, 85);
            this.txtTitulo.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtTitulo.Name = "txtTitulo";
            this.txtTitulo.Size = new System.Drawing.Size(295, 26);
            this.txtTitulo.TabIndex = 5;
            
            this.lblFecha.AutoSize = true;
            this.lblFecha.Location = new System.Drawing.Point(523, 94);
            this.lblFecha.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblFecha.Name = "lblFecha";
            this.lblFecha.Size = new System.Drawing.Size(58, 20);
            this.lblFecha.TabIndex = 6;
            this.lblFecha.Text = "Fecha:";
            
            this.dtpPrestamo.CustomFormat = "dd/MM/yyyy";
            this.dtpPrestamo.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpPrestamo.Location = new System.Drawing.Point(607, 91);
            this.dtpPrestamo.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.dtpPrestamo.Name = "dtpPrestamo";
            this.dtpPrestamo.Size = new System.Drawing.Size(148, 26);
            this.dtpPrestamo.TabIndex = 7;
            
            this.lblDias.AutoSize = true;
            this.lblDias.Location = new System.Drawing.Point(775, 103);
            this.lblDias.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblDias.Name = "lblDias";
            this.lblDias.Size = new System.Drawing.Size(45, 20);
            this.lblDias.TabIndex = 8;
            this.lblDias.Text = "Días:";
            
            this.txtDias.Location = new System.Drawing.Point(828, 100);
            this.txtDias.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtDias.Name = "txtDias";
            this.txtDias.Size = new System.Drawing.Size(57, 26);
            this.txtDias.TabIndex = 9;
            
            this.lblFechaLimite.AutoSize = true;
            this.lblFechaLimite.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblFechaLimite.Location = new System.Drawing.Point(26, 149);
            this.lblFechaLimite.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblFechaLimite.Name = "lblFechaLimite";
            this.lblFechaLimite.Size = new System.Drawing.Size(196, 25);
            this.lblFechaLimite.TabIndex = 10;
            this.lblFechaLimite.Text = "Fecha límite: --/--/----";
           
            this.lblDevuelto.AutoSize = true;
            this.lblDevuelto.Location = new System.Drawing.Point(26, 204);
            this.lblDevuelto.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblDevuelto.Name = "lblDevuelto";
            this.lblDevuelto.Size = new System.Drawing.Size(92, 20);
            this.lblDevuelto.TabIndex = 11;
            this.lblDevuelto.Text = "Devuelto el:";
            
            this.dtpDevolucion.CustomFormat = "dd/MM/yyyy";
            this.dtpDevolucion.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpDevolucion.Location = new System.Drawing.Point(129, 200);
            this.dtpDevolucion.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.dtpDevolucion.Name = "dtpDevolucion";
            this.dtpDevolucion.Size = new System.Drawing.Size(153, 26);
            this.dtpDevolucion.TabIndex = 12;
            
            this.lblResultado.AutoSize = true;
            this.lblResultado.Location = new System.Drawing.Point(321, 204);
            this.lblResultado.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblResultado.Name = "lblResultado";
            this.lblResultado.Size = new System.Drawing.Size(240, 20);
            this.lblResultado.TabIndex = 13;
            this.lblResultado.Text = "Retraso: 0 días   Mora: RD$ 0.00";
            
            this.btnPrestar.Location = new System.Drawing.Point(26, 273);
            this.btnPrestar.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnPrestar.Name = "btnPrestar";
            this.btnPrestar.Size = new System.Drawing.Size(193, 45);
            this.btnPrestar.TabIndex = 14;
            this.btnPrestar.Text = "Prestar";
            this.btnPrestar.UseVisualStyleBackColor = true;
            this.btnPrestar.Click += new System.EventHandler(this.btnPrestar_Click);
           
            this.btnDevolver.Location = new System.Drawing.Point(244, 273);
            this.btnDevolver.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnDevolver.Name = "btnDevolver";
            this.btnDevolver.Size = new System.Drawing.Size(193, 45);
            this.btnDevolver.TabIndex = 15;
            this.btnDevolver.Text = "Devolver";
            this.btnDevolver.UseVisualStyleBackColor = true;
            this.btnDevolver.Click += new System.EventHandler(this.btnDevolver_Click);
           
            this.btnSalir.Location = new System.Drawing.Point(527, 273);
            this.btnSalir.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnSalir.Name = "btnSalir";
            this.btnSalir.Size = new System.Drawing.Size(167, 45);
            this.btnSalir.TabIndex = 16;
            this.btnSalir.Text = "Salir";
            this.btnSalir.UseVisualStyleBackColor = true;
            this.btnSalir.Click += new System.EventHandler(this.btnSalir_Click);
            
            this.epValidacion.BlinkStyle = System.Windows.Forms.ErrorBlinkStyle.NeverBlink;
            this.epValidacion.ContainerControl = this;
            
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(898, 353);
            this.Controls.Add(this.lblEstudiante);
            this.Controls.Add(this.txtEstudiante);
            this.Controls.Add(this.lblCodigo);
            this.Controls.Add(this.txtCodigo);
            this.Controls.Add(this.lblTitulo);
            this.Controls.Add(this.txtTitulo);
            this.Controls.Add(this.lblFecha);
            this.Controls.Add(this.dtpPrestamo);
            this.Controls.Add(this.lblDias);
            this.Controls.Add(this.txtDias);
            this.Controls.Add(this.lblFechaLimite);
            this.Controls.Add(this.lblDevuelto);
            this.Controls.Add(this.dtpDevolucion);
            this.Controls.Add(this.lblResultado);
            this.Controls.Add(this.btnPrestar);
            this.Controls.Add(this.btnDevolver);
            this.Controls.Add(this.btnSalir);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.MaximizeBox = false;
            this.Name = "frmPrestamos";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Biblioteca - Préstamos";
            ((System.ComponentModel.ISupportInitialize)(this.epValidacion)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblEstudiante;
        private System.Windows.Forms.TextBox txtEstudiante;
        private System.Windows.Forms.Label lblCodigo;
        private System.Windows.Forms.TextBox txtCodigo;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.TextBox txtTitulo;
        private System.Windows.Forms.Label lblFecha;
        private System.Windows.Forms.DateTimePicker dtpPrestamo;
        private System.Windows.Forms.Label lblDias;
        private System.Windows.Forms.TextBox txtDias;
        private System.Windows.Forms.Label lblFechaLimite;
        private System.Windows.Forms.Label lblDevuelto;
        private System.Windows.Forms.DateTimePicker dtpDevolucion;
        private System.Windows.Forms.Label lblResultado;
        private System.Windows.Forms.Button btnPrestar;
        private System.Windows.Forms.Button btnDevolver;
        private System.Windows.Forms.Button btnSalir;
        private System.Windows.Forms.ErrorProvider epValidacion;
    }
}
