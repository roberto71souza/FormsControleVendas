using AppControleVendas.Dao;
using AppControleVendas.Model;
using System;
using System.Windows.Forms;

namespace AppControleVendas.View
{
    public partial class FrmClientes : Form
    {
        public FrmClientes()
        {
            InitializeComponent();
        }

        private void btnNovo_Click(object sender, EventArgs e)
        {
            Cliente cliente = new Cliente();
            ClienteDao clienteDao = new ClienteDao();

            cliente.Nome = txtNome.Text;
            cliente.Rg = maskTxtRg.Text;
            cliente.Cpf = mskTxtCpf.Text;
            cliente.Email = txtEmail.Text;
            cliente.Telefone = maskTxtTelefone.Text;
            cliente.Celular = maskTxtCelular.Text;
            cliente.Cep = maskTxtCep.Text;
            cliente.Endereco = txtEndereco.Text;
            cliente.Numero = Convert.ToInt32(txtNumero.Text);
            cliente.Complemento = txtComplemento.Text;
            cliente.Bairro = txtBairro.Text;
            cliente.Cidade = txtCidade.Text;
            cliente.Estado = cbEstado.Text;

            clienteDao.CadastrarCliente(cliente);
        }
    }
}
