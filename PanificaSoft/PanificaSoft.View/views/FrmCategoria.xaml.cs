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
    /// Interaction logic for FrmCategoria.xaml
    /// </summary>
    public partial class FrmCategoria : Window
    {
        CategoriaRepositorio negocioCategoria;
        private int erros = 0;
        private ValidacaoCategoria ValidaCategoria = new ValidacaoCategoria();
        public FrmCategoria()
        {
            InitializeComponent();
            negocioCategoria = new CategoriaRepositorio();
            GridCategoria.DataContext = ValidaCategoria;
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
                    btnSalvar.Visibility = System.Windows.Visibility.Collapsed;
                }
                if (permissao.Alterar == false)
                {
                    btnAlterar.Visibility = System.Windows.Visibility.Collapsed;
                }
                //if (permissao.Excluir == false)
                //{
                //    btnExcluir.Visibility = System.Windows.Visibility.Collapsed;
                //}
            }

        }
        private void btnSalvar_Click(object sender, RoutedEventArgs e)
        {
            Categoria categoria = new Categoria();
            try
            {
             
                categoria.NomeCategoria = txtDescricaoCategoria.Text;
                categoria.DataCategoria = DateTime.Now;
                if (rdbAtivo.IsChecked == true)
                {
                    categoria.AtivoCategoria = true;
                }
                else
                {
                    categoria.AtivoCategoria = false;
                }
                var descricao = negocioCategoria.VerificarDuplicidade(txtDescricaoCategoria.Text);
                if (ValidarCategoria(categoria) == false)
                {
                    return;
                }
                    
                if (descricao.Count() > 0)
                {
                    MessageBox.Show("Já existe está Descrição ", "Confirmar", MessageBoxButton.OK, MessageBoxImage.Information);
                    return;
                }

                var codigo = negocioCategoria.Incluir(categoria);
                LimpaControles();
                CarregaDataGrid();
                btnSalvar.IsEnabled = false;
                MessageBox.Show("Categoria incluido Código: " + codigo, "Incluir Categoria", MessageBoxButton.OK, MessageBoxImage.Information);
                
            }
            catch (Exception)
            {
                if (ValidarCategoria(categoria) == false)
                    return;
                MessageBox.Show("Erro ao Incluir a categoria", "ERRO", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }
        private void CarregaDataGrid()
        {
            var lista = negocioCategoria.ListarTodos();
            dgCategoria.ItemsSource = lista;
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            AcessoPermitido();
            CarregaDataGrid();
            btnSalvar.IsEnabled = false;
     
        }

        private void btnAlterar_Click(object sender, RoutedEventArgs e)
        {
            Categoria categoria = new Categoria();
            try
            {
   
                categoria.IDCategoria = int.Parse(txtCodigoCategoria.Text);
                categoria.NomeCategoria = txtDescricaoCategoria.Text;
                categoria.DataCategoria = DateTime.Now.Date;
                if (rdbAtivo.IsChecked == true)
                {
                    categoria.AtivoCategoria = true;
                }
                else
                {
                    categoria.AtivoCategoria = false;
                }

                negocioCategoria.Alterar(categoria);
                MessageBox.Show("Categoria alterado Código:  " + categoria.IDCategoria.ToString(), "Alterar Categoria", MessageBoxButton.OK, MessageBoxImage.Information);
                LimpaControles();
                CarregaDataGrid();
            }
            catch (Exception )
            {
                if (ValidarCategoria(categoria) == false)
                    return;
                MessageBox.Show("Erro ao alterar a categoria", "Aviso", MessageBoxButton.OK, MessageBoxImage.Exclamation);
            }
        }

        private void btnNovo_Click(object sender, RoutedEventArgs e)
        {
            LimpaControles();
            var codigo = negocioCategoria.CarregaCodigo();
            txtCodigoCategoria.Text = codigo.ToString();
            btnSalvar.IsEnabled = true;
            txtDescricaoCategoria.Focus();
        }

        private void btnCancelar_Click(object sender, RoutedEventArgs e)
        {
            btnSalvar.IsEnabled = false;
            LimpaControles();
            btnNovo.Focus();
        }

        //private void btnExcluir_Click(object sender, RoutedEventArgs e)
        //{
        //    if (txtCodigoCategoria.Text != "")
        //    {
        //        Categoria categoriaExcluir = new Categoria();
        //        categoriaExcluir.IDCategoria = int.Parse(txtCodigoCategoria.Text);
        //        if (System.Windows.MessageBox.Show("Tem certeza que deseja excluir o código: " + categoriaExcluir.IDCategoria.ToString(), "Excluir Perfil", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
        //        {
        //            negocioCategoria.Excluir(categoriaExcluir.IDCategoria);
        //            CarregaDataGrid();
        //            LimpaControles();
        //        }
        //    }
        //    else
        //    {
        //        System.Windows.MessageBox.Show("Tem que informar o Código do Produto no campo CÓDIGO para realizar a  exclusão ", "Excluir Produto", MessageBoxButton.OK, MessageBoxImage.Information);
        //    }

        //}

        private void txtCodigoCategoria_LostKeyboardFocus(object sender, KeyboardFocusChangedEventArgs e)
        {
            try
            {
                var categoria = negocioCategoria.ListaPorCodigo(int.Parse(txtCodigoCategoria.Text));
                if (txtCodigoCategoria.Text == "" || categoria == null)
                {
                    MessageBox.Show("Não existe esse código no sistema", "Confirmar", MessageBoxButton.OK, MessageBoxImage.Question);
                    txtCodigoCategoria.Text = "";
                    txtDescricaoCategoria.Text = "";

                }
                else
                {
                    txtDescricaoCategoria.Text = categoria.NomeCategoria;
                    if (categoria.AtivoCategoria == false)
                    {
                        rdbInativo.IsChecked = true;
                    }
                    else
                    {
                        rdbAtivo.IsChecked = true;
                    }
                }
            }
            catch (Exception)
            {
                MessageBox.Show("Não existe esse código no sistema", "Confirmar", MessageBoxButton.OK, MessageBoxImage.Question);
                LimpaControles();
            }

        }
        private bool ValidarCategoria(object obj)
        {
            var erros = Validacao.getValidationErros(obj);
            if (erros.Count() > 0)
            {
                foreach (var error in erros)
                {
                    MessageBox.Show((error.ErrorMessage));
                    break;
                }
                return false;
            }
            else
            {
                return true;
            }
        }
        private void LimpaControles()
        {
            txtCodigoCategoria.Text = "";
            txtDescricaoCategoria.Text = "";
        }

        private void txtCodigoCategoria_PreviewTextInput(object sender, TextCompositionEventArgs e)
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
            ValidaCategoria = new ValidacaoCategoria();
            GridCategoria.DataContext = ValidaCategoria;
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
