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
    /// Interaction logic for FrmPerfil.xaml
    /// </summary>
    public partial class FrmPerfil : Window
    {
        PerfilRepositorio negocioPerfil;
        private int erros = 0;
        private ValidacaoPerfil ValidaPerfil = new ValidacaoPerfil();
        public FrmPerfil()
        {
            InitializeComponent();
            negocioPerfil = new PerfilRepositorio();
            GridPerfil.DataContext = ValidaPerfil;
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
                    btnSalvarPerfil.Visibility = System.Windows.Visibility.Collapsed;
                }
                if (permissao.Alterar == false)
                {
                    btnAlterarPerfil.Visibility = System.Windows.Visibility.Collapsed;
                }
                //if (permissao.Excluir == false)
                //{
                    //btnExcluir.Visibility = System.Windows.Visibility.Collapsed;
                //}
            }

        }
        private void btnNovoPerfil_Click(object sender, RoutedEventArgs e)
        {
            LimpaControles();
            var retorno = negocioPerfil.CarregaCodigo();
            txtCodigoPerfil.Text = retorno.ToString();
            btnSalvarPerfil.IsEnabled = true;
            txtDescricaoPerfil.Focus();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            CarregaDataGrid();
            btnSalvarPerfil.IsEnabled = false;
            AcessoPermitido();
        }

        private void btnCancelarPerfil_Click(object sender, RoutedEventArgs e)
        {
            btnSalvarPerfil.IsEnabled = false;
            LimpaControles();
            btnNovoPerfil.Focus();
        }

        private void btnSalvarPerfil_Click(object sender, RoutedEventArgs e)
        {
            Perfil perfil = new Perfil();
            try
            {

                perfil.NomePerfil = txtDescricaoPerfil.Text;
                perfil.DataPerfil = DateTime.Now.Date;
                
               
                if (rdbAtivo.IsChecked == true)
                {
                    perfil.AtivoPerfil = true;
                }
                else
                {
                    perfil.AtivoPerfil = false;
                }


                var nomePerfil = negocioPerfil.VerificarDuplicidade(txtDescricaoPerfil.Text);
                if (ValidarCampos(perfil) == false)
                {
                    //System.Windows.MessageBox.Show("Prencha o campo requerido ", "Confirmar", MessageBoxButton.OK, MessageBoxImage.Information);
                    return;
                }

                if (nomePerfil.Count() > 0)
                {
                    System.Windows.MessageBox.Show("Já existe este Perfil ", "Confirmar", MessageBoxButton.OK, MessageBoxImage.Information);
                    return;
                }
                var codigo = negocioPerfil.Incluir(perfil); ;


                LimpaControles();
                CarregaDataGrid();
                btnSalvarPerfil.IsEnabled = false;
                System.Windows.MessageBox.Show("Perfil incluido Código:  " + codigo, "Incluir Perfil", MessageBoxButton.OK, MessageBoxImage.Information);

            }
            catch (Exception)
            {
                if (ValidarCampos(perfil) == false)
                    return;
                System.Windows.MessageBox.Show("Erro ao Incluir Perfil ,Preencha todos os campos obrigatório", "AVISO", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void btnAlterarPerfil_Click(object sender, RoutedEventArgs e)
        {
            Perfil perfil = new Perfil();
            try
            {
              
                perfil.IDPerfil = int.Parse(txtCodigoPerfil.Text);
                perfil.NomePerfil = txtDescricaoPerfil.Text;
                perfil.DataPerfil = DateTime.Now.Date;
                
                if (rdbAtivo.IsChecked == true)
                {
                    perfil.AtivoPerfil = true;
                }
                else
                {
                    perfil.AtivoPerfil = false;
                }

                if (ValidarCampos(perfil) == false)
                {
                    //System.Windows.MessageBox.Show("Prencha o campo requerido ", "Confirmar", MessageBoxButton.OK, MessageBoxImage.Information);
                    return;
                }

                negocioPerfil.Alterar(perfil);
                LimpaControles();
                CarregaDataGrid();
                btnSalvarPerfil.IsEnabled = false;
                System.Windows.MessageBox.Show("Perfil Alterado Código:  " + perfil.IDPerfil, "Alterar Perfil", MessageBoxButton.OK, MessageBoxImage.Information);

            }
            catch (Exception)
            {
                if (ValidarCampos(perfil) == false)
                    return;
                System.Windows.MessageBox.Show("Erro ao Incluir Fornecedor ,Preencha todos os campos obrigatório", "AVISO", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        //private void btnExcluirPerfil_Click(object sender, RoutedEventArgs e)
        //{
        //    if (txtCodigoPerfil.Text != "")
        //    {
        //        Perfil perfilExcluir = new Perfil();
        //        perfilExcluir.IDPerfil = int.Parse(txtCodigoPerfil.Text);
        //        if (System.Windows.MessageBox.Show("Tem certeza que deseja excluir o código: " + perfilExcluir.IDPerfil.ToString(), "Excluir Perfil", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
        //        {
        //            //appProduto.Excluir(produto.IDProduto);
        //            negocioPerfil.Excluir(perfilExcluir.IDPerfil);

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

        private void txtCodigoPerfil_LostKeyboardFocus(object sender, KeyboardFocusChangedEventArgs e)
        {
            try
            {
                var perfil = negocioPerfil.ListaPorCodigo(int.Parse(txtCodigoPerfil.Text));
                if (txtCodigoPerfil.Text == "" || perfil == null)
                {
                    System.Windows.MessageBox.Show("Não existe esse código no sistema", "Confirmar", MessageBoxButton.OK, MessageBoxImage.Question);
                    LimpaControles();
                }

                else
                {
                    txtDescricaoPerfil.Text = perfil.NomePerfil;
                   
                    if (perfil.AtivoPerfil == false)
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
                btnNovoPerfil.Focus();
            }
        }
        private void LimpaControles()
        {
            txtCodigoPerfil.Text = "";
            txtDescricaoPerfil.Text = "";
        }

        private void CarregaDataGrid()
        {
            var lista = negocioPerfil.ListarTodos();
            dgPerfil.ItemsSource = lista;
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

        private void txtCodigoPerfil_PreviewTextInput(object sender, TextCompositionEventArgs e)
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
            ValidaPerfil = new ValidacaoPerfil();
            GridPerfil.DataContext = ValidaPerfil;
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
