namespace AnalisisProgramacion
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
            this.btnGenerar = new System.Windows.Forms.Button();
            this.btnOrdenar = new System.Windows.Forms.Button();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.lstOrdenada = new System.Windows.Forms.ListBox();
            this.lstDatos = new System.Windows.Forms.ListBox();
            this.label1 = new System.Windows.Forms.Label();
            this.lblTiempoini = new System.Windows.Forms.Label();
            this.lblTiempofin = new System.Windows.Forms.Label();
            this.lblDuracion = new System.Windows.Forms.Label();
            this.txtCantidad = new System.Windows.Forms.TextBox();
            this.btnSelectionSort = new System.Windows.Forms.Button();
            this.btnMergeSort = new System.Windows.Forms.Button();
            this.btnJumpSearch = new System.Windows.Forms.Button();
            this.btnInterpolatedSearch = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.txtBuscar = new System.Windows.Forms.TextBox();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // btnGenerar
            // 
            this.btnGenerar.Location = new System.Drawing.Point(15, 45);
            this.btnGenerar.Name = "btnGenerar";
            this.btnGenerar.Size = new System.Drawing.Size(141, 42);
            this.btnGenerar.TabIndex = 0;
            this.btnGenerar.Text = "Generar Numeros";
            this.btnGenerar.UseVisualStyleBackColor = true;
            this.btnGenerar.Click += new System.EventHandler(this.btnGenerar_Click);
            // 
            // btnOrdenar
            // 
            this.btnOrdenar.Location = new System.Drawing.Point(162, 45);
            this.btnOrdenar.Name = "btnOrdenar";
            this.btnOrdenar.Size = new System.Drawing.Size(132, 42);
            this.btnOrdenar.TabIndex = 1;
            this.btnOrdenar.Text = "Ordenar";
            this.btnOrdenar.UseVisualStyleBackColor = true;
            this.btnOrdenar.Click += new System.EventHandler(this.btnOrdenar_Click);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.lstOrdenada);
            this.groupBox1.Controls.Add(this.lstDatos);
            this.groupBox1.Location = new System.Drawing.Point(216, 157);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(337, 416);
            this.groupBox1.TabIndex = 2;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Registros: 0";
            this.groupBox1.Enter += new System.EventHandler(this.groupBox1_Enter);
            // 
            // lstOrdenada
            // 
            this.lstOrdenada.FormattingEnabled = true;
            this.lstOrdenada.ItemHeight = 16;
            this.lstOrdenada.Location = new System.Drawing.Point(170, 21);
            this.lstOrdenada.Name = "lstOrdenada";
            this.lstOrdenada.Size = new System.Drawing.Size(147, 372);
            this.lstOrdenada.TabIndex = 1;
            this.lstOrdenada.SelectedIndexChanged += new System.EventHandler(this.lstOrdenada_SelectedIndexChanged);
            // 
            // lstDatos
            // 
            this.lstDatos.FormattingEnabled = true;
            this.lstDatos.ItemHeight = 16;
            this.lstDatos.Location = new System.Drawing.Point(6, 21);
            this.lstDatos.Name = "lstDatos";
            this.lstDatos.Size = new System.Drawing.Size(149, 372);
            this.lstDatos.TabIndex = 0;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(23, 15);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(144, 16);
            this.label1.TabIndex = 3;
            this.label1.Text = "Cantidad de Registros:";
            // 
            // lblTiempoini
            // 
            this.lblTiempoini.AutoSize = true;
            this.lblTiempoini.Location = new System.Drawing.Point(9, 361);
            this.lblTiempoini.Name = "lblTiempoini";
            this.lblTiempoini.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.lblTiempoini.Size = new System.Drawing.Size(158, 16);
            this.lblTiempoini.TabIndex = 4;
            this.lblTiempoini.Text = "Tiempo de incio: 00.00.00";
            // 
            // lblTiempofin
            // 
            this.lblTiempofin.AutoSize = true;
            this.lblTiempofin.Location = new System.Drawing.Point(9, 377);
            this.lblTiempofin.Name = "lblTiempofin";
            this.lblTiempofin.Size = new System.Drawing.Size(143, 16);
            this.lblTiempofin.TabIndex = 5;
            this.lblTiempofin.Text = "Tiempo de fin: 00.00.00";
            this.lblTiempofin.Click += new System.EventHandler(this.lblTiempofin_Click);
            // 
            // lblDuracion
            // 
            this.lblDuracion.AutoSize = true;
            this.lblDuracion.Location = new System.Drawing.Point(12, 407);
            this.lblDuracion.Name = "lblDuracion";
            this.lblDuracion.Size = new System.Drawing.Size(137, 16);
            this.lblDuracion.TabIndex = 6;
            this.lblDuracion.Text = "Duracion: 0 segundos";
            // 
            // txtCantidad
            // 
            this.txtCantidad.Location = new System.Drawing.Point(188, 12);
            this.txtCantidad.Name = "txtCantidad";
            this.txtCantidad.Size = new System.Drawing.Size(148, 22);
            this.txtCantidad.TabIndex = 7;
            // 
            // btnSelectionSort
            // 
            this.btnSelectionSort.Location = new System.Drawing.Point(15, 93);
            this.btnSelectionSort.Name = "btnSelectionSort";
            this.btnSelectionSort.Size = new System.Drawing.Size(140, 49);
            this.btnSelectionSort.TabIndex = 8;
            this.btnSelectionSort.Text = "Selection Sort";
            this.btnSelectionSort.UseVisualStyleBackColor = true;
            // 
            // btnMergeSort
            // 
            this.btnMergeSort.Location = new System.Drawing.Point(162, 93);
            this.btnMergeSort.Name = "btnMergeSort";
            this.btnMergeSort.Size = new System.Drawing.Size(133, 49);
            this.btnMergeSort.TabIndex = 9;
            this.btnMergeSort.Text = "Merge Sort";
            this.btnMergeSort.UseVisualStyleBackColor = true;
            // 
            // btnJumpSearch
            // 
            this.btnJumpSearch.Location = new System.Drawing.Point(386, 93);
            this.btnJumpSearch.Name = "btnJumpSearch";
            this.btnJumpSearch.Size = new System.Drawing.Size(147, 49);
            this.btnJumpSearch.TabIndex = 10;
            this.btnJumpSearch.Text = "Jump Search";
            this.btnJumpSearch.UseVisualStyleBackColor = true;
            // 
            // btnInterpolatedSearch
            // 
            this.btnInterpolatedSearch.Location = new System.Drawing.Point(384, 46);
            this.btnInterpolatedSearch.Name = "btnInterpolatedSearch";
            this.btnInterpolatedSearch.Size = new System.Drawing.Size(149, 44);
            this.btnInterpolatedSearch.TabIndex = 11;
            this.btnInterpolatedSearch.Text = "Búsqueda Interpolada";
            this.btnInterpolatedSearch.UseVisualStyleBackColor = true;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(383, 18);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(97, 16);
            this.label2.TabIndex = 12;
            this.label2.Text = "Valor a buscar:";
            // 
            // txtBuscar
            // 
            this.txtBuscar.Location = new System.Drawing.Point(507, 18);
            this.txtBuscar.Name = "txtBuscar";
            this.txtBuscar.Size = new System.Drawing.Size(195, 22);
            this.txtBuscar.TabIndex = 13;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1163, 647);
            this.Controls.Add(this.txtBuscar);
            this.Controls.Add(this.btnInterpolatedSearch);
            this.Controls.Add(this.btnJumpSearch);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.btnMergeSort);
            this.Controls.Add(this.btnSelectionSort);
            this.Controls.Add(this.txtCantidad);
            this.Controls.Add(this.lblDuracion);
            this.Controls.Add(this.lblTiempofin);
            this.Controls.Add(this.lblTiempoini);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.btnOrdenar);
            this.Controls.Add(this.btnGenerar);
            this.Name = "Form1";
            this.Text = "Form1";
            this.groupBox1.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnGenerar;
        private System.Windows.Forms.Button btnOrdenar;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lblTiempoini;
        private System.Windows.Forms.Label lblTiempofin;
        private System.Windows.Forms.Label lblDuracion;
        private System.Windows.Forms.TextBox txtCantidad;
        private System.Windows.Forms.ListBox lstDatos;
        private System.Windows.Forms.ListBox lstOrdenada;
        private System.Windows.Forms.Button btnSelectionSort;
        private System.Windows.Forms.Button btnMergeSort;
        private System.Windows.Forms.Button btnJumpSearch;
        private System.Windows.Forms.Button btnInterpolatedSearch;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtBuscar;
    }
}

