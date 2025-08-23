namespace GaussJordanApp
{
    partial class Form1
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.lblInstrucciones = new System.Windows.Forms.Label();
            this.lblResultados = new System.Windows.Forms.Label();
            this.dgvMatriz = new System.Windows.Forms.DataGridView();
            this.btnResolver = new System.Windows.Forms.Button();
            this.txtResultados = new System.Windows.Forms.RichTextBox();
            this.lblEcuaciones = new System.Windows.Forms.Label();
            this.txtEcuaciones = new System.Windows.Forms.TextBox();
            this.lblVariables = new System.Windows.Forms.Label();
            this.txtVariables = new System.Windows.Forms.TextBox();
            this.btnCrearMatriz = new System.Windows.Forms.Button();
            this.btnLimpiar = new System.Windows.Forms.Button();
            this.panelMenu = new System.Windows.Forms.Panel();
            this.panelVerificarDatos = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.panelResultado = new System.Windows.Forms.Panel();
            this.btnVolverMenu = new System.Windows.Forms.Button();
            this.btnVolverMenu1 = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMatriz)).BeginInit();
            this.panelMenu.SuspendLayout();
            this.panelVerificarDatos.SuspendLayout();
            this.panelResultado.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblInstrucciones
            // 
            this.lblInstrucciones.AutoSize = true;
            this.lblInstrucciones.Font = new System.Drawing.Font("Modern No. 20", 25.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblInstrucciones.ForeColor = System.Drawing.SystemColors.Control;
            this.lblInstrucciones.Location = new System.Drawing.Point(353, 25);
            this.lblInstrucciones.Name = "lblInstrucciones";
            this.lblInstrucciones.Size = new System.Drawing.Size(568, 45);
            this.lblInstrucciones.TabIndex = 1;
            this.lblInstrucciones.Text = "Ingresa la matriz del sistema:";
            this.lblInstrucciones.Click += new System.EventHandler(this.lblInstrucciones_Click);
            // 
            // lblResultados
            // 
            this.lblResultados.AutoSize = true;
            this.lblResultados.Font = new System.Drawing.Font("Modern No. 20", 22.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblResultados.ForeColor = System.Drawing.SystemColors.Control;
            this.lblResultados.Location = new System.Drawing.Point(516, 15);
            this.lblResultados.Name = "lblResultados";
            this.lblResultados.Size = new System.Drawing.Size(188, 38);
            this.lblResultados.TabIndex = 2;
            this.lblResultados.Text = "Resultados";
            // 
            // dgvMatriz
            // 
            this.dgvMatriz.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvMatriz.Location = new System.Drawing.Point(440, 87);
            this.dgvMatriz.Name = "dgvMatriz";
            this.dgvMatriz.RowHeadersWidth = 51;
            this.dgvMatriz.RowTemplate.Height = 24;
            this.dgvMatriz.Size = new System.Drawing.Size(384, 223);
            this.dgvMatriz.TabIndex = 3;
            // 
            // btnResolver
            // 
            this.btnResolver.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.btnResolver.FlatAppearance.BorderSize = 0;
            this.btnResolver.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Lime;
            this.btnResolver.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnResolver.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnResolver.ForeColor = System.Drawing.SystemColors.Control;
            this.btnResolver.Location = new System.Drawing.Point(669, 348);
            this.btnResolver.Name = "btnResolver";
            this.btnResolver.Size = new System.Drawing.Size(260, 44);
            this.btnResolver.TabIndex = 4;
            this.btnResolver.Text = "Resolver";
            this.btnResolver.UseVisualStyleBackColor = false;
            this.btnResolver.Click += new System.EventHandler(this.btnResolver_Click);
            // 
            // txtResultados
            // 
            this.txtResultados.Location = new System.Drawing.Point(421, 151);
            this.txtResultados.Name = "txtResultados";
            this.txtResultados.Size = new System.Drawing.Size(390, 223);
            this.txtResultados.TabIndex = 5;
            this.txtResultados.Text = "";
            // 
            // lblEcuaciones
            // 
            this.lblEcuaciones.AutoSize = true;
            this.lblEcuaciones.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lblEcuaciones.Font = new System.Drawing.Font("Palatino Linotype", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEcuaciones.ForeColor = System.Drawing.SystemColors.Control;
            this.lblEcuaciones.Location = new System.Drawing.Point(416, 201);
            this.lblEcuaciones.Name = "lblEcuaciones";
            this.lblEcuaciones.Size = new System.Drawing.Size(259, 38);
            this.lblEcuaciones.TabIndex = 6;
            this.lblEcuaciones.Text = "No. de ecuaciones: ";
            // 
            // txtEcuaciones
            // 
            this.txtEcuaciones.Location = new System.Drawing.Point(698, 213);
            this.txtEcuaciones.Name = "txtEcuaciones";
            this.txtEcuaciones.Size = new System.Drawing.Size(100, 22);
            this.txtEcuaciones.TabIndex = 7;
            // 
            // lblVariables
            // 
            this.lblVariables.AutoSize = true;
            this.lblVariables.Font = new System.Drawing.Font("Palatino Linotype", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblVariables.ForeColor = System.Drawing.SystemColors.Control;
            this.lblVariables.Location = new System.Drawing.Point(438, 151);
            this.lblVariables.Name = "lblVariables";
            this.lblVariables.Size = new System.Drawing.Size(237, 38);
            this.lblVariables.TabIndex = 8;
            this.lblVariables.Text = "No. de variables: ";
            this.lblVariables.Click += new System.EventHandler(this.lblVariables_Click);
            // 
            // txtVariables
            // 
            this.txtVariables.Location = new System.Drawing.Point(698, 163);
            this.txtVariables.Name = "txtVariables";
            this.txtVariables.Size = new System.Drawing.Size(100, 22);
            this.txtVariables.TabIndex = 9;
            // 
            // btnCrearMatriz
            // 
            this.btnCrearMatriz.BackColor = System.Drawing.SystemColors.ButtonShadow;
            this.btnCrearMatriz.FlatAppearance.BorderSize = 0;
            this.btnCrearMatriz.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Gray;
            this.btnCrearMatriz.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCrearMatriz.Font = new System.Drawing.Font("Century Schoolbook", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCrearMatriz.ForeColor = System.Drawing.SystemColors.Control;
            this.btnCrearMatriz.Location = new System.Drawing.Point(504, 330);
            this.btnCrearMatriz.Name = "btnCrearMatriz";
            this.btnCrearMatriz.Size = new System.Drawing.Size(272, 64);
            this.btnCrearMatriz.TabIndex = 10;
            this.btnCrearMatriz.Text = "Crear Matriz";
            this.btnCrearMatriz.UseVisualStyleBackColor = false;
            this.btnCrearMatriz.Click += new System.EventHandler(this.btnCrearMatriz_Click);
            // 
            // btnLimpiar
            // 
            this.btnLimpiar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btnLimpiar.FlatAppearance.BorderSize = 0;
            this.btnLimpiar.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Red;
            this.btnLimpiar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLimpiar.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLimpiar.ForeColor = System.Drawing.SystemColors.Control;
            this.btnLimpiar.Location = new System.Drawing.Point(358, 348);
            this.btnLimpiar.Name = "btnLimpiar";
            this.btnLimpiar.Size = new System.Drawing.Size(266, 44);
            this.btnLimpiar.TabIndex = 11;
            this.btnLimpiar.Text = "Limpiar";
            this.btnLimpiar.UseVisualStyleBackColor = false;
            this.btnLimpiar.Click += new System.EventHandler(this.btnLimpiar_Click);
            // 
            // panelMenu
            // 
            this.panelMenu.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.panelMenu.Controls.Add(this.lblInstrucciones);
            this.panelMenu.Controls.Add(this.btnCrearMatriz);
            this.panelMenu.Controls.Add(this.lblVariables);
            this.panelMenu.Controls.Add(this.txtVariables);
            this.panelMenu.Controls.Add(this.lblEcuaciones);
            this.panelMenu.Controls.Add(this.txtEcuaciones);
            this.panelMenu.Location = new System.Drawing.Point(0, 0);
            this.panelMenu.Name = "panelMenu";
            this.panelMenu.Size = new System.Drawing.Size(1200, 800);
            this.panelMenu.TabIndex = 12;
            // 
            // panelVerificarDatos
            // 
            this.panelVerificarDatos.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.panelVerificarDatos.Controls.Add(this.btnVolverMenu);
            this.panelVerificarDatos.Controls.Add(this.label1);
            this.panelVerificarDatos.Controls.Add(this.dgvMatriz);
            this.panelVerificarDatos.Controls.Add(this.btnLimpiar);
            this.panelVerificarDatos.Controls.Add(this.btnResolver);
            this.panelVerificarDatos.Location = new System.Drawing.Point(0, 0);
            this.panelVerificarDatos.Name = "panelVerificarDatos";
            this.panelVerificarDatos.Size = new System.Drawing.Size(1200, 800);
            this.panelVerificarDatos.TabIndex = 13;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Modern No. 20", 25.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.SystemColors.Control;
            this.label1.Location = new System.Drawing.Point(363, 28);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(566, 45);
            this.label1.TabIndex = 12;
            this.label1.Text = "Ingresa los datos de la matriz";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // panelResultado
            // 
            this.panelResultado.BackColor = System.Drawing.Color.Gray;
            this.panelResultado.Controls.Add(this.btnVolverMenu1);
            this.panelResultado.Controls.Add(this.lblResultados);
            this.panelResultado.Controls.Add(this.txtResultados);
            this.panelResultado.Location = new System.Drawing.Point(0, 0);
            this.panelResultado.Name = "panelResultado";
            this.panelResultado.Size = new System.Drawing.Size(1200, 800);
            this.panelResultado.TabIndex = 14;
            this.panelResultado.Paint += new System.Windows.Forms.PaintEventHandler(this.panel1_Paint);
            // 
            // btnVolverMenu
            // 
            this.btnVolverMenu.BackColor = System.Drawing.Color.Gray;
            this.btnVolverMenu.FlatAppearance.BorderSize = 0;
            this.btnVolverMenu.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Silver;
            this.btnVolverMenu.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnVolverMenu.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnVolverMenu.Location = new System.Drawing.Point(19, 37);
            this.btnVolverMenu.Name = "btnVolverMenu";
            this.btnVolverMenu.Size = new System.Drawing.Size(213, 44);
            this.btnVolverMenu.TabIndex = 13;
            this.btnVolverMenu.Text = "Volver a menu";
            this.btnVolverMenu.UseVisualStyleBackColor = false;
            this.btnVolverMenu.Click += new System.EventHandler(this.btnVolverMenu_Click);
            // 
            // btnVolverMenu1
            // 
            this.btnVolverMenu1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.btnVolverMenu1.FlatAppearance.BorderSize = 0;
            this.btnVolverMenu1.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Silver;
            this.btnVolverMenu1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnVolverMenu1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnVolverMenu1.ForeColor = System.Drawing.SystemColors.Control;
            this.btnVolverMenu1.Location = new System.Drawing.Point(22, 15);
            this.btnVolverMenu1.Name = "btnVolverMenu1";
            this.btnVolverMenu1.Size = new System.Drawing.Size(213, 44);
            this.btnVolverMenu1.TabIndex = 14;
            this.btnVolverMenu1.Text = "Volver a menu";
            this.btnVolverMenu1.UseVisualStyleBackColor = false;
            this.btnVolverMenu1.Click += new System.EventHandler(this.btnVolverMenu1_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1185, 756);
            this.Controls.Add(this.panelResultado);
            this.Controls.Add(this.panelVerificarDatos);
            this.Controls.Add(this.panelMenu);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvMatriz)).EndInit();
            this.panelMenu.ResumeLayout(false);
            this.panelMenu.PerformLayout();
            this.panelVerificarDatos.ResumeLayout(false);
            this.panelVerificarDatos.PerformLayout();
            this.panelResultado.ResumeLayout(false);
            this.panelResultado.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Label lblInstrucciones;
        private System.Windows.Forms.Label lblResultados;
        private System.Windows.Forms.DataGridView dgvMatriz;
        private System.Windows.Forms.Button btnResolver;
        private System.Windows.Forms.RichTextBox txtResultados;
        private System.Windows.Forms.Label lblEcuaciones;
        private System.Windows.Forms.TextBox txtEcuaciones;
        private System.Windows.Forms.Label lblVariables;
        private System.Windows.Forms.TextBox txtVariables;
        private System.Windows.Forms.Button btnCrearMatriz;
        private System.Windows.Forms.Button btnLimpiar;
        private System.Windows.Forms.Panel panelMenu;
        private System.Windows.Forms.Panel panelVerificarDatos;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Panel panelResultado;
        private System.Windows.Forms.Button btnVolverMenu;
        private System.Windows.Forms.Button btnVolverMenu1;
    }
}

