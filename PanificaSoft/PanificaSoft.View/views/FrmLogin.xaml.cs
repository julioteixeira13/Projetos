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
    /// Interaction logic for FrmLogin.xaml
    /// </summary>
    public partial class FrmLogin : Window
    {
        
        public static string UsuarioConectado;
        public static string NivelAcesso;
        public FrmLogin()
        {
            InitializeComponent();
        }

        private void btnEntrar_Click(object sender, RoutedEventArgs e)
        {
            //if ((MessageBox.Show("Deseja Logar no sistema ??", "Entrar no Sistema", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes))
            //    {
                    LoginRepositorio negocioLogar = new LoginRepositorio();
                    
                    string senha;
                    UsuarioConectado = txtLogin.Text;
                    senha = Criptografia.Criptografar(txtSenhaLogin.Password); //txtSenhaLogin.Password
                    //senha = txtSenhaLogin.Password;
                    //NivelAcesso = cmbLoginPerfil.Text;

                    if (!negocioLogar.LogarSistema(UsuarioConectado, senha))
                    {
                        MessageBox.Show("login ou senha estão incorretos,por favor corriga!!\nOu o Usuário solicitado nao está ATIVO !!", "Dados Incorretos", MessageBoxButton.OK, MessageBoxImage.Exclamation);
                    }
                    else
                    {
                        //try
                        //{
                        //    var acesso = negocioLogar.PermisaoAcessoSistema(FrmLogin.UsuarioConectado);
                        //    if (acesso == null)
                        //    {
                        //        System.Windows.MessageBox.Show("O acesso não está permitido para esse usuário,Tem que colocar as regras de acesso no cadastro de USUÁRIO", "Confirmar", MessageBoxButton.OK, MessageBoxImage.Question);
                        //        return;
                        //    }

                            FrmPrincipal frm = new FrmPrincipal();
                            Application.Current.MainWindow = frm;
                            frm.Show();
                            this.Close();
                        //}
                        //catch (Exception)
                        //{
                        //    System.Windows.MessageBox.Show("O acesso não está permitido para esse usuário,Tem que colocar as regras de acesso no cadastro de USUÁRIO", "Confirmar", MessageBoxButton.OK, MessageBoxImage.Question);
                        //    return;
                        //}
                       
                    }
                //}
            
        }

        private void btnCancelarLogin_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {

        }

        private void Hyperlink_Click(object sender, RoutedEventArgs e)
        {
            FrmAlterarSenha frm = new FrmAlterarSenha();
            //Application.Current.MainWindow = frm;
            frm.Show();
            //this.Close();
        }
    }
}
