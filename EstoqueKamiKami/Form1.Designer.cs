namespace EstoqueKamiKami
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            tableLayoutPanel1 = new TableLayoutPanel();
            tlpBusca = new TableLayoutPanel();
            txt_buscar = new TextBox();
            lblPesquisar = new Label();
            btn_buscar = new Button();
            tlpCadastro = new TableLayoutPanel();
            btn_editar = new Button();
            btn_adicionar = new Button();
            txt_preco = new TextBox();
            txt_qtde = new TextBox();
            txt_codigo = new TextBox();
            txt_nome = new TextBox();
            lblNome = new Label();
            lblCodigo = new Label();
            lblQtde = new Label();
            lblPreco = new Label();
            tlpTabela = new TableLayoutPanel();
            btn_remover = new Button();
            dgv_produtos = new DataGridView();
            menuStrip1 = new MenuStrip();
            tstmenu_loja = new ToolStripMenuItem();
            tstItem_criarpedido = new ToolStripMenuItem();
            tstItem_andamento = new ToolStripMenuItem();
            tstItem_financeiro = new ToolStripMenuItem();
            tstMenu_usuario = new ToolStripMenuItem();
            tstItem_cadastro = new ToolStripMenuItem();
            tstItem_resetsenha = new ToolStripMenuItem();
            tstMenu_sair = new ToolStripMenuItem();
            tableLayoutPanel1.SuspendLayout();
            tlpBusca.SuspendLayout();
            tlpCadastro.SuspendLayout();
            tlpTabela.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgv_produtos).BeginInit();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 4;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 10F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 36.629406F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 63.370594F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 10F));
            tableLayoutPanel1.Controls.Add(tlpBusca, 2, 1);
            tableLayoutPanel1.Controls.Add(tlpCadastro, 1, 2);
            tableLayoutPanel1.Controls.Add(tlpTabela, 2, 2);
            tableLayoutPanel1.Dock = DockStyle.Fill;
            tableLayoutPanel1.Location = new Point(0, 0);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 4;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 45F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 67F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 10F));
            tableLayoutPanel1.Size = new Size(1184, 761);
            tableLayoutPanel1.TabIndex = 15;
            // 
            // tlpBusca
            // 
            tlpBusca.ColumnCount = 3;
            tlpBusca.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 90F));
            tlpBusca.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpBusca.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 110F));
            tlpBusca.Controls.Add(txt_buscar, 1, 1);
            tlpBusca.Controls.Add(lblPesquisar, 0, 0);
            tlpBusca.Controls.Add(btn_buscar, 2, 1);
            tlpBusca.Dock = DockStyle.Fill;
            tlpBusca.Location = new Point(442, 51);
            tlpBusca.Margin = new Padding(6);
            tlpBusca.Name = "tlpBusca";
            tlpBusca.RowCount = 2;
            tlpBusca.RowStyles.Add(new RowStyle(SizeType.Absolute, 23F));
            tlpBusca.RowStyles.Add(new RowStyle(SizeType.Absolute, 29F));
            tlpBusca.Size = new Size(725, 55);
            tlpBusca.TabIndex = 0;
            // 
            // txt_buscar
            // 
            txt_buscar.Dock = DockStyle.Fill;
            txt_buscar.Font = new Font("Segoe UI Light", 8.25F, FontStyle.Italic, GraphicsUnit.Point, 0);
            txt_buscar.Location = new Point(93, 26);
            txt_buscar.MaxLength = 100;
            txt_buscar.Name = "txt_buscar";
            txt_buscar.PlaceholderText = "Digite o nome ou código do produto";
            txt_buscar.Size = new Size(519, 22);
            txt_buscar.TabIndex = 1;
            // 
            // lblPesquisar
            // 
            lblPesquisar.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblPesquisar.AutoSize = true;
            lblPesquisar.Location = new Point(3, 8);
            lblPesquisar.Name = "lblPesquisar";
            lblPesquisar.Size = new Size(62, 15);
            lblPesquisar.TabIndex = 0;
            lblPesquisar.Text = "Pesquisar:";
            // 
            // btn_buscar
            // 
            btn_buscar.Dock = DockStyle.Fill;
            btn_buscar.Location = new Point(618, 26);
            btn_buscar.Name = "btn_buscar";
            btn_buscar.Size = new Size(104, 26);
            btn_buscar.TabIndex = 2;
            btn_buscar.Text = "PESQUISAR";
            btn_buscar.UseVisualStyleBackColor = true;
            btn_buscar.Click += btn_buscar_Click;
            // 
            // tlpCadastro
            // 
            tlpCadastro.ColumnCount = 1;
            tlpCadastro.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpCadastro.Controls.Add(btn_editar, 0, 9);
            tlpCadastro.Controls.Add(btn_adicionar, 0, 8);
            tlpCadastro.Controls.Add(txt_preco, 0, 7);
            tlpCadastro.Controls.Add(txt_qtde, 0, 5);
            tlpCadastro.Controls.Add(txt_codigo, 0, 3);
            tlpCadastro.Controls.Add(txt_nome, 0, 1);
            tlpCadastro.Controls.Add(lblNome, 0, 0);
            tlpCadastro.Controls.Add(lblCodigo, 0, 2);
            tlpCadastro.Controls.Add(lblQtde, 0, 4);
            tlpCadastro.Controls.Add(lblPreco, 0, 6);
            tlpCadastro.Dock = DockStyle.Fill;
            tlpCadastro.Location = new Point(22, 124);
            tlpCadastro.Margin = new Padding(12);
            tlpCadastro.Name = "tlpCadastro";
            tlpCadastro.RowCount = 10;
            tlpCadastro.RowStyles.Add(new RowStyle(SizeType.Absolute, 22F));
            tlpCadastro.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F));
            tlpCadastro.RowStyles.Add(new RowStyle(SizeType.Absolute, 22F));
            tlpCadastro.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F));
            tlpCadastro.RowStyles.Add(new RowStyle(SizeType.Absolute, 22F));
            tlpCadastro.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F));
            tlpCadastro.RowStyles.Add(new RowStyle(SizeType.Absolute, 22F));
            tlpCadastro.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F));
            tlpCadastro.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
            tlpCadastro.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
            tlpCadastro.Size = new Size(402, 615);
            tlpCadastro.TabIndex = 1;
            // 
            // btn_editar
            // 
            btn_editar.Location = new Point(3, 269);
            btn_editar.Name = "btn_editar";
            btn_editar.Size = new Size(120, 26);
            btn_editar.TabIndex = 10;
            btn_editar.Text = "EDITAR";
            btn_editar.UseVisualStyleBackColor = true;
            btn_editar.Click += btn_editar_Click;
            // 
            // btn_adicionar
            // 
            btn_adicionar.Anchor = AnchorStyles.Left;
            btn_adicionar.Location = new Point(3, 232);
            btn_adicionar.Name = "btn_adicionar";
            btn_adicionar.Size = new Size(120, 26);
            btn_adicionar.TabIndex = 9;
            btn_adicionar.Text = "ADICIONAR";
            btn_adicionar.UseVisualStyleBackColor = true;
            btn_adicionar.Click += btn_adicionar_Click;
            // 
            // txt_preco
            // 
            txt_preco.Dock = DockStyle.Fill;
            txt_preco.Font = new Font("Segoe UI Light", 8.25F, FontStyle.Italic, GraphicsUnit.Point, 0);
            txt_preco.Location = new Point(3, 193);
            txt_preco.MaxLength = 100;
            txt_preco.Name = "txt_preco";
            txt_preco.Size = new Size(396, 22);
            txt_preco.TabIndex = 8;
            // 
            // txt_qtde
            // 
            txt_qtde.Dock = DockStyle.Fill;
            txt_qtde.Font = new Font("Segoe UI Light", 8.25F, FontStyle.Italic, GraphicsUnit.Point, 0);
            txt_qtde.Location = new Point(3, 137);
            txt_qtde.MaxLength = 100;
            txt_qtde.Name = "txt_qtde";
            txt_qtde.Size = new Size(396, 22);
            txt_qtde.TabIndex = 7;
            // 
            // txt_codigo
            // 
            txt_codigo.Dock = DockStyle.Fill;
            txt_codigo.Font = new Font("Segoe UI Light", 8.25F, FontStyle.Italic, GraphicsUnit.Point, 0);
            txt_codigo.Location = new Point(3, 81);
            txt_codigo.MaxLength = 100;
            txt_codigo.Name = "txt_codigo";
            txt_codigo.ReadOnly = true;
            txt_codigo.Size = new Size(396, 22);
            txt_codigo.TabIndex = 6;
            // 
            // txt_nome
            // 
            txt_nome.Dock = DockStyle.Fill;
            txt_nome.Font = new Font("Segoe UI Light", 8.25F, FontStyle.Italic, GraphicsUnit.Point, 0);
            txt_nome.Location = new Point(3, 25);
            txt_nome.MaxLength = 100;
            txt_nome.Name = "txt_nome";
            txt_nome.Size = new Size(396, 22);
            txt_nome.TabIndex = 5;
            // 
            // lblNome
            // 
            lblNome.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblNome.AutoSize = true;
            lblNome.Location = new Point(3, 7);
            lblNome.Name = "lblNome";
            lblNome.Size = new Size(109, 15);
            lblNome.TabIndex = 1;
            lblNome.Text = "Nome do produto:";
            // 
            // lblCodigo
            // 
            lblCodigo.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblCodigo.AutoSize = true;
            lblCodigo.Location = new Point(3, 63);
            lblCodigo.Name = "lblCodigo";
            lblCodigo.Size = new Size(113, 15);
            lblCodigo.TabIndex = 2;
            lblCodigo.Text = "Código do produto:";
            // 
            // lblQtde
            // 
            lblQtde.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblQtde.AutoSize = true;
            lblQtde.Location = new Point(3, 119);
            lblQtde.Name = "lblQtde";
            lblQtde.Size = new Size(74, 15);
            lblQtde.TabIndex = 3;
            lblQtde.Text = "Quantidade:";
            // 
            // lblPreco
            // 
            lblPreco.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblPreco.AutoSize = true;
            lblPreco.Location = new Point(3, 175);
            lblPreco.Name = "lblPreco";
            lblPreco.Size = new Size(42, 15);
            lblPreco.TabIndex = 4;
            lblPreco.Text = "Preço:";
            // 
            // tlpTabela
            // 
            tlpTabela.ColumnCount = 1;
            tlpTabela.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpTabela.Controls.Add(btn_remover, 0, 1);
            tlpTabela.Controls.Add(dgv_produtos, 0, 0);
            tlpTabela.Dock = DockStyle.Fill;
            tlpTabela.Location = new Point(448, 124);
            tlpTabela.Margin = new Padding(12);
            tlpTabela.Name = "tlpTabela";
            tlpTabela.RowCount = 2;
            tlpTabela.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpTabela.RowStyles.Add(new RowStyle(SizeType.Absolute, 50F));
            tlpTabela.Size = new Size(713, 615);
            tlpTabela.TabIndex = 2;
            // 
            // btn_remover
            // 
            btn_remover.Anchor = AnchorStyles.Right;
            btn_remover.Location = new Point(590, 577);
            btn_remover.Name = "btn_remover";
            btn_remover.Size = new Size(120, 26);
            btn_remover.TabIndex = 3;
            btn_remover.Text = "REMOVER";
            btn_remover.UseVisualStyleBackColor = true;
            btn_remover.Click += btn_remover_Click;
            // 
            // dgv_produtos
            // 
            dgv_produtos.AllowUserToAddRows = false;
            dgv_produtos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgv_produtos.Dock = DockStyle.Fill;
            dgv_produtos.Location = new Point(3, 3);
            dgv_produtos.MultiSelect = false;
            dgv_produtos.Name = "dgv_produtos";
            dgv_produtos.ReadOnly = true;
            dgv_produtos.RowHeadersVisible = false;
            dgv_produtos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv_produtos.Size = new Size(707, 559);
            dgv_produtos.TabIndex = 0;
            dgv_produtos.CellClick += dgv_produtos_CellClick;
            // 
            // menuStrip1
            // 
            menuStrip1.BackColor = Color.Black;
            menuStrip1.Items.AddRange(new ToolStripItem[] { tstmenu_loja, tstMenu_usuario, tstMenu_sair });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(1184, 24);
            menuStrip1.TabIndex = 16;
            menuStrip1.Text = "menuStrip1";
            // 
            // tstmenu_loja
            // 
            tstmenu_loja.DropDownItems.AddRange(new ToolStripItem[] { tstItem_criarpedido, tstItem_andamento, tstItem_financeiro });
            tstmenu_loja.ForeColor = Color.White;
            tstmenu_loja.Name = "tstmenu_loja";
            tstmenu_loja.Size = new Size(46, 20);
            tstmenu_loja.Text = "LOJA";
            // 
            // tstItem_criarpedido
            // 
            tstItem_criarpedido.BackColor = Color.Black;
            tstItem_criarpedido.ForeColor = Color.White;
            tstItem_criarpedido.Name = "tstItem_criarpedido";
            tstItem_criarpedido.Size = new Size(197, 22);
            tstItem_criarpedido.Text = "Criar Pedido";
            // 
            // tstItem_andamento
            // 
            tstItem_andamento.BackColor = Color.Black;
            tstItem_andamento.ForeColor = Color.White;
            tstItem_andamento.Name = "tstItem_andamento";
            tstItem_andamento.Size = new Size(197, 22);
            tstItem_andamento.Text = "Pedido em Andamento";
            // 
            // tstItem_financeiro
            // 
            tstItem_financeiro.BackColor = Color.Black;
            tstItem_financeiro.ForeColor = Color.White;
            tstItem_financeiro.Name = "tstItem_financeiro";
            tstItem_financeiro.Size = new Size(197, 22);
            tstItem_financeiro.Text = "Financeiro";
            // 
            // tstMenu_usuario
            // 
            tstMenu_usuario.DropDownItems.AddRange(new ToolStripItem[] { tstItem_cadastro, tstItem_resetsenha });
            tstMenu_usuario.ForeColor = Color.White;
            tstMenu_usuario.Name = "tstMenu_usuario";
            tstMenu_usuario.Size = new Size(68, 20);
            tstMenu_usuario.Text = "USUÁRIO";
            // 
            // tstItem_cadastro
            // 
            tstItem_cadastro.BackColor = Color.Black;
            tstItem_cadastro.ForeColor = Color.White;
            tstItem_cadastro.Name = "tstItem_cadastro";
            tstItem_cadastro.Size = new Size(242, 22);
            tstItem_cadastro.Text = "Gerenciamento de Funcionários";
            // 
            // tstItem_resetsenha
            // 
            tstItem_resetsenha.BackColor = Color.Black;
            tstItem_resetsenha.ForeColor = Color.White;
            tstItem_resetsenha.Name = "tstItem_resetsenha";
            tstItem_resetsenha.Size = new Size(242, 22);
            tstItem_resetsenha.Text = "Reset de Senha";
            // 
            // tstMenu_sair
            // 
            tstMenu_sair.ForeColor = Color.White;
            tstMenu_sair.Name = "tstMenu_sair";
            tstMenu_sair.Size = new Size(43, 20);
            tstMenu_sair.Text = "SAIR";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ControlLightLight;
            ClientSize = new Size(1184, 761);
            Controls.Add(menuStrip1);
            Controls.Add(tableLayoutPanel1);
            Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            ForeColor = SystemColors.ControlText;
            Icon = (Icon)resources.GetObject("$this.Icon");
            MainMenuStrip = menuStrip1;
            MinimumSize = new Size(800, 500);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Estoque KamiKami";
            Load += Form1_Load;
            tableLayoutPanel1.ResumeLayout(false);
            tlpBusca.ResumeLayout(false);
            tlpBusca.PerformLayout();
            tlpCadastro.ResumeLayout(false);
            tlpCadastro.PerformLayout();
            tlpTabela.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgv_produtos).EndInit();
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private TableLayoutPanel tableLayoutPanel1;
        private MenuStrip menuStrip1;
        private ToolStripMenuItem tstmenu_loja;
        private ToolStripMenuItem tstMenu_usuario;
        private ToolStripMenuItem tstMenu_sair;
        private TableLayoutPanel tlpBusca;
        private TextBox txt_buscar;
        private Label lblPesquisar;
        private Button btn_buscar;
        private TableLayoutPanel tlpCadastro;
        private Button btn_editar;
        private Button btn_adicionar;
        private TextBox txt_preco;
        private TextBox txt_qtde;
        private TextBox txt_codigo;
        private TextBox txt_nome;
        private Label lblNome;
        private Label lblCodigo;
        private Label lblQtde;
        private Label lblPreco;
        private TableLayoutPanel tlpTabela;
        private DataGridView dgv_produtos;
        private Button btn_remover;
        private ToolStripMenuItem tstItem_criarpedido;
        private ToolStripMenuItem tstItem_andamento;
        private ToolStripMenuItem tstItem_financeiro;
        private ToolStripMenuItem tstItem_estoque;
        private ToolStripMenuItem tstItem_cadastro;
        private ToolStripMenuItem tstItem_resetsenha;
    }
}
