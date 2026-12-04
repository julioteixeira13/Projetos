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
    /// Interaction logic for FrmEntradaProduto.xaml
    /// </summary>
    public partial class FrmEntradaProduto : Window
    {
        RegistroEntradaRepositorio negocioRegEntrada;
        //int codigoProdutoItem;
        public FrmEntradaProduto()
        {
            InitializeComponent();
            negocioRegEntrada = new RegistroEntradaRepositorio();
        }
        static string login;
        static string perfil;
        static int codigoUsuario;
        public void AcessoPermitido()
        {
            try
            {
                LoginRepositorio negocioLogar = new LoginRepositorio();
                PermissaoUsuario permissao = new PermissaoUsuario();
                permissao = negocioLogar.PermisaoAcessoSistema(FrmLogin.UsuarioConectado);

                if (permissao != null)
                {
                    codigoUsuario = permissao.Usuario.IDUsuario;
                    login = permissao.Usuario.Login;
                    perfil = permissao.Perfil.NomePerfil;
                    if (permissao.Incluir == false)
                    {
                        btnSalvarEntradaProduto.Visibility = System.Windows.Visibility.Collapsed;
                    }
                    if (permissao.Alterar == false)
                    {
                        btnAlterarEntradaProduto.Visibility = System.Windows.Visibility.Collapsed;
                    }
                    if (permissao.Excluir == false)
                    {
                        btnExcluirEntradaProduto.Visibility = System.Windows.Visibility.Collapsed;
                    }
                }
                else
                {
                    System.Windows.MessageBox.Show("O acesso não está permitido para esse usuário,Tem que colocar as regras de acesso no cadastro de USUÁRIO", "Confirmar", MessageBoxButton.OK, MessageBoxImage.Question);
                    return;
                }
            }
            catch (Exception)
            {
                System.Windows.MessageBox.Show("O acesso não está permitido para esse usuário,Tem que colocar as regras de acesso no cadastro de USUÁRIO", "Confirmar", MessageBoxButton.OK, MessageBoxImage.Question);
                return;
            }

        }
        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            AcessoPermitido();
            btnSalvarEntradaProduto.IsEnabled = false;
            DesabilitarBotoes();

        }
        private void DesabilitarBotoes()
        {
            txtCodigoItemEntrada.IsEnabled = false;
            txtCodigoBarras.IsEnabled = false;
            txtQuantidadeItem.IsEnabled = false;
            txtValorUnitItem.IsEnabled = false;
            txtDescricaoProduto.IsEnabled = false;
            btnIncluirItem.Visibility = Visibility.Hidden;
            btnRetirarItem.Visibility = Visibility.Hidden;
        }
        private void HabilitarBotoes()
        {
            txtCodigoItemEntrada.IsEnabled = true;
            txtCodigoBarras.IsEnabled = true;
            txtQuantidadeItem.IsEnabled = true;
            txtValorUnitItem.IsEnabled = true;
            txtDescricaoProduto.IsEnabled = true;
            btnIncluirItem.Visibility = Visibility.Visible;
            btnRetirarItem.Visibility = Visibility.Visible;
        }
        private void btnNovoEntradaProduto_Click(object sender, RoutedEventArgs e)
        {
            txtCodigoFornecedorEntrada.Focus();
            btnAlterarEntradaProduto.Visibility = System.Windows.Visibility.Visible;
            txtCodigoUsuario.IsEnabled = true;
            txtUsuarioLogado.IsEnabled = true;
            txtCodigoFornecedorEntrada.IsEnabled = true;
            txtRazaoSocialEntrada.IsEnabled = true;
            txtCodigoItemEntrada.IsEnabled = true;

            HabilitarBotoes();
            LimpaControles();
            dgEntradaProduto.ItemsSource = null;
            btnSalvarEntradaProduto.IsEnabled = true;
            txtCodigoUsuario.Text = codigoUsuario.ToString();
            txtUsuarioLogado.Text = login;

        }

        private void btnCancelarEntradaProduto_Click(object sender, RoutedEventArgs e)
        {
            btnNovoEntradaProduto.Focus();
            btnSalvarEntradaProduto.IsEnabled = false;
            LimpaControles();
            dgEntradaProduto.ItemsSource = null;
            DesabilitarBotoes();
        }

        private void btnSalvarEntradaProduto_Click(object sender, RoutedEventArgs e)
        {
            RegistroEntrada registro = new RegistroEntrada();
            try
            {
                registro.DataEntrada = DateTime.Now.Date;
                registro.IDFornecedor = int.Parse(txtCodigoFornecedorEntrada.Text);
                registro.IDUsuario = codigoUsuario;
                if (rdbNao.IsChecked == true)
                {
                    registro.EstornoEntrada = false;
                }
                else
                {
                    registro.EstornoEntrada = true;
                }
                if (rdbFinalizado.IsChecked == true)
                {
                    System.Windows.MessageBox.Show("Não é possivel finalizar a Entrada de Produto,sem tê-la aberto ", "Confirmar", MessageBoxButton.OK, MessageBoxImage.Information);
                    return;
                }

                registro.SituacaoEntrada = false;
                //if (ValidarCampos(registro) == false)
                //{
                //    return;
                //}

                var codigo = negocioRegEntrada.Incluir(registro);

                Window_Loaded(sender, e);

                txtCodigoEntradaProduto.Text = codigo.ToString();

                HabilitarBotoes();
                //LimpaControles();
                CarregaDataGrid();
                btnSalvarEntradaProduto.IsEnabled = false;
                System.Windows.MessageBox.Show("Entrada de produto Aberta Código:  " + codigo, "Abrir Movimentação", MessageBoxButton.OK, MessageBoxImage.Information);
                txtCodigoBarras.Focus();
            }
            catch (Exception)
            {
                if (txtCodigoFornecedorEntrada.Text == "")
                {
                    System.Windows.MessageBox.Show("Preencha o Código do Fornecedor ", "Confirmar", MessageBoxButton.OK, MessageBoxImage.Information);
                    return;
                }
                if (txtRazaoSocialEntrada.Text == "")
                {
                    System.Windows.MessageBox.Show("Preencha a Razão Social do Fornecedor ", "Confirmar", MessageBoxButton.OK, MessageBoxImage.Information);
                    return;
                }
                System.Windows.MessageBox.Show("Erro ao abrir Entrada de Produto ", "AVISO", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void btnAlterarEntradaProduto_Click(object sender, RoutedEventArgs e)
        {
            RegistroEntrada registro = new RegistroEntrada();
            try
            {

                if (txtCodigoEntradaProduto.Text.Trim() == "")
                {
                    System.Windows.MessageBox.Show("tem que informa o código da entrada para finalizar a movimentação de Entrada de Produto ", "Confirmar", MessageBoxButton.OK, MessageBoxImage.Information);
                    return;
                }
                registro.IDRegistroEntrada = int.Parse(txtCodigoEntradaProduto.Text);
                registro.DataEntrada = DateTime.Now.Date;
                registro.IDFornecedor = int.Parse(txtCodigoFornecedorEntrada.Text);
                registro.IDUsuario = codigoUsuario;

                if (rdbNao.IsChecked == true)
                {
                    registro.EstornoEntrada = false;
                }
                else
                {
                    registro.EstornoEntrada = true;
                }
                //if (rdbFinalizado.IsChecked == true)
                //{

                    registro.SituacaoEntrada = true;
                //}
                //else
                //{
                //    System.Windows.MessageBox.Show("Não é possivel finalizar a Entrada de Produto,sem marca-lo como finalizado ", "Confirmar", MessageBoxButton.OK, MessageBoxImage.Information);
                //    return;
                //}

                if (ValidarCampos(registro) == false)
                {
                    return;
                }
                negocioRegEntrada.FinalizarEntrada(registro);
                CarregaDataGrid();
                LimpaControles();
                Window_Loaded(sender, e);
                btnSalvarEntradaProduto.IsEnabled = false;
                System.Windows.MessageBox.Show("Entrada de produto Finalizado Código:  " + registro.IDRegistroEntrada.ToString(), "Finalizar Movimentação", MessageBoxButton.OK, MessageBoxImage.Information);

            }
            catch (Exception)
            {
                if (ValidarCampos(registro) == false)
                    return;
                System.Windows.MessageBox.Show("Erro ao Finalizar Entrada de Produto ", "AVISO", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void btnExcluirEntradaProduto_Click(object sender, RoutedEventArgs e)
        {
            /// NESTE SERA feito o estorno da entrada de material e da rollback no estoque
            try
            {
                RegistroEntradaRepositorio negocioRegistro = new RegistroEntradaRepositorio();
                var registroEntrada = negocioRegEntrada.ListaPorCodigo(int.Parse(txtCodigoEntradaProduto.Text));
                var retornoAtivo = negocioRegistro.VerificarEntradaFinalizada(Convert.ToBoolean(registroEntrada.EstornoEntrada));
                if (retornoAtivo == true)
                {
                    System.Windows.MessageBox.Show("Está Entrada de Produto ja foi estornada,portanto não poderá fazer está operação novamente  ", "Confirmar", MessageBoxButton.OK, MessageBoxImage.Information);
                    return;
                }

                if (txtCodigoEntradaProduto.Text.Trim() == "")
                {
                    System.Windows.MessageBox.Show("tem que informa o código da entrada para finalizar a movimentação de Entrada de Produto ", "Confirmar", MessageBoxButton.OK, MessageBoxImage.Information);
                    return;
                }

                RegistroEntrada registro = new RegistroEntrada();
                registro.IDRegistroEntrada = int.Parse(txtCodigoEntradaProduto.Text);
                registro.DataEntrada = DateTime.Now.Date;
                registro.IDFornecedor = int.Parse(txtCodigoFornecedorEntrada.Text);
                registro.IDUsuario = codigoUsuario;


                if (rdbNao.IsChecked == true)
                {
                    System.Windows.MessageBox.Show("Não é possivel Estornar a Entrada de Produto,sem marca-lo como SIM ", "Confirmar", MessageBoxButton.OK, MessageBoxImage.Information);
                    return;
                }

                registro.EstornoEntrada = true;
                registro.SituacaoEntrada = true;
                var rollbackEstoque = negocioRegEntrada.BuscarCodigoRollbackEstoque(registro.IDRegistroEntrada);

                EstoqueRepositorio negocioEstoque = new EstoqueRepositorio();
                foreach (var item in rollbackEstoque)
                {
                    Estoque estoque = new Estoque();
                    estoque.IDProduto = item.IDProduto;
                    estoque.QuantidadeEstocada = Convert.ToInt32(item.QuantidadeEntrada);
                    negocioEstoque.SubtraiEntradaEstoque(estoque);

                    EstoqueMovimentado estoqueMovimento = new EstoqueMovimentado();
                    estoqueMovimento.IDProduto = item.IDProduto;
                    estoqueMovimento.IDUsuario = registro.IDUsuario;
                    estoqueMovimento.QuantidadeEstMovimento = item.QuantidadeEntrada;
                    estoqueMovimento.DataHora = DateTime.Now.Date;
                    estoqueMovimento.EntrouSaiu = "ESTORNO ENTRADA";
                    negocioEstoque.InserirExtratoEstoqueMovimentado(estoqueMovimento);
                }
                negocioRegEntrada.FinalizarEntrada(registro);

                CarregaDataGrid();
                LimpaControles();
                Window_Loaded(sender, e);
                btnSalvarEntradaProduto.IsEnabled = false;
                System.Windows.MessageBox.Show("Entrada de produto Finalizado Código:  " + registro.IDRegistroEntrada.ToString(), "Estornar Movimentação", MessageBoxButton.OK, MessageBoxImage.Information);

            }
            catch (Exception)
            {

                System.Windows.MessageBox.Show("Erro ao Estornar Entrada de Produto ", "AVISO", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void btnSair_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void txtCodigoEntradaProduto_LostKeyboardFocus(object sender, KeyboardFocusChangedEventArgs e)
        {
            try
            {
                RegistroEntradaRepositorio negocioRegistro = new RegistroEntradaRepositorio();
                UsuarioRepositorio negocioUsuario = new UsuarioRepositorio();
                FornecedorRepositorio negocioFornecedor = new FornecedorRepositorio();
                var registroEntrada = negocioRegEntrada.ListaPorCodigo(int.Parse(txtCodigoEntradaProduto.Text));
                var retornoAtivo = negocioRegistro.VerificarEntradaFinalizada(Convert.ToBoolean(registroEntrada.EstornoEntrada));
                var retornoSituacao = negocioRegistro.VerificarEntradaFinalizada(Convert.ToBoolean(registroEntrada.SituacaoEntrada));

                if (retornoSituacao == true || retornoAtivo == true)
                {
                    //txtCodigoEntradaProduto.Text = "";
                    txtCodigoUsuario.IsEnabled = false;
                    txtUsuarioLogado.IsEnabled = false;
                    txtCodigoFornecedorEntrada.IsEnabled = false;
                    txtRazaoSocialEntrada.IsEnabled = false;
                    txtCodigoItemEntrada.IsEnabled = false;
                    txtCodigoBarras.IsEnabled = false;
                    txtQuantidadeItem.IsEnabled = false;
                    txtValorUnitItem.IsEnabled = false;
                    txtDescricaoProduto.IsEnabled = false;
                    btnAlterarEntradaProduto.Visibility = System.Windows.Visibility.Hidden;
                    btnIncluirItem.Visibility = System.Windows.Visibility.Hidden;
                    btnRetirarItem.Visibility = System.Windows.Visibility.Hidden;
                    txtCodigoUsuario.Text = registroEntrada.IDUsuario.ToString();
                    txtCodigoFornecedorEntrada.Text = registroEntrada.IDFornecedor.ToString();
                    var loginUsuario = negocioUsuario.ListaPorCodigo(registroEntrada.IDUsuario);
                    var razaoSocial = negocioFornecedor.ListaPorCodigo(registroEntrada.IDFornecedor);
                    txtUsuarioLogado.Text = loginUsuario.Login;
                    txtRazaoSocialEntrada.Text = razaoSocial.RazaoSocial;
                    if (registroEntrada.EstornoEntrada == true)
                    {
                        rdbSim.IsChecked = true;
                    }
                    else
                    {
                        rdbNao.IsChecked = true;
                    }
                    if (registroEntrada.SituacaoEntrada == false)
                    {
                        rdbAberto.IsChecked = true;
                    }
                    else
                    {
                        rdbFinalizado.IsChecked = true;
                    }

                    CarregaDataGrid();
                }
                else
                {
                    txtCodigoUsuario.IsEnabled = true;
                    txtUsuarioLogado.IsEnabled = true;
                    txtCodigoFornecedorEntrada.IsEnabled = true;
                    txtRazaoSocialEntrada.IsEnabled = true;
                    txtCodigoItemEntrada.IsEnabled = true;
                    txtCodigoBarras.IsEnabled = true;
                    txtQuantidadeItem.IsEnabled = true;
                    txtValorUnitItem.IsEnabled = true;
                    txtDescricaoProduto.IsEnabled = true;
                    btnAlterarEntradaProduto.Visibility = System.Windows.Visibility.Visible;
                    btnIncluirItem.Visibility = System.Windows.Visibility.Visible;
                    btnRetirarItem.Visibility = System.Windows.Visibility.Visible;
                }

                if (txtCodigoEntradaProduto.Text.Trim() != "")
                {

                    if (registroEntrada == null)
                    {
                        txtCodigoEntradaProduto.Focus();
                    }
                    else
                    {
                        txtCodigoUsuario.Text = registroEntrada.IDUsuario.ToString();
                        txtCodigoFornecedorEntrada.Text = registroEntrada.IDFornecedor.ToString();
                        var loginUsuario = negocioUsuario.ListaPorCodigo(registroEntrada.IDUsuario);
                        var razaoSocial = negocioFornecedor.ListaPorCodigo(registroEntrada.IDFornecedor);
                        txtUsuarioLogado.Text = loginUsuario.Login;
                        txtRazaoSocialEntrada.Text = razaoSocial.RazaoSocial;
                        if (registroEntrada.EstornoEntrada == true)
                        {
                            rdbSim.IsChecked = true;
                        }
                        else
                        {
                            rdbNao.IsChecked = true;
                        }
                        if (registroEntrada.SituacaoEntrada == false)
                        {
                            rdbAberto.IsChecked = true;
                        }
                        else
                        {
                            rdbFinalizado.IsChecked = true;
                        }
                        CarregaDataGrid();
                    }
                }
                else
                {
                    txtCodigoEntradaProduto.Text = "";
                }


            }
            catch (Exception)
            {
                System.Windows.MessageBox.Show("Não existe esse Código no sistema  \n", "Confirmar", MessageBoxButton.OK);
                txtCodigoUsuario.IsEnabled = true;
                txtUsuarioLogado.IsEnabled = true;
                txtCodigoFornecedorEntrada.IsEnabled = true;
                txtRazaoSocialEntrada.IsEnabled = true;
                txtCodigoItemEntrada.IsEnabled = true;

                HabilitarBotoes();
                btnAlterarEntradaProduto.Visibility = System.Windows.Visibility.Visible;
                btnIncluirItem.Visibility = System.Windows.Visibility.Visible;
                btnRetirarItem.Visibility = System.Windows.Visibility.Visible;
                LimpaControles();
                btnNovoEntradaProduto.Focus();
            }
        }

        private void btnIncluirItem_Click(object sender, RoutedEventArgs e)
        {
            try
            {

                EstoqueRepositorio negocioEstoque = new EstoqueRepositorio();
                RegistroEntradaItem registro = new RegistroEntradaItem();
                registro.IDProduto = int.Parse(txtCodigoItemEntrada.Text);
                registro.IDRegistroEntrada = int.Parse(txtCodigoEntradaProduto.Text);
                registro.QuantidadeEntrada = int.Parse(txtQuantidadeItem.Text);
                registro.PrecoEntrada = decimal.Parse(txtQuantidadeItem.Text);
                if (ValidarCampos(registro) == false)
                {
                    return;
                }
                negocioRegEntrada.IncluirItem(registro);
                var codigo = negocioEstoque.VerificarDuplicidade(registro.IDProduto);
                Estoque estoque = new Estoque();
                estoque.IDProduto = int.Parse(txtCodigoItemEntrada.Text);
                estoque.QuantidadeEstocada = int.Parse(txtQuantidadeItem.Text);
                if (codigo.Count() > 0)
                {
                    negocioEstoque.SomaEntradaEstoque(estoque);
                }
                else
                {
                    negocioEstoque.InserirEntradaEstoque(estoque);
                }
                EstoqueMovimentado estoqueMovimento = new EstoqueMovimentado();
                estoqueMovimento.IDProduto = estoque.IDProduto;
                estoqueMovimento.IDUsuario = codigoUsuario;
                estoqueMovimento.QuantidadeEstMovimento = estoque.QuantidadeEstocada;
                estoqueMovimento.DataHora = DateTime.Now.Date;
                estoqueMovimento.EntrouSaiu = "ENTROU";
                negocioEstoque.InserirExtratoEstoqueMovimentado(estoqueMovimento);
                CarregaDataGrid();
                LimpaControlesItem();
            }
            catch (Exception)
            {

                MessageBox.Show("Aconteceu um erro ao Inserir o ITEM");
            }


        }

        private void btnRetirarItem_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                View_EntradaProdutoItem item = (View_EntradaProdutoItem)dgEntradaProduto.SelectedItem;
                negocioRegEntrada.ExcluirItem(item.IDRegistroEntradaItem);

                Estoque estoque = new Estoque();
                estoque.IDProduto = item.IDProduto;
                estoque.QuantidadeEstocada = Convert.ToInt32(item.QuantidadeEntrada);
                EstoqueRepositorio negocioEstoque = new EstoqueRepositorio();

                negocioEstoque.SubtraiEntradaEstoque(estoque);
                EstoqueMovimentado estoqueMovimento = new EstoqueMovimentado();
                estoqueMovimento.IDProduto = estoque.IDProduto;
                estoqueMovimento.IDUsuario = codigoUsuario;
                estoqueMovimento.QuantidadeEstMovimento = estoque.QuantidadeEstocada;
                estoqueMovimento.DataHora = DateTime.Now.Date;
                estoqueMovimento.EntrouSaiu = "CANCELOU ENTRADA";
                negocioEstoque.InserirExtratoEstoqueMovimentado(estoqueMovimento);
                CarregaDataGrid();
            }
            catch (Exception)
            {

                MessageBox.Show("Tem que selecionar o ITEM no grid para retira esse produto");
            }

        }

        private void LimpaControles()
        {
            txtCodigoEntradaProduto.Text = "";
            txtCodigoUsuario.Text = "";
            txtUsuarioLogado.Text = "";
            txtCodigoFornecedorEntrada.Text = "";
            txtRazaoSocialEntrada.Text = "";
            txtCodigoItemEntrada.Text = "";
            txtCodigoBarras.Text = "";
            txtQuantidadeItem.Text = "";
            txtValorUnitItem.Text = "";
            txtDescricaoProduto.Text = "";
            dgEntradaProduto.ItemsSource = null;
        }
        private void LimpaControlesItem()
        {
            txtCodigoItemEntrada.Text = "";
            txtCodigoBarras.Text = "";
            txtQuantidadeItem.Text = "";
            txtValorUnitItem.Text = "";
            txtDescricaoProduto.Text = "";

        }
        private void CarregaDataGrid()
        {
            dgEntradaProduto.ItemsSource = negocioRegEntrada.selecionaItensRegistroEntrada(int.Parse(txtCodigoEntradaProduto.Text));

        }
        private bool ValidarCampos(object obj)
        {
            var erros = Validacao.getValidationErros(obj);
            if (erros.Count() > 0)
            {
                foreach (var error in erros)
                {
                    System.Windows.MessageBox.Show((error.ErrorMessage));

                }
                return false;
            }
            else
            {
                return true;
            }
        }

        private void txtCodigoFornecedorEntrada_LostKeyboardFocus(object sender, KeyboardFocusChangedEventArgs e)
        {
            try
            {
                FornecedorRepositorio negocioFornecedor = new FornecedorRepositorio();
                if (txtCodigoFornecedorEntrada.Text.Trim() != "")
                {
                    var codigoFornecedor = negocioFornecedor.ListaPorCodigo(int.Parse(txtCodigoFornecedorEntrada.Text));
                    if (codigoFornecedor == null)
                    {
                        txtCodigoFornecedorEntrada.Focus();
                    }
                    else
                    {
                        txtRazaoSocialEntrada.Text = codigoFornecedor.RazaoSocial;

                    }
                }
                else
                {
                    txtRazaoSocialEntrada.Text = "";
                }
            }
            catch (Exception)
            {
                System.Windows.MessageBox.Show("Não existe esse Código no sistema  \n", "Confirmar", MessageBoxButton.OK);
                LimpaControles();
                btnNovoEntradaProduto.Focus();
            }
        }

        private void txtCodigoBarras_KeyUp(object sender, KeyEventArgs e)
        {
            try
            {

                if (e.Key == Key.Enter)
                {
                    if (txtQuantidadeItem.Text != "")
                    {
                        //txtQuantidadeItem.Text = txtCodigoBarras.Text;
                        //txtCodigoBarras.Text = "";
                        //txtCodigoBarras.Focus();
                        ProdutoRepositorio negocioProduto = new ProdutoRepositorio();
                        var produto = negocioProduto.ListaPorCodigoBarras(txtCodigoBarras.Text);

                        txtValorUnitItem.Text = produto.PrecoCompra.ToString();

                        EstoqueRepositorio negocioEstoque = new EstoqueRepositorio();
                        RegistroEntradaItem registro = new RegistroEntradaItem();
                        registro.IDProduto = produto.IDProduto;
                        registro.IDRegistroEntrada = int.Parse(txtCodigoEntradaProduto.Text);
                        registro.QuantidadeEntrada = int.Parse(txtQuantidadeItem.Text);
                        //mexeu no preço 09/11/15
                        registro.PrecoEntrada = produto.PrecoCompra;

                        negocioRegEntrada.IncluirItem(registro);
                        var codigo = negocioEstoque.VerificarDuplicidade(registro.IDProduto);
                        Estoque estoque = new Estoque();
                        estoque.IDProduto = produto.IDProduto;
                        estoque.QuantidadeEstocada = int.Parse(txtQuantidadeItem.Text);
                        if (codigo.Count() > 0)
                        {
                            negocioEstoque.SomaEntradaEstoque(estoque);
                        }
                        else
                        {
                            negocioEstoque.InserirEntradaEstoque(estoque);
                        }
                        EstoqueMovimentado estoqueMovimento = new EstoqueMovimentado();
                        estoqueMovimento.IDProduto = estoque.IDProduto;
                        estoqueMovimento.IDUsuario = codigoUsuario;
                        estoqueMovimento.QuantidadeEstMovimento = estoque.QuantidadeEstocada;
                        estoqueMovimento.DataHora = DateTime.Now.Date;
                        estoqueMovimento.EntrouSaiu = "ENTROU";
                        negocioEstoque.InserirExtratoEstoqueMovimentado(estoqueMovimento);
                        CarregaDataGrid();
                        LimpaControlesItem();


                    }
                    else
                    {
                        ProdutoRepositorio negocioProduto = new ProdutoRepositorio();
                        var produto = negocioProduto.ListaPorCodigoBarras(txtCodigoBarras.Text);
                        int qtd = 1;

                        txtValorUnitItem.Text = produto.PrecoCompra.ToString();

                        EstoqueRepositorio negocioEstoque = new EstoqueRepositorio();
                        RegistroEntradaItem registro = new RegistroEntradaItem();
                        registro.IDProduto = produto.IDProduto;
                        registro.IDRegistroEntrada = int.Parse(txtCodigoEntradaProduto.Text);
                        registro.QuantidadeEntrada = qtd;
                        //mexeu no preço 09/11/15
                        registro.PrecoEntrada = produto.PrecoCompra;
                        negocioRegEntrada.IncluirItem(registro);
                        var codigo = negocioEstoque.VerificarDuplicidade(registro.IDProduto);
                        Estoque estoque = new Estoque();
                        estoque.IDProduto = produto.IDProduto;
                        estoque.QuantidadeEstocada = qtd;
                        if (codigo.Count() > 0)
                        {
                            negocioEstoque.SomaEntradaEstoque(estoque);
                        }
                        else
                        {
                            negocioEstoque.InserirEntradaEstoque(estoque);
                        }
                        EstoqueMovimentado estoqueMovimento = new EstoqueMovimentado();
                        estoqueMovimento.IDProduto = estoque.IDProduto;
                        estoqueMovimento.IDUsuario = codigoUsuario;
                        estoqueMovimento.QuantidadeEstMovimento = estoque.QuantidadeEstocada;
                        estoqueMovimento.DataHora = DateTime.Now.Date;
                        estoqueMovimento.EntrouSaiu = "ENTROU";
                        negocioEstoque.InserirExtratoEstoqueMovimentado(estoqueMovimento);
                        CarregaDataGrid();
                        LimpaControlesItem();
                    }

                }

            }
            catch (Exception)
            {
                txtCodigoBarras.Text = "";
                Window_Loaded(sender, e);
                System.Windows.MessageBox.Show("Houve um erro ao inserir o ITEM da Entrada  \n", "Confirmar", MessageBoxButton.OK);
            }

        }

        private void txtCodigoEntradaProduto_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            Formatacao.FormatarSomenteNumero(ref e);
        }

        private void txtCodigoFornecedorEntrada_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            Formatacao.FormatarSomenteNumero(ref e);
        }

        private void txtCodigoItemEntrada_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            Formatacao.FormatarSomenteNumero(ref e);
        }

        private void btnBuscarProduto_Click(object sender, RoutedEventArgs e)
        {
            FrmConsultarProduto frm = new FrmConsultarProduto(this);
            frm.Owner = this;
            frm.Show();
        }

    }
}
