using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ProjetoAppEscola
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            ExibirDados();
        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void radioButton2_CheckedChanged_1(object sender, EventArgs e)
        {

        }

        string tabela = "tblAlunos";
        ConexaoAluno bd = new ConexaoAluno();

        private void btncadastrar_Click(object sender, EventArgs e)
        {

            try
            {



                //ConexaoAluno c = new ConexaoAluno();
                //c.Conectarbd();
                string inserir;
                string unidade = rdbbarroca.Checked ? "b" : "F";
                int serie = rdbserie1.Checked ? 1 : rdbserie2.Checked ? 2 : 3;
                string turma = cmbturma.Text;
                int idade;
                if (int.TryParse(txtidade.Text, out idade) && !string.IsNullOrEmpty(txtnome.Text))
                {
                    inserir = string.Format($"INSERT INTO {tabela} VALUES (NULL,'{txtnome.Text}','{idade}','{unidade}','{serie}','{turma}')");
                    bd.ExecutarComandos(inserir);
                    ExibirDados();
                    limpaCampos();
                    MessageBox.Show("Dado inserido com sucesso!", "Confirmação", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Informação inváida", "Confirmação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch(Exception ex)
            {
                MessageBox.Show("Informação inváida" + ex.Message, "Confirmação", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public void limpaCampos()
        {
            lblid.Text = "";
            txtnome.Clear();
            txtidade.Clear();
            rdbbarroca.Checked = false;
            rdbfloresta.Checked = false;
            rdbserie1.Checked = false;
            rdbserie2.Checked = false;
            rdbserie3.Checked = false;
            cmbturma.Text = "";
            txtnome.Focus();
        }




        private void ExibirDados()
        {
            try
            {
            string dados = $"SELECT * FROM {tabela} ORDER BY nome";
            DataTable dt = bd.ExecutarConsulta(dados);
            dtgaluno.DataSource = dt.AsDataView();

            }
            catch(Exception ex)
            {
                MessageBox.Show("Informação inváida" + ex.Message, "Confirmação", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void btnpesquisar_Click(object sender, EventArgs e)
        {
            ExibirDados();
        }

        private void dtgaluno_CellClick(object sender, DataGridViewCellEventArgs e)
        {

            try
            {

            lblid.Text = dtgaluno.Rows[e.RowIndex].Cells[0].Value.ToString();
            txtnome.Text = dtgaluno.Rows[e.RowIndex].Cells[1].Value.ToString();
            txtidade.Text = dtgaluno.Rows[e.RowIndex].Cells[2].Value.ToString();
            string unidade = dtgaluno.Rows[e.RowIndex].Cells[3].Value.ToString();
            string serie = dtgaluno.Rows[e.RowIndex].Cells[4].Value.ToString();
            cmbturma.Text = dtgaluno.Rows[e.RowIndex].Cells[5].Value.ToString();
            rdbbarroca.Checked = unidade == "b" ? true : false;
            rdbfloresta.Checked = unidade == "F" ? true : false;
            rdbserie1.Checked = serie == "1" ? true : false;
            rdbserie2.Checked = serie == "2" ? true : false;
            rdbserie3.Checked = serie == "3" ? true : false;

            }
            catch(ArgumentOutOfRangeException  )
            {
                MessageBox.Show("clique em uma celula válida", "confirmação", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void btnalterar_Click(object sender, EventArgs e)
        {
            try
            {



                string alterar;
                string unidade = rdbbarroca.Checked ? "b" : "F";
                int serie = rdbserie1.Checked ? 1 : rdbserie2.Checked ? 2 : 3;
                string turma = cmbturma.Text;
                int idade;
                if (int.TryParse(txtidade.Text, out idade) && !string.IsNullOrEmpty(txtnome.Text))
                {
                    alterar = string.Format($"UPDATE {tabela} SET nome = '{txtnome.Text}',idade = '{idade}', unidade = '{unidade}', serie = '{serie}', turma = '{turma}' WHERE id = '{lblid.Text}'");
                    bd.ExecutarComandos(alterar);
                    ExibirDados();
                    limpaCampos();
                    MessageBox.Show("Dado atualizado com sucesso!", "Confirmação", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Informação inváida", "Confirmação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch(Exception ex)
            {
               MessageBox.Show("Informação inváida" + ex.Message, "Confirmação", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void btnexcluir_Click(object sender, EventArgs e)
        {

            try
            {
            string excluir;
            if (!string.IsNullOrEmpty(lblid.Text)){
                excluir = string.Format($"DELETE FROM {tabela} WHERE id = '{lblid.Text}'");
                bd.ExecutarComandos(excluir);
                ExibirDados();
                limpaCampos();
                MessageBox.Show("Dado excluido com sucesso!", "Confirmação", MessageBoxButtons.OK, MessageBoxIcon.Information);

            }
            else
            {
                MessageBox.Show("Informação inváida", "Confirmação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

            }
            catch(Exception ex)
            {
                MessageBox.Show("Informação inváida" + ex.Message, "Confirmação", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnsair_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
