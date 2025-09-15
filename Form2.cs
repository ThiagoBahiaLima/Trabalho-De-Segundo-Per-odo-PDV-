using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace acabe_comigo_imediatamente_plus
{
    public partial class TelaDeErro : Form
    {
        public TelaDeErro(string mensagemErro,string titulo)
        {
            InitializeComponent();
            lbErro.Text = mensagemErro;
            this.Text = titulo;

        }

        private void TelaDeErro_Load(object sender, EventArgs e)
        {

        }

        private void btnErro_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
