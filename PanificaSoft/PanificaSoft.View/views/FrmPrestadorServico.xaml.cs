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
    /// Interaction logic for FrmPrestadorServico.xaml
    /// </summary>
    public partial class FrmPrestadorServico : Window
    {
        PrestadorServicoRepositorio negocioPrestador;
        private int erros = 0;
        private ValidacaoPrestadorServico ValidaPrestadorServico = new ValidacaoPrestadorServico();
        public FrmPrestadorServico()
        {
            InitializeComponent();
            negocioPrestador = new PrestadorServicoRepositorio();
            GridPrestadorServico.DataContext = ValidaPrestadorServico;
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
                    btnSalvarPrestadorServico.Visibility = System.Windows.Visibility.Collapsed;
                }
                if (permissao.Alterar == false)
                {
                    btnAlterarPrestadorServico.Visibility = System.Windows.Visibility.Collapsed;
                }
                //if (permissao.Excluir == false)
                //{
                //    btnExcluirPrestadorServico.Visibility = System.Windows.Visibility.Collapsed;
                //}
            }

        }
        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            AcessoPermitido();
            PreencheEstado();
            btnSalvarPrestadorServico.IsEnabled = false;
            
        }

        private void btnNovoPrestadorServico_Click(object sender, RoutedEventArgs e)
        {
            LimpaControles();
            var retorno = negocioPrestador.CarregaCodigo();
            txtCodigoPrestador.Text = retorno.ToString();
            btnSalvarPrestadorServico.IsEnabled = true;
            txtNomePrestador.Focus();
        }

        private void btnCancelarPrestadorServico_Click(object sender, RoutedEventArgs e)
        {
            btnSalvarPrestadorServico.IsEnabled = false;
            LimpaControles();
            btnNovoPrestadorServico.Focus();
        }

        private void btnSalvarPrestadorServico_Click(object sender, RoutedEventArgs e)
        {
            PrestadorServico prestadorServico = new PrestadorServico();
            try
            {
             
                 prestadorServico.NomePrestador = txtNomePrestador.Text;
                 prestadorServico.DataPrestador = DateTime.Now;
                 prestadorServico.Documento = txtDocumento.Text;
                 prestadorServico.Email = txtEmailPrestador.Text;
                 prestadorServico.Cidade = txtCidadePrestador.Text;
                 prestadorServico.Bairro = txtBairroPrestador.Text;
                 prestadorServico.Logradouro = txtEnderecoPrestador.Text;
                 prestadorServico.Telefone = txtTelefonePrestador.Text;
                 prestadorServico.Celular = txtCelularPrestador.Text;
                var estado = cboEstadoPrestador.SelectedValue;
                 prestadorServico.Estado = estado.ToString();
                if (rdbAtivo.IsChecked == true)
                {
                     prestadorServico.AtivoPrestador = true;
                }
                else
                {
                     prestadorServico.AtivoPrestador  = false;
                }
                var documento = negocioPrestador.VerificarDuplicidade(txtDocumento.Text);
                if (ValidarCampos( prestadorServico) == false)
                {
                    return;
                }

                if (documento.Count() > 0)
                {
                    System.Windows.MessageBox.Show("Já existe este CNPJ ", "Confirmar", MessageBoxButton.OK, MessageBoxImage.Information);
                    return;
                }
                var codigo = negocioPrestador.Incluir( prestadorServico);

                LimpaControles();
                CarregaDataGrid();
                btnSalvarPrestadorServico.IsEnabled = false;
                System.Windows.MessageBox.Show(" Prestador Servico incluido Código:  " + codigo, "Incluir  prestadorServico", MessageBoxButton.OK, MessageBoxImage.Information);

            }
            catch (Exception)
            {
                if (ValidarCampos(prestadorServico) == false)
                    return;
                if (cboEstadoPrestador.SelectedItem == null)
                {
                    System.Windows.MessageBox.Show("O Estado está em branco ", "Confirmar", MessageBoxButton.OK, MessageBoxImage.Information);
                    return;
                }
                System.Windows.MessageBox.Show("Erro ao Incluir  prestadorServico ,Preencha todos os campos obrigatório", "AVISO", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void btnAlterarPrestadorServico_Click(object sender, RoutedEventArgs e)
        {
            PrestadorServico prestadorServico = new PrestadorServico();
            try
            {
        
                prestadorServico.IDPrestadorServico =int.Parse( txtCodigoPrestador.Text);
                prestadorServico.NomePrestador = txtNomePrestador.Text;
                prestadorServico.DataPrestador = DateTime.Now;
                prestadorServico.Documento = txtDocumento.Text;
                prestadorServico.Email = txtEmailPrestador.Text;
                prestadorServico.Cidade = txtCidadePrestador.Text;
                prestadorServico.Bairro = txtBairroPrestador.Text;
                prestadorServico.Logradouro = txtEnderecoPrestador.Text;
                prestadorServico.Telefone = txtTelefonePrestador.Text;
                prestadorServico.Celular = txtCelularPrestador.Text;
                var estado = cboEstadoPrestador.SelectedValue;
                prestadorServico.Estado = estado.ToString();
                if (rdbAtivo.IsChecked == true)
                {
                    prestadorServico.AtivoPrestador = true;
                }
                else
                {
                    prestadorServico.AtivoPrestador = false;
                }
                var documento = negocioPrestador.VerificarDuplicidade(txtDocumento.Text);
                if (ValidarCampos(prestadorServico) == false)
                {
                    return;
                }
                 negocioPrestador.Alterar(prestadorServico);

                LimpaControles();
                Window_Loaded(sender,e);
                btnSalvarPrestadorServico.IsEnabled = false;
                System.Windows.MessageBox.Show(" Prestador Servico Alterado Código:  " + prestadorServico.IDPrestadorServico.ToString(), "Incluir  prestadorServico", MessageBoxButton.OK, MessageBoxImage.Information);

            }
            catch (Exception)
            {
                if (ValidarCampos(prestadorServico) == false)
                    return;
                System.Windows.MessageBox.Show("Erro ao Alterar  Prestador de Serviço ,Preencha todos os campos obrigatório", "AVISO", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        //private void btnExcluirPrestadorServico_Click(object sender, RoutedEventArgs e)
        //{
        //    if (txtCodigoPrestador.Text != "")
        //    {
        //        PrestadorServico prestadorServico = new PrestadorServico();
        //        prestadorServico.IDPrestadorServico = int.Parse(txtCodigoPrestador.Text);
        //        if (System.Windows.MessageBox.Show("Tem certeza que deseja excluir o código: " + prestadorServico.IDPrestadorServico.ToString(), "Excluir Prestador", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
        //        {
        //            negocioPrestador.Excluir(prestadorServico.IDPrestadorServico);
        //            CarregaDataGrid();
        //            LimpaControles();
        //        }

        //    }
        //    else
        //    {
        //        System.Windows.MessageBox.Show("Tem que informar o Código do Produto no campo CÓDIGO para realizar a  exclusão ", "Excluir Produto", MessageBoxButton.OK, MessageBoxImage.Information);
        //    }
        //}
        private void txtCodigoFornecdor_LostKeyboardFocus(object sender, KeyboardFocusChangedEventArgs e)
        {
            try
            {
                PrestadorServicoRepositorio negocioPrestador = new PrestadorServicoRepositorio();
                if (txtCodigoPrestador.Text.Trim() != "")
                {
                    var codigoPrestador = negocioPrestador.ListaPorCodigo(int.Parse(txtCodigoPrestador.Text));
                    if (codigoPrestador == null)
                    {
                        txtCodigoPrestador.Focus();
                    }
                    else
                    {
                        txtNomePrestador.Text = codigoPrestador.NomePrestador;
                        txtDocumento.Text = codigoPrestador.Documento;
                        txtEnderecoPrestador.Text = codigoPrestador.Logradouro;
                        txtCidadePrestador.Text = codigoPrestador.Cidade;
                        txtTelefonePrestador.Text = codigoPrestador.Telefone;
                        txtCelularPrestador.Text = codigoPrestador.Celular;
                        txtEmailPrestador.Text = codigoPrestador.Email;
                        txtBairroPrestador.Text = codigoPrestador.Bairro;
                        var estado = codigoPrestador.Estado;
                        cboEstadoPrestador.Text = estado.ToString();
                        if (codigoPrestador.AtivoPrestador == false)
                        {
                            rdbInativo.IsChecked = true;
                        }
                        else
                        {
                            rdbAtivo.IsChecked = true;
                        }
                    }
                }
                else
                {
                    txtCodigoPrestador.Text = "";
                }
            }
            catch (Exception )
            {
                System.Windows.MessageBox.Show("Não existe esse Código no sistema ", "Confirmar", MessageBoxButton.OK);
                LimpaControles();
                btnNovoPrestadorServico.Focus();
            }
        }
        private void btnSair_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
        private void LimpaControles()
        {
            txtCodigoPrestador.Text = "";

            txtNomePrestador.Text = "";
            txtDocumento.Text = "";
            txtEmailPrestador.Text = "";

            txtCidadePrestador.Text = "";
            txtBairroPrestador.Text = "";
            txtEnderecoPrestador.Text = "";
            txtTelefonePrestador.Text = "";
            txtCelularPrestador.Text = "";
            cboEstadoPrestador.Text = "";

        }

        private void CarregaDataGrid()
        {
            //var lista = negocioPrestador.ListarTodos();
            //dgPrestadorServico.ItemsSource = lista;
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
        private void PreencheEstado()
        {
            List<string> lista = new List<string> {
                "Acre (AC)",
                "Alagoas (AL)",
                "Amapá (AP)",
                "Amazonas (AM)",
                "Bahia (BA)",                
                "Ceará (CE)",
                "Distrito Federal (DF)",
                "Espírito Santo (ES)",
                "Goiás (GO) ",
                "Maranhão (MA)",
                "Mato Grosso (MT)",
                "Mato Grosso do Sul (MS)",
                "Minas Gerais (MG)",
                "Pará (PA)",
                "Paraíba (PB)",
                "Paraná (PR)",
                "Pernambuco (PE)",
                "Piauí (PI)",
                "Rio de Janeiro (RJ)",
                "Rio Grande do Norte (RN)",
                "Rio Grande do Sul (RS)",
                "Rondônia (RO)",
                "Roraima (RR)",
                "Santa Catarina (SC)",
                "São Paulo (SP)",
                "Sergipe (SE)",
                "Tocantins (TO)"};
            cboEstadoPrestador.ItemsSource = lista;

        }

        private void txtCodigoPrestador_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            Formatacao.FormatarSomenteNumero(ref e);
        }

        private void txtDocumento_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            Formatacao.FormatarSomenteNumero(ref e);
        } 

        private void txtDocumento_KeyDown(object sender, KeyEventArgs e)
        {

        }

        private void txtTelefonePrestador_KeyDown(object sender, KeyEventArgs e)
        {
            Formatacao.FormatarTelefone(ref txtTelefonePrestador);
        }

        private void txtTelefonePrestador_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
              Formatacao.FormatarSomenteNumero(ref e);
        }

        private void txtCelularPrestador_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
              Formatacao.FormatarSomenteNumero(ref e);
        }

        private void txtCelularPrestador_KeyDown(object sender, KeyEventArgs e)
        {
            Formatacao.FormatarCelular(ref txtCelularPrestador);
        }

        private void Validacao_CanExecute(object sender, CanExecuteRoutedEventArgs e)
        {
            e.CanExecute = erros == 0;
            e.Handled = true;
        }

        private void Validacao_Executed(object sender, ExecutedRoutedEventArgs e)
        {
            ValidaPrestadorServico = new ValidacaoPrestadorServico();
            GridPrestadorServico.DataContext = ValidaPrestadorServico;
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
