using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EntornosDesarrollo2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnCalcular_Click(object sender, EventArgs e)
        {
            string textoTelegrama;
            char tipoTelegrama = 'o';   // Por defecto, ordinario
            int numPalabras = 0;
            double coste = 0;

            // Leo el telegrama
            textoTelegrama = txtTelegrama.Text;

            // telegrama urgente?
            if (chkUrgente.Checked)
            {
                tipoTelegrama = 'u';
            }

            // Obtengo el número de palabras que forma el telegrama
            if (!string.IsNullOrWhiteSpace(textoTelegrama))
            {
                // Cuenta palabras separadas por espacios / saltos de línea
                numPalabras = textoTelegrama
                    .Split(new char[] { ' ', '\t', '\n', '\r' },
                           StringSplitOptions.RemoveEmptyEntries)
                    .Length;
            }

            // Si el telegrama es ordinario
            if (tipoTelegrama == 'o')
            {
                if (numPalabras <= 10)
                {
                    coste = 2.5;
                }
                else
                {
                    // Mantengo tu fórmula original
                    coste = 0.5 * numPalabras;
                }
            }
            // Si el telegrama es urgente
            else if (tipoTelegrama == 'u')
            {
                if (numPalabras <= 10)
                {
                    coste = 5;
                }
                else
                {
                    coste = 5 + 0.75 * (numPalabras - 10);
                }
            }

            txtPrecio.Text = coste.ToString() + " euros";
        }
    }
}
