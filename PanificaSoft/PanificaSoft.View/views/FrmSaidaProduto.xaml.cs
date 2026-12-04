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
    /// Interaction logic for FrmSaidaProduto.xaml
    /// </summary>
    public partial class FrmSaidaProduto : Window
    {
        RegistroSaidaRepositorio negocioRegSaida;
        int codigoOperacao;
        public FrmSaidaProduto()
        {
            InitializeComponent();
            negocioRegSaida = new RegistroSaidaRepositorio();
        }
        static string login;
        static string perfil;
        static int codigoUsuario;
        public void AcessoPermitido()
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
                    btnAbrirSaidaProduto.Visibility = System.Windows.Visibility.Collapsed;
                }
                if (permissao.Alterar == false)
                {
                    btnFinalizarSaidaProduto.Visibility = System.Windows.Visibility.Collapsed;
                }
                if (permissao.Excluir == false)
                {
                    btnDesativarSaidaProduto.Visibility = System.Windows.Visibility.Collapsed;
                }
            }

        }
        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            CarregaCombo();
            AcessoPermitido();
            btnAbrirSaidaProduto.IsEnabled = false;

            DesabilitarBotoes();
            txtQtdItem.IsEnabled = false;
            //txtValorUnitItem.IsEnabled = true;
            txtDescricaoProduto.IsEnabled = false;
        }
        private void DesabilitarBotoes()
        {
            txtCodigoProdutoItem.IsEnabled = false;
            txtCodigoBarras.IsEnabled = false;
            txtQtdItem.IsEnabled = false;
            txtDescricaoProduto.IsEnabled = false;
            txtValorUnitItem.IsEnabled = false;
            btnIncluirItem.Visibility = Visibility.Hidden;
            btnRetirarItem.Visibility = Visibility.Hidden;
        }
        private void HabilitarBotoes()
        {
            txtCodigoSaidaProduto.IsEnabled = true;
            txtCodigoBarras.IsEnabled = true;
            txtQtdItem.IsEnabled = true;
            txtDescricaoProduto.IsEnabled = true;
            txtValorUnitItem.IsEnabled = true;
            btnIncluirItem.Visibility = Visibility.Visible;
            btnRetirarItem.Visibility = Visibility.Visible;

        }
        private void btnNovaSaida_Click(object sender, RoutedEventArgs e)
        {
            cboOperacao.Focus();
            btnFinalizarSaidaProduto.Visibility = System.Windows.Visibility.Visible;
            txtCodigoUsuario.IsEnabled = true;
            txtUsuarioLogado.IsEnabled = true;
            //txtCodigoOperacao.IsEnabled = true;
            //txtTipoOperacao.IsEnabled = true;
            cboOperacao.IsEnabled = true;
            txtCodigoProdutoItem.IsEnabled = true;

            HabilitarBotoes();
            LimpaControles();
            dgSaidaProduto.ItemsSource = null;
            btnAbrirSaidaProduto.IsEnabled = true;
            txtCodigoUsuario.Text = codigoUsuario.ToString();
            txtUsuarioLogado.Text = login;

        }

        private void btnCancelarSaida_Click(object sender, RoutedEventArgs e)
        {
            btnNovaSaida.Focus();
            btnAbrirSaidaProduto.IsEnabled = false;
            LimpaControles();
            dgSaidaProduto.ItemsSource = null;
            DesabilitarBotoes();
        }

        private void btnAbrirSaidaProduto_Click(object sender, RoutedEventArgs e)
        {
            RegistroSaida registro = new RegistroSaida();
            try
            {

                registro.DataSaida = DateTime.Now.Date;
                //registro.IDOperacao = int.Parse(txtCodigoOperacao.Text);
                registro.IDOperacao = codigoOperacao;
                registro.IDUsuario = codigoUsuario;
                if (rdbNao.IsChecked == true)
                {
                    registro.EstornoSaida = false;
                }
                else
                {
                    registro.EstornoSaida = true;
                }
                if (rdbFinalizado.IsChecked == true)
                {
                    System.Windows.MessageBox.Show("Não é possivel Abrir a Saída de Produto,sem tê-la aberto ", "Confirmar", MessageBoxButton.OK, MessageBoxImage.Information);
                    return;
                }
                registro.SituacaoSaida = false;

                //if (ValidarCampos(registro) == false)
                //{
                //    return;
                //}

                var codigo = negocioRegSaida.IncluirRegistroSaida(registro);

                Window_Loaded(sender, e);

                txtCodigoSaidaProduto.Text = codigo.ToString();

                HabilitarBotoes();
                //LimpaControles();
                CarregaDataGrid();
                btnAbrirSaidaProduto.IsEnabled = false;
                System.Windows.MessageBox.Show("Saída de produto incluido Código:  " + codigo, "Movimentação de Saída", MessageBoxButton.OK, MessageBoxImage.Information);
                txtCodigoBarras.Focus();
            }
            catch (Exception)
            {
                //if (txtCodigoOperacao.Text == "")
                //{
                //    System.Windows.MessageBox.Show("Preencha o Código da Operação ", "Confirmar", MessageBoxButton.OK, MessageBoxImage.Information);
                //    return;
                //}
                //if (txtTipoOperacao.Text == "")
                //{
                //    System.Windows.MessageBox.Show("Preencha o Tipo da Operação ", "Confirmar", MessageBoxButton.OK, MessageBoxImage.Information);
                //    return;
                //}
                if (cboOperacao.SelectedItem == null)
                {
                    System.Windows.MessageBox.Show("Preencha o Tipo da Operação ", "Confirmar", MessageBoxButton.OK, MessageBoxImage.Information);
                    return;
                }
                System.Windows.MessageBox.Show("Erro ao abrir Saída de Produto ", "AVISO", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void btnFinalizarSaidaProduto_Click(object sender, RoutedEventArgs e)
        {
            try
            {

                if (txtCodigoSaidaProduto.Text.Trim() == "")
                {
                    System.Windows.MessageBox.Show("tem que informa o código da Saída para finalizar a movimentação de Saída de Produto ", "Confirmar", MessageBoxButton.OK, MessageBoxImage.Information);
                    return;
                }
                RegistroSaida registro = new RegistroSaida();
                registro.IDRegistroSaida = int.Parse(txtCodigoSaidaProduto.Text);
                registro.DataSaida = DateTime.Now.Date;
                //registro.IDOperacao = int.Parse(txtCodigoOperacao.Text);
                registro.IDOperacao = codigoOperacao;
                registro.IDUsuario = codigoUsuario;

                if (rdbNao.IsChecked == true)
                {
                    registro.EstornoSaida = false;
                }
                else
                {
                    registro.EstornoSaida = true;
                }
                //if (rdbFinalizado.IsChecked == true)
                //{

                registro.SituacaoSaida = true;
                //}
                //else
                //{
                //    System.Windows.MessageBox.Show("Não é possivel finalizar a Saída de Produto,sem marca-lo como finalizado ", "Confirmar", MessageBoxButton.OK, MessageBoxImage.Information);
                //    return;
                //}
                if (ValidarCampos(registro) == false)
                {
                    return;
                }
                negocioRegSaida.FinalizarSaida(registro);

                //LimpaControles();
                CarregaDataGrid();
                btnAbrirSaidaProduto.IsEnabled = false;
                LimpaControles();
                Window_Loaded(sender, e);
                System.Windows.MessageBox.Show("Saída de produto Finalizado Código:  " + registro.IDRegistroSaida.ToString(), "Movimentação de Saída ", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception)
            {

                System.Windows.MessageBox.Show("Erro ao Finalizar a Saída de Produto ", "AVISO", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void btnDesativarSaidaProduto_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                RegistroSaidaRepositorio negocioRegistro = new RegistroSaidaRepositorio();
                var registroSaida = negocioRegSaida.ListaPorCodigo(int.Parse(txtCodigoSaidaProduto.Text));
                var retornoAtivo = negocioRegistro.VerificarSaidaFinalizada(Convert.ToBoolean(registroSaida.EstornoSaida));
                if (retornoAtivo == true)
                {
                    System.Windows.MessageBox.Show("Está Saída de Produto ja foi Estornada,Portanto não poderá fazer está operação novamente  ", "Confirmar", MessageBoxButton.OK, MessageBoxImage.Information);
                    return;
                }

                if (txtCodigoSaidaProduto.Text.Trim() == "")
                {
                    System.Windows.MessageBox.Show("tem que informa o código da Saída para Estorna a movimentação de Saída de Produto ", "Confirmar", MessageBoxButton.OK, MessageBoxImage.Information);
                    return;
                }

                RegistroSaida registro = new RegistroSaida();
                registro.IDRegistroSaida = int.Parse(txtCodigoSaidaProduto.Text);
                registro.DataSaida = DateTime.Now.Date;
                //registro.IDOperacao = int.Parse(txtCodigoOperacao.Text);
                registro.IDOperacao = codigoOperacao;
                registro.IDUsuario = codigoUsuario;


                if (rdbNao.IsChecked == true)
                {
                    System.Windows.MessageBox.Show("Não é possivel Estornar a Saída de Produto,sem marca-lo como SIM ", "Confirmar", MessageBoxButton.OK, MessageBoxImage.Information);
                    return;
                }

                registro.EstornoSaida = true;
                registro.SituacaoSaida = true;

                var rollbackEstoque = negocioRegSaida.BuscarCodigoRollbackEstoque(registro.IDRegistroSaida);

                EstoqueRepositorio negocioEstoque = new EstoqueRepositorio();
                foreach (var item in rollbackEstoque)
                {
                    Estoque estoque = new Estoque();
                    estoque.IDProduto = item.IDProduto;
                    estoque.QuantidadeEstocada = Convert.ToInt32(item.QuantidadeSaida);
                    negocioEstoque.SomaEntradaEstoque(estoque);

                    EstoqueMovimentado estoqueMovimento = new EstoqueMovimentado();
                    estoqueMovimento.IDProduto = item.IDProduto;
                    estoqueMovimento.IDUsuario = registro.IDUsuario;
                    estoqueMovimento.QuantidadeEstMovimento = item.QuantidadeSaida;
                    estoqueMovimento.DataHora = DateTime.Now.Date;
                    estoqueMovimento.EntrouSaiu = "ESTORNO SAÍDA";
                    negocioEstoque.InserirExtratoEstoqueMovimentado(estoqueMovimento);
                }
                negocioRegSaida.FinalizarSaida(registro);

                CarregaDataGrid();
                btnAbrirSaidaProduto.IsEnabled = false;
                LimpaControles();
                Window_Loaded(sender, e);
                System.Windows.MessageBox.Show("Saída de produto ESTORNADO Código:  " + registro.IDRegistroSaida.ToString(), "Desativar a Saída de Produto", MessageBoxButton.OK, MessageBoxImage.Information);

            }
            catch (Exception)
            {
                System.Windows.MessageBox.Show("Erro ao abrir Saída de Produto ", "AVISO", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void txtCodigoSaidaProduto_LostKeyboardFocus(object sender, KeyboardFocusChangedEventArgs e)
        {
            try
            {
                RegistroSaidaRepositorio negocioRegistro = new RegistroSaidaRepositorio();
                UsuarioRepositorio negocioUsuario = new UsuarioRepositorio();
                //FornecedorRepositorio negocioFornecedor = new FornecedorRepositorio();
                var registroSaida = negocioRegSaida.ListaPorCodigo(int.Parse(txtCodigoSaidaProduto.Text));
                var retornoAtivo = negocioRegistro.VerificarSaidaFinalizada(Convert.ToBoolean(registroSaida.EstornoSaida));
                var retornoSituacao = negocioRegistro.VerificarSaidaFinalizada(Convert.ToBoolean(registroSaida.SituacaoSaida));

                if (retornoSituacao == true || retornoAtivo == true)
                {
                    txtCodigoUsuario.IsEnabled = false;
                    txtUsuarioLogado.IsEnabled = false;
                    //txtCodigoOperacao.IsEnabled = false;
                    //txtTipoOperacao.IsEnabled = false;
                    txtValorUnitItem.IsEnabled = false;
                    cboOperacao.IsEnabled = false;
                    txtCodigoProdutoItem.IsEnabled = false;
                    txtCodigoBarras.IsEnabled = false;
                    txtQtdItem.IsEnabled = false;
                    txtDescricaoProduto.IsEnabled = false;
                    btnFinalizarSaidaProduto.Visibility = System.Windows.Visibility.Hidden;
                    btnIncluirItem.Visibility = System.Windows.Visibility.Hidden;
                    btnRetirarItem.Visibility = System.Windows.Visibility.Hidden;
                    txtCodigoUsuario.Text = registroSaida.IDUsuario.ToString();
                    //txtCodigoOperacao.Text = registroSaida.IDOperacao.ToString();
                    var loginUsuario = negocioUsuario.ListaPorCodigo(registroSaida.IDUsuario);
                    var tipoOperacao = negocioRegistro.ListaOperacaoPorCodigo(registroSaida.IDOperacao);
                    txtUsuarioLogado.Text = loginUsuario.Login;
                    //txtTipoOperacao.Text = tipoOperacao.TipoOperacao;
                    cboOperacao.Text = tipoOperacao.TipoOperacao;
                    if (registroSaida.EstornoSaida == true)
                    {
                        rdbSim.IsChecked = true;
                    }
                    else
                    {
                        rdbNao.IsChecked = true;
                    }
                    if (registroSaida.SituacaoSaida == false)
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
                    //txtCodigoOperacao.IsEnabled = true;
                    //txtTipoOperacao.IsEnabled = true;
                    txtValorUnitItem.IsEnabled = true;
                    cboOperacao.IsEnabled = true;
                    txtCodigoProdutoItem.IsEnabled = true;
                    txtCodigoBarras.IsEnabled = true;
                    txtQtdItem.IsEnabled = true;
                    txtDescricaoProduto.IsEnabled = true;
                    btnFinalizarSaidaProduto.Visibility = System.Windows.Visibility.Visible;
                    btnIncluirItem.Visibility = System.Windows.Visibility.Visible;
                    btnRetirarItem.Visibility = System.Windows.Visibility.Visible;
                }

                if (txtCodigoSaidaProduto.Text.Trim() != "")
                {

                    if (registroSaida == null)
                    {
                        txtCodigoSaidaProduto.Focus();
                    }
                    else
                    {
                        txtCodigoUsuario.Text = registroSaida.IDUsuario.ToString();
                        //txtCodigoOperacao.Text = registroSaida.IDOperacao.ToString();
                        var loginUsuario = negocioUsuario.ListaPorCodigo(registroSaida.IDUsuario);
                        var tipoOperacao = negocioRegistro.ListaOperacaoPorCodigo(registroSaida.IDOperacao);
                        txtUsuarioLogado.Text = loginUsuario.Login;
                        //txtTipoOperacao.Text = tipoOperacao.TipoOperacao;
                        cboOperacao.Text = tipoOperacao.TipoOperacao;
                        if (registroSaida.EstornoSaida == true)
                        {
                            rdbSim.IsChecked = true;
                        }
                        else
                        {
                            rdbNao.IsChecked = true;
                        }
                        if (registroSaida.SituacaoSaida == false)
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
                    txtCodigoSaidaProduto.Text = "";
                }


            }
            catch (Exception)
            {
                System.Windows.MessageBox.Show("Não existe esse Código no sistema  \n", "Confirmar", MessageBoxButton.OK);
                txtCodigoUsuario.IsEnabled = true;
                txtUsuarioLogado.IsEnabled = true;
                //txtCodigoOperacao.IsEnabled = true;
                //txtTipoOperacao.IsEnabled = true;
                cboOperacao.IsEnabled = true;
                txtCodigoProdutoItem.IsEnabled = true;
                txtValorUnitItem.IsEnabled = true;
                txtQtdItem.IsEnabled = true;
                txtDescricaoProduto.IsEnabled = true;
                btnFinalizarSaidaProduto.Visibility = System.Windows.Visibility.Visible;
                btnIncluirItem.Visibility = System.Windows.Visibility.Visible;
                btnRetirarItem.Visibility = System.Windows.Visibility.Visible;
                rdbAberto.IsChecked = true;
                rdbAberto.IsChecked = true;
                LimpaControles();
                btnNovaSaida.Focus();
            }
        }

        //private void txtCódigoOperacao_LostKeyboardFocus(object sender, KeyboardFocusChangedEventArgs e)
        //{
        //    try
        //    {
        //        RegistroSaidaRepositorio negocioRegistro = new RegistroSaidaRepositorio();
        //        if (txtCodigoOperacao.Text.Trim() != "")
        //        {
        //            var codigoOperacao = negocioRegistro.ListaOperacaoPorCodigo(int.Parse(txtCodigoOperacao.Text));
        //            if (codigoOperacao == null)
        //            {
        //                txtCodigoOperacao.Focus();
        //            }
        //            else
        //            {
        //                txtTipoOperacao.Text = codigoOperacao.TipoOperacao;
        //            }
        //        }
        //        else
        //        {
        //            txtTipoOperacao.Text = "";
        //        }
        //    }
        //    catch (Exception)
        //    {
        //        System.Windows.MessageBox.Show("Não existe esse Código no sistema  \n", "Confirmar", MessageBoxButton.OK);
        //        LimpaControles();
        //        btnNovaSaida.Focus();
        //    }
        //}

        private void btnIncluirItem_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                EstoqueRepositorio negocioEstoque = new EstoqueRepositorio();
                RegistroSaidaItem registro = new RegistroSaidaItem();
                registro.IDProduto = int.Parse(txtCodigoProdutoItem.Text);
                registro.IDRegistroSaida = int.Parse(txtCodigoSaidaProduto.Text);
                registro.QuantidadeSaida = int.Parse(txtQtdItem.Text);
                //mexeu no preço 09/11/15
                registro.PrecoSaida = decimal.Parse(txtValorUnitItem.Text);
                if (ValidarCampos(registro) == false)
                {
                    return;
                }
                var estoqueDisponivel = negocioEstoque.QuantidadeDisponivel(Convert.ToInt32(registro.QuantidadeSaida), registro.IDProduto);
                if (estoqueDisponivel.Count() == 0)
                {
                    System.Windows.MessageBox.Show("Não e possivel retirar a quantidade de  " + registro.QuantidadeSaida.ToString() + " produto do estoque. ", "Desativar a Saída de Produto", MessageBoxButton.OK, MessageBoxImage.Information);
                    return;
                }
                negocioRegSaida.IncluirItem(registro);
                var codigo = negocioEstoque.VerificarDuplicidade(registro.IDProduto);
                if (codigo.Count() > 0)
                {
                    Estoque estoque = new Estoque();
                    estoque.IDProduto = int.Parse(txtCodigoProdutoItem.Text);
                    estoque.QuantidadeEstocada = int.Parse(txtQtdItem.Text);
                    negocioEstoque.SubtraiEntradaEstoque(estoque);
                    EstoqueMovimentado estoqueMovimento = new EstoqueMovimentado();
                    estoqueMovimento.IDProduto = estoque.IDProduto;
                    estoqueMovimento.IDUsuario = codigoUsuario;
                    estoqueMovimento.QuantidadeEstMovimento = estoque.QuantidadeEstocada;
                    estoqueMovimento.DataHora = DateTime.Now.Date;
                    estoqueMovimento.EntrouSaiu = "SAIU";
                    negocioEstoque.InserirExtratoEstoqueMovimentado(estoqueMovimento);
                }
                else
                {
                    System.Windows.MessageBox.Show("Não existe este PRODUTO no estoque ", "Confirmar", MessageBoxButton.OK, MessageBoxImage.Information);
                    //negocioEstoque.InserirEntradaEstoque(estoque);
                }
                CarregaDataGrid();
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
                View_SaidaProdutoItem item = (View_SaidaProdutoItem)dgSaidaProduto.SelectedItem;
                negocioRegSaida.ExcluirItem(item.IDRegistroSaidaItem);

                Estoque estoque = new Estoque();
                estoque.IDProduto = item.IDProduto;
                estoque.QuantidadeEstocada = Convert.ToInt32(item.QuantidadeSaida);
                EstoqueRepositorio negocioEstoque = new EstoqueRepositorio();
                negocioEstoque.SomaEntradaEstoque(estoque);
                EstoqueMovimentado estoqueMovimento = new EstoqueMovimentado();
                estoqueMovimento.IDProduto = estoque.IDProduto;
                estoqueMovimento.IDUsuario = codigoUsuario;
                estoqueMovimento.QuantidadeEstMovimento = estoque.QuantidadeEstocada;
                estoqueMovimento.DataHora = DateTime.Now.Date;
                estoqueMovimento.EntrouSaiu = "CANCELOU SAÍDA";
                negocioEstoque.InserirExtratoEstoqueMovimentado(estoqueMovimento);
                CarregaDataGrid();
            }
            catch (Exception)
            {

                System.Windows.MessageBox.Show("Tem que selecionar a linha do GRID para remover o item \n", "Confirmar", MessageBoxButton.OK);
            }

        }

        private void LimpaControles()
        {
            txtCodigoSaidaProduto.Text = "";
            txtCodigoUsuario.Text = "";
            txtUsuarioLogado.Text = "";
            //txtCodigoOperacao.Text = "";
            //txtTipoOperacao.Text = "";
            cboOperacao.SelectedIndex = -1;
            txtCodigoProdutoItem.Text = "";

            txtQtdItem.Text = "";
            txtCodigoBarras.Text = "";
            txtDescricaoProduto.Text = "";
            dgSaidaProduto.ItemsSource = null;
        }
        private void LimpaControlesItem()
        {
            txtCodigoProdutoItem.Text = "";
            txtCodigoBarras.Text = "";
            txtQtdItem.Text = "";
            txtDescricaoProduto.Text = "";

        }
        private void CarregaDataGrid()
        {
            dgSaidaProduto.ItemsSource = negocioRegSaida.selecionaItensRegistroSaida(int.Parse(txtCodigoSaidaProduto.Text));

        }

        private bool ValidarCampos(object obj)
        {
            var erros = Validacao.getValidationErros(obj);
            if (erros.Count() > 0)
            {
                foreach (var error in erros)
                {
                    System.Windows.MessageBox.Show((error.ErrorMessage));
                    break;
                }
                return false;
            }
            else
            {
                return true;
            }
        }

        private void txtCodigoBarras_KeyUp(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.Key == Key.Enter)
                {
                    if (txtQtdItem.Text != "")
                    {
                        ProdutoRepositorio negocioProduto = new ProdutoRepositorio();
                        var produto = negocioProduto.ListaPorCodigoBarras(txtCodigoBarras.Text);
                        EstoqueRepositorio negocioEstoque = new EstoqueRepositorio();
                        RegistroSaidaItem registro = new RegistroSaidaItem();
                        registro.IDProduto = produto.IDProduto;
                        registro.IDRegistroSaida = int.Parse(txtCodigoSaidaProduto.Text);
                        registro.QuantidadeSaida = int.Parse(txtQtdItem.Text);
                        //mexeu no Preco 11/11/2015
                        var BuscarPrecoSaida = negocioProduto.ListaPorCodigoProdutoPrecoVenda(produto.IDProduto);
                        //txtValorUnitItem.Text = BuscarPrecoSaida.PrecoVenda.ToString();
                        //registro.PrecoSaida = decimal.Parse(txtValorUnitItem.Text);
                        registro.PrecoSaida = BuscarPrecoSaida.PrecoVenda;
                        var estoqueDisponivel = negocioEstoque.QuantidadeDisponivel(Convert.ToInt32(registro.QuantidadeSaida), registro.IDProduto);
                        if (estoqueDisponivel.Count() == 0)
                        {
                            System.Windows.MessageBox.Show("Não e possivel retirar a quantidade de  " + registro.QuantidadeSaida.ToString() + " produto do estoque. ", "Estoque Indisponível", MessageBoxButton.OK, MessageBoxImage.Information);
                            LimpaControlesItem();
                            return;
                        }
                        negocioRegSaida.IncluirItem(registro);
                        var codigo = negocioEstoque.VerificarDuplicidade(registro.IDProduto);
                        Estoque estoque = new Estoque();
                        estoque.IDProduto = produto.IDProduto;
                        estoque.QuantidadeEstocada = int.Parse(txtQtdItem.Text); ;
                        if (codigo.Count() > 0)
                        {
                            negocioEstoque.SubtraiEntradaEstoque(estoque);
                            EstoqueMovimentado estoqueMovimento = new EstoqueMovimentado();
                            estoqueMovimento.IDProduto = estoque.IDProduto;
                            estoqueMovimento.IDUsuario = codigoUsuario;
                            estoqueMovimento.QuantidadeEstMovimento = estoque.QuantidadeEstocada;
                            estoqueMovimento.DataHora = DateTime.Now.Date;
                            estoqueMovimento.EntrouSaiu = "SAIU";
                            negocioEstoque.InserirExtratoEstoqueMovimentado(estoqueMovimento);
                        }
                        else
                        {
                            System.Windows.MessageBox.Show("Não existe este PRODUTO no estoque ", "Confirmar", MessageBoxButton.OK, MessageBoxImage.Information);

                        }
                        CarregaDataGrid();
                        LimpaControlesItem();
                    }
                    else
                    {
                        ProdutoRepositorio negocioProduto = new ProdutoRepositorio();
                        var produto = negocioProduto.ListaPorCodigoBarras(txtCodigoBarras.Text);
                        int qtd = 1;
                        EstoqueRepositorio negocioEstoque = new EstoqueRepositorio();
                        RegistroSaidaItem registro = new RegistroSaidaItem();
                        registro.IDProduto = produto.IDProduto;
                        registro.IDRegistroSaida = int.Parse(txtCodigoSaidaProduto.Text);
                        registro.QuantidadeSaida = qtd;
                        //mexeu no Preco 11/11/2015
                        var BuscarPrecoSaida = negocioProduto.ListaPorCodigoProdutoPrecoVenda(produto.IDProduto);
                        registro.PrecoSaida = BuscarPrecoSaida.PrecoVenda;
                        var estoqueDisponivel = negocioEstoque.QuantidadeDisponivel(Convert.ToInt32(registro.QuantidadeSaida), registro.IDProduto);
                        if (estoqueDisponivel.Count() == 0)
                        {
                            System.Windows.MessageBox.Show("Não e possivel retirar a quantidade de  " + registro.QuantidadeSaida.ToString() + " produto do estoque. ", "Estoque Indisponível", MessageBoxButton.OK, MessageBoxImage.Information);
                            LimpaControlesItem();
                            return;
                        }
                        negocioRegSaida.IncluirItem(registro);
                        var codigo = negocioEstoque.VerificarDuplicidade(registro.IDProduto);
                        Estoque estoque = new Estoque();
                        estoque.IDProduto = produto.IDProduto;
                        estoque.QuantidadeEstocada = qtd;
                        if (codigo.Count() > 0)
                        {
                            negocioEstoque.SubtraiEntradaEstoque(estoque);
                            EstoqueMovimentado estoqueMovimento = new EstoqueMovimentado();
                            estoqueMovimento.IDProduto = estoque.IDProduto;
                            estoqueMovimento.IDUsuario = codigoUsuario;
                            estoqueMovimento.QuantidadeEstMovimento = estoque.QuantidadeEstocada;
                            estoqueMovimento.DataHora = DateTime.Now.Date;
                            estoqueMovimento.EntrouSaiu = "SAIU";
                            negocioEstoque.InserirExtratoEstoqueMovimentado(estoqueMovimento);
                        }
                        else
                        {
                            System.Windows.MessageBox.Show("Não existe este PRODUTO no estoque ", "Confirmar", MessageBoxButton.OK, MessageBoxImage.Information);

                        }
                        CarregaDataGrid();
                        LimpaControlesItem();
                    }

                }
            }
            catch (Exception)
            {
                txtCodigoBarras.Text = "";
                Window_Loaded(sender, e);
                System.Windows.MessageBox.Show("Houve um erro ao inserir o ITEM da Saída  \n", "Confirmar", MessageBoxButton.OK);

            }
        }

        private void btnSair_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void txtCodigoSaidaProduto_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            Formatacao.FormatarSomenteNumero(ref e);
        }

        private void txtCodigoProdutoItem_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            Formatacao.FormatarSomenteNumero(ref e);
        }

        private void txtQtdItem_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            Formatacao.FormatarSomenteNumero(ref e);
        }

        private void btnBuscarProduto_Click(object sender, RoutedEventArgs e)
        {
            FrmConsultarProduto frm = new FrmConsultarProduto(this);
            frm.Owner = this;
            frm.Show();
        }

        private void cboOperacao_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            //codigoFuncionario = (int)cboUsuario.SelectedValue;
            if (cboOperacao.SelectedItem != null)
            {

                Operacao operacao = (Operacao)cboOperacao.SelectedItem;
                codigoOperacao = operacao.IDOperacao;
            }
        }
        private void CarregaCombo()
        {
            var lista = negocioRegSaida.ListarTodasOperacao();
            cboOperacao.ItemsSource = lista;
            cboOperacao.DisplayMemberPath = "TipoOperacao";
            cboOperacao.SelectedValuePath = "IDOperacao";

        }
    }
}
