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
    /// Interaction logic for FrmPermissao.xaml
    /// </summary>
    public partial class FrmPermissao : Window
    {
        int CodigoUsuario;
        int CodigoPerfil;

        PermissaoRepositorio negocioPermissao;
        public FrmPermissao()
        {
            InitializeComponent();
            negocioPermissao = new PermissaoRepositorio();
        }
        static string login;
        static string perfil;
        static int CodigoUsuarioLogado;
        public void AcessoPermitido()
        {

            LoginRepositorio negocioLogar = new LoginRepositorio();
            PermissaoUsuario permissao = new PermissaoUsuario();
            permissao = negocioLogar.PermisaoAcessoSistema(FrmLogin.UsuarioConectado);

            if (permissao != null)
            {
                login = permissao.Usuario.Login;
                perfil = permissao.Perfil.NomePerfil;
                CodigoUsuarioLogado = permissao.IDUsuario;
                if (permissao.Incluir == false)
                {
                    btnSalvarPermissao.Visibility = System.Windows.Visibility.Collapsed;
                }
                //if (permissao.Alterar == false)
                //{
                //    btnAlterarPermissao.Visibility = System.Windows.Visibility.Collapsed;
                //}
                if (permissao.Excluir == false)
                {
                    btnExcluirPermissao.Visibility = System.Windows.Visibility.Collapsed;
                }
            }

        }
        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            AcessoPermitido();
            CarregaCombo();
            btnSalvarPermissao.IsEnabled = false;
        }

        private void btnNovoPermissao_Click(object sender, RoutedEventArgs e)
        {
            cboPermissaoNomeLoginUsuario.Focus();
            LimpaControles();
            btnSalvarPermissao.IsEnabled = true;
            cboPermissaoNomeLoginUsuario.Focus();

        }

        private void btnCancelarPermissao_Click(object sender, RoutedEventArgs e)
        {
            btnNovoPermissao.Focus();
            btnSalvarPermissao.IsEnabled = false;
            LimpaControles();
            btnNovoPermissao.Focus();
        }

        private void btnSalvarPermissao_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                PermissaoUsuario permissaoUsuario = new PermissaoUsuario();
                permissaoUsuario.IDUsuario = CodigoUsuario;
                permissaoUsuario.IDPerfil = CodigoPerfil;
                permissaoUsuario.DataPermissao = DateTime.Now.Date;

                if (chbSalvar.IsChecked == true)
                    permissaoUsuario.Incluir = true;
                else
                    permissaoUsuario.Incluir = false;

                if (chbAlterar.IsChecked == true)
                    permissaoUsuario.Alterar = true;
                else
                    permissaoUsuario.Alterar = false;

                if (chbExcluir.IsChecked == true)
                    permissaoUsuario.Excluir = true;
                else
                    permissaoUsuario.Excluir = false;

                if (chbConsultar.IsChecked == true)
                    permissaoUsuario.Consultar = true;
                else
                    permissaoUsuario.Consultar = false;

                var codigoUsu = negocioPermissao.VerificarDuplicidade(CodigoUsuario);
                //if (ValidarCampos(permissaoUsuario)==false)
                //{
                //    return;
                //}
                if( VerificaCampos()==false)
                {
                    return;
                }
                if (codigoUsu.Count() > 0)
                {
                    System.Windows.MessageBox.Show("Já existe esta Permissao ", "Confirmar", MessageBoxButton.OK, MessageBoxImage.Information);
                    return;
                }

                var codigo = negocioPermissao.Incluir(permissaoUsuario);

                LimpaControles();
                Window_Loaded(sender, e);
                btnSalvarPermissao.IsEnabled = false;
                System.Windows.MessageBox.Show("Permissão incluido Código:  " + codigo, "Incluir Permissão", MessageBoxButton.OK, MessageBoxImage.Information);

            }
            catch (Exception)
            {

                System.Windows.MessageBox.Show("Erro ao Incluir Permissão ,Preencha todos os campos obrigatório", "AVISO", MessageBoxButton.OK, MessageBoxImage.Information);
            }

        }

        //private void btnAlterarPermissao_Click(object sender, RoutedEventArgs e)
        //{
        //    //try
        //    //{
        //    PermissaoUsuario permissaoUsuario = new PermissaoUsuario();
        //    permissaoUsuario.IDUsuario = CodigoUsuario;
        //    permissaoUsuario.IDPerfil = CodigoPerfil;
        //    permissaoUsuario.DataPermissao = DateTime.Now.Date;

        //    if (chbSalvar.IsChecked == true)
        //        permissaoUsuario.Incluir = true;
        //    else
        //        permissaoUsuario.Incluir = false;

        //    if (chbAlterar.IsChecked == true)
        //        permissaoUsuario.Alterar = true;
        //    else
        //        permissaoUsuario.Alterar = false;

        //    if (chbExcluir.IsChecked == true)
        //        permissaoUsuario.Excluir = true;
        //    else
        //        permissaoUsuario.Excluir = false;

        //    if (chbConsultar.IsChecked == true)
        //        permissaoUsuario.Consultar = true;
        //    else
        //        permissaoUsuario.Consultar = false;

        //    if (ValidarCampos(permissaoUsuario) == false)
        //    {
        //        return;
        //    }


        //    negocioPermissao.Alterar(permissaoUsuario);

        //    LimpaControles();
        //    btnSalvarPermissao.IsEnabled = false;
        //    System.Windows.MessageBox.Show("Permissão alterado ! Código:  " + permissaoUsuario.IDUsuario.ToString(), "Alterar Usuário", MessageBoxButton.OK, MessageBoxImage.Information);
        //    //}
        //    //catch (Exception)
        //    //{

        //    //    System.Windows.MessageBox.Show("Erro ao Alterar Permissao ,Preencha todos os campos obrigatório", "ERRO", MessageBoxButton.OK, MessageBoxImage.Information);
        //    //}
        //}

        private void btnExcluirPermissao_Click(object sender, RoutedEventArgs e)
        {
            if (txtCodigoPermisaoUsuario.Text == "")
            {
                System.Windows.MessageBox.Show("Para retirar a Permissão de USUÁRIO ,tem que informa o Código do Usuário no CAMPO CÓDIGO", "AVISO", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }
            if(CodigoUsuarioLogado==int.Parse(txtCodigoPermisaoUsuario.Text))
            {
                System.Windows.MessageBox.Show("Não pode Retirar a Permissão de USUÁRIO,no qual o Senhor(a) Está Logado \n Para realizar está OPERAÇÃO terá que LOGAR com outro USUÁRIO.", "AVISO", MessageBoxButton.OK, MessageBoxImage.Exclamation);
                return;
            }
            
            PermissaoUsuario permissaoRetira = new PermissaoUsuario();
            permissaoRetira.IDUsuario = int.Parse(txtCodigoPermisaoUsuario.Text);

            var CodigoUsuarioExistente = negocioPermissao.VerificarDuplicidade(permissaoRetira.IDUsuario);
            if(CodigoUsuarioExistente.Count()== 0)
            {
                System.Windows.MessageBox.Show("Não existe este Código No SISTEMA ", "Confirmar", MessageBoxButton.OK, MessageBoxImage.Information);
                LimpaControles();
                Window_Loaded(sender, e);
                return;
            }

            if (System.Windows.MessageBox.Show("Tem certeza que deseja Retirar a PERMISSÃO do USUÁRIO !!! código: " + permissaoRetira.IDUsuario.ToString(), "Retirar Permissão", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                negocioPermissao.Excluir(permissaoRetira.IDUsuario);
                LimpaControles();
                Window_Loaded(sender, e);
            }



        }

        private void btnSair_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void txtCodigoPermisaoUsuario_LostKeyboardFocus(object sender, KeyboardFocusChangedEventArgs e)
        {

        }

        private void cboPermissaoNomeLoginUsuario_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            //CodigoUsuario = (int)cboPermissaoNomeLoginUsuario.SelectedValue;
            if (cboPermissaoNomeLoginUsuario.SelectedItem != null)
            {

                Usuario usuario = (Usuario)cboPermissaoNomeLoginUsuario.SelectedItem;
                txtCodigoPermisaoUsuario.Text = usuario.IDUsuario.ToString();
                CodigoUsuario = usuario.IDUsuario;
            }
        }

        private void cboPermissaoPerfilNome_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            //CodigoPerfil = (int)cboPermissaoPerfilNome.SelectedValue;
            if (cboPermissaoNomeLoginUsuario.SelectedItem != null)
            {

                Perfil perfil = (Perfil)cboPermissaoPerfilNome.SelectedItem;
                txtCodigoPermissaoPerfil.Text = perfil.IDPerfil.ToString();
                CodigoPerfil = perfil.IDPerfil;
            }
        }
        private void CarregaCombo()
        {
            PerfilRepositorio negocioPerfil = new PerfilRepositorio();
            UsuarioRepositorio negocioUsuario = new UsuarioRepositorio();
            var listaUsuario = negocioUsuario.ListarTodos();
            cboPermissaoNomeLoginUsuario.ItemsSource = listaUsuario;
            cboPermissaoNomeLoginUsuario.DisplayMemberPath = "Login";
            cboPermissaoNomeLoginUsuario.SelectedValuePath = "IDUsuario";

            var listaPerfil = negocioPerfil.ListarTodos();
            cboPermissaoPerfilNome.ItemsSource = listaPerfil;
            cboPermissaoPerfilNome.DisplayMemberPath = "NomePerfil";
            cboPermissaoPerfilNome.SelectedValuePath = "IDPerfil";
        }
        private void LimpaControles()
        {
            txtCodigoPermisaoUsuario.Text = "";
            txtCodigoPermissaoPerfil.Text = "";

            cboPermissaoNomeLoginUsuario.SelectedIndex = -1;
            cboPermissaoPerfilNome.SelectedIndex = -1;
            chbSalvar.IsChecked = false;
            chbAlterar.IsChecked = false;
            chbExcluir.IsChecked = false;
            chbConsultar.IsChecked = false;
        }
       private bool VerificaCampos()
        {
            if (cboPermissaoNomeLoginUsuario.SelectedItem == null || cboPermissaoPerfilNome.SelectedItem == null)
            {
                if (cboPermissaoNomeLoginUsuario.SelectedItem == null)
                {
                    System.Windows.MessageBox.Show("O Login do Usuário não foi informado", "AVISO", MessageBoxButton.OK, MessageBoxImage.Information);
                    return false;
                }
                if (cboPermissaoPerfilNome.SelectedItem == null)
                {
                    System.Windows.MessageBox.Show("O Perfil do Usuário não foi informado", "AVISO", MessageBoxButton.OK, MessageBoxImage.Information);
                    return false;
                }
                return false;          
            }
            else
            {
                return true;
            }
            //if (cboPermissaoPerfilNome.SelectedItem == null)
            //{
            //    System.Windows.MessageBox.Show("O Perfil do Usuário não foi informado", "AVISO", MessageBoxButton.OK, MessageBoxImage.Information);
            //    return;
            //}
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

        private void txtCodigoPermisaoUsuario_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            Formatacao.FormatarSomenteNumero(ref e);
        }

        private void txtCodigoPermissaoPerfil_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            Formatacao.FormatarSomenteNumero(ref e);
        }
    }
}
