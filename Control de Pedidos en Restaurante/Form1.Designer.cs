namespace Control_de_Pedidos_en_Restaurante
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
            this.labelNombreMesero = new System.Windows.Forms.Label();
            this.listBoxplatillosdisponibles = new System.Windows.Forms.ListBox();
            this.buttonagregar = new System.Windows.Forms.Button();
            this.labelPedido = new System.Windows.Forms.Label();
            this.textBoxPedido = new System.Windows.Forms.TextBox();
            this.listBoxpedidoactual = new System.Windows.Forms.ListBox();
            this.buttonQuitar = new System.Windows.Forms.Button();
            this.labelSubtotal = new System.Windows.Forms.Label();
            this.labelIVA = new System.Windows.Forms.Label();
            this.labelTotal = new System.Windows.Forms.Label();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.textBoxIVA = new System.Windows.Forms.TextBox();
            this.textBoxTotal = new System.Windows.Forms.TextBox();
            this.buttonCerrarpedidoGenerarcuenta = new System.Windows.Forms.Button();
            this.listBoxCuentas = new System.Windows.Forms.ListBox();
            this.comboBoxmesero = new System.Windows.Forms.ComboBox();
            this.buttonSalir = new System.Windows.Forms.Button();
            this.buttonReportes = new System.Windows.Forms.Button();
            this.uttonEliminarCuenta = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // labelNombreMesero
            // 
            this.labelNombreMesero.AutoSize = true;
            this.labelNombreMesero.Location = new System.Drawing.Point(10, 325);
            this.labelNombreMesero.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.labelNombreMesero.Name = "labelNombreMesero";
            this.labelNombreMesero.Size = new System.Drawing.Size(59, 16);
            this.labelNombreMesero.TabIndex = 0;
            this.labelNombreMesero.Text = "Mesero: ";
            // 
            // listBoxplatillosdisponibles
            // 
            this.listBoxplatillosdisponibles.FormattingEnabled = true;
            this.listBoxplatillosdisponibles.ItemHeight = 16;
            this.listBoxplatillosdisponibles.Location = new System.Drawing.Point(13, 19);
            this.listBoxplatillosdisponibles.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.listBoxplatillosdisponibles.Name = "listBoxplatillosdisponibles";
            this.listBoxplatillosdisponibles.Size = new System.Drawing.Size(228, 292);
            this.listBoxplatillosdisponibles.TabIndex = 2;
            this.listBoxplatillosdisponibles.SelectedIndexChanged += new System.EventHandler(this.listBoxplatillosdisponibles_SelectedIndexChanged);
            // 
            // buttonagregar
            // 
            this.buttonagregar.Location = new System.Drawing.Point(22, 400);
            this.buttonagregar.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.buttonagregar.Name = "buttonagregar";
            this.buttonagregar.Size = new System.Drawing.Size(100, 28);
            this.buttonagregar.TabIndex = 3;
            this.buttonagregar.Text = "Agregar";
            this.buttonagregar.UseVisualStyleBackColor = true;
            this.buttonagregar.Click += new System.EventHandler(this.buttonagregar_Click);
            // 
            // labelPedido
            // 
            this.labelPedido.AutoSize = true;
            this.labelPedido.Location = new System.Drawing.Point(10, 355);
            this.labelPedido.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.labelPedido.Name = "labelPedido";
            this.labelPedido.Size = new System.Drawing.Size(57, 16);
            this.labelPedido.TabIndex = 5;
            this.labelPedido.Text = "Pedido: ";
            // 
            // textBoxPedido
            // 
            this.textBoxPedido.Location = new System.Drawing.Point(63, 357);
            this.textBoxPedido.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.textBoxPedido.Name = "textBoxPedido";
            this.textBoxPedido.Size = new System.Drawing.Size(196, 22);
            this.textBoxPedido.TabIndex = 6;
            this.textBoxPedido.TextChanged += new System.EventHandler(this.textBoxPedido_TextChanged);
            // 
            // listBoxpedidoactual
            // 
            this.listBoxpedidoactual.FormattingEnabled = true;
            this.listBoxpedidoactual.ItemHeight = 16;
            this.listBoxpedidoactual.Location = new System.Drawing.Point(499, 27);
            this.listBoxpedidoactual.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.listBoxpedidoactual.Name = "listBoxpedidoactual";
            this.listBoxpedidoactual.Size = new System.Drawing.Size(385, 244);
            this.listBoxpedidoactual.TabIndex = 7;
            this.listBoxpedidoactual.SelectedIndexChanged += new System.EventHandler(this.listBoxpedidoactual_SelectedIndexChanged);
            // 
            // buttonQuitar
            // 
            this.buttonQuitar.Location = new System.Drawing.Point(141, 400);
            this.buttonQuitar.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.buttonQuitar.Name = "buttonQuitar";
            this.buttonQuitar.Size = new System.Drawing.Size(100, 28);
            this.buttonQuitar.TabIndex = 8;
            this.buttonQuitar.Text = "Quitar";
            this.buttonQuitar.UseVisualStyleBackColor = true;
            this.buttonQuitar.Click += new System.EventHandler(this.buttonQuitar_Click);
            // 
            // labelSubtotal
            // 
            this.labelSubtotal.AutoSize = true;
            this.labelSubtotal.Location = new System.Drawing.Point(336, 27);
            this.labelSubtotal.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.labelSubtotal.Name = "labelSubtotal";
            this.labelSubtotal.Size = new System.Drawing.Size(62, 16);
            this.labelSubtotal.TabIndex = 9;
            this.labelSubtotal.Text = "Subtotal: ";
            // 
            // labelIVA
            // 
            this.labelIVA.AutoSize = true;
            this.labelIVA.Location = new System.Drawing.Point(346, 73);
            this.labelIVA.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.labelIVA.Name = "labelIVA";
            this.labelIVA.Size = new System.Drawing.Size(34, 16);
            this.labelIVA.TabIndex = 10;
            this.labelIVA.Text = "IVA: ";
            // 
            // labelTotal
            // 
            this.labelTotal.AutoSize = true;
            this.labelTotal.Location = new System.Drawing.Point(336, 131);
            this.labelTotal.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.labelTotal.Name = "labelTotal";
            this.labelTotal.Size = new System.Drawing.Size(44, 16);
            this.labelTotal.TabIndex = 11;
            this.labelTotal.Text = "Total: ";
            // 
            // textBox1
            // 
            this.textBox1.Location = new System.Drawing.Point(267, 47);
            this.textBox1.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(196, 22);
            this.textBox1.TabIndex = 12;
            this.textBox1.TextChanged += new System.EventHandler(this.textBox1_TextChanged);
            // 
            // textBoxIVA
            // 
            this.textBoxIVA.Location = new System.Drawing.Point(267, 93);
            this.textBoxIVA.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.textBoxIVA.Name = "textBoxIVA";
            this.textBoxIVA.Size = new System.Drawing.Size(196, 22);
            this.textBoxIVA.TabIndex = 13;
            this.textBoxIVA.Text = " ";
            this.textBoxIVA.TextChanged += new System.EventHandler(this.textBoxIVA_TextChanged);
            // 
            // textBoxTotal
            // 
            this.textBoxTotal.Location = new System.Drawing.Point(267, 151);
            this.textBoxTotal.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.textBoxTotal.Name = "textBoxTotal";
            this.textBoxTotal.Size = new System.Drawing.Size(196, 22);
            this.textBoxTotal.TabIndex = 14;
            this.textBoxTotal.Text = " ";
            this.textBoxTotal.TextChanged += new System.EventHandler(this.textBoxTotal_TextChanged);
            // 
            // buttonCerrarpedidoGenerarcuenta
            // 
            this.buttonCerrarpedidoGenerarcuenta.Location = new System.Drawing.Point(267, 181);
            this.buttonCerrarpedidoGenerarcuenta.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.buttonCerrarpedidoGenerarcuenta.Name = "buttonCerrarpedidoGenerarcuenta";
            this.buttonCerrarpedidoGenerarcuenta.Size = new System.Drawing.Size(196, 44);
            this.buttonCerrarpedidoGenerarcuenta.TabIndex = 15;
            this.buttonCerrarpedidoGenerarcuenta.Text = "Generar cuenta";
            this.buttonCerrarpedidoGenerarcuenta.UseVisualStyleBackColor = true;
            this.buttonCerrarpedidoGenerarcuenta.Click += new System.EventHandler(this.buttonCerrarpedidoGenerarcuenta_Click);
            // 
            // listBoxCuentas
            // 
            this.listBoxCuentas.FormattingEnabled = true;
            this.listBoxCuentas.ItemHeight = 16;
            this.listBoxCuentas.Location = new System.Drawing.Point(499, 293);
            this.listBoxCuentas.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.listBoxCuentas.Name = "listBoxCuentas";
            this.listBoxCuentas.Size = new System.Drawing.Size(385, 260);
            this.listBoxCuentas.TabIndex = 16;
            this.listBoxCuentas.SelectedIndexChanged += new System.EventHandler(this.listBoxCuentas_SelectedIndexChanged);
            // 
            // comboBoxmesero
            // 
            this.comboBoxmesero.FormattingEnabled = true;
            this.comboBoxmesero.Location = new System.Drawing.Point(63, 325);
            this.comboBoxmesero.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.comboBoxmesero.Name = "comboBoxmesero";
            this.comboBoxmesero.Size = new System.Drawing.Size(193, 24);
            this.comboBoxmesero.TabIndex = 17;
            this.comboBoxmesero.SelectedIndexChanged += new System.EventHandler(this.comboBoxmesero_SelectedIndexChanged);
            // 
            // buttonSalir
            // 
            this.buttonSalir.Location = new System.Drawing.Point(13, 525);
            this.buttonSalir.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.buttonSalir.Name = "buttonSalir";
            this.buttonSalir.Size = new System.Drawing.Size(100, 28);
            this.buttonSalir.TabIndex = 18;
            this.buttonSalir.Text = "Salir";
            this.buttonSalir.UseVisualStyleBackColor = true;
            this.buttonSalir.Click += new System.EventHandler(this.buttonSalir_Click);
            // 
            // buttonReportes
            // 
            this.buttonReportes.Location = new System.Drawing.Point(312, 253);
            this.buttonReportes.Margin = new System.Windows.Forms.Padding(4);
            this.buttonReportes.Name = "buttonReportes";
            this.buttonReportes.Size = new System.Drawing.Size(100, 28);
            this.buttonReportes.TabIndex = 19;
            this.buttonReportes.Text = "Reportes";
            this.buttonReportes.UseVisualStyleBackColor = true;
            this.buttonReportes.Click += new System.EventHandler(this.buttonReportes_Click);
            // 
            // uttonEliminarCuenta
            // 
            this.uttonEliminarCuenta.Location = new System.Drawing.Point(85, 446);
            this.uttonEliminarCuenta.Margin = new System.Windows.Forms.Padding(4);
            this.uttonEliminarCuenta.Name = "uttonEliminarCuenta";
            this.uttonEliminarCuenta.Size = new System.Drawing.Size(100, 48);
            this.uttonEliminarCuenta.TabIndex = 20;
            this.uttonEliminarCuenta.Text = "Eliminar cuenta";
            this.uttonEliminarCuenta.UseVisualStyleBackColor = true;
            this.uttonEliminarCuenta.Click += new System.EventHandler(this.uttonEliminarCuenta_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(897, 566);
            this.Controls.Add(this.uttonEliminarCuenta);
            this.Controls.Add(this.buttonReportes);
            this.Controls.Add(this.buttonSalir);
            this.Controls.Add(this.comboBoxmesero);
            this.Controls.Add(this.listBoxCuentas);
            this.Controls.Add(this.buttonCerrarpedidoGenerarcuenta);
            this.Controls.Add(this.textBoxTotal);
            this.Controls.Add(this.textBoxIVA);
            this.Controls.Add(this.textBox1);
            this.Controls.Add(this.labelTotal);
            this.Controls.Add(this.labelIVA);
            this.Controls.Add(this.labelSubtotal);
            this.Controls.Add(this.buttonQuitar);
            this.Controls.Add(this.listBoxpedidoactual);
            this.Controls.Add(this.textBoxPedido);
            this.Controls.Add(this.labelPedido);
            this.Controls.Add(this.buttonagregar);
            this.Controls.Add(this.listBoxplatillosdisponibles);
            this.Controls.Add(this.labelNombreMesero);
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label labelNombreMesero;
        private System.Windows.Forms.ListBox listBoxplatillosdisponibles;
        private System.Windows.Forms.Button buttonagregar;
        private System.Windows.Forms.Label labelPedido;
        private System.Windows.Forms.TextBox textBoxPedido;
        private System.Windows.Forms.ListBox listBoxpedidoactual;
        private System.Windows.Forms.Button buttonQuitar;
        private System.Windows.Forms.Label labelSubtotal;
        private System.Windows.Forms.Label labelIVA;
        private System.Windows.Forms.Label labelTotal;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.TextBox textBoxIVA;
        private System.Windows.Forms.TextBox textBoxTotal;
        private System.Windows.Forms.Button buttonCerrarpedidoGenerarcuenta;
        private System.Windows.Forms.ListBox listBoxCuentas;
        private System.Windows.Forms.ComboBox comboBoxmesero;
        private System.Windows.Forms.Button buttonSalir;
        private System.Windows.Forms.Button buttonReportes;
        private System.Windows.Forms.Button uttonEliminarCuenta;
    }
}

