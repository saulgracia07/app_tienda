
namespace app_tienda
{
    partial class Registrarse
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
            txtNombre = new TextBox();
            btRegistrarse = new Button();
            btnLog = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(296, 52);
            label1.Name = "label1";
            label1.Size = new Size(186, 15);
            label1.TabIndex = 0;
            label1.Text = "Registrarse al sistema de la tienda ";
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(283, 84);
            txtNombre.Name = "txtNombre";
            txtNombre.PlaceholderText = "Escribe un nombre valido para registrar";
            txtNombre.Size = new Size(219, 23);
            txtNombre.TabIndex = 1;
            // 
            // btRegistrarse
            // 
            btRegistrarse.Location = new Point(347, 120);
            btRegistrarse.Name = "btRegistrarse";
            btRegistrarse.Size = new Size(75, 23);
            btRegistrarse.TabIndex = 2;
            btRegistrarse.Text = "Registrarse al sistema";
            btRegistrarse.UseVisualStyleBackColor = true;
            btRegistrarse.Click += btRegistrarse_Click_1;
            // 
            // btnLog
            // 
            btnLog.Location = new Point(589, 317);
            btnLog.Name = "btnLog";
            btnLog.Size = new Size(108, 23);
            btnLog.TabIndex = 3;
            btnLog.Text = "Volver a Login";
            btnLog.UseVisualStyleBackColor = true;
            btnLog.Click += btnLog_Click;
            // 
            // Registrarse
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnLog);
            Controls.Add(btRegistrarse);
            Controls.Add(txtNombre);
            Controls.Add(label1);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "Registrarse";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "App tienda Sign in";
            ResumeLayout(false);
            PerformLayout();
        }

        private void btRegistrarse_Click(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        #endregion

        private Label label1;
        private TextBox txtNombre;
        private Button btRegistrarse;
        private Button btnLog;
    }
}