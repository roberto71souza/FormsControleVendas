using AppControleVendas.Conexao;
using AppControleVendas.Model;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AppControleVendas.Dao
{
    public class ClienteDao
    {
        private SqlConnection Conexao;
        public ClienteDao()
        {
            Conexao = new ConnectionFactory().GetConnection();
        }

        public bool CadastrarCliente(Cliente cliente)
        {
            try
            {
                string query = @"insert into tb_clientes(nome, rg, cpf, email, telefone, celular, cep, endereco, numero, complemento, bairro, cidade, estado)
			                                 values(@nome, @rg, @cpf, @email, @telefone, @celular, @cep, @endereco, @numero, @complemento, @bairro, @cidade, @estado);";
                SqlCommand queryCoommand = new SqlCommand(query, Conexao);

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

                int rowsEffect = queryCoommand.ExecuteNonQuery();

                Conexao.Close();

                return (rowsEffect > 0) ? true : false;
            }
            catch (Exception ex)
            {
                Conexao.Close();

                throw new Exception(ex.Message);
            }

        }

        public bool AtualizarCliente(Cliente cliente)
        {
            try
            {
                string query = @"update tb_clientes 
                                 set nome=@nome, rg=@rg, cpf=@cpf, email=@email, telefone=@telefone, celular=@celular, cep=@cep, endereco=@endereco, numero=@numero, complemento=@complemento, bairro=@bairro, cidade=@cidade, estado=@estado  
                                 where id = @id;";
                SqlCommand sqlCommand = new SqlCommand(query, Conexao);

                sqlCommand.Parameters.AddWithValue("@nome", cliente.Nome);
                sqlCommand.Parameters.AddWithValue("@rg", cliente.Rg);
                sqlCommand.Parameters.AddWithValue("@cpf", cliente.Cpf);
                sqlCommand.Parameters.AddWithValue("@email", cliente.Email);
                sqlCommand.Parameters.AddWithValue("@telefone", cliente.Telefone);
                sqlCommand.Parameters.AddWithValue("@celular", cliente.Celular);
                sqlCommand.Parameters.AddWithValue("@cep", cliente.Cep);
                sqlCommand.Parameters.AddWithValue("@endereco", cliente.Endereco);
                sqlCommand.Parameters.AddWithValue("@numero", cliente.Numero);
                sqlCommand.Parameters.AddWithValue("@complemento", cliente.Complemento);
                sqlCommand.Parameters.AddWithValue("@bairro", cliente.Bairro);
                sqlCommand.Parameters.AddWithValue("@cidade", cliente.Cidade);
                sqlCommand.Parameters.AddWithValue("@estado", cliente.Estado);
                sqlCommand.Parameters.AddWithValue("@id", cliente.Id);

                Conexao.Open();

                int effectRows = sqlCommand.ExecuteNonQuery();

                Conexao.Close();

                return (effectRows > 0) ? true : false;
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
                string query = @"delete from tb_clientes where id = @id";
                SqlCommand sqlCommand = new SqlCommand(query, Conexao);

                sqlCommand.Parameters.AddWithValue("@id", clienteId);

                Conexao.Open();

                int rowsEffect = sqlCommand.ExecuteNonQuery();

                Conexao.Close();

                return (rowsEffect > 0) ? true : false;
            }
            catch (Exception ex)
            {
                Conexao.Close();
                throw new Exception(ex.Message);
            }
        }

        public DataTable ListarClientes()
        {
            try
            {
                string query = @"select id, nome, rg, cpf, email, telefone, celular, cep, endereco, numero, complemento, bairro, cidade, estado from tb_clientes;";
                DataTable dataTableCliente = new DataTable();
                List<Cliente> clientes = new List<Cliente>();
                SqlCommand sqlCommand = new SqlCommand(query, Conexao);

                Conexao.Open();

                sqlCommand.ExecuteNonQuery();

                SqlDataAdapter adapter = new SqlDataAdapter(sqlCommand);

                adapter.Fill(dataTableCliente);

                Conexao.Close();

                return dataTableCliente;
            }
            catch (Exception ex)
            {
                Conexao.Close();
                throw new Exception(ex.Message);
            }
        }

        public DataTable BuscarClientePorNome(string nome)
        {
            try
            {
                string query = @"select id, nome, rg, cpf, email, telefone, celular, cep, endereco, numero, complemento, bairro, cidade, estado 
                                 from tb_clientes
                                 where nome like @nome;";
                Cliente cliente = new Cliente();
                SqlCommand sqlCommand = new SqlCommand(query, Conexao);
                DataTable dataTableCliente = new DataTable();

                sqlCommand.Parameters.AddWithValue("@nome", $"%{nome}%");

                Conexao.Open();

                sqlCommand.ExecuteNonQuery();

                SqlDataAdapter adapter = new SqlDataAdapter(sqlCommand);
                adapter.Fill(dataTableCliente);

                Conexao.Close();

                return dataTableCliente;
            }
            catch (Exception ex)
            {
                Conexao.Close();
                throw new Exception(ex.Message);
            }
        }
    }
}
