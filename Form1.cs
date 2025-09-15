using AxWMPLib;
using QRCoder;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace acabe_comigo_imediatamente_plus
{
    
    struct prod
    {
        public string Nome;
        public decimal Preco;

        public prod(string Nome,decimal Preco)
        {
            this.Nome = Nome;
            this.Preco = Preco;
        }
    }


    public partial class SCG : Form
    {
        private long IDM;
        private string nomeM;
        private decimal precoM;
        private long QuantM;

        Carrinho carrinho = new Carrinho();
        Dictionary<long, prod> ProdutosCadastrados = new Dictionary<long, prod>();
        public SCG()
        {
            InitializeComponent();
            foreach (Control ctrl in this.Controls)
            {
                ctrl.Visible = false;
            }
            txtInserirID.Enabled = false;
            lbCopyRight.Show();
            pnlMenuInicial.Show();
            
            string caminhoArquivo = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "ProdutosCadastrados.txt"); 

            try
            {
                using (StreamReader sr = new StreamReader(caminhoArquivo))
                {
                    string linha;
                    while ((linha = sr.ReadLine()) != null)
                    {
                        string[] compLinha = linha.Split(';');
                        long id = Convert.ToInt64(compLinha[0]);
                        string nome = compLinha[1];
                        decimal preco = Convert.ToDecimal(compLinha[2]);

                        ProdutosCadastrados.Add(id,new prod(nome,preco));
                    }
                }
            }
            catch (Exception e)
            {
                TelaDeErro erro = new TelaDeErro(e.Message,"Erro");
                erro.ShowDialog();
            }
        }

        public void setID(string id)
        {
            ValidarIDFunc.Text = id;
        }

        private void IniciarVenda_Click(object sender, EventArgs e)
        {
            pnlMenuInicial.Hide();
            
            pnlMenuVenda.Show();
            
            btnSairGerente.Hide();
            
            cbRemoverProd.Hide();
            
            btnCancelar.Hide();
            
            btnProdManual.Hide();
            
            btnGerente.Show();
            
            txtInserirID.Show();
            
            txtInserirID.Enabled = true;

            btnLimparCarrinho.Hide();

            txtInserirID.Focus();
        }
        private void EncerrarPrograma_Click(object sender, EventArgs e)
        {
            VideoPlayer.Visible = true;
            VideoPlayer.URL = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "OBRIGADO.mp4");
            VideoPlayer.Ctlcontrols.play();
            VideoPlayer.PlayStateChange += VideoPlayer_PlayStateChange;
        }

        private void CopyRight_Load(object sender, EventArgs e)
        {
            
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void MenuInicial_Enter(object sender, EventArgs e)
        {

        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            carrinho.LimparCarrinho();
            pnlMenuInicial.Show();
            pnlMenuVenda.Hide();
            txtCarrinho.Clear();
            txtTotal.Clear();
        }

        private void txtInserirID_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                string[] inputs = txtInserirID.Text.Split('*');

                if (!cbRemoverProd.Checked)
                {
                    try
                    {
                        if (inputs.Length == 1)
                        {
                            try
                            {
                                long id = Convert.ToInt64(inputs[0]);
                                if (ProdutosCadastrados.ContainsKey(id))
                                {

                                    Produto prod = new Produto(id, ProdutosCadastrados[id].Nome, ProdutosCadastrados[id].Preco);
                                    carrinho.AddProduto(prod);
                                }
                                else
                                {
                                    throw new Exception("ID não cadastrado");
                                }
                            }
                            catch (Exception ex)
                            {
                                TelaDeErro erro = new TelaDeErro(ex.Message, "Erro");
                                erro.ShowDialog();
                            }
                        }
                        else if (inputs.Length == 2)
                        {
                            try
                            {
                                long quant = Convert.ToInt64(inputs[0]);
                                long id = Convert.ToInt64(inputs[1]);
                                if (ProdutosCadastrados.ContainsKey(id))
                                {

                                    Produto prod = new Produto(id, ProdutosCadastrados[id].Nome, ProdutosCadastrados[id].Preco);
                                    carrinho.AddProduto(quant, prod);
                                }
                                else
                                {
                                    throw new Exception("ID não cadastrado");
                                }
                            }
                            catch (Exception ex)
                            {
                                TelaDeErro erro = new TelaDeErro(ex.Message, "Erro");
                                erro.ShowDialog();
                            }
                        }
                        else
                        {
                            throw new Exception("Há exceço de parâmetros");
                        }
                    }
                    catch (Exception ex)
                    {
                        TelaDeErro erro = new TelaDeErro(ex.Message, "Erro");
                        erro.ShowDialog();
                    }
                }
                else
                {
                    try
                    {
                        if (inputs.Length == 1)
                        {
                            try
                            {
                                long id = Convert.ToInt64(inputs[0]);
                                if (ProdutosCadastrados.ContainsKey(id))
                                {
                                    carrinho.RemoverProduto(id);
                                }
                            }
                            catch (Exception ex)
                            {
                                TelaDeErro erro = new TelaDeErro(ex.Message, "Erro");
                                erro.ShowDialog();
                            }
                        }
                        else if (inputs.Length == 2)
                        {
                            try
                            {
                                long quant = Convert.ToInt64(inputs[0]);
                                long id = Convert.ToInt64(inputs[1]);
                                if (ProdutosCadastrados.ContainsKey(id))
                                {


                                    carrinho.RemoverProduto(quant, id);
                                }
                            }
                            catch (Exception ex)
                            {
                                TelaDeErro erro = new TelaDeErro(ex.Message, "Erro");
                                erro.ShowDialog();
                            }
                        }
                        else
                        {
                            throw new Exception("Há exceço de parâmetros");
                        }
                    }
                    catch (Exception ex)
                    {
                        TelaDeErro erro = new TelaDeErro(ex.Message, "Erro");
                        erro.ShowDialog();
                    }
                }

                List<ItemCarrinho> lista = carrinho.PegarLista();
                
                txtCarrinho.Clear();
                
                foreach(ItemCarrinho item in lista)
                {
                    txtCarrinho.Text += $"{item.produto.ID}\r\n{item.produto.nome} - Quantidade: {item.Quant} - Subtotal: {item.totalIndividual:C}\r\n\r\n";
                }

                txtTotal.Text = $"{carrinho.CalcularTotal():C}";

                txtInserirID.Clear();
            }

            
        }


        private void btnGerente_Click(object sender, EventArgs e)
        {
            IDFuncionario telaGerente = new IDFuncionario(this);
            telaGerente.ShowDialog();
        }

        private void ValidarIDFunc_TextChanged(object sender, EventArgs e)
        {
            if (ValidarIDFunc.Text != "") {
                if (ValidarIDFunc.Text == "69420")
                {
                    btnSairGerente.Show();
                    cbRemoverProd.Show();
                    btnGerente.Hide();
                    btnLimparCarrinho.Show();
                    btnCancelar.Show();
                    btnProdManual.Show();
                    ValidarIDFunc.Text = "";
                }
                else
                {
                    TelaDeErro erro = new TelaDeErro("Acesso negado", "Autenticação");
                    erro.ShowDialog();
                }
            }
        }

        private void btnSairGerente_Click(object sender, EventArgs e)
        {
            btnSairGerente.Hide();
            cbRemoverProd.Checked = false;
            cbRemoverProd.Hide();
            btnGerente.Show();
            btnCancelar.Hide();
            btnLimparCarrinho.Hide();
            btnProdManual.Hide();
        }

        private void btnLimparCarrinho_Click(object sender, EventArgs e)
        {
            carrinho.LimparCarrinho();
            txtCarrinho.Clear();
            txtTotal.Clear();
        }

        private void txtInserirID_Leave(object sender, EventArgs e)
        {
            txtInserirID.Focus();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            TelaDeErro muchoTrampo = new TelaDeErro("O programador não sabe usar API","Erro, kapa kapa");
            muchoTrampo.ShowDialog();
            Bitmap Qrcode = PixDemo.GerarPixQRCode("Chave pix demo","Nome demo","Cidade demo",carrinho.CalcularTotal());
            Pagamento pag = new Pagamento(Qrcode);
            pag.ShowDialog();
            carrinho.LimparCarrinho();
            pnlMenuInicial.Show();
            pnlMenuVenda.Hide();
            txtCarrinho.Clear();
            txtTotal.Clear();

        }

        public void ProdutoManual(params string[] inputs)
        {
            try
            {
                IDM = Convert.ToInt64(inputs[0]);
                nomeM = inputs[1];
                precoM = Convert.ToDecimal(inputs[2]);
                QuantM = Convert.ToInt64(inputs[3]);
                ProdutosCadastrados.Add(IDM, new prod(nomeM, precoM));

                if (ProdutosCadastrados.ContainsKey(IDM))
                {
                    Produto prod = new Produto(IDM, ProdutosCadastrados[IDM].Nome, ProdutosCadastrados[IDM].Preco);
                    carrinho.AddProduto(QuantM, prod);
                }

                List<ItemCarrinho> lista = carrinho.PegarLista();

                txtCarrinho.Clear();

                foreach (ItemCarrinho item in lista)
                {
                    txtCarrinho.Text += $"{item.produto.ID}\r\n{item.produto.nome} - Quantidade: {item.Quant} - Subtotal: R${item.totalIndividual:C}\r\n\r\n";
                }

                txtTotal.Text = $"{carrinho.CalcularTotal():C}";

                txtInserirID.Clear();

            }
            catch (Exception ex)
            {
                TelaDeErro erro = new TelaDeErro(ex.Message,"Erro");
            }
        }

        private void btnProdManual_Click(object sender, EventArgs e)
        {
            ProdutoManual telaS = new ProdutoManual(this);
            telaS.ShowDialog();
        }

        private void VideoPlayer_PlayStateChange(object sender, _WMPOCXEvents_PlayStateChangeEvent e)
        {
            if(e.newState == 8)
            {
                Application.Exit();
            }
        }
    }

    public class Produto
    {
        public long ID { get; }
        public string nome { get; }
        public decimal preco { get; }

        public Produto(long ID, string nome, decimal preco)
        {
            this.ID = ID;
            this.nome = nome;
            this.preco = preco;
        }

    }

    public class ItemCarrinho
    {
        public Produto produto { get; }
        public long Quant { get; private set; }

        public ItemCarrinho(Produto produto, long Quant)
        {
            this.produto = produto;
            this.Quant = Quant;
        }

        public ItemCarrinho(Produto produto) : this(produto, 1) { }


        public void addQuant(long Quant)
        {
            this.Quant = this.Quant + Quant;
        }


        public void addQuant()
        {
            this.Quant = this.Quant + 1;
        }

        public void removerQuant(long Quant)
        {
            this.Quant = this.Quant - Quant;
        }

        public decimal totalIndividual
        {
            get
            {
                return produto.preco * Quant;
            }
        }
    }

    public class Carrinho
    {
        private List<ItemCarrinho> listaCompras = new List<ItemCarrinho>();

        public void AddProduto(long quant, Produto produto)
        {
            ItemCarrinho item = listaCompras.FirstOrDefault(x => x.produto.ID == produto.ID);
            if (item == null)
            {
                listaCompras.Add(new ItemCarrinho(produto, quant));
            }
            else
            {
                item.addQuant(quant);
            }
        }

        public void AddProduto(Produto produto)
        {
            ItemCarrinho item = listaCompras.FirstOrDefault(x => x.produto.ID == produto.ID);
            if (item == null)
            {
                listaCompras.Add(new ItemCarrinho(produto));
            }
            else
            {
                item.addQuant();
            }
        }

        public void RemoverProduto(long id)
        {
            listaCompras.RemoveAll(item => item.produto.ID == id);
        }

        public void RemoverProduto(long quant, long id)
        {
            ItemCarrinho item = listaCompras.FirstOrDefault(x => x.produto.ID == id);
            if (item == null)
            {
                throw new Exception("Não produto não encontrado no carrinho");
            }
            else
            {
                if (item.Quant - quant <= 0)
                {
                    listaCompras.RemoveAll(i => i.produto.ID == id);
                }
                else
                {
                    item.removerQuant(quant);
                }
            }
        }

        public void LimparCarrinho()
        {
            listaCompras.Clear();
        }

        public List<ItemCarrinho> PegarLista()
        {
            return listaCompras;
        }

        public void ListarIDs()
        {
            Console.WriteLine("Itens no carrinho:");
            foreach (ItemCarrinho item in listaCompras)
            {
                Console.Write($"{item.produto.nome} - Quantidade: {item.Quant} - {item.produto.preco:C}");
                Console.WriteLine($" - Subtotal: {item.totalIndividual:C}");
            }
        }

        public decimal CalcularTotal()
        {
            decimal soma = 0;

            foreach (ItemCarrinho item in listaCompras)
            {
                soma = soma + item.totalIndividual;
            }

            return soma;
        }
    }

    public class PixDemo
    {
        public static Bitmap GerarPixQRCode(string chavePix, string nome, string cidade, decimal valor)
        {
            string payload =
                $"00020126580014BR.GOV.BCB.PIX01{chavePix.Length:D2}{chavePix}" +
                $"520400005303986540{valor.ToString("0.00").Replace(",", "")}" +
                $"5802BR59{nome.Length:D2}{nome}" +
                $"60{cidade.Length:D2}{cidade}" +
                $"62070503***";

            QRCodeGenerator qrGenerator = new QRCodeGenerator();
            QRCodeData qrCodeData = qrGenerator.CreateQrCode(payload, QRCodeGenerator.ECCLevel.Q);
            QRCode qrCode = new QRCode(qrCodeData);
            Bitmap qrCodeImage = qrCode.GetGraphic(20);

            return qrCodeImage;
        }
    }
}
