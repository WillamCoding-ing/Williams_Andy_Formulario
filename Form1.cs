namespace Formulario_Paneles
{
    public partial class Form1 : Form
    {
        const decimal Tamaño_Personal = 250m;
        const decimal Tamaño_Mediana = 450m;
        const decimal Tamaño_Familiar = 700m;

        const decimal queso = 80m;
        const decimal pepperoni = 100m;
        const decimal vegetales = 60m;
        const decimal descuento = 0.05m;
        const decimal domicilio = 150m;


        public Form1()
        {
            InitializeComponent();
        }

        private void txtNombre_TextChanged(object sender, EventArgs e)
        {

        }

        private void numericUpDown1_ValueChanged(object sender, EventArgs e)
        {

        }

        private void checkBox2_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {
        if (rbFamiliar.Checked) grpExtras.Enabled = true;
        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {
        if (rbMediana.Checked) grpExtras.Enabled = true;
        }

        private void chkQueso_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void chkVegetales_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void txtTelefono_TextChanged(object sender, EventArgs e)
        {

        }

        private void lblTituloNombre_Click(object sender, EventArgs e)
        {

        }

        private void lblTituloTelefono_Click(object sender, EventArgs e)
        {

        }

        private void rbPersonal_CheckedChanged(object sender, EventArgs e)
        {
        if (rbPersonal.Checked) grpExtras.Enabled = true;
        }

        private void rbLlevar_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void rbLocal_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void rbDomicilio_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void btnCalcular_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                MessageBox.Show("Por favor, ingrese un nombre en el campo!!!");
                txtNombre.Focus();
                return;
            }
            if (string.IsNullOrWhiteSpace(txtTelefono.Text))
            {
                MessageBox.Show("Por favor, ingrese un numero de telefono en el campo!!!");
                txtTelefono.Focus();
                return;
            }

            if (!rbPersonal.Checked && !rbMediana.Checked && !rbFamiliar.Checked)
            {
                MessageBox.Show("Por favor, seleccione un tamaño de pizza!!", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!rbLlevar.Checked && !rbDomicilio.Checked && !rbLocal.Checked)
            {
                MessageBox.Show("Por favor, seleccione un tipo de entrega!!", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            decimal tamaño = 0m;
            if (rbPersonal.Checked)
            {
                tamaño = Tamaño_Personal;
            }
            else if (rbMediana.Checked)
            {
                tamaño = Tamaño_Mediana;
            }
            else if (rbFamiliar.Checked)
            {
                tamaño = Tamaño_Familiar;
            }

            decimal Extras = 0m;
            if (chkQueso.Checked)
            {
                Extras += queso;
            }
            if (chkVegetales.Checked)
            {
                Extras += vegetales;
            }
            if (chkPepperoni.Checked)
            {
                Extras += pepperoni;
            }

        int cantidad = (int)nudCantidad.Value;
        decimal subtotal = (tamaño + Extras) * cantidad;

        decimal descuentoAplicado = 0m;
        decimal recargoAplicado = 0m;


            if (rbLlevar.Checked)
            {
                descuentoAplicado = subtotal * descuento;
            }
            else if (rbDomicilio.Checked)
            {
                recargoAplicado = domicilio;
            }


            decimal total = subtotal - descuentoAplicado + recargoAplicado;

            lblSubtotal.Text = $"RD$ {subtotal:N2}";
            lblDescuento.Text = $"RD$ {descuentoAplicado:N2}";
            lblRecargo.Text = $"RD$ {recargoAplicado:N2}";
            lblTotal.Text = $"TOTAL A PAGAR: RD$ {total:N2}";

            pnlResumen.Visible = true;

        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            txtNombre.Clear();
            txtTelefono.Clear();
            nudCantidad.Value = 1;

            rbPersonal.Checked = false;
            rbMediana.Checked = false;
            rbFamiliar.Checked = false;

            chkQueso.Checked = false;
            chkPepperoni.Checked = false;
            chkVegetales.Checked = false;
            grpExtras.Enabled = false;

            rbLlevar.Checked = false;
            rbDomicilio.Checked = false;
            rbLocal.Checked = false;

            pnlResumen.Visible = false;
            txtNombre.Focus();
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            DialogResult respuesta = MessageBox.Show(
                    "¿Está seguro de que desea salir de la aplicación?",
                    "Confirmar salida",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

            if (respuesta == DialogResult.Yes)
            {
                Close();
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            nudCantidad.Minimum = 1;
            nudCantidad.Maximum = 20;
            nudCantidad.Value = 1;

            grpExtras.Enabled = false;
            pnlResumen.Visible = false;
            rbPersonal.Checked = false;
            rbMediana.Checked = false;
            rbFamiliar.Checked = false;
        }
    }
}
