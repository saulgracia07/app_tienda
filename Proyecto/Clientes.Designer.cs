namespace app_tienda
{
    partial class Clientes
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
            btInsertar = new Button();
            btActualizar = new Button();
            btEliminar = new Button();
            btCargar = new Button();
            rbInsertar = new RadioButton();
            rbACTEL = new RadioButton();
            label2 = new Label();
            txtIDCliente = new TextBox();
            label3 = new Label();
            txtNombreCliente = new TextBox();
            label4 = new Label();
            txtDomicilioCliente = new TextBox();
            label5 = new Label();
            txtTelefonoCliente = new TextBox();
            label6 = new Label();
            txtCorreoCliente = new TextBox();
            dgv = new DataGridView();
            btVolverClientes = new Button();
            ((System.ComponentModel.ISupportInitialize)dgv).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 31);
            label1.Name = "label1";
            label1.Size = new Size(183, 15);
            label1.TabIndex = 0;
            label1.Text = "Formulario de registro de clientes";
            // 
            // btInsertar
            // 
            btInsertar.Location = new Point(12, 81);
            btInsertar.Name = "btInsertar";
            btInsertar.Size = new Size(93, 23);
            btInsertar.TabIndex = 1;
            btInsertar.Text = "Insertar datos";
            btInsertar.UseVisualStyleBackColor = true;
            btInsertar.Click += btInsertar_Click;
            // 
            // btActualizar
            // 
            btActualizar.Location = new Point(12, 110);
            btActualizar.Name = "btActualizar";
            btActualizar.Size = new Size(102, 23);
            btActualizar.TabIndex = 2;
            btActualizar.Text = "Actualizar datos";
            btActualizar.UseVisualStyleBackColor = true;
            btActualizar.Click += btActualizar_Click;
            // 
            // btEliminar
            // 
            btEliminar.Location = new Point(12, 139);
            btEliminar.Name = "btEliminar";
            btEliminar.Size = new Size(93, 23);
            btEliminar.TabIndex = 3;
            btEliminar.Text = "Eliminar datos";
            btEliminar.UseVisualStyleBackColor = true;
            btEliminar.Click += btEliminar_Click;
            // 
            // btCargar
            // 
            btCargar.Location = new Point(12, 168);
            btCargar.Name = "btCargar";
            btCargar.Size = new Size(93, 23);
            btCargar.TabIndex = 4;
            btCargar.Text = "Mostrar datos";
            btCargar.UseVisualStyleBackColor = true;
            btCargar.Click += btCargar_Click;
            // 
            // rbInsertar
            // 
            rbInsertar.AutoSize = true;
            rbInsertar.Checked = true;
            rbInsertar.Location = new Point(309, 33);
            rbInsertar.Name = "rbInsertar";
            rbInsertar.Size = new Size(96, 19);
            rbInsertar.TabIndex = 5;
            rbInsertar.TabStop = true;
            rbInsertar.Text = "Insertar datos";
            rbInsertar.UseVisualStyleBackColor = true;
            rbInsertar.CheckedChanged += rbInsertar_CheckedChanged;
            // 
            // rbACTEL
            // 
            rbACTEL.AutoSize = true;
            rbACTEL.Location = new Point(539, 33);
            rbACTEL.Name = "rbACTEL";
            rbACTEL.Size = new Size(157, 19);
            rbACTEL.TabIndex = 6;
            rbACTEL.Text = "Actualizar/Eliminar datos";
            rbACTEL.UseVisualStyleBackColor = true;
            rbACTEL.CheckedChanged += rbACTEL_CheckedChanged;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(196, 85);
            label2.Name = "label2";
            label2.Size = new Size(18, 15);
            label2.TabIndex = 7;
            label2.Text = "ID";
            // 
            // txtIDCliente
            // 
            txtIDCliente.Location = new Point(152, 110);
            txtIDCliente.Name = "txtIDCliente";
            txtIDCliente.Size = new Size(100, 23);
            txtIDCliente.TabIndex = 8;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(309, 81);
            label3.Name = "label3";
            label3.Size = new Size(51, 15);
            label3.TabIndex = 9;
            label3.Text = "Nombre";
            // 
            // txtNombreCliente
            // 
            txtNombreCliente.Location = new Point(282, 110);
            txtNombreCliente.Name = "txtNombreCliente";
            txtNombreCliente.Size = new Size(100, 23);
            txtNombreCliente.TabIndex = 10;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(424, 81);
            label4.Name = "label4";
            label4.Size = new Size(58, 15);
            label4.TabIndex = 11;
            label4.Text = "Domicilio";
            // 
            // txtDomicilioCliente
            // 
            txtDomicilioCliente.Location = new Point(407, 110);
            txtDomicilioCliente.Name = "txtDomicilioCliente";
            txtDomicilioCliente.Size = new Size(100, 23);
            txtDomicilioCliente.TabIndex = 12;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(551, 81);
            label5.Name = "label5";
            label5.Size = new Size(53, 15);
            label5.TabIndex = 13;
            label5.Text = "Telefono";
            // 
            // txtTelefonoCliente
            // 
            txtTelefonoCliente.Location = new Point(539, 110);
            txtTelefonoCliente.Name = "txtTelefonoCliente";
            txtTelefonoCliente.Size = new Size(100, 23);
            txtTelefonoCliente.TabIndex = 14;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(693, 81);
            label6.Name = "label6";
            label6.Size = new Size(43, 15);
            label6.TabIndex = 15;
            label6.Text = "Correo";
            // 
            // txtCorreoCliente
            // 
            txtCorreoCliente.Location = new Point(668, 111);
            txtCorreoCliente.Name = "txtCorreoCliente";
            txtCorreoCliente.Size = new Size(100, 23);
            txtCorreoCliente.TabIndex = 16;
            // 
            // dgv
            // 
            dgv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgv.Location = new Point(12, 252);
            dgv.Name = "dgv";
            dgv.Size = new Size(756, 186);
            dgv.TabIndex = 17;
            // 
            // btVolverClientes
            // 
            btVolverClientes.Location = new Point(14, 206);
            btVolverClientes.Name = "btVolverClientes";
            btVolverClientes.Size = new Size(158, 23);
            btVolverClientes.TabIndex = 18;
            btVolverClientes.Text = "Volver a pantalla principal";
            btVolverClientes.UseVisualStyleBackColor = true;
            btVolverClientes.Click += btVolverClientes_Click;
            // 
            // Clientes
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btVolverClientes);
            Controls.Add(dgv);
            Controls.Add(txtCorreoCliente);
            Controls.Add(label6);
            Controls.Add(txtTelefonoCliente);
            Controls.Add(label5);
            Controls.Add(txtDomicilioCliente);
            Controls.Add(label4);
            Controls.Add(txtNombreCliente);
            Controls.Add(label3);
            Controls.Add(txtIDCliente);
            Controls.Add(label2);
            Controls.Add(rbACTEL);
            Controls.Add(rbInsertar);
            Controls.Add(btCargar);
            Controls.Add(btEliminar);
            Controls.Add(btActualizar);
            Controls.Add(btInsertar);
            Controls.Add(label1);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "Clientes";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "app tienda Clientes";
            Load += Clientes_Load;
            ((System.ComponentModel.ISupportInitialize)dgv).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Button btInsertar;
        private Button btActualizar;
        private Button btEliminar;
        private Button btCargar;
        private RadioButton rbInsertar;
        private RadioButton rbACTEL;
        private Label label2;
        private TextBox txtIDCliente;
        private Label label3;
        private TextBox txtNombreCliente;
        private Label label4;
        private TextBox txtDomicilioCliente;
        private Label label5;
        private TextBox txtTelefonoCliente;
        private Label label6;
        private TextBox txtCorreoCliente;
        private DataGridView dgv;
        private Button btVolverClientes;
    }
}