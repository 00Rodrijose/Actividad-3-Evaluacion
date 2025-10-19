using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Actividadejer3
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            this.Text = "Rodrigo Escalante | 202201234";
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            errorProvider1.Clear();

            
            if (string.IsNullOrWhiteSpace(textBox1.Text))
            {
                errorProvider1.SetError(textBox1, "Debe colocar su usuario");
                return;
            }

            if (string.IsNullOrWhiteSpace(textBox2.Text))
            {
                errorProvider1.SetError(textBox2, "Debe colocar su contraseña");
                return;
            }

            string usuario = "Rodrigo Escalante";
            string contrasena = "27-0255-2023";

            if (textBox1.Text == usuario && textBox2.Text == contrasena)
            {
                FormBienvenida bienvenida = new FormBienvenida(usuario);
                bienvenida.Show();

                

            }
            else
            {
                MessageBox.Show("Usuario o contraseña incorrectos",
                                "Acceso denegado",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error);
            }


        }
    }
}
