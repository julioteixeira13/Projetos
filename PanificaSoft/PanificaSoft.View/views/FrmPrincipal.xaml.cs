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
    /// Interaction logic for FrmPrincipal.xaml
    /// </summary>
    public partial class FrmPrincipal : Window
    {
        public static string login;
        public static string perfil;
        public static bool Acesso;
        public FrmPrincipal()
        {
            InitializeComponent();
        }

        public void AcessoPermitido()
        {

            LoginRepositorio negocioLogar = new LoginRepositorio();
            var usuarioLogado = negocioLogar.StatusTelaPrincipalUsuario(FrmLogin.UsuarioConectado);
            login = usuarioLogado.Login;

            sbiUsuariologado.Content = "Olá  " + login + "    Você está logado ! ";
            //seu Perfil é " + perfil;
            sbiDataAtual.Content = DateTime.Now.ToString("dd/MM/yyyy");
        }
        private void FrmMenu_Loaded(object sender, RoutedEventArgs e)
        {
            AcessoPermitido();
        }

        private void menuProduto_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                LoginRepositorio negocioLogar = new LoginRepositorio();
                PermissaoUsuario permissao = new PermissaoUsuario();
                permissao = negocioLogar.PermisaoAcessoSistema(FrmLogin.UsuarioConectado);

                if (permissao == null)
                {
                    System.Windows.MessageBox.Show("O acesso não está permitido para esse usuário,Tem que colocar as regras de acesso no cadastro de USUÁRIO", "Confirmar", MessageBoxButton.OK, MessageBoxImage.Question);
                    return;
                }
                if (Application.Current.Windows.OfType<FrmProduto>().Count() > 0)
                {
                    Application.Current.Windows.OfType<FrmProduto>().First().Focus();
                }
                else
                {
                    FrmProduto frm = new FrmProduto();
                    frm.Owner = this;
                    frm.Show();
                }
            }
            catch (Exception)
            {
                System.Windows.MessageBox.Show("O acesso não está permitido para esse usuário,Tem que colocar as regras de acesso no cadastro de USUÁRIO", "Confirmar", MessageBoxButton.OK, MessageBoxImage.Question);
                return;
            }

        }

        private void menuFuncionario_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                LoginRepositorio negocioLogar = new LoginRepositorio();
                PermissaoUsuario permissao = new PermissaoUsuario();
                permissao = negocioLogar.PermisaoAcessoSistema(FrmLogin.UsuarioConectado);

                if (permissao == null)
                {
                    System.Windows.MessageBox.Show("O acesso não está permitido para esse usuário,Tem que colocar as regras de acesso no cadastro de USUÁRIO", "Confirmar", MessageBoxButton.OK, MessageBoxImage.Question);
                    return;
                }
                if (Application.Current.Windows.OfType<FrmFuncionario>().Count() > 0)
                {
                    Application.Current.Windows.OfType<FrmFuncionario>().First().Focus();
                }
                else
                {
                    FrmFuncionario frm = new FrmFuncionario();
                    frm.Owner = this;
                    frm.Show();
                }

            }
            catch (Exception)
            {
                System.Windows.MessageBox.Show("O acesso não está permitido para esse usuário,Tem que colocar as regras de acesso no cadastro de USUÁRIO", "Confirmar", MessageBoxButton.OK, MessageBoxImage.Question);
                return;
            }


        }

        private void btnFuncionario_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                LoginRepositorio negocioLogar = new LoginRepositorio();
                PermissaoUsuario permissao = new PermissaoUsuario();
                permissao = negocioLogar.PermisaoAcessoSistema(FrmLogin.UsuarioConectado);

                if (permissao == null)
                {
                    System.Windows.MessageBox.Show("O acesso não está permitido para esse usuário,Tem que colocar as regras de acesso no cadastro de USUÁRIO", "Confirmar", MessageBoxButton.OK, MessageBoxImage.Question);
                    return;
                }
                if (Application.Current.Windows.OfType<FrmFuncionario>().Count() > 0)
                {
                    Application.Current.Windows.OfType<FrmFuncionario>().First().Focus();
                }
                else
                {
                    FrmFuncionario frm = new FrmFuncionario();
                    frm.Owner = this;
                    frm.Show();
                }

            }
            catch (Exception)
            {
                System.Windows.MessageBox.Show("O acesso não está permitido para esse usuário,Tem que colocar as regras de acesso no cadastro de USUÁRIO", "Confirmar", MessageBoxButton.OK, MessageBoxImage.Question);
                return;
            }


        }

        private void btnProduto_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                LoginRepositorio negocioLogar = new LoginRepositorio();
                PermissaoUsuario permissao = new PermissaoUsuario();
                permissao = negocioLogar.PermisaoAcessoSistema(FrmLogin.UsuarioConectado);

                if (permissao == null)
                {
                    System.Windows.MessageBox.Show("O acesso não está permitido para esse usuário,Tem que colocar as regras de acesso no cadastro de USUÁRIO", "Confirmar", MessageBoxButton.OK, MessageBoxImage.Question);
                    return;
                }
                if (Application.Current.Windows.OfType<FrmProduto>().Count() > 0)
                {
                    Application.Current.Windows.OfType<FrmProduto>().First().Focus();
                }
                else
                {
                    FrmProduto frm = new FrmProduto();
                    frm.Owner = this;
                    frm.Show();
                }
            }
            catch (Exception)
            {
                System.Windows.MessageBox.Show("O acesso não está permitido para esse usuário,Tem que colocar as regras de acesso no cadastro de USUÁRIO", "Confirmar", MessageBoxButton.OK, MessageBoxImage.Question);
                return;
            }

        }

        private void btnFornecedor_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                LoginRepositorio negocioLogar = new LoginRepositorio();
                PermissaoUsuario permissao = new PermissaoUsuario();
                permissao = negocioLogar.PermisaoAcessoSistema(FrmLogin.UsuarioConectado);

                if (permissao == null)
                {
                    System.Windows.MessageBox.Show("O acesso não está permitido para esse usuário,Tem que colocar as regras de acesso no cadastro de USUÁRIO", "Confirmar", MessageBoxButton.OK, MessageBoxImage.Question);
                    return;
                }
                if (Application.Current.Windows.OfType<FrmFornecedor>().Count() > 0)
                {
                    Application.Current.Windows.OfType<FrmFornecedor>().First().Focus();
                }
                else
                {
                    FrmFornecedor frm = new FrmFornecedor();
                    frm.Owner = this;
                    frm.Show();
                }
            }
            catch (Exception)
            {
                System.Windows.MessageBox.Show("O acesso não está permitido para esse usuário,Tem que colocar as regras de acesso no cadastro de USUÁRIO", "Confirmar", MessageBoxButton.OK, MessageBoxImage.Question);
                return;
            }


        }

        private void btnEquipamento_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                LoginRepositorio negocioLogar = new LoginRepositorio();
                PermissaoUsuario permissao = new PermissaoUsuario();
                permissao = negocioLogar.PermisaoAcessoSistema(FrmLogin.UsuarioConectado);

                if (permissao == null)
                {
                    System.Windows.MessageBox.Show("O acesso não está permitido para esse usuário,Tem que colocar as regras de acesso no cadastro de USUÁRIO", "Confirmar", MessageBoxButton.OK, MessageBoxImage.Question);
                    return;
                }
                if (Application.Current.Windows.OfType<FrmEquipamento>().Count() > 0)
                {
                    Application.Current.Windows.OfType<FrmEquipamento>().First().Focus();
                }
                else
                {
                    FrmEquipamento frm = new FrmEquipamento();
                    frm.Owner = this;
                    frm.Show();
                }
            }
            catch (Exception)
            {
                System.Windows.MessageBox.Show("O acesso não está permitido para esse usuário,Tem que colocar as regras de acesso no cadastro de USUÁRIO", "Confirmar", MessageBoxButton.OK, MessageBoxImage.Question);
                return;
            }

        }

        private void btnUsuario_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                LoginRepositorio negocioLogar = new LoginRepositorio();
                PermissaoUsuario permissao = new PermissaoUsuario();
                permissao = negocioLogar.PermisaoAcessoSistema(FrmLogin.UsuarioConectado);

                if (permissao == null)
                {
                    System.Windows.MessageBox.Show("O acesso não está permitido para esse usuário,Tem que colocar as regras de acesso no cadastro de USUÁRIO", "Confirmar", MessageBoxButton.OK, MessageBoxImage.Question);
                    return;
                }
                if (Application.Current.Windows.OfType<FrmUsuario>().Count() > 0)
                {
                    Application.Current.Windows.OfType<FrmUsuario>().First().Focus();
                }
                else
                {
                    FrmUsuario frm = new FrmUsuario();
                    frm.Owner = this;
                    frm.Show();
                }
            }
            catch (Exception)
            {
                System.Windows.MessageBox.Show("O acesso não está permitido para esse usuário,Tem que colocar as regras de acesso no cadastro de USUÁRIO", "Confirmar", MessageBoxButton.OK, MessageBoxImage.Question);
                return;
            }

        }
        private void menuFornecedor_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                LoginRepositorio negocioLogar = new LoginRepositorio();
                PermissaoUsuario permissao = new PermissaoUsuario();
                permissao = negocioLogar.PermisaoAcessoSistema(FrmLogin.UsuarioConectado);

                if (permissao == null)
                {
                    System.Windows.MessageBox.Show("O acesso não está permitido para esse usuário,Tem que colocar as regras de acesso no cadastro de USUÁRIO", "Confirmar", MessageBoxButton.OK, MessageBoxImage.Question);
                    return;
                }
                if (Application.Current.Windows.OfType<FrmFornecedor>().Count() > 0)
                {
                    Application.Current.Windows.OfType<FrmFornecedor>().First().Focus();
                }
                else
                {
                    FrmFornecedor frm = new FrmFornecedor();
                    frm.Owner = this;
                    frm.Show();
                }
            }
            catch (Exception)
            {
                System.Windows.MessageBox.Show("O acesso não está permitido para esse usuário,Tem que colocar as regras de acesso no cadastro de USUÁRIO", "Confirmar", MessageBoxButton.OK, MessageBoxImage.Question);
                return;
            }


        }
        private void menuPerfil_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                LoginRepositorio negocioLogar = new LoginRepositorio();
                PermissaoUsuario permissao = new PermissaoUsuario();
                permissao = negocioLogar.PermisaoAcessoSistema(FrmLogin.UsuarioConectado);

                if (permissao == null)
                {
                    System.Windows.MessageBox.Show("O acesso não está permitido para esse usuário,Tem que colocar as regras de acesso no cadastro de USUÁRIO", "Confirmar", MessageBoxButton.OK, MessageBoxImage.Question);
                    return;
                }
                if (Application.Current.Windows.OfType<FrmPerfil>().Count() > 0)
                {
                    Application.Current.Windows.OfType<FrmPerfil>().First().Focus();
                }
                else
                {
                    FrmPerfil frm = new FrmPerfil();
                    frm.Owner = this;
                    frm.Show();
                }
            }
            catch (Exception)
            {
                System.Windows.MessageBox.Show("O acesso não está permitido para esse usuário,Tem que colocar as regras de acesso no cadastro de USUÁRIO", "Confirmar", MessageBoxButton.OK, MessageBoxImage.Question);
                return;
            }

        }

        private void menuUsuario_Click(object sender, RoutedEventArgs e)
        {

            try
            {
                LoginRepositorio negocioLogar = new LoginRepositorio();
                PermissaoUsuario permissao = new PermissaoUsuario();
                permissao = negocioLogar.PermisaoAcessoSistema(FrmLogin.UsuarioConectado);

                if (permissao == null)
                {
                    System.Windows.MessageBox.Show("O acesso não está permitido para esse usuário,Tem que colocar as regras de acesso no cadastro de USUÁRIO", "Confirmar", MessageBoxButton.OK, MessageBoxImage.Question);
                    return;
                }
                if (Application.Current.Windows.OfType<FrmUsuario>().Count() > 0)
                {
                    Application.Current.Windows.OfType<FrmUsuario>().First().Focus();
                }
                else
                {
                    FrmUsuario frm = new FrmUsuario();
                    frm.Owner = this;
                    frm.Show();
                }
            }
            catch (Exception)
            {
                System.Windows.MessageBox.Show("O acesso não está permitido para esse usuário,Tem que colocar as regras de acesso no cadastro de USUÁRIO", "Confirmar", MessageBoxButton.OK, MessageBoxImage.Question);
                return;
            }


        }

        private void menuPermissao_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                LoginRepositorio negocioLogar = new LoginRepositorio();
                PermissaoUsuario permissao = new PermissaoUsuario();
                permissao = negocioLogar.PermisaoAcessoSistema(FrmLogin.UsuarioConectado);

                if (permissao == null)
                {
                    System.Windows.MessageBox.Show("O acesso não está permitido para esse usuário,Tem que colocar as regras de acesso no cadastro de USUÁRIO", "Confirmar", MessageBoxButton.OK, MessageBoxImage.Question);
                    return;
                }
                if (Application.Current.Windows.OfType<FrmPermissao>().Count() > 0)
                {
                    Application.Current.Windows.OfType<FrmPermissao>().First().Focus();
                }
                else
                {
                    FrmPermissao frm = new FrmPermissao();
                    frm.Owner = this;
                    frm.Show();
                }
            }
            catch (Exception)
            {
                System.Windows.MessageBox.Show("O acesso não está permitido para esse usuário,Tem que colocar as regras de acesso no cadastro de USUÁRIO", "Confirmar", MessageBoxButton.OK, MessageBoxImage.Question);
                return;
            }

        }

        private void menuOrdemServico_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                LoginRepositorio negocioLogar = new LoginRepositorio();
                PermissaoUsuario permissao = new PermissaoUsuario();
                permissao = negocioLogar.PermisaoAcessoSistema(FrmLogin.UsuarioConectado);

                if (permissao == null)
                {
                    System.Windows.MessageBox.Show("O acesso não está permitido para esse usuário,Tem que colocar as regras de acesso no cadastro de USUÁRIO", "Confirmar", MessageBoxButton.OK, MessageBoxImage.Question);
                    return;
                }
                if (Application.Current.Windows.OfType<FrmOrdemServico>().Count() > 0)
                {
                    Application.Current.Windows.OfType<FrmOrdemServico>().First().Focus();
                }
                else
                {
                    FrmOrdemServico frm = new FrmOrdemServico();
                    frm.Owner = this;
                    frm.Show();
                }
            }
            catch (Exception)
            {
                System.Windows.MessageBox.Show("O acesso não está permitido para esse usuário,Tem que colocar as regras de acesso no cadastro de USUÁRIO", "Confirmar", MessageBoxButton.OK, MessageBoxImage.Question);
                return;
            }


        }

        private void btnOrdemServico_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                LoginRepositorio negocioLogar = new LoginRepositorio();
                PermissaoUsuario permissao = new PermissaoUsuario();
                permissao = negocioLogar.PermisaoAcessoSistema(FrmLogin.UsuarioConectado);

                if (permissao == null)
                {
                    System.Windows.MessageBox.Show("O acesso não está permitido para esse usuário,Tem que colocar as regras de acesso no cadastro de USUÁRIO", "Confirmar", MessageBoxButton.OK, MessageBoxImage.Question);
                    return;
                }
                if (Application.Current.Windows.OfType<FrmOrdemServico>().Count() > 0)
                {
                    Application.Current.Windows.OfType<FrmOrdemServico>().First().Focus();
                }
                else
                {
                    FrmOrdemServico frm = new FrmOrdemServico();
                    frm.Owner = this;
                    frm.Show();
                }
            }
            catch (Exception)
            {
                System.Windows.MessageBox.Show("O acesso não está permitido para esse usuário,Tem que colocar as regras de acesso no cadastro de USUÁRIO", "Confirmar", MessageBoxButton.OK, MessageBoxImage.Question);
                return;
            }
        }

        private void menuEntradaProduto_Click(object sender, RoutedEventArgs e)
        {

            try
            {
                LoginRepositorio negocioLogar = new LoginRepositorio();
                PermissaoUsuario permissao = new PermissaoUsuario();
                permissao = negocioLogar.PermisaoAcessoSistema(FrmLogin.UsuarioConectado);

                if (permissao == null)
                {
                    System.Windows.MessageBox.Show("O acesso não está permitido para esse usuário,Tem que colocar as regras de acesso no cadastro de USUÁRIO", "Confirmar", MessageBoxButton.OK, MessageBoxImage.Question);
                    return;
                }
                if (Application.Current.Windows.OfType<FrmEntradaProduto>().Count() > 0)
                {
                    Application.Current.Windows.OfType<FrmEntradaProduto>().First().Focus();
                }
                else
                {
                    FrmEntradaProduto frm = new FrmEntradaProduto();
                    frm.Owner = this;
                    frm.Show();
                }
            }
            catch (Exception)
            {
                System.Windows.MessageBox.Show("O acesso não está permitido para esse usuário,Tem que colocar as regras de acesso no cadastro de USUÁRIO", "Confirmar", MessageBoxButton.OK, MessageBoxImage.Question);
                return;
            }

        }

        private void btnEntradaProduto_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                LoginRepositorio negocioLogar = new LoginRepositorio();
                PermissaoUsuario permissao = new PermissaoUsuario();
                permissao = negocioLogar.PermisaoAcessoSistema(FrmLogin.UsuarioConectado);

                if (permissao == null)
                {
                    System.Windows.MessageBox.Show("O acesso não está permitido para esse usuário,Tem que colocar as regras de acesso no cadastro de USUÁRIO", "Confirmar", MessageBoxButton.OK, MessageBoxImage.Question);
                    return;
                }
                if (Application.Current.Windows.OfType<FrmEntradaProduto>().Count() > 0)
                {
                    Application.Current.Windows.OfType<FrmEntradaProduto>().First().Focus();
                }
                else
                {
                    FrmEntradaProduto frm = new FrmEntradaProduto();
                    frm.Owner = this;
                    frm.Show();
                }
            }
            catch (Exception)
            {
                System.Windows.MessageBox.Show("O acesso não está permitido para esse usuário,Tem que colocar as regras de acesso no cadastro de USUÁRIO", "Confirmar", MessageBoxButton.OK, MessageBoxImage.Question);
                return;
            }

        }

        private void menuSaidaProduto_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                LoginRepositorio negocioLogar = new LoginRepositorio();
                PermissaoUsuario permissao = new PermissaoUsuario();
                permissao = negocioLogar.PermisaoAcessoSistema(FrmLogin.UsuarioConectado);

                if (permissao == null)
                {
                    System.Windows.MessageBox.Show("O acesso não está permitido para esse usuário,Tem que colocar as regras de acesso no cadastro de USUÁRIO", "Confirmar", MessageBoxButton.OK, MessageBoxImage.Question);
                    return;
                }
                if (Application.Current.Windows.OfType<FrmSaidaProduto>().Count() > 0)
                {
                    Application.Current.Windows.OfType<FrmSaidaProduto>().First().Focus();
                }
                else
                {
                    FrmSaidaProduto frm = new FrmSaidaProduto();
                    frm.Owner = this;
                    frm.Show();
                }
            }
            catch (Exception)
            {
                System.Windows.MessageBox.Show("O acesso não está permitido para esse usuário,Tem que colocar as regras de acesso no cadastro de USUÁRIO", "Confirmar", MessageBoxButton.OK, MessageBoxImage.Question);
                return;
            }

        }

        private void btnSaidaProduto_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                LoginRepositorio negocioLogar = new LoginRepositorio();
                PermissaoUsuario permissao = new PermissaoUsuario();
                permissao = negocioLogar.PermisaoAcessoSistema(FrmLogin.UsuarioConectado);

                if (permissao == null)
                {
                    System.Windows.MessageBox.Show("O acesso não está permitido para esse usuário,Tem que colocar as regras de acesso no cadastro de USUÁRIO", "Confirmar", MessageBoxButton.OK, MessageBoxImage.Question);
                    return;
                }
                if (Application.Current.Windows.OfType<FrmSaidaProduto>().Count() > 0)
                {
                    Application.Current.Windows.OfType<FrmSaidaProduto>().First().Focus();
                }
                else
                {
                    FrmSaidaProduto frm = new FrmSaidaProduto();
                    frm.Owner = this;
                    frm.Show();
                }
            }
            catch (Exception)
            {
                System.Windows.MessageBox.Show("O acesso não está permitido para esse usuário,Tem que colocar as regras de acesso no cadastro de USUÁRIO", "Confirmar", MessageBoxButton.OK, MessageBoxImage.Question);
                return;
            }


        }

        private void menuCategoria_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                LoginRepositorio negocioLogar = new LoginRepositorio();
                PermissaoUsuario permissao = new PermissaoUsuario();
                permissao = negocioLogar.PermisaoAcessoSistema(FrmLogin.UsuarioConectado);

                if (permissao == null)
                {
                    System.Windows.MessageBox.Show("O acesso não está permitido para esse usuário,Tem que colocar as regras de acesso no cadastro de USUÁRIO", "Confirmar", MessageBoxButton.OK, MessageBoxImage.Question);
                    return;
                }
                if (Application.Current.Windows.OfType<FrmCategoria>().Count() > 0)
                {
                    Application.Current.Windows.OfType<FrmCategoria>().First().Focus();
                }
                else
                {
                    FrmCategoria frm = new FrmCategoria();
                    frm.Owner = this;
                    frm.Show();
                }
            }
            catch (Exception)
            {
                System.Windows.MessageBox.Show("O acesso não está permitido para esse usuário,Tem que colocar as regras de acesso no cadastro de USUÁRIO", "Confirmar", MessageBoxButton.OK, MessageBoxImage.Question);
                return;
            }

        }

        private void menuPrestadorServico_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                LoginRepositorio negocioLogar = new LoginRepositorio();
                PermissaoUsuario permissao = new PermissaoUsuario();
                permissao = negocioLogar.PermisaoAcessoSistema(FrmLogin.UsuarioConectado);

                if (permissao == null)
                {
                    System.Windows.MessageBox.Show("O acesso não está permitido para esse usuário,Tem que colocar as regras de acesso no cadastro de USUÁRIO", "Confirmar", MessageBoxButton.OK, MessageBoxImage.Question);
                    return;
                }
                if (Application.Current.Windows.OfType<FrmPrestadorServico>().Count() > 0)
                {
                    Application.Current.Windows.OfType<FrmPrestadorServico>().First().Focus();
                }
                else
                {
                    FrmPrestadorServico frm = new FrmPrestadorServico();
                    frm.Owner = this;
                    frm.Show();
                }
            }
            catch (Exception)
            {
                System.Windows.MessageBox.Show("O acesso não está permitido para esse usuário,Tem que colocar as regras de acesso no cadastro de USUÁRIO", "Confirmar", MessageBoxButton.OK, MessageBoxImage.Question);
                return;
            }
        }

        private void menuConsultaEstoque_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                LoginRepositorio negocioLogar = new LoginRepositorio();
                PermissaoUsuario permissao = new PermissaoUsuario();
                permissao = negocioLogar.PermisaoAcessoSistema(FrmLogin.UsuarioConectado);

                if (permissao == null)
                {
                    System.Windows.MessageBox.Show("O acesso não está permitido para esse usuário,Tem que colocar as regras de acesso no cadastro de USUÁRIO", "Confirmar", MessageBoxButton.OK, MessageBoxImage.Question);
                    return;
                }
                if (Application.Current.Windows.OfType<FrmConsultarEstoque>().Count() > 0)
                {
                    Application.Current.Windows.OfType<FrmConsultarEstoque>().First().Focus();
                }
                else
                {
                    FrmConsultarEstoque frm = new FrmConsultarEstoque();
                    frm.Owner = this;
                    frm.Show();
                }
            }
            catch (Exception)
            {
                System.Windows.MessageBox.Show("O acesso não está permitido para esse usuário,Tem que colocar as regras de acesso no cadastro de USUÁRIO", "Confirmar", MessageBoxButton.OK, MessageBoxImage.Question);
                return;
            }

        }

        private void menuPrecoVenda_Click(object sender, RoutedEventArgs e)
        {

            try
            {
                LoginRepositorio negocioLogar = new LoginRepositorio();
                PermissaoUsuario permissao = new PermissaoUsuario();
                permissao = negocioLogar.PermisaoAcessoSistema(FrmLogin.UsuarioConectado);

                if (permissao == null)
                {
                    System.Windows.MessageBox.Show("O acesso não está permitido para esse usuário,Tem que colocar as regras de acesso no cadastro de USUÁRIO", "Confirmar", MessageBoxButton.OK, MessageBoxImage.Question);
                    return;
                }
                if (Application.Current.Windows.OfType<FrmPreco>().Count() > 0)
                {
                    Application.Current.Windows.OfType<FrmPreco>().First().Focus();
                }
                else
                {
                    FrmPreco frm = new FrmPreco();
                    frm.Owner = this;
                    frm.Show();


                }
            }
            catch (Exception)
            {
                System.Windows.MessageBox.Show("O acesso não está permitido para esse usuário,Tem que colocar as regras de acesso no cadastro de USUÁRIO", "Confirmar", MessageBoxButton.OK, MessageBoxImage.Question);
                return;
            }

        }

        private void menuConsultaMovimentacaoEstoque_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                LoginRepositorio negocioLogar = new LoginRepositorio();
                PermissaoUsuario permissao = new PermissaoUsuario();
                permissao = negocioLogar.PermisaoAcessoSistema(FrmLogin.UsuarioConectado);

                if (permissao == null)
                {
                    System.Windows.MessageBox.Show("O acesso não está permitido para esse usuário,Tem que colocar as regras de acesso no cadastro de USUÁRIO", "Confirmar", MessageBoxButton.OK, MessageBoxImage.Question);
                    return;
                }
                if (Application.Current.Windows.OfType<FrmConsultarEstoqueMovimentado>().Count() > 0)
                {
                    Application.Current.Windows.OfType<FrmConsultarEstoqueMovimentado>().First().Focus();
                }
                else
                {
                    FrmConsultarEstoqueMovimentado frm = new FrmConsultarEstoqueMovimentado();
                    frm.Owner = this;
                    frm.Show();


                }
            }
            catch (Exception)
            {
                System.Windows.MessageBox.Show("O acesso não está permitido para esse usuário,Tem que colocar as regras de acesso no cadastro de USUÁRIO", "Confirmar", MessageBoxButton.OK, MessageBoxImage.Question);
                return;
            }

        }
        private void menuConsultaResuprimento_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                LoginRepositorio negocioLogar = new LoginRepositorio();
                PermissaoUsuario permissao = new PermissaoUsuario();
                permissao = negocioLogar.PermisaoAcessoSistema(FrmLogin.UsuarioConectado);

                if (permissao == null)
                {
                    System.Windows.MessageBox.Show("O acesso não está permitido para esse usuário,Tem que colocar as regras de acesso no cadastro de USUÁRIO", "Confirmar", MessageBoxButton.OK, MessageBoxImage.Question);
                    return;
                }
                if (Application.Current.Windows.OfType<FrmConsultarResuprimento>().Count() > 0)
                {
                    Application.Current.Windows.OfType<FrmConsultarResuprimento>().First().Focus();
                }
                else
                {
                    FrmConsultarResuprimento frm = new FrmConsultarResuprimento();
                    frm.Owner = this;
                    frm.Show();


                }
            }
            catch (Exception)
            {
                System.Windows.MessageBox.Show("O acesso não está permitido para esse usuário,Tem que colocar as regras de acesso no cadastro de USUÁRIO", "Confirmar", MessageBoxButton.OK, MessageBoxImage.Question);
                return;
            }
        }
        private void menuConsultaEntradaProduto_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                LoginRepositorio negocioLogar = new LoginRepositorio();
                PermissaoUsuario permissao = new PermissaoUsuario();
                permissao = negocioLogar.PermisaoAcessoSistema(FrmLogin.UsuarioConectado);

                if (permissao == null)
                {
                    System.Windows.MessageBox.Show("O acesso não está permitido para esse usuário,Tem que colocar as regras de acesso no cadastro de USUÁRIO", "Confirmar", MessageBoxButton.OK, MessageBoxImage.Question);
                    return;
                }
                if (Application.Current.Windows.OfType<FrmConsultarEntradaProduto>().Count() > 0)
                {
                    Application.Current.Windows.OfType<FrmConsultarEntradaProduto>().First().Focus();
                }
                else
                {
                    FrmConsultarEntradaProduto frm = new FrmConsultarEntradaProduto();
                    frm.Owner = this;
                    frm.Show();
                }
            }
            catch (Exception)
            {
                System.Windows.MessageBox.Show("O acesso não está permitido para esse usuário,Tem que colocar as regras de acesso no cadastro de USUÁRIO", "Confirmar", MessageBoxButton.OK, MessageBoxImage.Question);
                return;
            }


        }

        private void menuConsultaEquipamento_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                LoginRepositorio negocioLogar = new LoginRepositorio();
                PermissaoUsuario permissao = new PermissaoUsuario();
                permissao = negocioLogar.PermisaoAcessoSistema(FrmLogin.UsuarioConectado);

                if (permissao == null)
                {
                    System.Windows.MessageBox.Show("O acesso não está permitido para esse usuário,Tem que colocar as regras de acesso no cadastro de USUÁRIO", "Confirmar", MessageBoxButton.OK, MessageBoxImage.Question);
                    return;
                }
                if (Application.Current.Windows.OfType<FrmConsultarEquipamento>().Count() > 0)
                {
                    Application.Current.Windows.OfType<FrmConsultarEquipamento>().First().Focus();
                }
                else
                {
                    FrmConsultarEquipamento frm = new FrmConsultarEquipamento();
                    frm.Owner = this;
                    frm.Show();


                }
            }
            catch (Exception)
            {
                System.Windows.MessageBox.Show("O acesso não está permitido para esse usuário,Tem que colocar as regras de acesso no cadastro de USUÁRIO", "Confirmar", MessageBoxButton.OK, MessageBoxImage.Question);
                return;
            }

        }

        private void menuConsultaFornecedor_Click(object sender, RoutedEventArgs e)
        {

            try
            {
                LoginRepositorio negocioLogar = new LoginRepositorio();
                PermissaoUsuario permissao = new PermissaoUsuario();
                permissao = negocioLogar.PermisaoAcessoSistema(FrmLogin.UsuarioConectado);

                if (permissao == null)
                {
                    System.Windows.MessageBox.Show("O acesso não está permitido para esse usuário,Tem que colocar as regras de acesso no cadastro de USUÁRIO", "Confirmar", MessageBoxButton.OK, MessageBoxImage.Question);
                    return;
                }
                if (Application.Current.Windows.OfType<FrmConsultarFornecedor>().Count() > 0)
                {
                    Application.Current.Windows.OfType<FrmConsultarFornecedor>().First().Focus();
                }
                else
                {
                    FrmConsultarFornecedor frm = new FrmConsultarFornecedor();
                    frm.Owner = this;
                    frm.Show();


                }
            }
            catch (Exception)
            {
                System.Windows.MessageBox.Show("O acesso não está permitido para esse usuário,Tem que colocar as regras de acesso no cadastro de USUÁRIO", "Confirmar", MessageBoxButton.OK, MessageBoxImage.Question);
                return;
            }

        }

        private void menuConsultaFuncionario_Click(object sender, RoutedEventArgs e)
        {

            try
            {
                LoginRepositorio negocioLogar = new LoginRepositorio();
                PermissaoUsuario permissao = new PermissaoUsuario();
                permissao = negocioLogar.PermisaoAcessoSistema(FrmLogin.UsuarioConectado);

                if (permissao == null)
                {
                    System.Windows.MessageBox.Show("O acesso não está permitido para esse usuário,Tem que colocar as regras de acesso no cadastro de USUÁRIO", "Confirmar", MessageBoxButton.OK, MessageBoxImage.Question);
                    return;
                }
                if (Application.Current.Windows.OfType<FrmConsultarFuncionario>().Count() > 0)
                {
                    Application.Current.Windows.OfType<FrmConsultarFuncionario>().First().Focus();
                }
                else
                {
                    FrmConsultarFuncionario frm = new FrmConsultarFuncionario();
                    frm.Owner = this;
                    frm.Show();


                }
            }
            catch (Exception)
            {
                System.Windows.MessageBox.Show("O acesso não está permitido para esse usuário,Tem que colocar as regras de acesso no cadastro de USUÁRIO", "Confirmar", MessageBoxButton.OK, MessageBoxImage.Question);
                return;
            }

        }

        private void menuConsultaOrdemServico_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                LoginRepositorio negocioLogar = new LoginRepositorio();
                PermissaoUsuario permissao = new PermissaoUsuario();
                permissao = negocioLogar.PermisaoAcessoSistema(FrmLogin.UsuarioConectado);

                if (permissao == null)
                {
                    System.Windows.MessageBox.Show("O acesso não está permitido para esse usuário,Tem que colocar as regras de acesso no cadastro de USUÁRIO", "Confirmar", MessageBoxButton.OK, MessageBoxImage.Question);
                    return;
                }
                if (Application.Current.Windows.OfType<FrmConsultarOrdemServico>().Count() > 0)
                {
                    Application.Current.Windows.OfType<FrmConsultarOrdemServico>().First().Focus();
                }
                else
                {
                    FrmConsultarOrdemServico frm = new FrmConsultarOrdemServico();
                    frm.Owner = this;
                    frm.Show();


                }
            }
            catch (Exception)
            {
                System.Windows.MessageBox.Show("O acesso não está permitido para esse usuário,Tem que colocar as regras de acesso no cadastro de USUÁRIO", "Confirmar", MessageBoxButton.OK, MessageBoxImage.Question);
                return;
            }

        }

        private void menuConsultaPermissaoUsuario_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                LoginRepositorio negocioLogar = new LoginRepositorio();
                PermissaoUsuario permissao = new PermissaoUsuario();
                permissao = negocioLogar.PermisaoAcessoSistema(FrmLogin.UsuarioConectado);

                if (permissao == null)
                {
                    System.Windows.MessageBox.Show("O acesso não está permitido para esse usuário,Tem que colocar as regras de acesso no cadastro de USUÁRIO", "Confirmar", MessageBoxButton.OK, MessageBoxImage.Question);
                    return;
                }
                if (Application.Current.Windows.OfType<FrmConsultarPermissaoUsuario>().Count() > 0)
                {
                    Application.Current.Windows.OfType<FrmConsultarPermissaoUsuario>().First().Focus();
                }
                else
                {
                    FrmConsultarPermissaoUsuario frm = new FrmConsultarPermissaoUsuario();
                    frm.Owner = this;
                    frm.Show();


                }
            }
            catch (Exception)
            {
                System.Windows.MessageBox.Show("O acesso não está permitido para esse usuário,Tem que colocar as regras de acesso no cadastro de USUÁRIO", "Confirmar", MessageBoxButton.OK, MessageBoxImage.Question);
                return;
            }

        }

        private void menuConsultaPrestadorServico_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                LoginRepositorio negocioLogar = new LoginRepositorio();
                PermissaoUsuario permissao = new PermissaoUsuario();
                permissao = negocioLogar.PermisaoAcessoSistema(FrmLogin.UsuarioConectado);

                if (permissao == null)
                {
                    System.Windows.MessageBox.Show("O acesso não está permitido para esse usuário,Tem que colocar as regras de acesso no cadastro de USUÁRIO", "Confirmar", MessageBoxButton.OK, MessageBoxImage.Question);
                    return;
                }
                if (Application.Current.Windows.OfType<FrmConsultarPrestadorServico>().Count() > 0)
                {
                    Application.Current.Windows.OfType<FrmConsultarPrestadorServico>().First().Focus();
                }
                else
                {
                    FrmConsultarPrestadorServico frm = new FrmConsultarPrestadorServico();
                    frm.Owner = this;
                    frm.Show();


                }
            }
            catch (Exception)
            {
                System.Windows.MessageBox.Show("O acesso não está permitido para esse usuário,Tem que colocar as regras de acesso no cadastro de USUÁRIO", "Confirmar", MessageBoxButton.OK, MessageBoxImage.Question);
                return;
            }

        }

        private void menuConsultaProduto_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                LoginRepositorio negocioLogar = new LoginRepositorio();
                PermissaoUsuario permissao = new PermissaoUsuario();
                permissao = negocioLogar.PermisaoAcessoSistema(FrmLogin.UsuarioConectado);

                if (permissao == null)
                {
                    System.Windows.MessageBox.Show("O acesso não está permitido para esse usuário,Tem que colocar as regras de acesso no cadastro de USUÁRIO", "Confirmar", MessageBoxButton.OK, MessageBoxImage.Question);
                    return;
                }
                if (Application.Current.Windows.OfType<FrmConsultarProduto>().Count() > 0)
                {
                    Application.Current.Windows.OfType<FrmConsultarProduto>().First().Focus();
                }
                else
                {
                    FrmConsultarProduto frm = new FrmConsultarProduto();
                    frm.Owner = this;
                    frm.Show();


                }
            }
            catch (Exception)
            {
                System.Windows.MessageBox.Show("O acesso não está permitido para esse usuário,Tem que colocar as regras de acesso no cadastro de USUÁRIO", "Confirmar", MessageBoxButton.OK, MessageBoxImage.Question);
                return;
            }


        }

        private void menuConsultaSaidaProduto_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                LoginRepositorio negocioLogar = new LoginRepositorio();
                PermissaoUsuario permissao = new PermissaoUsuario();
                permissao = negocioLogar.PermisaoAcessoSistema(FrmLogin.UsuarioConectado);

                if (permissao == null)
                {
                    System.Windows.MessageBox.Show("O acesso não está permitido para esse usuário,Tem que colocar as regras de acesso no cadastro de USUÁRIO", "Confirmar", MessageBoxButton.OK, MessageBoxImage.Question);
                    return;
                }
                if (Application.Current.Windows.OfType<FrmConsultarSaidaProduto>().Count() > 0)
                {
                    Application.Current.Windows.OfType<FrmConsultarSaidaProduto>().First().Focus();
                }
                else
                {
                    FrmConsultarSaidaProduto frm = new FrmConsultarSaidaProduto();
                    frm.Owner = this;
                    frm.Show();

                }
            }
            catch (Exception)
            {
                System.Windows.MessageBox.Show("O acesso não está permitido para esse usuário,Tem que colocar as regras de acesso no cadastro de USUÁRIO", "Confirmar", MessageBoxButton.OK, MessageBoxImage.Question);
                return;
            }

        }

        private void menuRelatorioSaidaProduto_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                LoginRepositorio negocioLogar = new LoginRepositorio();
                PermissaoUsuario permissao = new PermissaoUsuario();
                permissao = negocioLogar.PermisaoAcessoSistema(FrmLogin.UsuarioConectado);

                if (permissao == null)
                {
                    System.Windows.MessageBox.Show("O acesso não está permitido para esse usuário,Tem que colocar as regras de acesso no cadastro de USUÁRIO", "Confirmar", MessageBoxButton.OK, MessageBoxImage.Question);
                    return;
                }
                if (Application.Current.Windows.OfType<FrmSaidaProdutoRelatorio>().Count() > 0)
                {
                    Application.Current.Windows.OfType<FrmSaidaProdutoRelatorio>().First().Focus();
                }
                else
                {
                    FrmSaidaProdutoRelatorio frm = new FrmSaidaProdutoRelatorio();
                    frm.Owner = this;
                    frm.Show();
                }
            }
            catch (Exception)
            {
                System.Windows.MessageBox.Show("O acesso não está permitido para esse usuário,Tem que colocar as regras de acesso no cadastro de USUÁRIO", "Confirmar", MessageBoxButton.OK, MessageBoxImage.Question);
                return;
            }

        }
        private void menuRelatorioQtdEstoque_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                LoginRepositorio negocioLogar = new LoginRepositorio();
                PermissaoUsuario permissao = new PermissaoUsuario();
                permissao = negocioLogar.PermisaoAcessoSistema(FrmLogin.UsuarioConectado);

                if (permissao == null)
                {
                    System.Windows.MessageBox.Show("O acesso não está permitido para esse usuário,Tem que colocar as regras de acesso no cadastro de USUÁRIO", "Confirmar", MessageBoxButton.OK, MessageBoxImage.Question);
                    return;
                }
                if (Application.Current.Windows.OfType<FrmEstoqueRelatorio>().Count() > 0)
                {
                    Application.Current.Windows.OfType<FrmEstoqueRelatorio>().First().Focus();
                }
                else
                {
                    FrmEstoqueRelatorio frm = new FrmEstoqueRelatorio();
                    frm.Owner = this;
                    frm.Show();
                }
            }
            catch (Exception)
            {
                System.Windows.MessageBox.Show("O acesso não está permitido para esse usuário,Tem que colocar as regras de acesso no cadastro de USUÁRIO", "Confirmar", MessageBoxButton.OK, MessageBoxImage.Question);
                return;
            }
        }

        private void menuRelatorioEntradaProduto_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                LoginRepositorio negocioLogar = new LoginRepositorio();
                PermissaoUsuario permissao = new PermissaoUsuario();
                permissao = negocioLogar.PermisaoAcessoSistema(FrmLogin.UsuarioConectado);

                if (permissao == null)
                {
                    System.Windows.MessageBox.Show("O acesso não está permitido para esse usuário,Tem que colocar as regras de acesso no cadastro de USUÁRIO", "Confirmar", MessageBoxButton.OK, MessageBoxImage.Question);
                    return;
                }
                if (Application.Current.Windows.OfType<FrmEntradaProdutoRelatorio>().Count() > 0)
                {
                    Application.Current.Windows.OfType<FrmEntradaProdutoRelatorio>().First().Focus();
                }
                else
                {
                    FrmEntradaProdutoRelatorio frm = new FrmEntradaProdutoRelatorio();
                    frm.Owner = this;
                    frm.Show();
                }
            }
            catch (Exception)
            {
                System.Windows.MessageBox.Show("O acesso não está permitido para esse usuário,Tem que colocar as regras de acesso no cadastro de USUÁRIO", "Confirmar", MessageBoxButton.OK, MessageBoxImage.Question);
                return;
            }
        }

        private void menuRelatorioOrdemServico_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                LoginRepositorio negocioLogar = new LoginRepositorio();
                PermissaoUsuario permissao = new PermissaoUsuario();
                permissao = negocioLogar.PermisaoAcessoSistema(FrmLogin.UsuarioConectado);

                if (permissao == null)
                {
                    System.Windows.MessageBox.Show("O acesso não está permitido para esse usuário,Tem que colocar as regras de acesso no cadastro de USUÁRIO", "Confirmar", MessageBoxButton.OK, MessageBoxImage.Question);
                    return;
                }
                if (Application.Current.Windows.OfType<FrmOrdemServicoRelatorio>().Count() > 0)
                {
                    Application.Current.Windows.OfType<FrmOrdemServicoRelatorio>().First().Focus();
                }
                else
                {
                    FrmOrdemServicoRelatorio frm = new FrmOrdemServicoRelatorio();
                    frm.Owner = this;
                    frm.Show();
                }
            }
            catch (Exception)
            {
                System.Windows.MessageBox.Show("O acesso não está permitido para esse usuário,Tem que colocar as regras de acesso no cadastro de USUÁRIO", "Confirmar", MessageBoxButton.OK, MessageBoxImage.Question);
                return;
            }
        }

        private void menuRelatorioFornecedor_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                LoginRepositorio negocioLogar = new LoginRepositorio();
                PermissaoUsuario permissao = new PermissaoUsuario();
                permissao = negocioLogar.PermisaoAcessoSistema(FrmLogin.UsuarioConectado);

                if (permissao == null)
                {
                    System.Windows.MessageBox.Show("O acesso não está permitido para esse usuário,Tem que colocar as regras de acesso no cadastro de USUÁRIO", "Confirmar", MessageBoxButton.OK, MessageBoxImage.Question);
                    return;
                }
                if (Application.Current.Windows.OfType<FrmFornecedorRelatorio>().Count() > 0)
                {
                    Application.Current.Windows.OfType<FrmFornecedorRelatorio>().First().Focus();
                }
                else
                {
                    FrmFornecedorRelatorio frm = new FrmFornecedorRelatorio();
                    frm.Owner = this;
                    frm.Show();
                }
            }
            catch (Exception)
            {
                System.Windows.MessageBox.Show("O acesso não está permitido para esse usuário,Tem que colocar as regras de acesso no cadastro de USUÁRIO", "Confirmar", MessageBoxButton.OK, MessageBoxImage.Question);
                return;
            }
        }
        private void menuEquipamento_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                LoginRepositorio negocioLogar = new LoginRepositorio();
                PermissaoUsuario permissao = new PermissaoUsuario();
                permissao = negocioLogar.PermisaoAcessoSistema(FrmLogin.UsuarioConectado);

                if (permissao == null)
                {
                    System.Windows.MessageBox.Show("O acesso não está permitido para esse usuário,Tem que colocar as regras de acesso no cadastro de USUÁRIO", "Confirmar", MessageBoxButton.OK, MessageBoxImage.Question);
                    return;
                }
                if (Application.Current.Windows.OfType<FrmEquipamento>().Count() > 0)
                {
                    Application.Current.Windows.OfType<FrmEquipamento>().First().Focus();
                }
                else
                {
                    FrmEquipamento frm = new FrmEquipamento();
                    frm.Owner = this;
                    frm.Show();


                }
            }
            catch (Exception)
            {
                System.Windows.MessageBox.Show("O acesso não está permitido para esse usuário,Tem que colocar as regras de acesso no cadastro de USUÁRIO", "Confirmar", MessageBoxButton.OK, MessageBoxImage.Question);
                return;
            }

        }

        private void btnPermissaoUsuario_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                LoginRepositorio negocioLogar = new LoginRepositorio();
                PermissaoUsuario permissao = new PermissaoUsuario();
                permissao = negocioLogar.PermisaoAcessoSistema(FrmLogin.UsuarioConectado);

                if (permissao == null)
                {
                    System.Windows.MessageBox.Show("O acesso não está permitido para esse usuário,Tem que colocar as regras de acesso no cadastro de USUÁRIO", "Confirmar", MessageBoxButton.OK, MessageBoxImage.Question);
                    return;
                }
                if (Application.Current.Windows.OfType<FrmPermissao>().Count() > 0)
                {
                    Application.Current.Windows.OfType<FrmPermissao>().First().Focus();
                }
                else
                {
                    FrmPermissao frm = new FrmPermissao();
                    frm.Owner = this;
                    frm.Show();
                }
            }
            catch (Exception)
            {
                System.Windows.MessageBox.Show("O acesso não está permitido para esse usuário,Tem que colocar as regras de acesso no cadastro de USUÁRIO", "Confirmar", MessageBoxButton.OK, MessageBoxImage.Question);
                return;
            }

        }
        //private void menuGeradorCodigoBarras_Click(object sender, RoutedEventArgs e)
        //{
        //    try
        //    {
        //        LoginRepositorio negocioLogar = new LoginRepositorio();
        //        PermissaoUsuario permissao = new PermissaoUsuario();
        //        permissao = negocioLogar.PermisaoAcessoSistema(FrmLogin.UsuarioConectado);

        //        if (permissao == null)
        //        {
        //            System.Windows.MessageBox.Show("O acesso não está permitido para esse usuário,Tem que colocar as regras de acesso no cadastro de USUÁRIO", "Confirmar", MessageBoxButton.OK, MessageBoxImage.Question);
        //            return;
        //        }
        //        if (Application.Current.Windows.OfType<FrmGerarCodigoBarras>().Count() > 0)
        //        {
        //            Application.Current.Windows.OfType<FrmGerarCodigoBarras>().First().Focus();
        //        }
        //        else
        //        {
        //            FrmGerarCodigoBarras frm = new FrmGerarCodigoBarras();
        //            frm.Owner = this;
        //            frm.Show();
        //        }
        //    }
        //    catch (Exception)
        //    {
        //        System.Windows.MessageBox.Show("O acesso não está permitido para esse usuário,Tem que colocar as regras de acesso no cadastro de USUÁRIO", "Confirmar", MessageBoxButton.OK, MessageBoxImage.Question);
        //        return;
        //    }

        //}

        private void btnSairDoSistema_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void Window_KeyUp(object sender, KeyEventArgs e)
        {
            //if (Keyboard.IsKeyDown(Key.LeftCtrl) || Keyboard.IsKeyDown(Key.RightCtrl) && Keyboard.IsKeyDown(Key.F))
            //{
            //    menuFuncionario_Click(sender, e);
            //}
        }

        private void Window_KeyDown(object sender, KeyEventArgs e)
        {
            if(Keyboard.IsKeyDown(Key.F5))
            {
                FrmMenu_Loaded(sender, e);
            }
            if ( Keyboard.IsKeyDown(Key.F))
            {
                menuFuncionario_Click(sender, e);
            }

            if ( Keyboard.IsKeyDown(Key.F1))
            {
                menuEntradaProduto_Click(sender, e);
            }
            if ( Keyboard.IsKeyDown(Key.F2))
            {
                menuSaidaProduto_Click(sender, e);
            }
            if ( Keyboard.IsKeyDown(Key.F3))
            {
                menuOrdemServico_Click(sender, e);
            }
            if ( Keyboard.IsKeyDown(Key.O))
            {
                menuProduto_Click(sender, e);

            }
            if (Keyboard.IsKeyDown(Key.F))
            {
                menuFuncionario_Click(sender, e);
            }
            if ( Keyboard.IsKeyDown(Key.E))
            {
                menuEquipamento_Click(sender, e);
            }
            if (Keyboard.IsKeyDown(Key.L))
            {
                menuFornecedor_Click(sender, e);
            }
            if (Keyboard.IsKeyDown(Key.B))
            {
                menuCategoria_Click(sender, e);
            }
            if (Keyboard.IsKeyDown(Key.Q))
            {
                menuPerfil_Click(sender, e);
            }
            if (Keyboard.IsKeyDown(Key.U))
            {
                menuUsuario_Click(sender, e);
            }
            if (Keyboard.IsKeyDown(Key.Y) )
            {
                menuPermissao_Click(sender, e);
            }
            if (Keyboard.IsKeyDown(Key.W) )
            {
                menuPrestadorServico_Click(sender, e);
            }
            if (Keyboard.IsKeyDown(Key.T))
            {
                menuPrecoVenda_Click(sender, e);
            }
            if (Keyboard.IsKeyDown(Key.R))
            {
                menuAlterarSenhaUsuario_Click(sender, e);
            }
        }

        private void menuAjuda_Click(object sender, RoutedEventArgs e)
        {
            System.Diagnostics.Process.Start(@"C:\Users\Julio Cesar\Desktop\PanificaSoft\PanificaSoft.View\Images\manual.pdf"); 
        }

        private void menuAlterarSenhaUsuario_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                LoginRepositorio negocioLogar = new LoginRepositorio();
                PermissaoUsuario permissao = new PermissaoUsuario();
                permissao = negocioLogar.PermisaoAcessoSistema(FrmLogin.UsuarioConectado);

                if (permissao == null)
                {
                    System.Windows.MessageBox.Show("O acesso não está permitido para esse usuário,Tem que colocar as regras de acesso no cadastro de USUÁRIO", "Confirmar", MessageBoxButton.OK, MessageBoxImage.Question);
                    return;
                }
                if (Application.Current.Windows.OfType<FrmAlterarSenha>().Count() > 0)
                {
                    Application.Current.Windows.OfType<FrmAlterarSenha>().First().Focus();
                }
                else
                {
                    FrmAlterarSenha frm = new FrmAlterarSenha();
                    frm.Owner = this;
                    frm.Show();
                }
            }
            catch (Exception)
            {
                System.Windows.MessageBox.Show("O acesso não está permitido para esse usuário,Tem que colocar as regras de acesso no cadastro de USUÁRIO", "Confirmar", MessageBoxButton.OK, MessageBoxImage.Question);
                return;
            }
        }

        
    }
}
