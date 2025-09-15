namespace acabe_comigo_imediatamente_plus
{
    partial class SCG
    {
        /// <summary>
        /// Variável de designer necessária.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpar os recursos que estão sendo usados.
        /// </summary>
        /// <param name="disposing">true se for necessário descartar os recursos gerenciados; caso contrário, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código gerado pelo Windows Form Designer

        /// <summary>
        /// Método necessário para suporte ao Designer - não modifique 
        /// o conteúdo deste método com o editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(SCG));
            this.btnIniciarVenda = new System.Windows.Forms.Button();
            this.btnEncerrarPrograma = new System.Windows.Forms.Button();
            this.lbTextoDeContexto = new System.Windows.Forms.Label();
            this.lbCopyRight = new System.Windows.Forms.Label();
            this.txtCarrinho = new System.Windows.Forms.TextBox();
            this.txtTotal = new System.Windows.Forms.TextBox();
            this.lbTotal = new System.Windows.Forms.Label();
            this.txtInserirID = new System.Windows.Forms.TextBox();
            this.btnCancelar = new System.Windows.Forms.Button();
            this.btnGerente = new System.Windows.Forms.Button();
            this.pnlMenuInicial = new System.Windows.Forms.Panel();
            this.pnlMenuVenda = new System.Windows.Forms.Panel();
            this.VideoPlayer = new AxWMPLib.AxWindowsMediaPlayer();
            this.label1 = new System.Windows.Forms.Label();
            this.btnProdManual = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            this.btnLimparCarrinho = new System.Windows.Forms.Button();
            this.btnSairGerente = new System.Windows.Forms.Button();
            this.cbRemoverProd = new System.Windows.Forms.CheckBox();
            this.ValidarIDFunc = new System.Windows.Forms.Label();
            this.pnlMenuInicial.SuspendLayout();
            this.pnlMenuVenda.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.VideoPlayer)).BeginInit();
            this.SuspendLayout();
            // 
            // btnIniciarVenda
            // 
            this.btnIniciarVenda.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnIniciarVenda.Location = new System.Drawing.Point(41, 102);
            this.btnIniciarVenda.Name = "btnIniciarVenda";
            this.btnIniciarVenda.Size = new System.Drawing.Size(424, 57);
            this.btnIniciarVenda.TabIndex = 0;
            this.btnIniciarVenda.Text = "Iniciar nova venda";
            this.btnIniciarVenda.UseVisualStyleBackColor = true;
            this.btnIniciarVenda.Click += new System.EventHandler(this.IniciarVenda_Click);
            // 
            // btnEncerrarPrograma
            // 
            this.btnEncerrarPrograma.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnEncerrarPrograma.Location = new System.Drawing.Point(41, 183);
            this.btnEncerrarPrograma.Name = "btnEncerrarPrograma";
            this.btnEncerrarPrograma.Size = new System.Drawing.Size(424, 57);
            this.btnEncerrarPrograma.TabIndex = 1;
            this.btnEncerrarPrograma.Text = "Encerrar programa";
            this.btnEncerrarPrograma.UseVisualStyleBackColor = true;
            this.btnEncerrarPrograma.Click += new System.EventHandler(this.EncerrarPrograma_Click);
            // 
            // lbTextoDeContexto
            // 
            this.lbTextoDeContexto.AutoSize = true;
            this.lbTextoDeContexto.Font = new System.Drawing.Font("Microsoft Sans Serif", 25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbTextoDeContexto.Location = new System.Drawing.Point(86, 31);
            this.lbTextoDeContexto.Name = "lbTextoDeContexto";
            this.lbTextoDeContexto.Size = new System.Drawing.Size(338, 48);
            this.lbTextoDeContexto.TabIndex = 2;
            this.lbTextoDeContexto.Text = "Sistema de caixa";
            // 
            // lbCopyRight
            // 
            this.lbCopyRight.AutoSize = true;
            this.lbCopyRight.Location = new System.Drawing.Point(2, 431);
            this.lbCopyRight.Name = "lbCopyRight";
            this.lbCopyRight.Size = new System.Drawing.Size(375, 16);
            this.lbCopyRight.TabIndex = 3;
            this.lbCopyRight.Text = "© 2025 Taygo Bay Corporation. Todos os direitos reservados.";
            // 
            // txtCarrinho
            // 
            this.txtCarrinho.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtCarrinho.Location = new System.Drawing.Point(133, 0);
            this.txtCarrinho.Multiline = true;
            this.txtCarrinho.Name = "txtCarrinho";
            this.txtCarrinho.ReadOnly = true;
            this.txtCarrinho.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtCarrinho.Size = new System.Drawing.Size(664, 301);
            this.txtCarrinho.TabIndex = 4;
            // 
            // txtTotal
            // 
            this.txtTotal.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtTotal.Location = new System.Drawing.Point(534, 307);
            this.txtTotal.Multiline = true;
            this.txtTotal.Name = "txtTotal";
            this.txtTotal.ReadOnly = true;
            this.txtTotal.Size = new System.Drawing.Size(263, 53);
            this.txtTotal.TabIndex = 5;
            // 
            // lbTotal
            // 
            this.lbTotal.AutoSize = true;
            this.lbTotal.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbTotal.Location = new System.Drawing.Point(426, 321);
            this.lbTotal.Name = "lbTotal";
            this.lbTotal.Size = new System.Drawing.Size(102, 39);
            this.lbTotal.TabIndex = 6;
            this.lbTotal.Text = "Total:";
            // 
            // txtInserirID
            // 
            this.txtInserirID.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtInserirID.Location = new System.Drawing.Point(177, 329);
            this.txtInserirID.Multiline = true;
            this.txtInserirID.Name = "txtInserirID";
            this.txtInserirID.Size = new System.Drawing.Size(135, 31);
            this.txtInserirID.TabIndex = 7;
            this.txtInserirID.Visible = false;
            this.txtInserirID.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtInserirID_KeyDown);
            this.txtInserirID.Leave += new System.EventHandler(this.txtInserirID_Leave);
            // 
            // btnCancelar
            // 
            this.btnCancelar.Location = new System.Drawing.Point(7, 71);
            this.btnCancelar.Name = "btnCancelar";
            this.btnCancelar.Size = new System.Drawing.Size(100, 60);
            this.btnCancelar.TabIndex = 8;
            this.btnCancelar.Text = "Cancelar venda";
            this.btnCancelar.UseVisualStyleBackColor = true;
            this.btnCancelar.Click += new System.EventHandler(this.btnCancelar_Click);
            // 
            // btnGerente
            // 
            this.btnGerente.Location = new System.Drawing.Point(7, 9);
            this.btnGerente.Name = "btnGerente";
            this.btnGerente.Size = new System.Drawing.Size(100, 59);
            this.btnGerente.TabIndex = 9;
            this.btnGerente.Text = "Modo gerente";
            this.btnGerente.UseVisualStyleBackColor = true;
            this.btnGerente.Click += new System.EventHandler(this.btnGerente_Click);
            // 
            // pnlMenuInicial
            // 
            this.pnlMenuInicial.Controls.Add(this.lbTextoDeContexto);
            this.pnlMenuInicial.Controls.Add(this.btnIniciarVenda);
            this.pnlMenuInicial.Controls.Add(this.btnEncerrarPrograma);
            this.pnlMenuInicial.Location = new System.Drawing.Point(158, 59);
            this.pnlMenuInicial.Name = "pnlMenuInicial";
            this.pnlMenuInicial.Size = new System.Drawing.Size(495, 282);
            this.pnlMenuInicial.TabIndex = 10;
            // 
            // pnlMenuVenda
            // 
            this.pnlMenuVenda.Controls.Add(this.label1);
            this.pnlMenuVenda.Controls.Add(this.btnProdManual);
            this.pnlMenuVenda.Controls.Add(this.button1);
            this.pnlMenuVenda.Controls.Add(this.btnLimparCarrinho);
            this.pnlMenuVenda.Controls.Add(this.txtInserirID);
            this.pnlMenuVenda.Controls.Add(this.btnSairGerente);
            this.pnlMenuVenda.Controls.Add(this.cbRemoverProd);
            this.pnlMenuVenda.Controls.Add(this.txtCarrinho);
            this.pnlMenuVenda.Controls.Add(this.btnCancelar);
            this.pnlMenuVenda.Controls.Add(this.btnGerente);
            this.pnlMenuVenda.Controls.Add(this.lbTotal);
            this.pnlMenuVenda.Controls.Add(this.txtTotal);
            this.pnlMenuVenda.Location = new System.Drawing.Point(5, 2);
            this.pnlMenuVenda.Name = "pnlMenuVenda";
            this.pnlMenuVenda.Size = new System.Drawing.Size(800, 426);
            this.pnlMenuVenda.TabIndex = 11;
            // 
            // VideoPlayer
            // 
            this.VideoPlayer.Dock = System.Windows.Forms.DockStyle.Fill;
            this.VideoPlayer.Enabled = true;
            this.VideoPlayer.Location = new System.Drawing.Point(0, 0);
            this.VideoPlayer.Name = "VideoPlayer";
            this.VideoPlayer.OcxState = ((System.Windows.Forms.AxHost.State)(resources.GetObject("VideoPlayer.OcxState")));
            this.VideoPlayer.Size = new System.Drawing.Size(807, 451);
            this.VideoPlayer.TabIndex = 12;
            this.VideoPlayer.Visible = false;
            this.VideoPlayer.PlayStateChange += new AxWMPLib._WMPOCXEvents_PlayStateChangeEventHandler(this.VideoPlayer_PlayStateChange);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(128, 329);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(44, 29);
            this.label1.TabIndex = 15;
            this.label1.Text = "ID:";
            // 
            // btnProdManual
            // 
            this.btnProdManual.Location = new System.Drawing.Point(7, 195);
            this.btnProdManual.Name = "btnProdManual";
            this.btnProdManual.Size = new System.Drawing.Size(100, 55);
            this.btnProdManual.TabIndex = 14;
            this.btnProdManual.Text = "Inserção manual";
            this.btnProdManual.UseVisualStyleBackColor = true;
            this.btnProdManual.Click += new System.EventHandler(this.btnProdManual_Click);
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(670, 366);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(120, 47);
            this.button1.TabIndex = 13;
            this.button1.Text = "Prosseguir para pagamento";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // btnLimparCarrinho
            // 
            this.btnLimparCarrinho.Location = new System.Drawing.Point(7, 134);
            this.btnLimparCarrinho.Name = "btnLimparCarrinho";
            this.btnLimparCarrinho.Size = new System.Drawing.Size(100, 55);
            this.btnLimparCarrinho.TabIndex = 12;
            this.btnLimparCarrinho.Text = "Limpar carrinho";
            this.btnLimparCarrinho.UseVisualStyleBackColor = true;
            this.btnLimparCarrinho.Click += new System.EventHandler(this.btnLimparCarrinho_Click);
            // 
            // btnSairGerente
            // 
            this.btnSairGerente.Location = new System.Drawing.Point(7, 11);
            this.btnSairGerente.Name = "btnSairGerente";
            this.btnSairGerente.Size = new System.Drawing.Size(100, 55);
            this.btnSairGerente.TabIndex = 11;
            this.btnSairGerente.Text = "Modo padrão";
            this.btnSairGerente.UseVisualStyleBackColor = true;
            this.btnSairGerente.Click += new System.EventHandler(this.btnSairGerente_Click);
            // 
            // cbRemoverProd
            // 
            this.cbRemoverProd.AutoSize = true;
            this.cbRemoverProd.Location = new System.Drawing.Point(7, 393);
            this.cbRemoverProd.Name = "cbRemoverProd";
            this.cbRemoverProd.Size = new System.Drawing.Size(215, 20);
            this.cbRemoverProd.TabIndex = 10;
            this.cbRemoverProd.Text = "Modo de remoção de produtos";
            this.cbRemoverProd.UseVisualStyleBackColor = true;
            // 
            // ValidarIDFunc
            // 
            this.ValidarIDFunc.AutoSize = true;
            this.ValidarIDFunc.Location = new System.Drawing.Point(383, 431);
            this.ValidarIDFunc.Name = "ValidarIDFunc";
            this.ValidarIDFunc.Size = new System.Drawing.Size(36, 16);
            this.ValidarIDFunc.TabIndex = 10;
            this.ValidarIDFunc.Text = "seila";
            this.ValidarIDFunc.Visible = false;
            this.ValidarIDFunc.TextChanged += new System.EventHandler(this.ValidarIDFunc_TextChanged);
            // 
            // SCG
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(807, 451);
            this.Controls.Add(this.VideoPlayer);
            this.Controls.Add(this.ValidarIDFunc);
            this.Controls.Add(this.pnlMenuVenda);
            this.Controls.Add(this.pnlMenuInicial);
            this.Controls.Add(this.lbCopyRight);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D;
            this.MaximizeBox = false;
            this.Name = "SCG";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Load += new System.EventHandler(this.CopyRight_Load);
            this.pnlMenuInicial.ResumeLayout(false);
            this.pnlMenuInicial.PerformLayout();
            this.pnlMenuVenda.ResumeLayout(false);
            this.pnlMenuVenda.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.VideoPlayer)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnIniciarVenda;
        private System.Windows.Forms.Button btnEncerrarPrograma;
        private System.Windows.Forms.Label lbTextoDeContexto;
        private System.Windows.Forms.Label lbCopyRight;
        private System.Windows.Forms.TextBox txtCarrinho;
        private System.Windows.Forms.TextBox txtTotal;
        private System.Windows.Forms.Label lbTotal;
        private System.Windows.Forms.TextBox txtInserirID;
        private System.Windows.Forms.Button btnCancelar;
        private System.Windows.Forms.Button btnGerente;
        private System.Windows.Forms.Panel pnlMenuInicial;
        private System.Windows.Forms.Panel pnlMenuVenda;
        private System.Windows.Forms.Label ValidarIDFunc;
        private System.Windows.Forms.Button btnSairGerente;
        private System.Windows.Forms.CheckBox cbRemoverProd;
        private System.Windows.Forms.Button btnLimparCarrinho;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button btnProdManual;
        private System.Windows.Forms.Label label1;
        private AxWMPLib.AxWindowsMediaPlayer VideoPlayer;
    }
}

