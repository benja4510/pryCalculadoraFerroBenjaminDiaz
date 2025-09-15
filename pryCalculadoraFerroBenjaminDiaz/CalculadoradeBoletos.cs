using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace pryCalculadoraFerroBenjaminDiaz
{
    public partial class frmCalculadoradeBoletos : Form
    {
        public frmCalculadoradeBoletos()
        {
            InitializeComponent();
        }

        private void txtDistancia_TextChanged(object sender, EventArgs e)
        {
            // Habilitar o deshabilitar botones según el contenido del TextBox
            if (txtDistancia.Text != "")
            {
                btnCalcular.Enabled = true;
                nudDias.Enabled = true;
                btnLimpiar.Enabled = true;
            }
            else
            {
                btnCalcular.Enabled = false;
                nudDias.Enabled = false;
                btnLimpiar.Enabled = false;
            }
        }

        private void lblDistancia_Click(object sender, EventArgs e)
        {

        }

        private void btnCalcular_Click(object sender, EventArgs e)
        {   
            //Variables 
            double distancia = double.Parse(txtDistancia.Text);
            int dias = (int)nudDias.Value;

            //Validaciones  
            if (distancia <= 0)
            {
                MessageBox.Show("La distancia debe ser mayor a 0 km.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            //Calcular precio base
            double distanciaTotal = distancia * 2; // ida y vuelta
            double precio = distanciaTotal * 5; // 5 pesos por km

            //Aplicar descuentos
            if (distancia >= 100 && dias >= 7)
            {
                precio *= 0.5; // 50% de descuento
            }

            //Mostrar resultado y limpiar
            MessageBox.Show($"El precio del boleto ida y vuelta es: ${precio} pesos", "Resultado", MessageBoxButtons.OK, MessageBoxIcon.Information);
            txtDistancia.Clear();
            nudDias.Value = 1;


        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            txtDistancia.Clear();
            nudDias.Value = 1;
        }

        private void frmCalculadoradeBoletos_Load(object sender, EventArgs e)
        {
            btnCalcular.Enabled = false;
            nudDias.Enabled = false;
            btnLimpiar.Enabled = false;
        }
    }
}
