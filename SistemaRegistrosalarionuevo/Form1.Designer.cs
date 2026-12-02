namespace sistemasRegistrosSalario
{
    partial class Form1
    {
        /// <summary>
        /// Erforderliche Designervariable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Verwendete Ressourcen bereinigen.
        /// </summary>
        /// <param name="disposing">True, wenn verwaltete Ressourcen gelöscht werden sollen; andernfalls False.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Vom Windows Form-Designer generierter Code

        /// <summary>
        /// Erforderliche Methode für die Designerunterstützung.
        /// Der Inhalt der Methode darf nicht mit dem Code-Editor geändert werden.
        /// </summary>
        private void InitializeComponent()
        {
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges1 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges2 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges3 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges4 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            txt_Nombre = new TextBox();
            txt_salarioB = new TextBox();
            txt_AFP = new TextBox();
            txt_PAFP = new TextBox();
            txt_salarioN = new TextBox();
            btnLimpiar = new Button();
            nombreEmpleado = new Guna.UI2.WinForms.Guna2HtmlLabel();
            salarioBruto = new Guna.UI2.WinForms.Guna2HtmlLabel();
            porcentajeAFP = new Guna.UI2.WinForms.Guna2HtmlLabel();
            AFP = new Guna.UI2.WinForms.Guna2HtmlLabel();
            salarioNeto = new Guna.UI2.WinForms.Guna2HtmlLabel();
            btnCalcular = new Guna.UI2.WinForms.Guna2Button();
            guna2Panel1 = new Guna.UI2.WinForms.Guna2Panel();
            guna2HtmlLabel1 = new Guna.UI2.WinForms.Guna2HtmlLabel();
            guna2Panel1.SuspendLayout();
            SuspendLayout();
            // 
            // txt_Nombre
            // 
            txt_Nombre.Location = new Point(128, 72);
            txt_Nombre.Margin = new Padding(4);
            txt_Nombre.Name = "txt_Nombre";
            txt_Nombre.Size = new Size(193, 23);
            txt_Nombre.TabIndex = 2;
            txt_Nombre.TextChanged += txt_Nombre_TextChanged;
            // 
            // txt_salarioB
            // 
            txt_salarioB.Location = new Point(128, 123);
            txt_salarioB.Margin = new Padding(4);
            txt_salarioB.Name = "txt_salarioB";
            txt_salarioB.Size = new Size(193, 23);
            txt_salarioB.TabIndex = 3;
            // 
            // txt_AFP
            // 
            txt_AFP.Location = new Point(542, 214);
            txt_AFP.Margin = new Padding(4);
            txt_AFP.Name = "txt_AFP";
            txt_AFP.ReadOnly = true;
            txt_AFP.Size = new Size(126, 23);
            txt_AFP.TabIndex = 5;
            txt_AFP.Text = "salarioBruto * porcentajeAFP";
            // 
            // txt_PAFP
            // 
            txt_PAFP.Location = new Point(542, 171);
            txt_PAFP.Margin = new Padding(4);
            txt_PAFP.Name = "txt_PAFP";
            txt_PAFP.ReadOnly = true;
            txt_PAFP.Size = new Size(126, 23);
            txt_PAFP.TabIndex = 8;
            txt_PAFP.Text = "0.0725";
            txt_PAFP.TextChanged += textBox1_TextChanged;
            // 
            // txt_salarioN
            // 
            txt_salarioN.Location = new Point(542, 257);
            txt_salarioN.Margin = new Padding(4);
            txt_salarioN.Name = "txt_salarioN";
            txt_salarioN.ReadOnly = true;
            txt_salarioN.Size = new Size(126, 23);
            txt_salarioN.TabIndex = 10;
            txt_salarioN.Text = "SalarioBruto - AFP";
            // 
            // btnLimpiar
            // 
            btnLimpiar.BackColor = Color.FromArgb(128, 64, 0);
            btnLimpiar.Font = new Font("Constantia", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLimpiar.Location = new Point(640, 316);
            btnLimpiar.Margin = new Padding(4);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(130, 54);
            btnLimpiar.TabIndex = 12;
            btnLimpiar.Text = "Limpiar";
            btnLimpiar.UseVisualStyleBackColor = false;
            btnLimpiar.Click += btnLimpiar_Click;
            // 
            // nombreEmpleado
            // 
            nombreEmpleado.BackColor = Color.Transparent;
            nombreEmpleado.Font = new Font("Yu Gothic UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            nombreEmpleado.Location = new Point(47, 72);
            nombreEmpleado.Name = "nombreEmpleado";
            nombreEmpleado.Size = new Size(74, 27);
            nombreEmpleado.TabIndex = 13;
            nombreEmpleado.Text = "Nombre";
            // 
            // salarioBruto
            // 
            salarioBruto.BackColor = Color.Transparent;
            salarioBruto.Font = new Font("Yu Gothic UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            salarioBruto.Location = new Point(12, 119);
            salarioBruto.Name = "salarioBruto";
            salarioBruto.Size = new Size(113, 27);
            salarioBruto.TabIndex = 14;
            salarioBruto.Text = "Salario Bruto";
            salarioBruto.Click += salarioBruto_Click;
            // 
            // porcentajeAFP
            // 
            porcentajeAFP.BackColor = Color.Transparent;
            porcentajeAFP.Font = new Font("Yu Gothic UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            porcentajeAFP.Location = new Point(407, 167);
            porcentajeAFP.Name = "porcentajeAFP";
            porcentajeAFP.Size = new Size(128, 27);
            porcentajeAFP.TabIndex = 15;
            porcentajeAFP.Text = "PorcentajeAFP";
            // 
            // AFP
            // 
            AFP.BackColor = Color.Transparent;
            AFP.Font = new Font("Yu Gothic UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            AFP.ForeColor = SystemColors.ControlText;
            AFP.Location = new Point(407, 214);
            AFP.Name = "AFP";
            AFP.Size = new Size(37, 27);
            AFP.TabIndex = 16;
            AFP.Text = "AFP";
            AFP.Click += AFP_Click;
            // 
            // salarioNeto
            // 
            salarioNeto.BackColor = Color.Transparent;
            salarioNeto.Font = new Font("Yu Gothic UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            salarioNeto.Location = new Point(407, 257);
            salarioNeto.Name = "salarioNeto";
            salarioNeto.Size = new Size(109, 27);
            salarioNeto.TabIndex = 17;
            salarioNeto.Text = "Salario Neto";
            salarioNeto.Click += guna2HtmlLabel3_Click;
            // 
            // btnCalcular
            // 
            btnCalcular.BackColor = Color.IndianRed;
            btnCalcular.CustomizableEdges = customizableEdges1;
            btnCalcular.DisabledState.BorderColor = Color.DarkGray;
            btnCalcular.DisabledState.CustomBorderColor = Color.DarkGray;
            btnCalcular.DisabledState.FillColor = Color.FromArgb(169, 169, 169);
            btnCalcular.DisabledState.ForeColor = Color.FromArgb(141, 141, 141);
            btnCalcular.FillColor = Color.FromArgb(128, 64, 0);
            btnCalcular.Font = new Font("Tahoma", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCalcular.ForeColor = Color.White;
            btnCalcular.Location = new Point(343, 323);
            btnCalcular.Name = "btnCalcular";
            btnCalcular.ShadowDecoration.CustomizableEdges = customizableEdges2;
            btnCalcular.Size = new Size(144, 47);
            btnCalcular.TabIndex = 18;
            btnCalcular.Text = "Calcular";
            btnCalcular.Click += btnCalcular_Click;
            // 
            // guna2Panel1
            // 
            guna2Panel1.BackColor = Color.DarkSlateBlue;
            guna2Panel1.Controls.Add(guna2HtmlLabel1);
            guna2Panel1.CustomizableEdges = customizableEdges3;
            guna2Panel1.Dock = DockStyle.Top;
            guna2Panel1.FillColor = Color.FromArgb(0, 64, 64);
            guna2Panel1.Location = new Point(0, 0);
            guna2Panel1.Name = "guna2Panel1";
            guna2Panel1.ShadowDecoration.CustomizableEdges = customizableEdges4;
            guna2Panel1.Size = new Size(796, 51);
            guna2Panel1.TabIndex = 19;
            // 
            // guna2HtmlLabel1
            // 
            guna2HtmlLabel1.BackColor = Color.Transparent;
            guna2HtmlLabel1.Font = new Font("Showcard Gothic", 24F, FontStyle.Regular, GraphicsUnit.Point, 0);
            guna2HtmlLabel1.Location = new Point(206, 0);
            guna2HtmlLabel1.Name = "guna2HtmlLabel1";
            guna2HtmlLabel1.Size = new Size(360, 42);
            guna2HtmlLabel1.TabIndex = 0;
            guna2HtmlLabel1.Text = "REGISTRO DE SALARIOS";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Gray;
            ClientSize = new Size(796, 486);
            Controls.Add(guna2Panel1);
            Controls.Add(btnCalcular);
            Controls.Add(salarioNeto);
            Controls.Add(AFP);
            Controls.Add(porcentajeAFP);
            Controls.Add(salarioBruto);
            Controls.Add(nombreEmpleado);
            Controls.Add(btnLimpiar);
            Controls.Add(txt_salarioN);
            Controls.Add(txt_PAFP);
            Controls.Add(txt_AFP);
            Controls.Add(txt_salarioB);
            Controls.Add(txt_Nombre);
            Margin = new Padding(4);
            Name = "Form1";
            Text = "Pago del Empledo";
            guna2Panel1.ResumeLayout(false);
            guna2Panel1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion


        private System.Windows.Forms.TextBox txt_Nombre;
        private System.Windows.Forms.TextBox txt_salarioB;
        private System.Windows.Forms.TextBox txt_AFP;
        private System.Windows.Forms.TextBox txt_PAFP;
        private System.Windows.Forms.TextBox txt_salarioN;
        private System.Windows.Forms.Button btnLimpiar;
        private Guna.UI2.WinForms.Guna2HtmlLabel nombreEmpleado;
        private Guna.UI2.WinForms.Guna2HtmlLabel salarioBruto;
        private Guna.UI2.WinForms.Guna2HtmlLabel porcentajeAFP;
        private Guna.UI2.WinForms.Guna2HtmlLabel AFP;
        private Guna.UI2.WinForms.Guna2HtmlLabel salarioNeto;
        private Guna.UI2.WinForms.Guna2Button btnCalcular;
        private Guna.UI2.WinForms.Guna2Panel guna2Panel1;
        private Guna.UI2.WinForms.Guna2HtmlLabel guna2HtmlLabel1;
    }
}

