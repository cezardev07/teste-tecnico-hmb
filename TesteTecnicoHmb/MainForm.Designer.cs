namespace TesteTecnicoHmb
{
    partial class MainForm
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
            this.lblAccent = new System.Windows.Forms.Label();
            this.btnSave = new System.Windows.Forms.Button();
            this.txtInput = new System.Windows.Forms.TextBox();
            this.lblCount = new System.Windows.Forms.Label();
            this.lblText = new System.Windows.Forms.Label();
            this.lblTxtInput = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblAccent
            // 
            this.lblAccent.AutoSize = true;
            this.lblAccent.Location = new System.Drawing.Point(14, 114);
            this.lblAccent.Name = "lblAccent";
            this.lblAccent.Size = new System.Drawing.Size(100, 13);
            this.lblAccent.TabIndex = 0;
            this.lblAccent.Text = "Texto sem acentos:";
            // 
            // btnSave
            // 
            this.btnSave.Location = new System.Drawing.Point(17, 233);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(198, 45);
            this.btnSave.TabIndex = 1;
            this.btnSave.Text = "Salvar em txt";
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // txtInput
            // 
            this.txtInput.Location = new System.Drawing.Point(17, 186);
            this.txtInput.Name = "txtInput";
            this.txtInput.Size = new System.Drawing.Size(198, 20);
            this.txtInput.TabIndex = 2;
            this.txtInput.TextChanged += new System.EventHandler(this.txtInput_TextChanged);
            // 
            // lblCount
            // 
            this.lblCount.AutoSize = true;
            this.lblCount.Location = new System.Drawing.Point(14, 89);
            this.lblCount.Name = "lblCount";
            this.lblCount.Size = new System.Drawing.Size(121, 13);
            this.lblCount.TabIndex = 3;
            this.lblCount.Text = "Quantidade de buracos:";
            // 
            // lblText
            // 
            this.lblText.AutoSize = true;
            this.lblText.Location = new System.Drawing.Point(14, 65);
            this.lblText.Name = "lblText";
            this.lblText.Size = new System.Drawing.Size(37, 13);
            this.lblText.TabIndex = 4;
            this.lblText.Text = "Texto:";
            // 
            // lblTxtInput
            // 
            this.lblTxtInput.AutoSize = true;
            this.lblTxtInput.Location = new System.Drawing.Point(14, 161);
            this.lblTxtInput.Name = "lblTxtInput";
            this.lblTxtInput.Size = new System.Drawing.Size(60, 13);
            this.lblTxtInput.TabIndex = 5;
            this.lblTxtInput.Text = "Digite aqui:";
            // 
            // panel1
            // 
            this.panel1.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.panel1.AutoSize = true;
            this.panel1.Controls.Add(this.btnSave);
            this.panel1.Controls.Add(this.lblTxtInput);
            this.panel1.Controls.Add(this.lblAccent);
            this.panel1.Controls.Add(this.lblText);
            this.panel1.Controls.Add(this.txtInput);
            this.panel1.Controls.Add(this.lblCount);
            this.panel1.Location = new System.Drawing.Point(85, 24);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(231, 298);
            this.panel1.TabIndex = 6;
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSize = true;
            this.ClientSize = new System.Drawing.Size(406, 386);
            this.Controls.Add(this.panel1);
            this.Name = "MainForm";
            this.Text = "Teste Tecnico HMB";
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblAccent;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.TextBox txtInput;
        private System.Windows.Forms.Label lblCount;
        private System.Windows.Forms.Label lblText;
        private System.Windows.Forms.Label lblTxtInput;
        private System.Windows.Forms.Panel panel1;
    }
}

