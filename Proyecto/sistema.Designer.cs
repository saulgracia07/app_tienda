namespace app_tienda
{
    partial class Sistema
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
            btnClientes = new Button();
            btnProductos = new Button();
            btnVentas = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(301, 37);
            label1.Name = "label1";
            label1.Size = new Size(136, 15);
            label1.TabIndex = 0;
            label1.Text = "Elegir modulo a trabajar:";
            // 
            // btnClientes
            // 
            btnClientes.Location = new Point(301, 93);
            btnClientes.Name = "btnClientes";
            btnClientes.Size = new Size(136, 23);
            btnClientes.TabIndex = 1;
            btnClientes.Text = "Modulo Clientes";
            btnClientes.UseVisualStyleBackColor = true;
            btnClientes.Click += btnClientes_Click;
            // 
            // btnProductos
            // 
            btnProductos.Location = new Point(301, 139);
            btnProductos.Name = "btnProductos";
            btnProductos.Size = new Size(136, 23);
            btnProductos.TabIndex = 2;
            btnProductos.Text = "Modulo Productos";
            btnProductos.UseVisualStyleBackColor = true;
            btnProductos.Click += btnProductos_Click;
            // 
            // btnVentas
            // 
            btnVentas.Location = new Point(301, 184);
            btnVentas.Name = "btnVentas";
            btnVentas.Size = new Size(136, 23);
            btnVentas.TabIndex = 3;
            btnVentas.Text = "Modulo Ventas";
            btnVentas.UseVisualStyleBackColor = true;
            btnVentas.Click += btnVentas_Click;
            // 
            // Sistema
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnVentas);
            Controls.Add(btnProductos);
            Controls.Add(btnClientes);
            Controls.Add(label1);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "Sistema";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "App tienda Sistema";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Button btnClientes;
        private Button btnProductos;
        private Button btnVentas;
    }
}