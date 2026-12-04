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
    /// Interaction logic for FrmEquipamento.xaml
    /// </summary>
    public partial class FrmEquipamento : Window
    {
        EquipamentoRepositorio negocioEquipamento;
        FuncionarioRepositorio negocioFuncionario;
        private int erros = 0;
        private ValidacaoEquipamento ValidaEquipamento = new ValidacaoEquipamento();
        public FrmEquipamento()
        {
            InitializeComponent();
            negocioEquipamento = new EquipamentoRepositorio();
            negocioFuncionario = new FuncionarioRepositorio();
            GridEquipamento.DataContext = ValidaEquipamento;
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
                    btnSalvarEquipamento.Visibility = System.Windows.Visibility.Collapsed;
                }
                if (permissao.Alterar == false)
                {
                    btnAlterarEquipamento.Visibility = System.Windows.Visibility.Collapsed;
                }
                //if (permissao.Excluir == false)
                //{
                //    btnExclurEquipamento.Visibility = System.Windows.Visibility.Collapsed;
                //}
            }

        }
        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            btnSalvarEquipamento.IsEnabled = false;
            AcessoPermitido();
            //Formatacao format = new Formatacao();
            //format.SomenteNumero(ref dtDataAquisicao);
        }

        private void btnNovoEquipamento_Click(object sender, RoutedEventArgs e)
        {
            LimpaControles();
            var retorno = negocioEquipamento.CarregaCodigo();
            txtCodigoEquipamento.Text = retorno.ToString();
            btnSalvarEquipamento.IsEnabled = true;
            txtNumeroSerie.Focus();
            dtDataAquisicao.Text = DateTime.Now.ToString("dd/MM/yyyy");
        }

        private void btnCancelarEquipamento_Click(object sender, RoutedEventArgs e)
        {
            btnSalvarEquipamento.IsEnabled = false;
            LimpaControles();
            btnNovoEquipamento.Focus();
        }

        private void btnSalvarEquipamento_Click(object sender, RoutedEventArgs e)
        {
            Equipamento equipamento = new Equipamento();
            try
            {            
                equipamento.NomeEquipamento = txtNomeEquipamento.Text;
                equipamento.DataCadastroEquipamento = DateTime.Now.Date;
                equipamento.MarcaEquipamento = txtMarcaEquipamento.Text;             
                equipamento.Observacao = txtObservacao.Text;
                equipamento.NumeroSerie = txtNumeroSerie.Text;
                if (rdbAtivo.IsChecked == true)
                {
                    equipamento.AtivoEquipamento = true;
                }
                else
                {
                    equipamento.AtivoEquipamento = false;
                }
                equipamento.DataAquisicao = DateTime.Parse(dtDataAquisicao.Text);

                var numeroSerie = negocioEquipamento.VerificarDuplicidade(txtNumeroSerie.Text);
                if (ValidarCampos(equipamento) == false)
                {
                    //System.Windows.MessageBox.Show("Prencha o campo requerido ", "Confirmar", MessageBoxButton.OK, MessageBoxImage.Information);
                    return;
                }

                if (numeroSerie.Count() > 0)
                {
                    System.Windows.MessageBox.Show("Já existe este Numero de Série ", "Confirmar", MessageBoxButton.OK, MessageBoxImage.Information);
                    return;
                }
                var codigo = negocioEquipamento.Incluir(equipamento);


                LimpaControles();
                btnSalvarEquipamento.IsEnabled = false;
                System.Windows.MessageBox.Show("Equipamento incluido Código:  " + codigo, "Incluir Equipamento", MessageBoxButton.OK, MessageBoxImage.Information);

            }
            catch (Exception)
            {
                if (ValidarCampos(equipamento) == false)
                    return;
                System.Windows.MessageBox.Show("Erro ao Incluir Equipamento ,Preencha todos os campos obrigatório", "AVISO", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void btnAlterarEquipamento_Click(object sender, RoutedEventArgs e)
        {
            Equipamento equipamento = new Equipamento();
            try
            {
             
                equipamento.IDEquipamento=int.Parse( txtCodigoEquipamento.Text);
                equipamento.NomeEquipamento = txtNomeEquipamento.Text;
                equipamento.DataCadastroEquipamento = DateTime.Now.Date;
                equipamento.MarcaEquipamento = txtMarcaEquipamento.Text;
     
                equipamento.Observacao = txtObservacao.Text;
                equipamento.NumeroSerie = txtNumeroSerie.Text;
                if (rdbAtivo.IsChecked == true)
                {
                    equipamento.AtivoEquipamento = true;
                }
                else
                {
                    equipamento.AtivoEquipamento = false;
                }
                equipamento.DataAquisicao = DateTime.Parse(dtDataAquisicao.Text);
                if (ValidarCampos(equipamento) == false)
                {
                    //System.Windows.MessageBox.Show("Prencha o campo requerido ", "Confirmar", MessageBoxButton.OK, MessageBoxImage.Information);
                    return;
                }

                negocioEquipamento.Alterar(equipamento);
                LimpaControles();
                btnSalvarEquipamento.IsEnabled = false;
                System.Windows.MessageBox.Show("Equipamento Alterado Código:  " + equipamento.IDEquipamento, "Alterar Equipamento", MessageBoxButton.OK, MessageBoxImage.Information);

            }
            catch (Exception)
            {
                if (ValidarCampos(equipamento) == false)
                    return;
                System.Windows.MessageBox.Show("Erro ao Alterar Equipamento ,Preencha todos os campos obrigatório", "AVISO", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        //private void btnExclurEquipamento_Click(object sender, RoutedEventArgs e)
        //{
        //    if (txtCodigoEquipamento.Text != "")
        //    {
        //        Equipamento equipamentoExcluir = new Equipamento();
        //        equipamentoExcluir.IDEquipamento = int.Parse(txtCodigoEquipamento.Text);
        //        if (System.Windows.MessageBox.Show("Tem certeza que deseja excluir o código: " + equipamentoExcluir.IDEquipamento.ToString(), "Excluir Equipamento", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
        //        {
        //            negocioEquipamento.Excluir(equipamentoExcluir.IDEquipamento);

        //            CarregaDataGrid();
        //            LimpaControles();
        //        }

        //    }
        //    else
        //    {
        //        System.Windows.MessageBox.Show("Tem que informar o Código do Produto no campo CÓDIGO para realizar a  exclusão ", "Excluir Produto", MessageBoxButton.OK, MessageBoxImage.Information);
        //    }
        //}

        private void btnSair_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void txtCodigoEquipamento_LostKeyboardFocus(object sender, KeyboardFocusChangedEventArgs e)
        {
            try
            {
                var equipamento = negocioEquipamento.ListaPorCodigo(int.Parse(txtCodigoEquipamento.Text));
                if (txtCodigoEquipamento.Text == "" || equipamento == null)
                {
                    System.Windows.MessageBox.Show("Não existe esse código no sistema", "Confirmar", MessageBoxButton.OK, MessageBoxImage.Question);
                    LimpaControles();
                }

                else
                {
                    txtNomeEquipamento.Text = equipamento.NomeEquipamento;
                    txtMarcaEquipamento.Text = equipamento.MarcaEquipamento;
                    dtDataAquisicao.Text = equipamento.DataAquisicao.ToString();
                    txtObservacao.Text = equipamento.Observacao;
                    txtNumeroSerie.Text = equipamento.NumeroSerie;
                    if (equipamento.AtivoEquipamento == false)
                    {
                        rdbInativo.IsChecked = true;
                    }
                    else
                    {
                        rdbAtivo.IsChecked = true;
                    }

                }
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show("Não existe esse Código no sistema  \n" + ex.Message, "Confirmar", MessageBoxButton.OK);
                LimpaControles();
                btnNovoEquipamento.Focus();
            }
        }
        private void LimpaControles()
        {
            txtCodigoEquipamento.Text = "";
            txtNumeroSerie.Text = "";
            txtNomeEquipamento.Text = "";
            dtDataAquisicao.Text = "";
            txtObservacao.Text = "";
            txtMarcaEquipamento.Text = "";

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

        private void dtDataAquisicao_KeyDown(object sender, KeyEventArgs e)
        {
            Formatacao.FormatarData(ref dtDataAquisicao);
        }

        private void dtDataAquisicao_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            Formatacao.FormatarSomenteNumero(ref e);
        }

        private void txtNumeroSerie_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            Formatacao.FormatarSomenteNumero(ref e);
        }

        private void txtCodigoEquipamento_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            Formatacao.FormatarSomenteNumero(ref e);
        }

        private void Validacao_CanExecute(object sender, CanExecuteRoutedEventArgs e)
        {
            e.CanExecute = erros == 0;
            e.Handled = true;
        }

        private void Validacao_Executed(object sender, ExecutedRoutedEventArgs e)
        {
            ValidaEquipamento = new ValidacaoEquipamento();
            GridEquipamento.DataContext = ValidaEquipamento;
            e.Handled = true;
        }
        private void Validation_Error(object sender, ValidationErrorEventArgs e)
        {
            if (e.Action == ValidationErrorEventAction.Added)
                erros++;
            else
                erros--;
        }
    }
}
