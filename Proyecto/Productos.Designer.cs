namespace app_tienda
{
    partial class Productos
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
            btInsertarProductos = new Button();
            btActualizarProductos = new Button();
            btEliminarProductos = new Button();
            btMostrarProductos = new Button();
            rbInsertarProductos = new RadioButton();
            rbACTELPR = new RadioButton();
            label2 = new Label();
            txtIDProductos = new TextBox();
            label3 = new Label();
            txtNombreProductos = new TextBox();
            label4 = new Label();
            txtDescripcionProductos = new TextBox();
            label5 = new Label();
            txtCantidadProductos = new TextBox();
            label6 = new Label();
            txtPrecioProductos = new TextBox();
            dgvProductos = new DataGridView();
            btVolverProductos = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvProductos).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(23, 36);
            label1.Name = "label1";
            label1.Size = new Size(181, 15);
            label1.TabIndex = 0;
            label1.Text = "Formulario registro de Productos";
            // 
            // btInsertarProductos
            // 
            btInsertarProductos.Location = new Point(37, 83);
            btInsertarProductos.Name = "btInsertarProductos";
            btInsertarProductos.Size = new Size(94, 23);
            btInsertarProductos.TabIndex = 1;
            btInsertarProductos.Text = "Insertar datos";
            btInsertarProductos.UseVisualStyleBackColor = true;
            btInsertarProductos.Click += btInsertarProductos_Click;
            // 
            // btActualizarProductos
            // 
            btActualizarProductos.Location = new Point(37, 112);
            btActualizarProductos.Name = "btActualizarProductos";
            btActualizarProductos.Size = new Size(102, 23);
            btActualizarProductos.TabIndex = 2;
            btActualizarProductos.Text = "Actualizar datos";
            btActualizarProductos.UseVisualStyleBackColor = true;
            btActualizarProductos.Click += btActualizarProductos_Click;
            // 
            // btEliminarProductos
            // 
            btEliminarProductos.Location = new Point(37, 141);
            btEliminarProductos.Name = "btEliminarProductos";
            btEliminarProductos.Size = new Size(102, 23);
            btEliminarProductos.TabIndex = 3;
            btEliminarProductos.Text = "Eliminar datos";
            btEliminarProductos.UseVisualStyleBackColor = true;
            btEliminarProductos.Click += btEliminarProductos_Click;
            // 
            // btMostrarProductos
            // 
            btMostrarProductos.Location = new Point(37, 170);
            btMostrarProductos.Name = "btMostrarProductos";
            btMostrarProductos.Size = new Size(94, 23);
            btMostrarProductos.TabIndex = 4;
            btMostrarProductos.Text = "Mostrar datos";
            btMostrarProductos.UseVisualStyleBackColor = true;
            btMostrarProductos.Click += btMostrarProductos_Click;
            // 
            // rbInsertarProductos
            // 
            rbInsertarProductos.AutoSize = true;
            rbInsertarProductos.Checked = true;
            rbInsertarProductos.Location = new Point(269, 36);
            rbInsertarProductos.Name = "rbInsertarProductos";
            rbInsertarProductos.Size = new Size(96, 19);
            rbInsertarProductos.TabIndex = 5;
            rbInsertarProductos.TabStop = true;
            rbInsertarProductos.Text = "Insertar datos";
            rbInsertarProductos.UseVisualStyleBackColor = true;
            rbInsertarProductos.CheckedChanged += rbInsertarProductos_CheckedChanged;
            // 
            // rbACTELPR
            // 
            rbACTELPR.AutoSize = true;
            rbACTELPR.Location = new Point(528, 36);
            rbACTELPR.Name = "rbACTELPR";
            rbACTELPR.Size = new Size(157, 19);
            rbACTELPR.TabIndex = 6;
            rbACTELPR.Text = "Actualizar/Eliminar datos";
            rbACTELPR.UseVisualStyleBackColor = true;
            rbACTELPR.CheckedChanged += rbACTELPR_CheckedChanged;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(213, 83);
            label2.Name = "label2";
            label2.Size = new Size(18, 15);
            label2.TabIndex = 7;
            label2.Text = "ID";
            // 
            // txtIDProductos
            // 
            txtIDProductos.Location = new Point(177, 101);
            txtIDProductos.Name = "txtIDProductos";
            txtIDProductos.Size = new Size(100, 23);
            txtIDProductos.TabIndex = 8;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(327, 83);
            label3.Name = "label3";
            label3.Size = new Size(56, 15);
            label3.TabIndex = 9;
            label3.Text = "Producto";
            // 
            // txtNombreProductos
            // 
            txtNombreProductos.Location = new Point(303, 101);
            txtNombreProductos.Name = "txtNombreProductos";
            txtNombreProductos.Size = new Size(100, 23);
            txtNombreProductos.TabIndex = 10;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(440, 83);
            label4.Name = "label4";
            label4.Size = new Size(72, 15);
            label4.TabIndex = 11;
            label4.Text = "Descripcion ";
            // 
            // txtDescripcionProductos
            // 
            txtDescripcionProductos.Location = new Point(423, 101);
            txtDescripcionProductos.Name = "txtDescripcionProductos";
            txtDescripcionProductos.Size = new Size(100, 23);
            txtDescripcionProductos.TabIndex = 12;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(562, 83);
            label5.Name = "label5";
            label5.Size = new Size(55, 15);
            label5.TabIndex = 13;
            label5.Text = "Cantidad";
            // 
            // txtCantidadProductos
            // 
            txtCantidadProductos.Location = new Point(540, 101);
            txtCantidadProductos.Name = "txtCantidadProductos";
            txtCantidadProductos.Size = new Size(100, 23);
            txtCantidadProductos.TabIndex = 14;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(691, 83);
            label6.Name = "label6";
            label6.Size = new Size(40, 15);
            label6.TabIndex = 15;
            label6.Text = "Precio";
            // 
            // txtPrecioProductos
            // 
            txtPrecioProductos.Location = new Point(663, 101);
            txtPrecioProductos.Name = "txtPrecioProductos";
            txtPrecioProductos.Size = new Size(100, 23);
            txtPrecioProductos.TabIndex = 16;
            // 
            // dgvProductos
            // 
            dgvProductos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvProductos.Location = new Point(23, 254);
            dgvProductos.Name = "dgvProductos";
            dgvProductos.Size = new Size(740, 184);
            dgvProductos.TabIndex = 17;
            // 
            // btVolverProductos
            // 
            btVolverProductos.Location = new Point(37, 199);
            btVolverProductos.Name = "btVolverProductos";
            btVolverProductos.Size = new Size(152, 23);
            btVolverProductos.TabIndex = 18;
            btVolverProductos.Text = "Volver a pantalla principal";
            btVolverProductos.UseVisualStyleBackColor = true;
            btVolverProductos.Click += btVolverProductos_Click;
            // 
            // Productos
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btVolverProductos);
            Controls.Add(dgvProductos);
            Controls.Add(txtPrecioProductos);
            Controls.Add(label6);
            Controls.Add(txtCantidadProductos);
            Controls.Add(label5);
            Controls.Add(txtDescripcionProductos);
            Controls.Add(label4);
            Controls.Add(txtNombreProductos);
            Controls.Add(label3);
            Controls.Add(txtIDProductos);
            Controls.Add(label2);
            Controls.Add(rbACTELPR);
            Controls.Add(rbInsertarProductos);
            Controls.Add(btMostrarProductos);
            Controls.Add(btEliminarProductos);
            Controls.Add(btActualizarProductos);
            Controls.Add(btInsertarProductos);
            Controls.Add(label1);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "Productos";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "app tienda Productos";
            Load += Productos_Load;
            ((System.ComponentModel.ISupportInitialize)dgvProductos).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Button btInsertarProductos;
        private Button btActualizarProductos;
        private Button btEliminarProductos;
        private Button btMostrarProductos;
        private RadioButton rbInsertarProductos;
        private RadioButton rbACTELPR;
        private Label label2;
        private TextBox txtIDProductos;
        private Label label3;
        private TextBox txtNombreProductos;
        private Label label4;
        private TextBox txtDescripcionProductos;
        private Label label5;
        private TextBox txtCantidadProductos;
        private Label label6;
        private TextBox txtPrecioProductos;
        private DataGridView dgvProductos;
        private Button btVolverProductos;
    }
}