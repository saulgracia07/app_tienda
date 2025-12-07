namespace app_tienda
{
    partial class Ventas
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

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            btInsertarVentas = new Button();
            btMostrarVentas = new Button();
            label3 = new Label();
            txtTotalVentas = new TextBox();
            label4 = new Label();
            txtPrecioVentas = new TextBox();
            dgvVentas = new DataGridView();
            btReporte = new Button();
            label2 = new Label();
            dtpVentas = new DateTimePicker();
            btVolverVentas = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvVentas).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(21, 39);
            label1.Name = "label1";
            label1.Size = new Size(177, 15);
            label1.TabIndex = 0;
            label1.Text = "Formulario de registro de ventas";
            // 
            // btInsertarVentas
            // 
            btInsertarVentas.Location = new Point(34, 86);
            btInsertarVentas.Name = "btInsertarVentas";
            btInsertarVentas.Size = new Size(94, 23);
            btInsertarVentas.TabIndex = 1;
            btInsertarVentas.Text = "Insertar datos";
            btInsertarVentas.UseVisualStyleBackColor = true;
            btInsertarVentas.Click += btInsertarVentas_Click;
            // 
            // btMostrarVentas
            // 
            btMostrarVentas.Location = new Point(34, 115);
            btMostrarVentas.Name = "btMostrarVentas";
            btMostrarVentas.Size = new Size(94, 23);
            btMostrarVentas.TabIndex = 2;
            btMostrarVentas.Text = "Mostrar datos";
            btMostrarVentas.UseVisualStyleBackColor = true;
            btMostrarVentas.Click += btMostrarVentas_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(313, 76);
            label3.Name = "label3";
            label3.Size = new Size(33, 15);
            label3.TabIndex = 5;
            label3.Text = "Total";
            // 
            // txtTotalVentas
            // 
            txtTotalVentas.Location = new Point(282, 94);
            txtTotalVentas.Name = "txtTotalVentas";
            txtTotalVentas.Size = new Size(100, 23);
            txtTotalVentas.TabIndex = 6;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(424, 76);
            label4.Name = "label4";
            label4.Size = new Size(40, 15);
            label4.TabIndex = 7;
            label4.Text = "Precio";
            // 
            // txtPrecioVentas
            // 
            txtPrecioVentas.Location = new Point(398, 94);
            txtPrecioVentas.Name = "txtPrecioVentas";
            txtPrecioVentas.Size = new Size(100, 23);
            txtPrecioVentas.TabIndex = 8;
            // 
            // dgvVentas
            // 
            dgvVentas.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvVentas.Location = new Point(21, 220);
            dgvVentas.Name = "dgvVentas";
            dgvVentas.Size = new Size(756, 197);
            dgvVentas.TabIndex = 9;
            // 
            // btReporte
            // 
            btReporte.Location = new Point(34, 144);
            btReporte.Name = "btReporte";
            btReporte.Size = new Size(162, 23);
            btReporte.TabIndex = 10;
            btReporte.Text = "Generar reporte de ventas";
            btReporte.UseVisualStyleBackColor = true;
            btReporte.Click += btReporte_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(564, 76);
            label2.Name = "label2";
            label2.Size = new Size(98, 15);
            label2.TabIndex = 11;
            label2.Text = "Fecha de la venta";
            // 
            // dtpVentas
            // 
            dtpVentas.Location = new Point(515, 94);
            dtpVentas.Name = "dtpVentas";
            dtpVentas.Size = new Size(200, 23);
            dtpVentas.TabIndex = 12;
            // 
            // btVolverVentas
            // 
            btVolverVentas.Location = new Point(34, 173);
            btVolverVentas.Name = "btVolverVentas";
            btVolverVentas.Size = new Size(153, 23);
            btVolverVentas.TabIndex = 13;
            btVolverVentas.Text = "Volver a pantalla principal";
            btVolverVentas.UseVisualStyleBackColor = true;
            btVolverVentas.Click += btVolverVentas_Click;
            // 
            // Ventas
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btVolverVentas);
            Controls.Add(dtpVentas);
            Controls.Add(label2);
            Controls.Add(btReporte);
            Controls.Add(dgvVentas);
            Controls.Add(txtPrecioVentas);
            Controls.Add(label4);
            Controls.Add(txtTotalVentas);
            Controls.Add(label3);
            Controls.Add(btMostrarVentas);
            Controls.Add(btInsertarVentas);
            Controls.Add(label1);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "Ventas";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "app tienda Ventas";
            ((System.ComponentModel.ISupportInitialize)dgvVentas).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Button btInsertarVentas;
        private Button btMostrarVentas;
        private Label label3;
        private TextBox txtTotalVentas;
        private Label label4;
        private TextBox txtPrecioVentas;
        private DataGridView dgvVentas;
        private Button btReporte;
        private Label label2;
        private DateTimePicker dtpVentas;
        private Button btVolverVentas;
    }
}