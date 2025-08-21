namespace WinFormsApp1
{
    partial class Form1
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
            this.components = new System.ComponentModel.Container();
            this.Lblop1 = new System.Windows.Forms.Label();
            this.Lblop2 = new System.Windows.Forms.Label();
            this.Lblrta = new System.Windows.Forms.Label();
            this.Txtop1 = new System.Windows.Forms.TextBox();
            this.Txtop2 = new System.Windows.Forms.TextBox();
            this.Txtrta = new System.Windows.Forms.TextBox();
            this.Btnsuma = new System.Windows.Forms.Button();
            this.Btnresta = new System.Windows.Forms.Button();
            this.Btnprod = new System.Windows.Forms.Button();
            this.Btncoc = new System.Windows.Forms.Button();
            this.Btnsalir = new System.Windows.Forms.Button();
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.Lblop1);
            this.Controls.Add(this.Lblop2);
            this.Controls.Add(this.Lblrta);
            this.Controls.Add(this.Txtop1);
            this.Controls.Add(this.Txtop2);
            this.Controls.Add(this.Txtrta);
            this.Controls.Add(this.Btnsuma);
            this.Controls.Add(this.Btnresta);
            this.Controls.Add(this.Btnprod);
            this.Controls.Add(this.Btncoc);
            this.Controls.Add(this.Btnsalir);
            this.Text = "Form1";

            // Lblop1
            this.Lblop1.AutoSize = true;
            this.Lblop1.Location = new System.Drawing.Point(30, 30);
            this.Lblop1.Name = "Lblop1";
            this.Lblop1.Size = new System.Drawing.Size(80, 20);
            this.Lblop1.Text = "1er operador";
            // Lblop2
            this.Lblop2.AutoSize = true;
            this.Lblop2.Location = new System.Drawing.Point(30, 70);
            this.Lblop2.Name = "Lblop2";
            this.Lblop2.Size = new System.Drawing.Size(90, 20);
            this.Lblop2.Text = "2do operador";
            // Lblrta
            this.Lblrta.AutoSize = true;
            this.Lblrta.Location = new System.Drawing.Point(30, 110);
            this.Lblrta.Name = "Lblrta";
            this.Lblrta.Size = new System.Drawing.Size(70, 20);
            this.Lblrta.Text = "Resultado";
            // Txtop1
            this.Txtop1.Location = new System.Drawing.Point(150, 30);
            this.Txtop1.Name = "Txtop1";
            this.Txtop1.Size = new System.Drawing.Size(100, 23);
            // Txtop2
            this.Txtop2.Location = new System.Drawing.Point(150, 70);
            this.Txtop2.Name = "Txtop2";
            this.Txtop2.Size = new System.Drawing.Size(100, 23);
            // Txtrta
            this.Txtrta.Location = new System.Drawing.Point(150, 110);
            this.Txtrta.Name = "Txtrta";
            this.Txtrta.Size = new System.Drawing.Size(100, 23);
            this.Txtrta.ReadOnly = true;
            // Btnsuma
            this.Btnsuma.Location = new System.Drawing.Point(30, 160);
            this.Btnsuma.Name = "Btnsuma";
            this.Btnsuma.Size = new System.Drawing.Size(75, 30);
            this.Btnsuma.Text = "Suma";
            this.Btnsuma.Click += new System.EventHandler(this.Btnsuma_Click);
            // Btnresta
            this.Btnresta.Location = new System.Drawing.Point(120, 160);
            this.Btnresta.Name = "Btnresta";
            this.Btnresta.Size = new System.Drawing.Size(75, 30);
            this.Btnresta.Text = "Resta";
            this.Btnresta.Click += new System.EventHandler(this.Btnresta_Click);
            // Btnprod
            this.Btnprod.Location = new System.Drawing.Point(210, 160);
            this.Btnprod.Name = "Btnprod";
            this.Btnprod.Size = new System.Drawing.Size(75, 30);
            this.Btnprod.Text = "Producto";
            this.Btnprod.Click += new System.EventHandler(this.Btnprod_Click);
            // Btncoc
            this.Btncoc.Location = new System.Drawing.Point(300, 160);
            this.Btncoc.Name = "Btncoc";
            this.Btncoc.Size = new System.Drawing.Size(75, 30);
            this.Btncoc.Text = "Cociente";
            this.Btncoc.Click += new System.EventHandler(this.Btncoc_Click);
            // Btnsalir
            this.Btnsalir.Location = new System.Drawing.Point(390, 160);
            this.Btnsalir.Name = "Btnsalir";
            this.Btnsalir.Size = new System.Drawing.Size(75, 30);
            this.Btnsalir.Text = "Salir";
            this.Btnsalir.Click += new System.EventHandler(this.Btnsalir_Click);
        }

        #endregion
    }
}
