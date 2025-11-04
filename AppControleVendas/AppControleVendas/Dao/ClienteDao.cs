using AppControleVendas.Conexao;
using AppControleVendas.Model;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AppControleVendas.Dao
{
    public class ClienteDao
    {
        private readonly SqlConnection Conexao;
        public void CadastrarCliente(Cliente cliente)
        {
            Conexao = new ConnectionFactory().GetConnection();
        }

        public Cliente CriarCliente(Cliente cliente, int idCliente)
        {
            try
            {
                Cliente clienteResposta = new Cliente();

                string query = @"insert into tb_clientes(nome, rg, cpf, email, telefone, celular, cep, endereco, numero, complemento, bairro, cidade, estado)
			                             values(@nome, @rg, @cpf, @email, @telefone, @celular, @cep, @endereco, @numero, @complemento, @bairro, @cidade, @estado);";

                SqlCommand queryCoommand = new SqlCommand();

                queryCoommand.Parameters.AddWithValue("@nome", cliente.Nome);
                queryCoommand.Parameters.AddWithValue("@rg", cliente.Rg);
                queryCoommand.Parameters.AddWithValue("@cpf", cliente.Cpf);
                queryCoommand.Parameters.AddWithValue("@email", cliente.Email);
                queryCoommand.Parameters.AddWithValue("@telefone", cliente.Telefone);
                queryCoommand.Parameters.AddWithValue("@celular", cliente.Celular);
                queryCoommand.Parameters.AddWithValue("@cep", cliente.Cep);
                queryCoommand.Parameters.AddWithValue("@endereco", cliente.Endereco);
                queryCoommand.Parameters.AddWithValue("@numero", cliente.Numero);
                queryCoommand.Parameters.AddWithValue("@complemento", cliente.Complemento);
                queryCoommand.Parameters.AddWithValue("@bairro", cliente.Bairro);
                queryCoommand.Parameters.AddWithValue("@cidade", cliente.Cidade);
                queryCoommand.Parameters.AddWithValue("@estado", cliente.Estado);

                Conexao.Open();

                queryCoommand.ExecuteNonQuery();

                MessageBox.Show("Cliente Cadastrado com sucesso!!");

                Conexao.Close();

                return clienteResposta;
            }
            catch (Exception ex)
            {
                Conexao.Close();

                throw new Exception(ex.Message);
            }

        }

        public bool ExcluirCliente(int clienteId)
        {
            try
            {
                return false;

            }
            catch (Exception ex)
            {

                throw new Exception(ex.Message);
            }
        }

        public List<Cliente> ListarClientes()
        {
            try
            {
                return new List<Cliente>();

            }
            catch (Exception ex)
            {

                throw new Exception(ex.Message);
            }
        }

        public Cliente BuscarClientePorCpf(string cpf)
        {
            try
            {
                return null;

            }
            catch (Exception ex)
            {

                throw new Exception(ex.Message);
            }
        }
    }
}
