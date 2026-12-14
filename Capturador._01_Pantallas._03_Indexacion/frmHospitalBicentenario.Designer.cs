namespace Capturador._01_Pantallas._03_Indexacion
{
    partial class frmHospitalBicentenario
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

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.dgvLotes = new System.Windows.Forms.DataGridView();
            this.pnlBotones = new System.Windows.Forms.Panel();
            this.btnSeleccionarTodos = new System.Windows.Forms.Button();
            this.btnDeseleccionarTodos = new System.Windows.Forms.Button();
            this.btnSeleccionarCarpetaSalida = new System.Windows.Forms.Button();
            this.txtCarpetaSalida = new System.Windows.Forms.TextBox();
            this.btnProcesar = new System.Windows.Forms.Button();
            this.pnlInferior = new System.Windows.Forms.Panel();
            this.progressBar1 = new System.Windows.Forms.ProgressBar();
            this.lblEstado = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLotes)).BeginInit();
            this.pnlBotones.SuspendLayout();
            this.pnlInferior.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlBotones
            // 
            this.pnlBotones.Controls.Add(this.btnSeleccionarTodos);
            this.pnlBotones.Controls.Add(this.btnDeseleccionarTodos);
            this.pnlBotones.Controls.Add(this.btnSeleccionarCarpetaSalida);
            this.pnlBotones.Controls.Add(this.txtCarpetaSalida);
            this.pnlBotones.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlBotones.Name = "pnlBotones";
            this.pnlBotones.Size = new System.Drawing.Size(800, 75);
            // 
            // btnSeleccionarTodos
            // 
            this.btnSeleccionarTodos.Location = new System.Drawing.Point(12, 8);
            this.btnSeleccionarTodos.Name = "btnSeleccionarTodos";
            this.btnSeleccionarTodos.Size = new System.Drawing.Size(120, 25);
            this.btnSeleccionarTodos.Text = "Seleccionar Todos";
            this.btnSeleccionarTodos.Click += new System.EventHandler(this.btnSeleccionarTodos_Click);
            // 
            // btnDeseleccionarTodos
            // 
            this.btnDeseleccionarTodos.Location = new System.Drawing.Point(138, 8);
            this.btnDeseleccionarTodos.Name = "btnDeseleccionarTodos";
            this.btnDeseleccionarTodos.Size = new System.Drawing.Size(130, 25);
            this.btnDeseleccionarTodos.Text = "Deseleccionar Todos";
            this.btnDeseleccionarTodos.Click += new System.EventHandler(this.btnDeseleccionarTodos_Click);
            // 
            // btnSeleccionarCarpetaSalida
            // 
            this.btnSeleccionarCarpetaSalida.Location = new System.Drawing.Point(12, 40);
            this.btnSeleccionarCarpetaSalida.Name = "btnSeleccionarCarpetaSalida";
            this.btnSeleccionarCarpetaSalida.Size = new System.Drawing.Size(190, 25);
            this.btnSeleccionarCarpetaSalida.Text = "Seleccionar Carpeta de Salida";
            this.btnSeleccionarCarpetaSalida.Click += new System.EventHandler(this.btnSeleccionarCarpetaSalida_Click);
            // 
            // txtCarpetaSalida
            // 
            this.txtCarpetaSalida.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.txtCarpetaSalida.Location = new System.Drawing.Point(208, 43);
            this.txtCarpetaSalida.Name = "txtCarpetaSalida";
            this.txtCarpetaSalida.ReadOnly = true;
            this.txtCarpetaSalida.Size = new System.Drawing.Size(570, 20);
            // 
            // dgvLotes
            // 
            this.dgvLotes.AllowUserToAddRows = false;
            this.dgvLotes.AllowUserToDeleteRows = false;
            this.dgvLotes.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvLotes.Name = "dgvLotes";
            this.dgvLotes.RowHeadersVisible = false;
            this.dgvLotes.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            // 
            // btnProcesar
            // 
            this.btnProcesar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnProcesar.Location = new System.Drawing.Point(690, 8);
            this.btnProcesar.Name = "btnProcesar";
            this.btnProcesar.Size = new System.Drawing.Size(100, 30);
            this.btnProcesar.Text = "Procesar";
            this.btnProcesar.Click += new System.EventHandler(this.btnProcesar_Click);
            // 
            // progressBar1
            // 
            this.progressBar1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.progressBar1.Location = new System.Drawing.Point(12, 12);
            this.progressBar1.Name = "progressBar1";
            this.progressBar1.Size = new System.Drawing.Size(660, 22);
            // 
            // lblEstado
            // 
            this.lblEstado.AutoSize = true;
            this.lblEstado.Location = new System.Drawing.Point(12, 42);
            this.lblEstado.Name = "lblEstado";
            // 
            // pnlInferior
            // 
            this.pnlInferior.Controls.Add(this.progressBar1);
            this.pnlInferior.Controls.Add(this.lblEstado);
            this.pnlInferior.Controls.Add(this.btnProcesar);
            this.pnlInferior.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlInferior.Name = "pnlInferior";
            this.pnlInferior.Size = new System.Drawing.Size(800, 65);
            // 
            // frmHospitalBicentenario
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.dgvLotes);
            this.Controls.Add(this.pnlInferior);
            this.Controls.Add(this.pnlBotones);
            this.Name = "frmHospitalBicentenario";
            this.Text = "Hospital Bicentenario - Historias Clinicas";
            this.Load += new System.EventHandler(this.frmHospitalBicentenario_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvLotes)).EndInit();
            this.pnlBotones.ResumeLayout(false);
            this.pnlBotones.PerformLayout();
            this.pnlInferior.ResumeLayout(false);
            this.pnlInferior.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvLotes;
        private System.Windows.Forms.Panel pnlBotones;
        private System.Windows.Forms.Panel pnlInferior;
        private System.Windows.Forms.Button btnSeleccionarTodos;
        private System.Windows.Forms.Button btnDeseleccionarTodos;
        private System.Windows.Forms.Button btnSeleccionarCarpetaSalida;
        private System.Windows.Forms.TextBox txtCarpetaSalida;
        private System.Windows.Forms.Button btnProcesar;
        private System.Windows.Forms.ProgressBar progressBar1;
        private System.Windows.Forms.Label lblEstado;
    }
}
