using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.ConstrainedExecution;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ProgressBar;

namespace Actividadejer1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            cbguia.Items.Add("40");
            cbguia.Items.Add("20");

            cblectura.Items.Add("20");
            cblectura.Items.Add("0");

            cbguia.SelectedIndex = 0;
            cblectura.SelectedIndex = 0;

            cbguia.SelectedIndexChanged += cbguia_SelectedIndexChanged;
            btncalcular.Click += btncalcular_Click;
            btncontacto.Click += btncontacto_Click;
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void cbguia_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbguia.SelectedItem.ToString() == "40")
            {
                textBox4.Enabled = true;
                cblectura.SelectedItem = "0";
                cblectura.Enabled = false;
            }
            else
            {
                textBox4.Enabled = true;
                cblectura.SelectedItem = "20";
                cblectura.Enabled = true;
            }
        }

        private void btncalcular_Click(object sender, EventArgs e)
        {
            try
            {
                string nombre = textBox1.Text;
                double Parcial = Double.Parse(textBox2.Text);
                double guia = Double.Parse(textBox3.Text);
                double lectura = textBox4.Enabled ? double.Parse(textBox4.Text) : 0;

                double porparcial = 0.6;
                double porguia = double.Parse(cbguia.SelectedItem.ToString()) / 100;
                double porlectura = double.Parse(cblectura.SelectedItem.ToString()) / 100;

                double promedio = (Parcial * porparcial) + (guia * porguia) + (lectura * porlectura);
                string resultado = promedio >= 6 ? "Aprobado" : "Reprobado";

                MessageBox.Show($"Alumno: {nombre}\nPromedio: {promedio:F2}\nResultado: {resultado}",
                                 "Resultado", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch
            {
                 MessageBox.Show("Por Favor Ingrese valores validos en todas las casillas","Error",
                     MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btncontacto_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Desarrollado por: Rodrigo Jose Escalante Orellana.\nCarnet: 27-0255-2023",
                "Contacto",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
