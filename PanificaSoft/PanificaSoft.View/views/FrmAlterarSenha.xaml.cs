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
    /// Interaction logic for FrmAlterarSenha.xaml
    /// </summary>
    public partial class FrmAlterarSenha : Window
    {
        UsuarioRepositorio usuarioNegocio;
        public FrmAlterarSenha()
        {
            InitializeComponent();
        }

        private void btnBuscarUsuario_Click(object sender, RoutedEventArgs e)
        {
            txtSenha.Focus();
            usuarioNegocio = new UsuarioRepositorio();
            try
            {
                string senha = Criptografia.Criptografar(txtSenhaUsuarioConsultar.Password);
                var BuscarUsuario = usuarioNegocio.BuscarUsuarioAlterarSenha(txtLoginUsuarioConsultar.Text,senha);
                if(BuscarUsuario==null)
                {
                    System.Windows.MessageBox.Show("Nao Existe esse Usuário", "Confirmar", MessageBoxButton.OK, MessageBoxImage.Question);
                    return;
                }
                HabilitaCampos();
                txtCodigoUsuario.Text = BuscarUsuario.IDUsuario.ToString();
                txtLogin.Text = BuscarUsuario.Login;
              //  txtSenha.Password =BuscarUsuario.Senha;
            }
            catch (Exception)
            {
                System.Windows.MessageBox.Show("Não foi possível Possível Buscar o Usuário", "Confirmar", MessageBoxButton.OK, MessageBoxImage.Question);
            }
        }

        private void btnSalvarNovaSenha_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                usuarioNegocio = new UsuarioRepositorio();
                Usuario usuario = new Usuario();
                usuario.IDUsuario = int.Parse(txtCodigoUsuario.Text);
                usuario.Login = txtLogin.Text;
                usuario.Senha = Criptografia.Criptografar(txtSenha.Password);
                usuarioNegocio.AlterarSenha(usuario);
                System.Windows.MessageBox.Show("Login e Senha alterado com sucesso !!", "Confirmar", MessageBoxButton.OK, MessageBoxImage.Question);
                limpaCampos();
            }
            catch (Exception)
            {
                
                System.Windows.MessageBox.Show("Não foi possível alterar a senha", "Confirmar", MessageBoxButton.OK, MessageBoxImage.Question);
            }
        }

        private void btnCancelarNovaSenha_Click(object sender, RoutedEventArgs e)
        {
            limpaCampos();
            Window_Loaded(sender, e);
        }

        private void btnSair_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
        private void limpaCampos()
        {
            txtCodigoUsuario.Text = "";
            txtLogin.Text = "";
            txtSenha.Password = "";
            txtLoginUsuarioConsultar.Text = "";
            txtSenhaUsuarioConsultar.Password = "";
        }
        private void HabilitaCampos()
        {
            //txtLogin.IsEnabled = true;
            txtSenha.IsEnabled = true;

        }
        private void DesabilitaCampos()
        {
            //txtLogin.IsEnabled = false;
            txtSenha.IsEnabled =false;

        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            DesabilitaCampos();
            txtCodigoUsuario.IsReadOnly = true;
            txtLogin.IsReadOnly = true;
        }
    }
}
