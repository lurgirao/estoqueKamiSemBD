using System;
using System.ComponentModel;
using System.Linq;
using System.Windows.Forms;

namespace EstoqueKamiKami
{
    public partial class Form1 : Form
    {
        BindingList<Produto> listaProdutos = new BindingList<Produto>();

        public Form1()
        {
            InitializeComponent();
            ConfigurarDataGridView();
        }
        //TABELINHA DE TESTE PARA VER SE O PRODUTO ESTÁ SENDO ADICIONADO À LISTA
        private void ConfigurarDataGridView()
        {
            dgv_produtos.AutoGenerateColumns = true;
            dgv_produtos.AllowUserToAddRows = false;
            dgv_produtos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv_produtos.MultiSelect = false;
            dgv_produtos.ReadOnly = true;
            dgv_produtos.RowHeadersVisible = false;

            dgv_produtos.DataSource = listaProdutos;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            /*ConfigurarGrid();
            CarregarProdutosIniciais(); serão usados quando a conexão com o banco de dados estiver implementada*/
        }
        private void CarregarProdutosDoBanco()
        {
            // Aqui futuramente virá a leitura do banco de dados.
            // Enquanto não houver banco implementado, deixe vazio.
        }

        //CONFIGURAÇÕES DO BOTÃO ADICIONAR, CHECA SE OS ITENS ESTÃO OK E ADICIONA O PRODUTO NA LISTA. APÓS ADD, LIMPA OS CAMPOS // CÓDIGO É GERADO AUTOMATICAMENTE
        private void btn_adicionar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txt_nome.Text) ||
                string.IsNullOrWhiteSpace(txt_qtde.Text) ||
                string.IsNullOrWhiteSpace(txt_preco.Text))
            {
                MessageBox.Show("Preencha todos os campos.");
                return;
            }
            if (!int.TryParse(txt_qtde.Text, out int quantidade))
            {
                MessageBox.Show("Digite uma quantidade válida.");
                txt_qtde.Focus();
                return;
            }
            if (!decimal.TryParse(txt_preco.Text, out decimal preco))
            {
                MessageBox.Show("Digite um preço válido.");
                txt_preco.Focus();
                return;
            }
            Produto p = new Produto
            {
                Nome = txt_nome.Text,
                Codigo = GerarCodigoAutomatico(),
                Quantidade = quantidade,
                Preco = preco
            };

            listaProdutos.Add(p);
            /*MessageBox.Show(listaProdutos.Count.ToString()); Teste para verificar se o produto está sendo adicionado à lista*/

            LimparCampos();
            txt_codigo.Text = GerarCodigoAutomatico();
            dgv_produtos.ClearSelection();
            dgv_produtos.CurrentCell = null;
        }
        private string GerarCodigoAutomatico() // Habilita a função de gerar o código automático do produto
        {
            int proximoNumero = listaProdutos.Count + 1;
            return proximoNumero.ToString("D3");
        }
        private void LimparCampos() // Habilita a função de limpar os campos após adicionar um produto
        {
            txt_nome.Clear();
            txt_qtde.Clear();
            txt_preco.Clear();
            txt_nome.Focus();
        }
        //CONFUGURAÇÕES DO BOTÃO REMOVER. PEDE CONFIRMAÇÃO ANTES DA EXCLUSÃO TBM!
        private void btn_remover_Click(object sender, EventArgs e)
        {
            if (dgv_produtos.CurrentRow == null)
            {
                MessageBox.Show("Selecione um produto para remover.");
                return;
            }
            Produto produtoSelecionado =
                dgv_produtos.CurrentRow.DataBoundItem as Produto;
            if (produtoSelecionado == null)
            {
                MessageBox.Show("Selecione uma linha válida.");
                return;
            }
            DialogResult resultado = MessageBox.Show(
                $"Deseja remover este item: {produtoSelecionado.Nome}?",
                "Confirmar exclusão",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );
            if (resultado == DialogResult.Yes)
            {
                listaProdutos.Remove(produtoSelecionado);
                LimparCampos();
                dgv_produtos.ClearSelection();
                dgv_produtos.CurrentCell = null;
            }
        }
        private void dgv_produtos_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                Produto produtoSelecionado =
                    dgv_produtos.Rows[e.RowIndex].DataBoundItem as Produto;
                if (produtoSelecionado != null)
                {
                    txt_nome.Text = produtoSelecionado.Nome;
                    txt_codigo.Text = produtoSelecionado.Codigo;
                    txt_qtde.Text = produtoSelecionado.Quantidade.ToString();
                    txt_preco.Text = produtoSelecionado.Preco.ToString();
                }
            }
        }
        //CONFIGURAÇÕES DO BOTÃO EDITAR
        private void btn_editar_Click(object sender, EventArgs e)
        {
            if (dgv_produtos.CurrentRow == null)
            {
                MessageBox.Show("Selecione um produto para editar.");
                return;
            }
            Produto produtoSelecionado =
                dgv_produtos.CurrentRow.DataBoundItem as Produto;
            if (produtoSelecionado == null)
            {
                MessageBox.Show("Selecione uma linha válida.");
                return;
            }
            if (!int.TryParse(txt_qtde.Text, out int quantidade))
            {
                MessageBox.Show("Quantidade inválida.");
                return;
            }
            if (!decimal.TryParse(txt_preco.Text, out decimal preco))
            {
                MessageBox.Show("Preço inválido.");
                return;
            }

            produtoSelecionado.Nome = txt_nome.Text;
            produtoSelecionado.Codigo = txt_codigo.Text;
            produtoSelecionado.Quantidade = quantidade;
            produtoSelecionado.Preco = preco;

            dgv_produtos.Refresh();
            LimparCampos();
            dgv_produtos.ClearSelection();
            dgv_produtos.CurrentCell = null;
            MessageBox.Show("Produto atualizado com sucesso!");
        }
        //CONFIGURAÇÕES DO BOTÃO BUSCAR
        private void btn_buscar_Click(object sender, EventArgs e)
        {
            string termo = txt_buscar.Text.ToLower();
            foreach (DataGridViewRow row in dgv_produtos.Rows)
            {
                Produto produto =
                    row.DataBoundItem as Produto;
                if (produto != null)
                {
                    if (produto.Nome.ToLower().Contains(termo) ||
                        produto.Codigo.ToLower().Contains(termo))
                    {
                        row.Selected = true;
                        dgv_produtos.CurrentCell = row.Cells[0];
                        txt_buscar.Clear();
                        return;
                    }
                }
            }
            MessageBox.Show("Produto não encontrado.");
        }

        //FUNÇÃO PARA DAR BAIXA NO ESTOQUE APÓS A VENDA DE UM PRODUTO.
        public void DarBaixaNoEstoque(string codigoProduto, int quantidadeVendida)
        {
            Produto produto = listaProdutos.FirstOrDefault(p => p.Codigo == codigoProduto);
            if (produto != null)
            {
                produto.Quantidade -= quantidadeVendida;
                if (produto.Quantidade < 0)
                    produto.Quantidade = 0;
                dgv_produtos.Refresh();
            }
        }
    }
}
