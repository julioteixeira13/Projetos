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
    /// Interaction logic for FrmPreco.xaml
    /// </summary>
    public partial class FrmPreco : Window
    {
        //List<Produto> ListaCodigoTodosProdutos; 
        int codigoProduto;
        ProdutoRepositorio negocioProduto;
        public FrmPreco()
        {
            InitializeComponent();
            negocioProduto = new ProdutoRepositorio();
        }
        static string login;
        static string perfil;
        public void AcessoPermitido()
        {
            LoginRepositorio negocioLogar = new LoginRepositorio();
            PermissaoUsuario permissao = new PermissaoUsuario();
            permissao = negocioLogar.PermisaoAcessoSistema(FrmLogin.UsuarioConectado);

            if (permissao != null)
            {
                login = permissao.Usuario.Login;
                perfil = permissao.Perfil.NomePerfil;
                if (permissao.Incluir == false)
                {
                    btnReajustarPreco.Visibility = System.Windows.Visibility.Collapsed;
                }
               
            }

        }
        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            AcessoPermitido();
            CarregaCombo();
        }

        private void btnReajustarPreco_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                Preco precoIncluir = new Preco();
                precoIncluir.Percentual = decimal.Parse(txtPercentualReajuste.Text);
                if (rdbAlterarUmProduto.IsChecked == true)
                {
                    //txtPrecoCompra.Visibility = System.Windows.Visibility.Visible;
                    //cboProdutoPreco.Visibility = System.Windows.Visibility.Visible;
                    //txtCodigoPreco.Visibility = System.Windows.Visibility.Visible;
                   
                    precoIncluir.PrecoVenda = decimal.Parse(txtPrecoCompra.Text);
                    precoIncluir.IDProduto = codigoProduto;
                    var codigoPrecoDuplicado = negocioProduto.VerificarDuplicidadeCodigoPreco(precoIncluir.IDProduto);
                    if (codigoPrecoDuplicado.Count() == 0)
                    {
                        negocioProduto.IncluirPrecoProduto(precoIncluir);
                    }
                    else
                    {
                        Preco precoAlterar = new Preco();
                        precoAlterar.Percentual = decimal.Parse(txtPercentualReajuste.Text);
                        //precoAlterar.PrecoVenda = decimal.Parse(txtPrecoCompra.Text);
                        precoAlterar.IDProduto = codigoProduto;
                        negocioProduto.AlterarPrecoProduto(precoIncluir);
                    }
                }
                else
                {
                    Window_Loaded(sender, e);
                    var lista = negocioProduto.ListarProduto();
                    
                    //txtPrecoCompra.Visibility = System.Windows.Visibility.Hidden;
                    //cboProdutoPreco.Visibility = System.Windows.Visibility.Hidden;
                    //txtCodigoPreco.Visibility = System.Windows.Visibility.Hidden;
                    //preco.Percentual = decimal.Parse(txtPercentualReajuste.Text);
                    negocioProduto.ReajustarPrecoDeProdutos(Convert.ToDecimal(precoIncluir.Percentual));
                }
                limpaControles();              
                System.Windows.MessageBox.Show("Preço do produto  Reajustado  ", "Reajustar Preço", MessageBoxButton.OK, MessageBoxImage.Information);
                Window_Loaded(sender, e);
            }
            catch (Exception)
            {

                MessageBox.Show("PREENCHA TODOS OS CAMPOS");
            }
           
        }

        private void cboProdutoPreco_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            //codigoProduto = (int)cboProdutoPreco.SelectedValue;
            if (cboProdutoPreco.SelectedItem != null)
            {

                Produto produto = (Produto)cboProdutoPreco.SelectedItem;
                txtPrecoCompra.Text = produto.PrecoCompra.ToString();
                txtCodigoPreco.Text = produto.IDProduto.ToString();
                //txtValorUnitItem.Text = produto.PrecoCompra.ToString();
                codigoProduto = produto.IDProduto;
            }
        }
        private void CarregaCombo()
        {
         
            var lista = negocioProduto.ListarProduto();
            cboProdutoPreco.ItemsSource = lista;
            cboProdutoPreco.DisplayMemberPath = "DescricaoProduto";
            cboProdutoPreco.SelectedValuePath = "IDProduto";

            
        }
        private void limpaControles()
        {
            txtCodigoPreco.Text = "";
            txtPercentualReajuste.Text = "";
            txtPrecoCompra.Text = "";
            cboProdutoPreco.SelectedIndex = -1;
        }
        private void txtCodigoPreco_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            Formatacao.FormatarSomenteNumero(ref e);
        }

        private void txtPercentualReajuste_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            Formatacao.FormatarSomenteNumero(ref e);
        }

        private void txtPrecoCompra_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            Formatacao.FormatarSomenteNumero(ref e);
        }

        private void txtPrecoCompra_KeyDown(object sender, KeyEventArgs e)
        {
            Formatacao.FormatarMoeda(ref txtPrecoCompra);
        }
    }
}
