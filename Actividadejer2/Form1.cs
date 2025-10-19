using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Actividadejer2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            btnsuma.Click += btnsuma_Click;
            btnresta.Click += btnresta_Click;
            btnmulti.Click += btnmulti_Click;
            btndivision.Click += btndivision_Click;
            btnraiz.Click += btnraiz_Click;
        }

        private void numericUpDown1_ValueChanged(object sender, EventArgs e)
        {

        }

        private void btnsuma_Click(object sender, EventArgs e)
        {
            double num1 = (double)numericUpDown1.Value;
            double num2 = (double)numericUpDown2.Value;
            double resultado = num1 + num2;
            MessageBox.Show("El resultado de la suma es: " + resultado.ToString());

        }

        private void btnresta_Click(object sender, EventArgs e)
        {
            double num1 = (double)numericUpDown1.Value;
            double num2 = (double)numericUpDown2.Value;
            double resultado = num1 - num2;
            MessageBox.Show("El resultado de la resta es: " + resultado.ToString());
        }

        private void btnmulti_Click(object sender, EventArgs e)
        {
            double num1 = (double)numericUpDown1.Value;
            double num2 = (double)numericUpDown2.Value;
            double resultado = num1 * num2;
            MessageBox.Show("El resultado de la multiplicación es: " + resultado.ToString());
        }

        private void btndivision_Click(object sender, EventArgs e)
        {
            double num1 = (double)numericUpDown1.Value;
            double num2 = (double)numericUpDown2.Value;
            
            if (num2 != 0)
            {
                double resultado = num1 / num2;
                MessageBox.Show("El resultado de la división es: " + resultado.ToString());
            }
            else
            {
                MessageBox.Show("Error: No se puede dividir entre cero.");
            }
        }

        private void btnraiz_Click(object sender, EventArgs e)
        {
            double num1 = (double)numericUpDown1.Value;

            if (num1 < 0)
            {
                MessageBox.Show("Error: No se puede calcular la raíz cuadrada de un número negativo.");
            }
            else
            {
                double resultado = Math.Sqrt(num1);
                MessageBox.Show("El resultado de la raíz cuadrada es: " + resultado.ToString());
            }
        }
    }
}
