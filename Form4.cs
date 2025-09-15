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
    public partial class ProdutoManual : Form
    {
        SCG telaP;
        public ProdutoManual(SCG telaP)
        {
            InitializeComponent();
            this.telaP = telaP;
        }

        private void ProdutoManual_Load(object sender, EventArgs e)
        {

        }

        private void ProdutoManual_KeyUp(object sender, KeyEventArgs e)
        {

        }

        private void ProdutoManual_KeyDown(object sender, KeyEventArgs e)
        {

        }

        private void txtQuantidade_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                telaP.ProdutoManual(txtID.Text, txtNome.Text, txtPreco.Text, txtQuantidade.Text);
                this.Close();
            }
        }

        private void txtID_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                txtNome.Focus();
                e.SuppressKeyPress = true;
            }
        }

        private void txtPreco_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                txtQuantidade.Focus();
                e.SuppressKeyPress = true;
            }
        }

        private void txtNome_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                txtPreco.Focus();
                e.SuppressKeyPress = true;
            }
        }
    }
}
