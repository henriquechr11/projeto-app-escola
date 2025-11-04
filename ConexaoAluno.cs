using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjetoAppEscola
{
    internal class ConexaoAluno
    {
        MySqlConnection conn;
    public void Conectarbd()
    {
            try
            {

                conn = new MySqlConnection("Persist Security info = false; server = localhost; database = bdescola; user=root; pwd=;");
                conn.Open();
            }
            catch(Exception ex)
            {
                throw new Exception("erro ao abrir o banco de dados: " + ex.Message);
            }
    }


        public bool ExecutarComandos(string sql)
        {
            try
            {
                Conectarbd();
                MySqlCommand cmd = new MySqlCommand(sql, conn);
                cmd.ExecuteNonQuery();
            }
            catch(Exception ex)
            {

                throw new Exception("Erro ao executar o comando sql: " + ex.Message);

            }
            finally
            {
                conn.Close();
            }
                return true;
        }
        public DataTable ExecutarConsulta(string sql)
        {
            try
            {
                Conectarbd();
                MySqlDataAdapter da = new MySqlDataAdapter(sql, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }catch(Exception ex)
            {
                throw new Exception("Erro ao executar a consulta: " + ex.Message);

            }
            finally
            {
                conn.Close();
            }
        }

    }
}
