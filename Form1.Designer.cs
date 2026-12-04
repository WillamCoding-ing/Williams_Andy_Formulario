namespace Formulario_Paneles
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
            pnlEncabezado = new Panel();
            lblSubtitulo = new Label();
            lblTitulo = new Label();
            grpTamaño = new GroupBox();
            rbFamiliar = new RadioButton();
            rbMediana = new RadioButton();
            rbPersonal = new RadioButton();
            grpExtras = new GroupBox();
            chkVegetales = new CheckBox();
            chkPepperoni = new CheckBox();
            chkQueso = new CheckBox();
            grpEntrega = new GroupBox();
            rbLocal = new RadioButton();
            rbDomicilio = new RadioButton();
            rbLlevar = new RadioButton();
            groupBox1 = new GroupBox();
            nudCantidad = new NumericUpDown();
            txtTelefono = new TextBox();
            txtNombre = new TextBox();
            lblTituloCantidad = new Label();
            lblTituloTelefono = new Label();
            lblTituloNombre = new Label();
            pnlResumen = new Panel();
            lblRecargo = new Label();
            lblDescuento = new Label();
            lblSubtotal = new Label();
            lblTotal = new Label();
            lblTituloRecargo = new Label();
            lblTituloDescuento = new Label();
            lblTituloSubtotal = new Label();
            pnlBotones = new Panel();
            btnSalir = new Button();
            btnLimpiar = new Button();
            btnCalcular = new Button();
            pnlEncabezado.SuspendLayout();
            grpTamaño.SuspendLayout();
            grpExtras.SuspendLayout();
            grpEntrega.SuspendLayout();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudCantidad).BeginInit();
            pnlResumen.SuspendLayout();
            pnlBotones.SuspendLayout();
            SuspendLayout();
            // 
            // pnlEncabezado
            // 
            pnlEncabezado.BackColor = Color.MediumAquamarine;
            pnlEncabezado.Controls.Add(lblSubtitulo);
            pnlEncabezado.Controls.Add(lblTitulo);
            pnlEncabezado.Location = new Point(12, 12);
            pnlEncabezado.Name = "pnlEncabezado";
            pnlEncabezado.Size = new Size(776, 85);
            pnlEncabezado.TabIndex = 0;
            // 
            // lblSubtitulo
            // 
            lblSubtitulo.AutoSize = true;
            lblSubtitulo.Font = new Font("Times New Roman", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblSubtitulo.ForeColor = SystemColors.ButtonHighlight;
            lblSubtitulo.Location = new Point(333, 47);
            lblSubtitulo.Name = "lblSubtitulo";
            lblSubtitulo.Size = new Size(130, 19);
            lblSubtitulo.TabIndex = 1;
            lblSubtitulo.Text = "Registro de pedidos";
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Times New Roman", 24F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTitulo.ForeColor = SystemColors.ButtonHighlight;
            lblTitulo.Location = new Point(231, 11);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(355, 36);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "PIZZERÍA LA TOSCANA";
            // 
            // grpTamaño
            // 
            grpTamaño.Controls.Add(rbFamiliar);
            grpTamaño.Controls.Add(rbMediana);
            grpTamaño.Controls.Add(rbPersonal);
            grpTamaño.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            grpTamaño.ForeColor = Color.Teal;
            grpTamaño.Location = new Point(13, 223);
            grpTamaño.Name = "grpTamaño";
            grpTamaño.Size = new Size(211, 133);
            grpTamaño.TabIndex = 1;
            grpTamaño.TabStop = false;
            grpTamaño.Text = "Tamaño";
            // 
            // rbFamiliar
            // 
            rbFamiliar.AutoSize = true;
            rbFamiliar.ForeColor = SystemColors.ControlText;
            rbFamiliar.Location = new Point(30, 90);
            rbFamiliar.Name = "rbFamiliar";
            rbFamiliar.Size = new Size(71, 21);
            rbFamiliar.TabIndex = 6;
            rbFamiliar.TabStop = true;
            rbFamiliar.Text = "Familiar";
            rbFamiliar.UseVisualStyleBackColor = true;
            rbFamiliar.CheckedChanged += radioButton2_CheckedChanged;
            // 
            // rbMediana
            // 
            rbMediana.AutoSize = true;
            rbMediana.ForeColor = SystemColors.ControlText;
            rbMediana.Location = new Point(30, 63);
            rbMediana.Name = "rbMediana";
            rbMediana.Size = new Size(77, 21);
            rbMediana.TabIndex = 5;
            rbMediana.TabStop = true;
            rbMediana.Text = "Mediana";
            rbMediana.UseVisualStyleBackColor = true;
            rbMediana.CheckedChanged += radioButton1_CheckedChanged;
            // 
            // rbPersonal
            // 
            rbPersonal.AutoSize = true;
            rbPersonal.ForeColor = SystemColors.ControlText;
            rbPersonal.Location = new Point(30, 36);
            rbPersonal.Name = "rbPersonal";
            rbPersonal.Size = new Size(76, 21);
            rbPersonal.TabIndex = 0;
            rbPersonal.TabStop = true;
            rbPersonal.Text = "Personal";
            rbPersonal.UseVisualStyleBackColor = true;
            rbPersonal.CheckedChanged += rbPersonal_CheckedChanged;
            // 
            // grpExtras
            // 
            grpExtras.Controls.Add(chkVegetales);
            grpExtras.Controls.Add(chkPepperoni);
            grpExtras.Controls.Add(chkQueso);
            grpExtras.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            grpExtras.ForeColor = Color.Teal;
            grpExtras.Location = new Point(243, 223);
            grpExtras.Name = "grpExtras";
            grpExtras.Size = new Size(279, 133);
            grpExtras.TabIndex = 2;
            grpExtras.TabStop = false;
            grpExtras.Text = "Extras";
            // 
            // chkVegetales
            // 
            chkVegetales.AutoSize = true;
            chkVegetales.ForeColor = SystemColors.ControlText;
            chkVegetales.Location = new Point(31, 90);
            chkVegetales.Name = "chkVegetales";
            chkVegetales.Size = new Size(83, 21);
            chkVegetales.TabIndex = 2;
            chkVegetales.Text = "Vegetales";
            chkVegetales.UseVisualStyleBackColor = true;
            chkVegetales.CheckedChanged += chkVegetales_CheckedChanged;
            // 
            // chkPepperoni
            // 
            chkPepperoni.AutoSize = true;
            chkPepperoni.ForeColor = SystemColors.ControlText;
            chkPepperoni.Location = new Point(31, 63);
            chkPepperoni.Name = "chkPepperoni";
            chkPepperoni.Size = new Size(87, 21);
            chkPepperoni.TabIndex = 1;
            chkPepperoni.Text = "Pepperoni";
            chkPepperoni.UseVisualStyleBackColor = true;
            chkPepperoni.CheckedChanged += checkBox2_CheckedChanged;
            // 
            // chkQueso
            // 
            chkQueso.AutoSize = true;
            chkQueso.ForeColor = SystemColors.ControlText;
            chkQueso.Location = new Point(31, 36);
            chkQueso.Name = "chkQueso";
            chkQueso.Size = new Size(98, 21);
            chkQueso.TabIndex = 0;
            chkQueso.Text = "Queso Extra";
            chkQueso.UseVisualStyleBackColor = true;
            chkQueso.CheckedChanged += chkQueso_CheckedChanged;
            // 
            // grpEntrega
            // 
            grpEntrega.Controls.Add(rbLocal);
            grpEntrega.Controls.Add(rbDomicilio);
            grpEntrega.Controls.Add(rbLlevar);
            grpEntrega.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            grpEntrega.ForeColor = Color.Teal;
            grpEntrega.Location = new Point(538, 223);
            grpEntrega.Name = "grpEntrega";
            grpEntrega.Size = new Size(249, 133);
            grpEntrega.TabIndex = 3;
            grpEntrega.TabStop = false;
            grpEntrega.Text = "Entrega";
            // 
            // rbLocal
            // 
            rbLocal.AutoSize = true;
            rbLocal.ForeColor = SystemColors.ControlText;
            rbLocal.Location = new Point(27, 90);
            rbLocal.Name = "rbLocal";
            rbLocal.Size = new Size(85, 21);
            rbLocal.TabIndex = 5;
            rbLocal.TabStop = true;
            rbLocal.Text = "En el local";
            rbLocal.UseVisualStyleBackColor = true;
            rbLocal.CheckedChanged += rbLocal_CheckedChanged;
            // 
            // rbDomicilio
            // 
            rbDomicilio.AutoSize = true;
            rbDomicilio.ForeColor = SystemColors.ControlText;
            rbDomicilio.Location = new Point(27, 63);
            rbDomicilio.Name = "rbDomicilio";
            rbDomicilio.Size = new Size(91, 21);
            rbDomicilio.TabIndex = 2;
            rbDomicilio.TabStop = true;
            rbDomicilio.Text = "A domicilio";
            rbDomicilio.UseVisualStyleBackColor = true;
            rbDomicilio.CheckedChanged += rbDomicilio_CheckedChanged;
            // 
            // rbLlevar
            // 
            rbLlevar.AutoSize = true;
            rbLlevar.ForeColor = SystemColors.ControlText;
            rbLlevar.Location = new Point(27, 36);
            rbLlevar.Name = "rbLlevar";
            rbLlevar.Size = new Size(87, 21);
            rbLlevar.TabIndex = 1;
            rbLlevar.TabStop = true;
            rbLlevar.Text = "Para llevar";
            rbLlevar.UseVisualStyleBackColor = true;
            rbLlevar.CheckedChanged += rbLlevar_CheckedChanged;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(nudCantidad);
            groupBox1.Controls.Add(txtTelefono);
            groupBox1.Controls.Add(txtNombre);
            groupBox1.Controls.Add(lblTituloCantidad);
            groupBox1.Controls.Add(lblTituloTelefono);
            groupBox1.Controls.Add(lblTituloNombre);
            groupBox1.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            groupBox1.ForeColor = Color.Teal;
            groupBox1.Location = new Point(13, 103);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(774, 114);
            groupBox1.TabIndex = 4;
            groupBox1.TabStop = false;
            groupBox1.Text = "Datos del pedido";
            // 
            // nudCantidad
            // 
            nudCantidad.Location = new Point(552, 64);
            nudCantidad.Name = "nudCantidad";
            nudCantidad.Size = new Size(85, 25);
            nudCantidad.TabIndex = 5;
            nudCantidad.ValueChanged += numericUpDown1_ValueChanged;
            // 
            // txtTelefono
            // 
            txtTelefono.Location = new Point(156, 66);
            txtTelefono.Name = "txtTelefono";
            txtTelefono.Size = new Size(205, 25);
            txtTelefono.TabIndex = 4;
            txtTelefono.TextChanged += txtTelefono_TextChanged;
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(156, 29);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(591, 25);
            txtNombre.TabIndex = 3;
            txtNombre.TextChanged += txtNombre_TextChanged;
            // 
            // lblTituloCantidad
            // 
            lblTituloCantidad.AutoSize = true;
            lblTituloCantidad.ForeColor = SystemColors.ControlText;
            lblTituloCantidad.Location = new Point(483, 66);
            lblTituloCantidad.Name = "lblTituloCantidad";
            lblTituloCantidad.Size = new Size(63, 17);
            lblTituloCantidad.TabIndex = 2;
            lblTituloCantidad.Text = "Cantidad:";
            // 
            // lblTituloTelefono
            // 
            lblTituloTelefono.AutoSize = true;
            lblTituloTelefono.ForeColor = SystemColors.ControlText;
            lblTituloTelefono.Location = new Point(21, 66);
            lblTituloTelefono.Name = "lblTituloTelefono";
            lblTituloTelefono.Size = new Size(61, 17);
            lblTituloTelefono.TabIndex = 1;
            lblTituloTelefono.Text = "Teléfono:";
            lblTituloTelefono.Click += lblTituloTelefono_Click;
            // 
            // lblTituloNombre
            // 
            lblTituloNombre.AutoSize = true;
            lblTituloNombre.ForeColor = SystemColors.ControlText;
            lblTituloNombre.Location = new Point(21, 32);
            lblTituloNombre.Name = "lblTituloNombre";
            lblTituloNombre.Size = new Size(119, 17);
            lblTituloNombre.TabIndex = 0;
            lblTituloNombre.Text = "Nombre completo:";
            lblTituloNombre.Click += lblTituloNombre_Click;
            // 
            // pnlResumen
            // 
            pnlResumen.BackColor = Color.MediumAquamarine;
            pnlResumen.BorderStyle = BorderStyle.FixedSingle;
            pnlResumen.Controls.Add(lblRecargo);
            pnlResumen.Controls.Add(lblDescuento);
            pnlResumen.Controls.Add(lblSubtotal);
            pnlResumen.Controls.Add(lblTotal);
            pnlResumen.Controls.Add(lblTituloRecargo);
            pnlResumen.Controls.Add(lblTituloDescuento);
            pnlResumen.Controls.Add(lblTituloSubtotal);
            pnlResumen.Location = new Point(14, 373);
            pnlResumen.Name = "pnlResumen";
            pnlResumen.Size = new Size(774, 134);
            pnlResumen.TabIndex = 5;
            // 
            // lblRecargo
            // 
            lblRecargo.BorderStyle = BorderStyle.FixedSingle;
            lblRecargo.Location = new Point(154, 63);
            lblRecargo.Name = "lblRecargo";
            lblRecargo.Size = new Size(125, 15);
            lblRecargo.TabIndex = 6;
            // 
            // lblDescuento
            // 
            lblDescuento.BorderStyle = BorderStyle.FixedSingle;
            lblDescuento.Location = new Point(154, 38);
            lblDescuento.Name = "lblDescuento";
            lblDescuento.Size = new Size(125, 15);
            lblDescuento.TabIndex = 5;
            // 
            // lblSubtotal
            // 
            lblSubtotal.BorderStyle = BorderStyle.FixedSingle;
            lblSubtotal.Location = new Point(154, 12);
            lblSubtotal.Name = "lblSubtotal";
            lblSubtotal.Size = new Size(125, 15);
            lblSubtotal.TabIndex = 4;
            // 
            // lblTotal
            // 
            lblTotal.AutoSize = true;
            lblTotal.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTotal.ForeColor = Color.Teal;
            lblTotal.Location = new Point(30, 86);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(180, 30);
            lblTotal.TabIndex = 3;
            lblTotal.Text = "TOTAL A PAGAR:";
            // 
            // lblTituloRecargo
            // 
            lblTituloRecargo.AutoSize = true;
            lblTituloRecargo.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTituloRecargo.Location = new Point(31, 61);
            lblTituloRecargo.Name = "lblTituloRecargo";
            lblTituloRecargo.Size = new Size(60, 17);
            lblTituloRecargo.TabIndex = 2;
            lblTituloRecargo.Text = "Recargo:";
            // 
            // lblTituloDescuento
            // 
            lblTituloDescuento.AutoSize = true;
            lblTituloDescuento.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTituloDescuento.Location = new Point(31, 36);
            lblTituloDescuento.Name = "lblTituloDescuento";
            lblTituloDescuento.Size = new Size(72, 17);
            lblTituloDescuento.TabIndex = 1;
            lblTituloDescuento.Text = "Descuento:";
            // 
            // lblTituloSubtotal
            // 
            lblTituloSubtotal.AutoSize = true;
            lblTituloSubtotal.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTituloSubtotal.Location = new Point(30, 12);
            lblTituloSubtotal.Name = "lblTituloSubtotal";
            lblTituloSubtotal.Size = new Size(59, 17);
            lblTituloSubtotal.TabIndex = 0;
            lblTituloSubtotal.Text = "Subtotal:";
            // 
            // pnlBotones
            // 
            pnlBotones.BackColor = Color.LightGreen;
            pnlBotones.Controls.Add(btnSalir);
            pnlBotones.Controls.Add(btnLimpiar);
            pnlBotones.Controls.Add(btnCalcular);
            pnlBotones.Location = new Point(17, 513);
            pnlBotones.Name = "pnlBotones";
            pnlBotones.Size = new Size(764, 68);
            pnlBotones.TabIndex = 6;
            // 
            // btnSalir
            // 
            btnSalir.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnSalir.Location = new Point(440, 12);
            btnSalir.Name = "btnSalir";
            btnSalir.Size = new Size(152, 41);
            btnSalir.TabIndex = 2;
            btnSalir.Text = "Salir";
            btnSalir.UseVisualStyleBackColor = true;
            btnSalir.Click += btnSalir_Click;
            // 
            // btnLimpiar
            // 
            btnLimpiar.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnLimpiar.Location = new Point(257, 12);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(152, 41);
            btnLimpiar.TabIndex = 1;
            btnLimpiar.Text = "Limpiar";
            btnLimpiar.UseVisualStyleBackColor = true;
            btnLimpiar.Click += btnLimpiar_Click;
            // 
            // btnCalcular
            // 
            btnCalcular.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnCalcular.ForeColor = SystemColors.ControlText;
            btnCalcular.Location = new Point(65, 12);
            btnCalcular.Name = "btnCalcular";
            btnCalcular.Size = new Size(152, 41);
            btnCalcular.TabIndex = 0;
            btnCalcular.Text = "Calcular";
            btnCalcular.UseVisualStyleBackColor = true;
            btnCalcular.Click += btnCalcular_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 583);
            Controls.Add(pnlBotones);
            Controls.Add(pnlResumen);
            Controls.Add(groupBox1);
            Controls.Add(grpEntrega);
            Controls.Add(grpExtras);
            Controls.Add(grpTamaño);
            Controls.Add(pnlEncabezado);
            Name = "Form1";
            Text = "FORMULARIO PIZZERÍA LA TOSCANA";
            Load += Form1_Load;
            pnlEncabezado.ResumeLayout(false);
            pnlEncabezado.PerformLayout();
            grpTamaño.ResumeLayout(false);
            grpTamaño.PerformLayout();
            grpExtras.ResumeLayout(false);
            grpExtras.PerformLayout();
            grpEntrega.ResumeLayout(false);
            grpEntrega.PerformLayout();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudCantidad).EndInit();
            pnlResumen.ResumeLayout(false);
            pnlResumen.PerformLayout();
            pnlBotones.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlEncabezado;
        private Label lblTitulo;
        private Label lblSubtitulo;
        private GroupBox grpTamaño;
        private GroupBox grpExtras;
        private GroupBox grpEntrega;
        private GroupBox groupBox1;
        private TextBox txtTelefono;
        private TextBox txtNombre;
        private Label lblTituloCantidad;
        private Label lblTituloTelefono;
        private Label lblTituloNombre;
        private NumericUpDown nudCantidad;
        private CheckBox chkVegetales;
        private CheckBox chkPepperoni;
        private CheckBox chkQueso;
        private RadioButton rbFamiliar;
        private RadioButton rbMediana;
        private RadioButton rbPersonal;
        private RadioButton rbLocal;
        private RadioButton rbDomicilio;
        private RadioButton rbLlevar;
        private Panel pnlResumen;
        private Label lblTituloRecargo;
        private Label lblTituloDescuento;
        private Label lblTituloSubtotal;
        private Panel pnlBotones;
        private Button btnLimpiar;
        private Button btnCalcular;
        private Button btnSalir;
        private Label lblTotal;
        private Label lblRecargo;
        private Label lblDescuento;
        private Label lblSubtotal;
    }
}
