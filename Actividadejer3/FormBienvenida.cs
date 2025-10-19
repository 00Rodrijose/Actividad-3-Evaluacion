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
    public partial class FormBienvenida : Form
    {
        string nombreUsuario;

        public FormBienvenida(string usuario)
        {
            InitializeComponent();
            nombreUsuario = usuario;
        }

        private void FormBienvenida_Load(object sender, EventArgs e)
        {
            label1.Text = "¡Bienvenido, " + nombreUsuario + "!";
        }

        private void btnCerrarSesion_Click(object sender, EventArgs e)
        {
            
            Form1 login = new Form1();
            login.Show();
            this.Close();
        }
    }
}
