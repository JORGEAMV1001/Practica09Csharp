namespace Practica09Csharp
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
            this.lbllimite = new System.Windows.Forms.Label();
            this.lbltempo = new System.Windows.Forms.Label();
            this.lbltemperatura = new System.Windows.Forms.Label();
            this.lblconexion = new System.Windows.Forms.Label();
            this.tblim = new System.Windows.Forms.TextBox();
            this.Btnconectar = new System.Windows.Forms.Button();
            this.Btndesconectar = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lbllimite
            // 
            this.lbllimite.AutoSize = true;
            this.lbllimite.Location = new System.Drawing.Point(96, 74);
            this.lbllimite.Name = "lbllimite";
            this.lbllimite.Size = new System.Drawing.Size(136, 16);
            this.lbllimite.TabIndex = 0;
            this.lbllimite.Text = "Limite de temperatura";
            // 
            // lbltempo
            // 
            this.lbltempo.AutoSize = true;
            this.lbltempo.Location = new System.Drawing.Point(591, 76);
            this.lbltempo.Name = "lbltempo";
            this.lbltempo.Size = new System.Drawing.Size(85, 16);
            this.lbltempo.TabIndex = 1;
            this.lbltempo.Text = "Temperatura";
            // 
            // lbltemperatura
            // 
            this.lbltemperatura.AutoSize = true;
            this.lbltemperatura.BackColor = System.Drawing.Color.Transparent;
            this.lbltemperatura.Font = new System.Drawing.Font("Microsoft Sans Serif", 25.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbltemperatura.ForeColor = System.Drawing.Color.Lime;
            this.lbltemperatura.Location = new System.Drawing.Point(585, 145);
            this.lbltemperatura.Name = "lbltemperatura";
            this.lbltemperatura.Size = new System.Drawing.Size(85, 51);
            this.lbltemperatura.TabIndex = 2;
            this.lbltemperatura.Text = "0.0";
            // 
            // lblconexion
            // 
            this.lblconexion.AutoSize = true;
            this.lblconexion.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblconexion.ForeColor = System.Drawing.Color.DarkMagenta;
            this.lblconexion.Location = new System.Drawing.Point(102, 166);
            this.lblconexion.Name = "lblconexion";
            this.lblconexion.Size = new System.Drawing.Size(130, 25);
            this.lblconexion.TabIndex = 3;
            this.lblconexion.Text = "Sin Conexion";
            // 
            // tblim
            // 
            this.tblim.Location = new System.Drawing.Point(99, 109);
            this.tblim.Name = "tblim";
            this.tblim.Size = new System.Drawing.Size(127, 22);
            this.tblim.TabIndex = 4;
            // 
            // Btnconectar
            // 
            this.Btnconectar.BackColor = System.Drawing.Color.LightGreen;
            this.Btnconectar.ForeColor = System.Drawing.Color.Black;
            this.Btnconectar.Location = new System.Drawing.Point(90, 241);
            this.Btnconectar.Name = "Btnconectar";
            this.Btnconectar.Size = new System.Drawing.Size(161, 64);
            this.Btnconectar.TabIndex = 5;
            this.Btnconectar.Text = "Conectar";
            this.Btnconectar.UseVisualStyleBackColor = false;
            this.Btnconectar.Click += new System.EventHandler(this.Btnconectar_Click_1);
            // 
            // Btndesconectar
            // 
            this.Btndesconectar.BackColor = System.Drawing.Color.LightCoral;
            this.Btndesconectar.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Btndesconectar.ForeColor = System.Drawing.Color.Black;
            this.Btndesconectar.Location = new System.Drawing.Point(541, 241);
            this.Btndesconectar.Name = "Btndesconectar";
            this.Btndesconectar.Size = new System.Drawing.Size(157, 64);
            this.Btndesconectar.TabIndex = 6;
            this.Btndesconectar.Text = "Desconectar";
            this.Btndesconectar.UseVisualStyleBackColor = false;
            this.Btndesconectar.Click += new System.EventHandler(this.Btndesconectar_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::Practica09Csharp.Properties.Resources.Captura_de_pantalla_2025_10_07_221937;
            this.ClientSize = new System.Drawing.Size(800, 397);
            this.Controls.Add(this.Btndesconectar);
            this.Controls.Add(this.Btnconectar);
            this.Controls.Add(this.tblim);
            this.Controls.Add(this.lblconexion);
            this.Controls.Add(this.lbltemperatura);
            this.Controls.Add(this.lbltempo);
            this.Controls.Add(this.lbllimite);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lbllimite;
        private System.Windows.Forms.Label lbltempo;
        private System.Windows.Forms.Label lbltemperatura;
        private System.Windows.Forms.Label lblconexion;
        private System.Windows.Forms.TextBox tblim;
        private System.Windows.Forms.Button Btnconectar;
        private System.Windows.Forms.Button Btndesconectar;
    }
}

