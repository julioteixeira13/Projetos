using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using PanificaSoft.Dados;

namespace PanificaSoft.View
{
    /// <summary>
    /// Interaction logic for FrmConsultarProduto.xaml
    /// </summary>
    public partial class FrmConsultarProduto : Window
    {
        ProdutoRepositorio negocioProduto;
        public FrmEntradaProduto frmEntradaProduto;
        public FrmSaidaProduto frmSaidaProduto;
        public FrmConsultarProduto()
        {
            InitializeComponent();
            negocioProduto = new ProdutoRepositorio();
        }
        public FrmConsultarProduto(FrmEntradaProduto frm)
        {
            InitializeComponent();
            frmEntradaProduto = frm;
            negocioProduto = new ProdutoRepositorio();
        }

        public FrmConsultarProduto(FrmSaidaProduto frm)
        {
            InitializeComponent();
            frmSaidaProduto = frm;
            negocioProduto = new ProdutoRepositorio();
        }

        private void btnConsultarProduto_Click(object sender, RoutedEventArgs e)
        {

            var listarTodos = negocioProduto.ListarTodos();
            dgProdutoConsultar.ItemsSource = listarTodos;
        }

        private void btnConsultarProdutoPorCodigoNome_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (txtCodigoConsultar.Text == "" && txtDescricaoConsultar.Text == "")
                {
                    System.Windows.MessageBox.Show("Tem que preencher o CÓDIGO ou a DESCRIÇÃO para realizar uma consulta ao PRODUTO", "Consultar", MessageBoxButton.OK, MessageBoxImage.Information);
                    return;
                }
                else
                {
                    if (txtCodigoConsultar.Text.Trim() != "")
                    {
                        var pesquisarPorCodigo = negocioProduto.PesquisarProdutoPorCodigo(int.Parse(txtCodigoConsultar.Text));
                        dgProdutoConsultar.ItemsSource = pesquisarPorCodigo;
                        return;
                    }
                    if (txtDescricaoConsultar.Text != "")
                    {
                        var pesquisarPorNome = negocioProduto.PesquisarProdutoPorNome(txtDescricaoConsultar.Text);
                        dgProdutoConsultar.ItemsSource = pesquisarPorNome;
                    }
                }
                txtCodigoConsultar.Text = "";
                txtDescricaoConsultar.Text = "";
            }
            catch (Exception)
            {
                System.Windows.MessageBox.Show("Aconteceu algum ao realizar uma consulta ao ESTOQUE", "Consultar", MessageBoxButton.OK, MessageBoxImage.Information);
            }      
        }

        private void btnConsultarAtivo_Click(object sender, RoutedEventArgs e)
        {
            var listaAtivo = negocioProduto.ListarProdutoAtivo();
            dgProdutoConsultar.ItemsSource = listaAtivo;
        }

        private void btnSelecionarProduto_Click(object sender, RoutedEventArgs e)
        {
            if (dgProdutoConsultar.SelectedItem == null)
            {
                MessageBox.Show("Nenhum Produto foi Selecionado");
                return;
            }
            View_Produto produtoSelecionada = new View_Produto();
            produtoSelecionada = dgProdutoConsultar.SelectedItem as View_Produto;
            //string ProdutoDescricao = produtoSelecionada.DescricaoProduto;
            //int CodigoProduto = produtoSelecionada.IDProduto;


            if (Application.Current.Windows.OfType<FrmEntradaProduto>().Count() > 0)
            {
                frmEntradaProduto.txtCodigoItemEntrada.Text=produtoSelecionada.IDProduto.ToString();
                frmEntradaProduto.txtDescricaoProduto.Text = produtoSelecionada.DescricaoProduto;
                frmEntradaProduto.txtValorUnitItem.Text = produtoSelecionada.PrecoCompra.ToString();
                this.Close();
            }
            else if (Application.Current.Windows.OfType<FrmSaidaProduto>().Count() > 0)
            {
                frmSaidaProduto.txtCodigoProdutoItem.Text = produtoSelecionada.IDProduto.ToString();
                frmSaidaProduto.txtDescricaoProduto.Text = produtoSelecionada.DescricaoProduto;
                frmSaidaProduto.txtValorUnitItem.Text = produtoSelecionada.PrecoVenda.ToString();
                this.Close();
            }
            else
            {
                MessageBox.Show("O Formulário entrada de produto ou de Saída de Produto não está aberto!\nPara clicar neste Botão terá que está realizando uma\n ENTRADA DE PRODUTO ou SAÍDA DE PRODUTO no ESTABELECIMENTO !\n Obrigado !");
            }

        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            var listarTodos = negocioProduto.ListarProdutoAtivo();
            dgProdutoConsultar.ItemsSource = listarTodos;
        }
    }
}
