using AppControleVendas.Dao;
using AppControleVendas.Model;
using System;
using System.Data;
using System.Windows.Forms;

namespace AppControleVendas.View
{
    public partial class FrmClientes : Form
    {
        public FrmClientes()
        {
            InitializeComponent();
        }

        private void FrmClientes_Load(object sender, EventArgs e)
        {
            /*ClienteDao clienteDao = new ClienteDao();
            dgCadastroClientes.DataSource = clienteDao.ListarClientes();*/
        }

        private void btnNovo_Click(object sender, EventArgs e)
        {

        }

        private void dgCadastroClientes_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            txtId.Text = dgCadastroClientes.CurrentRow.Cells[0].Value.ToString();
            txtNome.Text = dgCadastroClientes.CurrentRow.Cells[1].Value.ToString();
            maskTxtRg.Text = dgCadastroClientes.CurrentRow.Cells[2].Value.ToString();
            mskTxtCpf.Text = dgCadastroClientes.CurrentRow.Cells[3].Value.ToString();
            txtEmail.Text = dgCadastroClientes.CurrentRow.Cells[4].Value.ToString();
            maskTxtTelefone.Text = dgCadastroClientes.CurrentRow.Cells[5].Value.ToString();
            maskTxtCelular.Text = dgCadastroClientes.CurrentRow.Cells[6].Value.ToString();
            maskTxtCep.Text = dgCadastroClientes.CurrentRow.Cells[7].Value.ToString();
            txtEndereco.Text = dgCadastroClientes.CurrentRow.Cells[8].Value.ToString();
            txtNumero.Text = dgCadastroClientes.CurrentRow.Cells[9].Value.ToString();
            txtComplemento.Text = dgCadastroClientes.CurrentRow.Cells[10].Value.ToString();
            txtBairro.Text = dgCadastroClientes.CurrentRow.Cells[11].Value.ToString();
            txtCidade.Text = dgCadastroClientes.CurrentRow.Cells[12].Value.ToString();
            cbEstado.Text = dgCadastroClientes.CurrentRow.Cells[13].Value.ToString();

            TabControlFrmClientes.SelectedTab = tbDadosPessoais;

        }

        private void btnExcluir_Click(object sender, EventArgs e)
        {
            int idCliente = int.Parse(txtId.Text);

            ClienteDao clienteDao = new ClienteDao();

            bool clienteExcluido = clienteDao.ExcluirCliente(idCliente);

            if (clienteExcluido)
            {
                MessageBox.Show("Cliente excluido com sucesso!!");
                dgCadastroClientes.DataSource = clienteDao.ListarClientes();
            }
            else
            {
                MessageBox.Show("Erro ao excluir cliente");
            }
        }

        private void btnSalvar_Click(object sender, EventArgs e)
        {
            ClienteDao clienteDao = new ClienteDao();
            Cliente cliente = new Cliente();
            cliente.Nome = txtNome.Text;
            cliente.Rg = maskTxtRg.Text;
            cliente.Cpf = mskTxtCpf.Text;
            cliente.Email = txtEmail.Text;
            cliente.Telefone = maskTxtTelefone.Text;
            cliente.Celular = maskTxtCelular.Text;
            cliente.Cep = maskTxtCep.Text;
            cliente.Endereco = txtEndereco.Text;
            cliente.Numero = int.Parse(txtNumero.Text);
            cliente.Complemento = txtComplemento.Text;
            cliente.Bairro = txtBairro.Text;
            cliente.Cidade = txtCidade.Text;
            cliente.Estado = cbEstado.Text;

            bool clienteCadastrado = clienteDao.CadastrarCliente(cliente);

            if (clienteCadastrado)
            {
                MessageBox.Show("Cliente Cadastrado com sucessso!!");
                dgCadastroClientes.DataSource = clienteDao.ListarClientes();
            }
            else
            {
                MessageBox.Show("Erro ao Cadastrado cliente!");
            }
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            ClienteDao clienteDao = new ClienteDao();
            Cliente cliente = new Cliente();
            cliente.Id = int.Parse(txtId.Text);
            cliente.Nome = txtNome.Text;
            cliente.Rg = maskTxtRg.Text;
            cliente.Cpf = mskTxtCpf.Text;
            cliente.Email = txtEmail.Text;
            cliente.Telefone = maskTxtTelefone.Text;
            cliente.Celular = maskTxtCelular.Text;
            cliente.Cep = maskTxtCep.Text;
            cliente.Endereco = txtEndereco.Text;
            cliente.Numero = int.Parse(txtNumero.Text);
            cliente.Complemento = txtComplemento.Text;
            cliente.Bairro = txtBairro.Text;
            cliente.Cidade = txtCidade.Text;
            cliente.Estado = cbEstado.Text;

            bool usuarioAtualizado = clienteDao.AtualizarCliente(cliente);

            if (usuarioAtualizado)
            {
                MessageBox.Show("Cliente atualizado com sucessso!!");
                dgCadastroClientes.DataSource = clienteDao.ListarClientes();
            }
            else
            {
                MessageBox.Show("Erro ao atualizar cliente!");
            }
        }

        private void btnPesquisar_Click(object sender, EventArgs e)
        {
            ClienteDao clienteDao = new ClienteDao();
            string nomeCliente = txtPesquisar.Text;

            DataTable pesquisaClientes = clienteDao.BuscarClientePorNome(nomeCliente);

            if (dgCadastroClientes.Rows.Count >= 0)
            {
                dgCadastroClientes.DataSource = clienteDao.ListarClientes();
            }
            else
            {
                dgCadastroClientes.DataSource = pesquisaClientes;
            }
        }

        private void txtPesquisar_KeyPress(object sender, KeyPressEventArgs e)
        {
            ClienteDao clienteDao = new ClienteDao();
            string nomeCliente = txtPesquisar.Text;

            DataTable pesquisaClientes = clienteDao.BuscarClientePorNome(nomeCliente);

            if (dgCadastroClientes.Rows.Count >= 0)
            {
                dgCadastroClientes.DataSource = clienteDao.ListarClientes();
            }
            else
            {
                dgCadastroClientes.DataSource = pesquisaClientes;
            }
        }

        private void btnBuscarCep_Click(object sender, EventArgs e)
        {
            Cliente cliente = new Cliente();
            cliente.Cep = maskTxtCep.Text;

            Endereco endereco = cliente.PesquisarEndereço();

            txtEndereco.Text = endereco.Logradouro;
            txtBairro.Text = endereco.Bairro;
            txtNumero.Text = endereco.Logradouro;
            txtComplemento.Text = endereco.Complemento;
            txtCidade.Text = endereco.Localidade;
            cbEstado.Text = endereco.Uf;
        }
    }
}
