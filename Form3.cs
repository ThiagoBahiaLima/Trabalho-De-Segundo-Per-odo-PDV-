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
    public partial class IDFuncionario : Form
    {
        SCG telaP;
        public IDFuncionario(SCG telaP)
        {
            InitializeComponent();
            this.telaP = telaP;
        }

        private void textBox1_KeyDown(object sender, KeyEventArgs e)
        {

        }

        private void IDFuncionario_Load(object sender, EventArgs e)
        {

        }

        private void txtIDFuncionario_KeyDown(object sender, KeyEventArgs e)
        {
            if(e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                telaP.setID(txtIDFuncionario.Text);
                this.Close();
            }

            
        }
    }
}
