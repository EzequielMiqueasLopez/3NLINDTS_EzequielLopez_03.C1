using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _3NLINDTS_EzequielLopez_03.C1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnConvertir_Click(object sender, EventArgs e)
        {

            try
            {
                double valor = double.Parse(txtValor.Text);

                // Obtener selección de los ComboBox
                string de = comboDe.SelectedItem?.ToString();
                string a = comboA.SelectedItem?.ToString();

                if (string.IsNullOrEmpty(de) || string.IsNullOrEmpty(a))
                {
                    MessageBox.Show("Selecciona las unidades de conversión.");
                    return;
                }

                if (de == a)
                {
                    lblResultado.Text = $"{valor} {de} = {valor} {a}";
                    return;
                }

                double resultado = ConvertirTemperatura(valor, de, a);

                lblResultado.Text = $"{valor} {de} = {resultado:F2} {a}";
            }
            catch
            {
                MessageBox.Show("Por favor ingresa un número válido.");
            }

        }

        private double ConvertirTemperatura(double valor, string de, string a)
        {
            double celsius;

            // Primero a Celsius
            if (de == "Celsius")
                celsius = valor;
            else if (de == "Fahrenheit")
                celsius = (valor - 32) * 5 / 9;
            else // Kelvin
                celsius = valor - 273.15;

            // Ahora del Celsius a la unidad destino
            if (a == "Celsius")
                return celsius;
            else if (a == "Fahrenheit")
                return (celsius * 9 / 5) + 32;
            else // Kelvin
                return celsius + 273.15;
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            txtValor.Clear();
            lblResultado.Text = "";
            comboDe.SelectedIndex = -1;
            comboA.SelectedIndex = -1;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            comboDe.Items.Add("Celsius");
            comboDe.Items.Add("Fahrenheit");
            comboDe.Items.Add("Kelvin");

            comboA.Items.Add("Celsius");
            comboA.Items.Add("Fahrenheit");
            comboA.Items.Add("Kelvin");
        }
    }
}
