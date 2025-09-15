namespace acabe_comigo_imediatamente_plus
{
    partial class TelaDeErro
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.lbErro = new System.Windows.Forms.Label();
            this.btnErro = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lbErro
            // 
            this.lbErro.AutoSize = true;
            this.lbErro.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbErro.Location = new System.Drawing.Point(12, 30);
            this.lbErro.MaximumSize = new System.Drawing.Size(320, 175);
            this.lbErro.Name = "lbErro";
            this.lbErro.Size = new System.Drawing.Size(118, 25);
            this.lbErro.TabIndex = 0;
            this.lbErro.Text = "PlaceHolder";
            this.lbErro.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // btnErro
            // 
            this.btnErro.Location = new System.Drawing.Point(255, 125);
            this.btnErro.Name = "btnErro";
            this.btnErro.Size = new System.Drawing.Size(75, 23);
            this.btnErro.TabIndex = 1;
            this.btnErro.Text = "Ok";
            this.btnErro.UseVisualStyleBackColor = true;
            this.btnErro.Click += new System.EventHandler(this.btnErro_Click);
            // 
            // TelaDeErro
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(342, 162);
            this.Controls.Add(this.btnErro);
            this.Controls.Add(this.lbErro);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D;
            this.Name = "TelaDeErro";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Erro";
            this.Load += new System.EventHandler(this.TelaDeErro_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lbErro;
        private System.Windows.Forms.Button btnErro;
    }
}