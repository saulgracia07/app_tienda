
namespace app_tienda
{
    partial class Login
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            txtEmpleado = new TextBox();
            btnLog = new Button();
            btnRegistrar = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(307, 52);
            label1.Name = "label1";
            label1.Size = new Size(159, 15);
            label1.TabIndex = 0;
            label1.Text = "Log in al sistema de la tienda";
            // 
            // txtEmpleado
            // 
            txtEmpleado.Location = new Point(295, 97);
            txtEmpleado.Name = "txtEmpleado";
            txtEmpleado.PlaceholderText = "Introducir nombre de empleado";
            txtEmpleado.Size = new Size(180, 23);
            txtEmpleado.TabIndex = 1;
            // 
            // btnLog
            // 
            btnLog.Location = new Point(349, 140);
            btnLog.Name = "btnLog";
            btnLog.Size = new Size(75, 23);
            btnLog.TabIndex = 2;
            btnLog.Text = "Log in";
            btnLog.UseVisualStyleBackColor = true;
            btnLog.Click += btnLog_Click;
            // 
            // btnRegistrar
            // 
            btnRegistrar.Location = new Point(586, 317);
            btnRegistrar.Name = "btnRegistrar";
            btnRegistrar.Size = new Size(132, 23);
            btnRegistrar.TabIndex = 3;
            btnRegistrar.Text = "Registrarse al sistema";
            btnRegistrar.UseVisualStyleBackColor = true;
            btnRegistrar.Click += btnRegistrar_Click;
            // 
            // Login
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnRegistrar);
            Controls.Add(btnLog);
            Controls.Add(txtEmpleado);
            Controls.Add(label1);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "Login";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "App tienda Log in";
            ResumeLayout(false);
            PerformLayout();
        }



        #endregion

        private Label label1;
        private TextBox txtEmpleado;
        private Button btnLog;
        private Button btnRegistrar;
    }
}
