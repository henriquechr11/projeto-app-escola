namespace ProjetoAppEscola
{
    partial class Form1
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
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.btncadastrar = new System.Windows.Forms.Button();
            this.btnalterar = new System.Windows.Forms.Button();
            this.btnexcluir = new System.Windows.Forms.Button();
            this.btnpesquisar = new System.Windows.Forms.Button();
            this.btnsair = new System.Windows.Forms.Button();
            this.txtnome = new System.Windows.Forms.TextBox();
            this.txtidade = new System.Windows.Forms.TextBox();
            this.cmbturma = new System.Windows.Forms.ComboBox();
            this.panel1 = new System.Windows.Forms.Panel();
            this.rdbfloresta = new System.Windows.Forms.RadioButton();
            this.rdbbarroca = new System.Windows.Forms.RadioButton();
            this.panel2 = new System.Windows.Forms.Panel();
            this.rdbserie2 = new System.Windows.Forms.RadioButton();
            this.rdbserie3 = new System.Windows.Forms.RadioButton();
            this.rdbserie1 = new System.Windows.Forms.RadioButton();
            this.dtgaluno = new System.Windows.Forms.DataGridView();
            this.lblid = new System.Windows.Forms.Label();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dtgaluno)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(132, 47);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(18, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "ID";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(8, 1);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(31, 13);
            this.label2.TabIndex = 1;
            this.label2.Text = "Serie";
            this.label2.Click += new System.EventHandler(this.label2_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(153, 95);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(35, 13);
            this.label3.TabIndex = 2;
            this.label3.Text = "Nome";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(498, 95);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(33, 13);
            this.label4.TabIndex = 3;
            this.label4.Text = "idade";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(498, 130);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(37, 13);
            this.label5.TabIndex = 4;
            this.label5.Text = "Turma";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(8, 17);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(47, 13);
            this.label6.TabIndex = 5;
            this.label6.Text = "Unidade";
            this.label6.Click += new System.EventHandler(this.label6_Click);
            // 
            // btncadastrar
            // 
            this.btncadastrar.Location = new System.Drawing.Point(137, 400);
            this.btncadastrar.Name = "btncadastrar";
            this.btncadastrar.Size = new System.Drawing.Size(75, 23);
            this.btncadastrar.TabIndex = 6;
            this.btncadastrar.Text = "cadastrar";
            this.btncadastrar.UseVisualStyleBackColor = true;
            this.btncadastrar.Click += new System.EventHandler(this.btncadastrar_Click);
            // 
            // btnalterar
            // 
            this.btnalterar.Location = new System.Drawing.Point(234, 400);
            this.btnalterar.Name = "btnalterar";
            this.btnalterar.Size = new System.Drawing.Size(75, 23);
            this.btnalterar.TabIndex = 7;
            this.btnalterar.Text = "Alterar";
            this.btnalterar.UseVisualStyleBackColor = true;
            this.btnalterar.Click += new System.EventHandler(this.btnalterar_Click);
            // 
            // btnexcluir
            // 
            this.btnexcluir.Location = new System.Drawing.Point(333, 400);
            this.btnexcluir.Name = "btnexcluir";
            this.btnexcluir.Size = new System.Drawing.Size(75, 23);
            this.btnexcluir.TabIndex = 8;
            this.btnexcluir.Text = "excluir";
            this.btnexcluir.UseVisualStyleBackColor = true;
            this.btnexcluir.Click += new System.EventHandler(this.btnexcluir_Click);
            // 
            // btnpesquisar
            // 
            this.btnpesquisar.Location = new System.Drawing.Point(443, 400);
            this.btnpesquisar.Name = "btnpesquisar";
            this.btnpesquisar.Size = new System.Drawing.Size(75, 23);
            this.btnpesquisar.TabIndex = 9;
            this.btnpesquisar.Text = "pesquisar";
            this.btnpesquisar.UseVisualStyleBackColor = true;
            this.btnpesquisar.Click += new System.EventHandler(this.btnpesquisar_Click);
            // 
            // btnsair
            // 
            this.btnsair.Location = new System.Drawing.Point(560, 400);
            this.btnsair.Name = "btnsair";
            this.btnsair.Size = new System.Drawing.Size(75, 23);
            this.btnsair.TabIndex = 10;
            this.btnsair.Text = "sair";
            this.btnsair.UseVisualStyleBackColor = true;
            this.btnsair.Click += new System.EventHandler(this.btnsair_Click);
            // 
            // txtnome
            // 
            this.txtnome.Location = new System.Drawing.Point(197, 95);
            this.txtnome.Multiline = true;
            this.txtnome.Name = "txtnome";
            this.txtnome.Size = new System.Drawing.Size(243, 20);
            this.txtnome.TabIndex = 11;
            // 
            // txtidade
            // 
            this.txtidade.Location = new System.Drawing.Point(537, 92);
            this.txtidade.Multiline = true;
            this.txtidade.Name = "txtidade";
            this.txtidade.Size = new System.Drawing.Size(103, 20);
            this.txtidade.TabIndex = 12;
            // 
            // cmbturma
            // 
            this.cmbturma.FormattingEnabled = true;
            this.cmbturma.Items.AddRange(new object[] {
            "2A",
            "2B",
            "2C",
            "2E"});
            this.cmbturma.Location = new System.Drawing.Point(541, 127);
            this.cmbturma.Name = "cmbturma";
            this.cmbturma.Size = new System.Drawing.Size(123, 21);
            this.cmbturma.TabIndex = 13;
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.rdbfloresta);
            this.panel1.Controls.Add(this.rdbbarroca);
            this.panel1.Controls.Add(this.label6);
            this.panel1.Location = new System.Drawing.Point(156, 162);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(210, 106);
            this.panel1.TabIndex = 14;
            // 
            // rdbfloresta
            // 
            this.rdbfloresta.AutoSize = true;
            this.rdbfloresta.Location = new System.Drawing.Point(32, 69);
            this.rdbfloresta.Name = "rdbfloresta";
            this.rdbfloresta.Size = new System.Drawing.Size(62, 17);
            this.rdbfloresta.TabIndex = 1;
            this.rdbfloresta.TabStop = true;
            this.rdbfloresta.Text = "Floresta";
            this.rdbfloresta.UseVisualStyleBackColor = true;
            this.rdbfloresta.CheckedChanged += new System.EventHandler(this.radioButton2_CheckedChanged);
            // 
            // rdbbarroca
            // 
            this.rdbbarroca.AutoSize = true;
            this.rdbbarroca.Location = new System.Drawing.Point(32, 33);
            this.rdbbarroca.Name = "rdbbarroca";
            this.rdbbarroca.Size = new System.Drawing.Size(62, 17);
            this.rdbbarroca.TabIndex = 0;
            this.rdbbarroca.TabStop = true;
            this.rdbbarroca.Text = "Barroca";
            this.rdbbarroca.UseVisualStyleBackColor = true;
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.rdbserie2);
            this.panel2.Controls.Add(this.rdbserie3);
            this.panel2.Controls.Add(this.rdbserie1);
            this.panel2.Controls.Add(this.label2);
            this.panel2.Location = new System.Drawing.Point(432, 162);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(218, 107);
            this.panel2.TabIndex = 15;
            // 
            // rdbserie2
            // 
            this.rdbserie2.AutoSize = true;
            this.rdbserie2.Location = new System.Drawing.Point(132, 34);
            this.rdbserie2.Name = "rdbserie2";
            this.rdbserie2.Size = new System.Drawing.Size(31, 17);
            this.rdbserie2.TabIndex = 4;
            this.rdbserie2.TabStop = true;
            this.rdbserie2.Text = "2";
            this.rdbserie2.UseVisualStyleBackColor = true;
            // 
            // rdbserie3
            // 
            this.rdbserie3.AutoSize = true;
            this.rdbserie3.Location = new System.Drawing.Point(11, 59);
            this.rdbserie3.Name = "rdbserie3";
            this.rdbserie3.Size = new System.Drawing.Size(31, 17);
            this.rdbserie3.TabIndex = 3;
            this.rdbserie3.TabStop = true;
            this.rdbserie3.Text = "3";
            this.rdbserie3.UseVisualStyleBackColor = true;
            this.rdbserie3.CheckedChanged += new System.EventHandler(this.radioButton2_CheckedChanged_1);
            // 
            // rdbserie1
            // 
            this.rdbserie1.AutoSize = true;
            this.rdbserie1.Location = new System.Drawing.Point(11, 34);
            this.rdbserie1.Name = "rdbserie1";
            this.rdbserie1.Size = new System.Drawing.Size(31, 17);
            this.rdbserie1.TabIndex = 2;
            this.rdbserie1.TabStop = true;
            this.rdbserie1.Text = "1";
            this.rdbserie1.UseVisualStyleBackColor = true;
            // 
            // dtgaluno
            // 
            this.dtgaluno.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dtgaluno.Location = new System.Drawing.Point(146, 286);
            this.dtgaluno.Name = "dtgaluno";
            this.dtgaluno.Size = new System.Drawing.Size(503, 97);
            this.dtgaluno.TabIndex = 16;
            this.dtgaluno.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dtgaluno_CellClick);
            // 
            // lblid
            // 
            this.lblid.AutoSize = true;
            this.lblid.Location = new System.Drawing.Point(153, 47);
            this.lblid.Name = "lblid";
            this.lblid.Size = new System.Drawing.Size(0, 13);
            this.lblid.TabIndex = 17;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.lblid);
            this.Controls.Add(this.dtgaluno);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.cmbturma);
            this.Controls.Add(this.txtidade);
            this.Controls.Add(this.txtnome);
            this.Controls.Add(this.btnsair);
            this.Controls.Add(this.btnpesquisar);
            this.Controls.Add(this.btnexcluir);
            this.Controls.Add(this.btnalterar);
            this.Controls.Add(this.btncadastrar);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dtgaluno)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Button btncadastrar;
        private System.Windows.Forms.Button btnalterar;
        private System.Windows.Forms.Button btnexcluir;
        private System.Windows.Forms.Button btnpesquisar;
        private System.Windows.Forms.Button btnsair;
        private System.Windows.Forms.TextBox txtnome;
        private System.Windows.Forms.TextBox txtidade;
        private System.Windows.Forms.ComboBox cmbturma;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.RadioButton rdbfloresta;
        private System.Windows.Forms.RadioButton rdbbarroca;
        private System.Windows.Forms.RadioButton rdbserie2;
        private System.Windows.Forms.RadioButton rdbserie3;
        private System.Windows.Forms.RadioButton rdbserie1;
        private System.Windows.Forms.DataGridView dtgaluno;
        private System.Windows.Forms.Label lblid;
    }
}

