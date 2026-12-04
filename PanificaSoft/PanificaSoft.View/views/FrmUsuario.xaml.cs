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
    /// Interaction logic for FrmUsuario.xaml
    /// </summary>
    public partial class FrmUsuario : Window
    {
        int codigoFuncionario;
        FuncionarioRepositorio negocioFuncionario;
        UsuarioRepositorio negocioUsuario;
        private int erros = 0;
        private ValidacaoUsuario ValidaUsuario = new ValidacaoUsuario();
        public FrmUsuario()
        {
            InitializeComponent();
            negocioFuncionario = new FuncionarioRepositorio();
            negocioUsuario = new UsuarioRepositorio();
            GridUsuario.DataContext = ValidaUsuario;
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
                    btnSalvarUsuario.Visibility = System.Windows.Visibility.Collapsed;
                }
                if (permissao.Alterar == false)
                {
                    btnAlterarUsuario.Visibility = System.Windows.Visibility.Collapsed;
                }
                //if (permissao.Excluir == false)
                //{
                //    btnExcluirUsuario.Visibility = System.Windows.Visibility.Collapsed;
                //}
            }

        }
        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            AcessoPermitido();
            CarregaDataGrid();
            CarregaCombo();
            btnSalvarUsuario.IsEnabled = false;
        }

        private void btnCancelarUsuario_Click(object sender, RoutedEventArgs e)
        {
            btnNovoUsuario.Focus();
            btnSalvarUsuario.IsEnabled = false;
            LimpaControles();
            Window_Loaded(sender, e);
            btnNovoUsuario.Focus();
        }

        private void btnSalvarUsuario_Click(object sender, RoutedEventArgs e)
        {
            Usuario usuario = new Usuario();
            try
            {             
                usuario.Login = txtLogin.Text;
                usuario.Senha = Criptografia.Criptografar(txtSenha.Password);

                if (rdbAtivo.IsChecked == true)
                {
                    usuario.AtivoUsuario = true;
                }
                else
                {
                    usuario.AtivoUsuario = false;
                }
                usuario.IDFuncionario = codigoFuncionario;

                var codigoFunc = negocioUsuario.VerificarDuplicidade(codigoFuncionario);
                if (ValidarCampos(usuario) == false)
                {
                    return;
                }

                if (codigoFunc.Count() > 0)
                {
                    System.Windows.MessageBox.Show("Já existe este Login ", "Confirmar", MessageBoxButton.OK, MessageBoxImage.Information);
                    return;
                }

                var codigo = negocioUsuario.Incluir(usuario);
                CarregaDataGrid();
                LimpaControles();
                Window_Loaded(sender, e);
                btnSalvarUsuario.IsEnabled = false;
                System.Windows.MessageBox.Show("Usuário Adicionado Código:  "+ codigo, "Adicionar Usuário", MessageBoxButton.OK, MessageBoxImage.Information);

            }
            catch (Exception)
            {
                if (ValidarCampos(usuario) == false)
                    return;

                System.Windows.MessageBox.Show("Erro ao Adicionar Usuário  ,Preencha todos os campos obrigatório", "AVISO", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void btnAlterarUsuario_Click(object sender, RoutedEventArgs e)
        {
            Usuario usuario = new Usuario();
            try
            {         
                usuario.IDUsuario = int.Parse(txtCodigoUsuario.Text);
                usuario.IDFuncionario = codigoFuncionario;
                usuario.Login = txtLogin.Text;
                usuario.Senha = Criptografia.Criptografar(txtSenha.Password);

                if (rdbAtivo.IsChecked == true)
                {
                    usuario.AtivoUsuario = true;
                }
                else
                {
                    usuario.AtivoUsuario = false;
                }
  
                if (ValidarCampos(usuario) == false)
                {
                    return;
                }

                negocioUsuario.Alterar(usuario);
                CarregaDataGrid();
                LimpaControles();
                Window_Loaded(sender, e);
                btnSalvarUsuario.IsEnabled = false;
                System.Windows.MessageBox.Show("Usuário alterado ! Código:  " + usuario.IDFuncionario.ToString(), "Alterar Usuário", MessageBoxButton.OK, MessageBoxImage.Information);

            }
            catch (Exception)
            {
                if (ValidarCampos(usuario) == false)
                    return;
                System.Windows.MessageBox.Show("Erro ao Alterar Usuário ,Preencha todos os campos obrigatório", "ERRO", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        //private void btnExcluirUsuario_Click(object sender, RoutedEventArgs e)
        //{
        //    if (txtCodigoUsuario.Text != "")
        //    {
        //        Usuario usuarioExcluir = new Usuario();
        //        usuarioExcluir.IDUsuario = int.Parse(txtCodigoUsuario.Text);
        //        if (System.Windows.MessageBox.Show("Tem certeza que deseja excluir o código: " + usuarioExcluir.IDUsuario.ToString(), "Excluir Perfil", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
        //        {
        //            //appProduto.Excluir(produto.IDProduto);
        //            //FuncionarioRepositorio negocioFuncionario = new FuncionarioRepositorio();
        //            //negocioFuncionario.Excluir(usuarioExcluir.IDFuncionario);
        //            negocioUsuario.Excluir(usuarioExcluir.IDUsuario);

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

        private void txtCodigoUsuario_LostKeyboardFocus(object sender, KeyboardFocusChangedEventArgs e)
        {
            try
            {
                var usuario = negocioUsuario.ListaPorCodigo(int.Parse(txtCodigoUsuario.Text));
                if (txtCodigoUsuario.Text == "" || usuario == null)
                {
                    System.Windows.MessageBox.Show("Não existe esse código no sistema", "Confirmar", MessageBoxButton.OK, MessageBoxImage.Question);
                    LimpaControles();
                }

                else
                {
                    txtLogin.Text = usuario.Login;
                    txtSenha.Password = usuario.Senha;
                    var nomeUsuario = usuario.Funcionario.Nome;
                    cboUsuario.Text = nomeUsuario.ToString();
                    if (usuario.AtivoUsuario == false)
                    {
                        rdbInativo.IsChecked = true;
                    }
                    else
                    {
                        rdbAtivo.IsChecked = true;
                    }

                }
            }
            catch (Exception )
            {
                System.Windows.MessageBox.Show("Não existe esse Código no sistema  \n", "Confirmar", MessageBoxButton.OK);
                LimpaControles();
                btnNovoUsuario.Focus();
            }
        }

        private void cboUsuario_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            //codigoFuncionario = (int)cboUsuario.SelectedValue;
            if (cboUsuario.SelectedItem != null)
            {

                Funcionario funcionario = (Funcionario)cboUsuario.SelectedItem;
                codigoFuncionario = funcionario.IDFuncionario;
            }
        }
        private void CarregaCombo()
        {
            var lista = negocioUsuario.ListarTodosUsuarios();
            cboUsuario.ItemsSource = lista;
            cboUsuario.DisplayMemberPath = "Nome";
            cboUsuario.SelectedValuePath = "IDFuncionario";

        }
        private void LimpaControles()
        {
            txtCodigoUsuario.Text = "";
            txtLogin.Text = "";
            txtSenha.Password = "";
            cboUsuario.SelectedIndex=-1;
        }

        private void CarregaDataGrid()
        {
            var lista = negocioUsuario.ListarTodos();
            dgUsuario.ItemsSource = lista;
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

        private void btnNovoUsuario_Click(object sender, RoutedEventArgs e)
        {
            cboUsuario.Focus();
            LimpaControles();
            var retorno = negocioUsuario.CarregaCodigo();
            txtCodigoUsuario.Text = retorno.ToString();
            btnSalvarUsuario.IsEnabled = true;
            //txtLogin.Focus();
        }

        private void txtCodigoUsuario_PreviewTextInput(object sender, TextCompositionEventArgs e)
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
            ValidaUsuario = new ValidacaoUsuario();
            GridUsuario.DataContext = ValidaUsuario;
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
