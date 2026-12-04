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
    /// Interaction logic for FrmOrdemServico.xaml
    /// </summary>
    public partial class FrmOrdemServico : Window
    {
        OrdemServicoRepositorio negocioOS;
        int CodigoEquipamento;
        public FrmOrdemServico()
        {
            InitializeComponent();
            negocioOS = new OrdemServicoRepositorio();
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
                    btnAbrirOS.Visibility = System.Windows.Visibility.Collapsed;
                }
                if (permissao.Alterar == false)
                {
                    btnFinalizarOS.Visibility = System.Windows.Visibility.Collapsed;
                }
                if (permissao.Excluir == false)
                {
                    btnDesativarOS.Visibility = System.Windows.Visibility.Collapsed;
                }
            }

        }
        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            AcessoPermitido();
            btnAbrirOS.IsEnabled = false;
            CarregaCombo();
            DesabilitarBotoes();
        }
        private void btnNovoOS_Click(object sender, RoutedEventArgs e)
        {
            txtCodigoPrestadorServico.Focus();
            HabilitarBotoes();
            LimpaControles();
            dgOrdemServico.ItemsSource = null;
            btnAbrirOS.IsEnabled = true;
            txtCodigoUsuario.Text = codigoUsuario.ToString();
            txtUsuarioLogado.Text = login;
         
        }
        private void btnCancelarOS_Click(object sender, RoutedEventArgs e)
        {
            btnNovoOS.Focus();
            btnAbrirOS.IsEnabled = false;
            LimpaControles();
            DesabilitarBotoes();
            dgOrdemServico.ItemsSource = null;

        }

        private void btnAbrirOS_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                OrdemServico ordem = new OrdemServico();

                ordem.DataOS = DateTime.Now.Date;
                ordem.IDPrestadorServico = int.Parse(txtCodigoPrestadorServico.Text);
                ordem.IDUsuario = codigoUsuario;
                if (rdbAtivo.IsChecked == true)
                {
                    ordem.EstornoOS = true;
                }
                else
                {
                    ordem.EstornoOS = false;
                }
                if (rdbFinalizado.IsChecked == true)
                {
                    System.Windows.MessageBox.Show("Não é possivel finalizar a Ordem de Serviço,sem tê-la aberto ", "Confirmar", MessageBoxButton.OK, MessageBoxImage.Information);
                    return;
                }
                else
                {
                    ordem.SituacaoOS = false;
                }
                //if (ValidarCampos(ordem) == false)
                //{
                //    return;
                //}

                var codigo = negocioOS.IncluirOS(ordem);
                Window_Loaded(sender, e);

                txtCodigoOS.Text = codigo.ToString();

                HabilitarBotoes();
                //LimpaControles();
                CarregaDataGrid();
                btnAbrirOS.IsEnabled = false;
                System.Windows.MessageBox.Show("Ordem de Serviço incluido Código:  " + codigo, "ORDEM SERVIÇO", MessageBoxButton.OK, MessageBoxImage.Information);
                cboEquipamentoItem.Focus();
            }
            catch (Exception)
            {

                System.Windows.MessageBox.Show("Erro ao abrir Saída de Produto ", "AVISO", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void btnFinalizarOS_Click(object sender, RoutedEventArgs e)
        {

            try
            {

                if (txtCodigoOS.Text.Trim() == "")
                {
                    System.Windows.MessageBox.Show("tem que informa o código da Ordem de Serviço para finalizar a Ordem de Serviço ", "Confirmar", MessageBoxButton.OK, MessageBoxImage.Information);
                    return;
                }
                OrdemServico ordem = new OrdemServico();
                ordem.IDOrdemServico = int.Parse(txtCodigoOS.Text);
                ordem.DataOS = DateTime.Now.Date;
                ordem.IDPrestadorServico = int.Parse(txtCodigoPrestadorServico.Text);
                ordem.IDUsuario = codigoUsuario;

                if (rdbAtivo.IsChecked == true)
                {
                    ordem.EstornoOS = true;
                }
                else
                {
                    ordem.EstornoOS = false;
                }
                if (rdbFinalizado.IsChecked == true)
                {

                    ordem.SituacaoOS = true;
                }
                //else
                //{
                //    System.Windows.MessageBox.Show("Não é possivel finalizar a Ordem de Serviço,sem marca-lo como finalizado ", "Confirmar", MessageBoxButton.OK, MessageBoxImage.Information);
                //    //ordem.SituacaoOS = false;
                //    return;
                //}
                if (ValidarCampos(ordem) == false)
                {
                    return;
                }
                negocioOS.FinalizarOS(ordem);
                CarregaDataGrid();
                LimpaControles();
                Window_Loaded(sender, e);
                btnAbrirOS.IsEnabled = false;
                System.Windows.MessageBox.Show("Ordem de Serviço Finalizado Código:  " + ordem.IDOrdemServico.ToString(), "FINALIZAR ORDEM DE SERVIÇO ", MessageBoxButton.OK, MessageBoxImage.Information);

            }
            catch (Exception)
            {

                System.Windows.MessageBox.Show("Erro ao Finalizar Ordem de Serviço ", "AVISO", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void btnDesativarOS_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                OrdemServicoRepositorio negocioOrdem = new OrdemServicoRepositorio();
                var ordemServico = negocioOS.ListaPorCodigo(int.Parse(txtCodigoOS.Text));
                var retornoAtivo = negocioOrdem.VerificarOrdemServicoFinalizada(Convert.ToBoolean(ordemServico.EstornoOS));
                if (retornoAtivo == false)
                {
                    System.Windows.MessageBox.Show("Está Ordem de Serviço ja foi desativada,Portanto não poderá fazer está operação novamente  ", "Confirmar", MessageBoxButton.OK, MessageBoxImage.Information);
                    return;
                }

                if (txtCodigoOS.Text.Trim() == "")
                {
                    System.Windows.MessageBox.Show("tem que informa o código da Saída para desativar a Ordem de Serviço ", "Confirmar", MessageBoxButton.OK, MessageBoxImage.Information);
                    return;
                }

                OrdemServico ordem = new OrdemServico();
                ordem.IDOrdemServico = int.Parse(txtCodigoOS.Text);
                ordem.DataOS = DateTime.Now.Date;
                ordem.IDPrestadorServico = int.Parse(txtCodigoPrestadorServico.Text);
                ordem.IDUsuario = codigoUsuario;
                //if (rdbAtivo.IsChecked == true)
                //{
                //    System.Windows.MessageBox.Show("Não é possivel desativar está Ordem de Serviço,sem marca-lo como INATIVO ", "Confirmar", MessageBoxButton.OK, MessageBoxImage.Information);
                //    //ordem.AtivoEntrada = true;
                //    return;
                //}
                //else
                //{
                ordem.EstornoOS = false;
                //}
                negocioOS.FinalizarOS(ordem);
                CarregaDataGrid();
                LimpaControles();
                Window_Loaded(sender, e);
                btnAbrirOS.IsEnabled = false;
                System.Windows.MessageBox.Show("Ordem de Serviço Desativado Código:  " + ordem.IDOrdemServico.ToString(), "Desativar a Ordem Serviço", MessageBoxButton.OK, MessageBoxImage.Information);

            }
            catch (Exception)
            {
                System.Windows.MessageBox.Show("Erro ao abrir Saída de Produto ", "AVISO", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void txtCodigoOS_LostKeyboardFocus(object sender, KeyboardFocusChangedEventArgs e)
        {
            try
            {
                OrdemServicoRepositorio negocioOrdem = new OrdemServicoRepositorio();
                UsuarioRepositorio negocioUsuario = new UsuarioRepositorio();
                PrestadorServicoRepositorio negocioPrestador = new PrestadorServicoRepositorio();
                var ordemServico = negocioOS.ListaPorCodigo(int.Parse(txtCodigoOS.Text));
                var retornoAtivo = negocioOrdem.VerificarOrdemServicoFinalizada(Convert.ToBoolean(ordemServico.EstornoOS));
                var retornoSituacao = negocioOrdem.VerificarOrdemServicoFinalizada(Convert.ToBoolean(ordemServico.SituacaoOS));

                if (retornoSituacao == true || retornoAtivo == false)
                {
                    //txtCodigoEntradaProduto.Text = "";
                    txtCodigoUsuario.IsEnabled = false;
                    txtUsuarioLogado.IsEnabled = false;
                    txtCodigoPrestadorServico.IsEnabled = false;
                    txtNomePrestador.IsEnabled = false;
                    DesabilitarBotoes();
                    btnFinalizarOS.Visibility = System.Windows.Visibility.Collapsed;
                    txtCodigoUsuario.Text = ordemServico.IDUsuario.ToString();
                    txtCodigoPrestadorServico.Text = ordemServico.IDPrestadorServico.ToString();
                    var loginUsuario = negocioUsuario.ListaPorCodigo(ordemServico.IDUsuario);
                    var nomePrestador = negocioPrestador.ListaPorCodigo(ordemServico.IDPrestadorServico);
                    txtUsuarioLogado.Text = loginUsuario.Login;
                    txtNomePrestador.Text = nomePrestador.NomePrestador;
                    if (ordemServico.EstornoOS == false)
                    {
                        rdbInativo.IsChecked = true;
                    }
                    else
                    {
                        rdbAtivo.IsChecked = true;
                    }
                    if (ordemServico.SituacaoOS == false)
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
                    txtCodigoPrestadorServico.IsEnabled = true;
                    txtNomePrestador.IsEnabled = true;
                    HabilitarBotoes();
                    btnFinalizarOS.Visibility = System.Windows.Visibility.Visible;
                }

                if (txtCodigoOS.Text.Trim() != "")
                {

                    if (ordemServico == null)
                    {
                        txtCodigoOS.Focus();
                    }
                    else
                    {
                        txtCodigoUsuario.Text = ordemServico.IDUsuario.ToString();
                        txtCodigoPrestadorServico.Text = ordemServico.IDPrestadorServico.ToString();
                        var loginUsuario = negocioUsuario.ListaPorCodigo(ordemServico.IDUsuario);
                        var nomePrestador = negocioPrestador.ListaPorCodigo(ordemServico.IDPrestadorServico);
                        txtUsuarioLogado.Text = loginUsuario.Login;
                        txtNomePrestador.Text = nomePrestador.NomePrestador;
                        if (ordemServico.EstornoOS == false)
                        {
                            rdbInativo.IsChecked = true;
                        }
                        else
                        {
                            rdbAtivo.IsChecked = true;
                        }
                        if (ordemServico.SituacaoOS == false)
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
                    txtCodigoOS.Text = "";
                }


            }
            catch (Exception)
            {
                System.Windows.MessageBox.Show("Não existe esse Código no sistema  \n", "Confirmar", MessageBoxButton.OK);
                txtCodigoUsuario.IsEnabled = true;
                txtUsuarioLogado.IsEnabled = true;
                txtCodigoPrestadorServico.IsEnabled = true;
                txtNomePrestador.IsEnabled = true;
                HabilitarBotoes();
                btnFinalizarOS.Visibility = System.Windows.Visibility.Visible;
                rdbAberto.IsChecked = true;
                rdbAberto.IsChecked = true;
                LimpaControles();
                btnNovoOS.Focus();
            }
        }

        private void txtCodigoPrestadorServico_LostKeyboardFocus(object sender, KeyboardFocusChangedEventArgs e)
        {
            try
            {
                PrestadorServicoRepositorio negocioPrestador = new PrestadorServicoRepositorio();
                if (txtCodigoPrestadorServico.Text.Trim() != "")
                {
                    var codigoPrestador = negocioPrestador.ListaPorCodigo(int.Parse(txtCodigoPrestadorServico.Text));
                    if (codigoPrestador == null)
                    {
                        txtCodigoPrestadorServico.Focus();
                    }
                    else
                    {
                        txtNomePrestador.Text = codigoPrestador.NomePrestador;
                    }
                }
                else
                {
                    txtCodigoPrestadorServico.Text = "";
                }
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show("Não existe esse Código no sistema  \n" + ex.Message, "Confirmar", MessageBoxButton.OK);
                LimpaControles();
                btnNovoOS.Focus();
            }
        }

        private void txtCodigoEquipamentoItem_LostKeyboardFocus(object sender, KeyboardFocusChangedEventArgs e)
        {

        }

        private void cboEquipamentoItem_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            //CodigoEquipamento = (int)cboEquipamentoItem.SelectedValue;
            if (cboEquipamentoItem.SelectedItem != null)
            {
                Equipamento equipamento = (Equipamento)cboEquipamentoItem.SelectedItem;
                txtCodigoEquipamentoItem.Text = equipamento.IDEquipamento.ToString();
                CodigoEquipamento = equipamento.IDEquipamento;
            }
        }

        private void btnIncluir_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                OrdemServicoItem ordemEquipamento = new OrdemServicoItem();
                ordemEquipamento.IDEquipamento = int.Parse(txtCodigoEquipamentoItem.Text);
                ordemEquipamento.IDOrdemServico = int.Parse(txtCodigoOS.Text);
                ordemEquipamento.Defeito = txtDefeitoItem.Text;

                if (ValidarCampos(ordemEquipamento) == false)
                {
                    return;
                }
                negocioOS.IncluirItem(ordemEquipamento);
                LimpaControlesItem();
                CarregaDataGrid();
            }
            catch (Exception)
            {
                System.Windows.MessageBox.Show("Não pode inserir o mesmo Equipamento nessa ORDEM DE SERVIÇO \n", "Confirmar", MessageBoxButton.OK);
            }
        }

        private void btnRetirar_Click(object sender, RoutedEventArgs e)
        {

            try
            {
                View_OrdemServicoItem item = (View_OrdemServicoItem)dgOrdemServico.SelectedItem;
                negocioOS.ExcluirItem(item.IDEquipamento);
                CarregaDataGrid();
            }
            catch (Exception)
            {

                System.Windows.MessageBox.Show("Tem que selecionar a linha do GRID para remover o Equipamento \n", "Confirmar", MessageBoxButton.OK);
            }
        }
        private void DesabilitarBotoes()
        {
            txtCodigoEquipamentoItem.IsEnabled = false;
            txtDefeitoItem.IsEnabled = false;
            cboEquipamentoItem.IsEnabled = false;
            btnIncluir.Visibility = Visibility.Hidden;
            btnRetirar.Visibility = Visibility.Hidden;
        }
        private void HabilitarBotoes()
        {
            txtCodigoEquipamentoItem.IsEnabled = true;
            txtDefeitoItem.IsEnabled = true;
            cboEquipamentoItem.IsEnabled = true;
            btnIncluir.Visibility = Visibility.Visible;
            btnRetirar.Visibility = Visibility.Visible;
        }
        private void LimpaControles()
        {
            txtCodigoOS.Text = "";
            txtCodigoUsuario.Text = "";
            txtUsuarioLogado.Text = "";
            txtCodigoPrestadorServico.Text = "";
            txtNomePrestador.Text = "";
            txtCodigoEquipamentoItem.Text = "";

            txtDefeitoItem.Text = "";
            cboEquipamentoItem.SelectedIndex = -1;
            dgOrdemServico.ItemsSource = null;
        }
        private void LimpaControlesItem()
        {
            txtCodigoEquipamentoItem.Text = "";

            txtDefeitoItem.Text = "";
            cboEquipamentoItem.SelectedIndex = -1;

        }

        private void CarregaDataGrid()
        {
            dgOrdemServico.ItemsSource = negocioOS.selecionaItensOrdemServico(int.Parse(txtCodigoOS.Text));

        }
        private void CarregaCombo()
        {
            EquipamentoRepositorio negocioEquipamneto = new EquipamentoRepositorio();
            var lista = negocioEquipamneto.ListarTodos();
            cboEquipamentoItem.ItemsSource = lista;
            cboEquipamentoItem.DisplayMemberPath = "NomeEquipamento";
            cboEquipamentoItem.SelectedValuePath = "IDEquipamento";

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

        private void txtCodigoOS_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            Formatacao.FormatarSomenteNumero(ref e);
        }

        private void txtCodigoPrestadorServico_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            Formatacao.FormatarSomenteNumero(ref e);
        }

        private void txtCodigoEquipamentoItem_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            Formatacao.FormatarSomenteNumero(ref e);
        }

        private void btnSair_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}
