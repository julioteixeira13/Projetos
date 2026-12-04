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
    /// Interaction logic for FrmFornecedor.xaml
    /// </summary>
    public partial class FrmFornecedor : Window
    {
        FornecedorRepositorio negocio;
        private int erros = 0;
        private ValidacaoFornecedor ValidaFornecedor = new ValidacaoFornecedor();
        public FrmFornecedor()
        {
            InitializeComponent();
            negocio = new FornecedorRepositorio();
            GridFornecedor.DataContext = ValidaFornecedor;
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
                    btnSalvarFornecedor.Visibility = System.Windows.Visibility.Collapsed;
                }
                if (permissao.Alterar == false)
                {
                    btnAlterarFornecedor.Visibility = System.Windows.Visibility.Collapsed;
                }
                //if (permissao.Excluir == false)
                //{
                //    //btnExcluir.Visibility = System.Windows.Visibility.Collapsed;
                //}
            }

        }
        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            btnSalvarFornecedor.IsEnabled = false;
            AcessoPermitido();
            PreencheEstado();
        }

        private void btnNovoFornecedor_Click(object sender, RoutedEventArgs e)
        {
            LimpaControles();
            var retorno = negocio.CarregaCodigo();
            txtCodigoFornecdor.Text = retorno.ToString();
            btnSalvarFornecedor.IsEnabled = true;
            txtRazaoSocial.Focus();
        }

        private void btnCancelarFornecedor_Click(object sender, RoutedEventArgs e)
        {
            btnSalvarFornecedor.IsEnabled = false;
            LimpaControles();
            btnNovoFornecedor.Focus();
        }

        private void btnSalvarFornecedor_Click(object sender, RoutedEventArgs e)
        {
            Fornecedor fornecedor = new Fornecedor();
            try
            {
                

                fornecedor.RazaoSocial = txtRazaoSocial.Text;
                fornecedor.NomeFantasia = txtNomeFantasia.Text;
                fornecedor.DataCadastroFornecedor = DateTime.Now;
                fornecedor.Cnpj = txtCnpj.Text;
                fornecedor.Representante = txtRepresentante.Text;
                fornecedor.Site = txtSite.Text;
                if (rdbAtivo.IsChecked == true)
                {
                    fornecedor.AtivoFornecedor = true;
                }
                else
                {
                    fornecedor.AtivoFornecedor = false;
                }

                fornecedor.Email = txtEmailFornecedor.Text;
                fornecedor.Cidade = txtCidadeFornecedor.Text;
                fornecedor.Bairro = txtBairroFornecedor.Text;
                fornecedor.Logradouro = txtEnderecoFornecedor.Text;
                fornecedor.Telefone = txtTelefoneFornecedor.Text;
                fornecedor.Celular = txtCelularFornecedor.Text;
                var estado = cboEstadoFornecedor.SelectedValue;
                fornecedor.Estado = estado.ToString();

                var cnpj = negocio.VerificarDuplicidade(txtCnpj.Text);
                if (ValidarCampos(fornecedor) == false)
                {                  
                    return;
                }

                if (cnpj.Count() > 0)
                {
                    System.Windows.MessageBox.Show("Já existe este CNPJ ", "Confirmar", MessageBoxButton.OK, MessageBoxImage.Information);
                    return;
                }
                var codigo = negocio.Incluir(fornecedor);

                LimpaControles();
                Window_Loaded(sender, e);
                btnSalvarFornecedor.IsEnabled = false;
                System.Windows.MessageBox.Show("Fornecedor incluido Código:  " + codigo, "Incluir Fornecedor", MessageBoxButton.OK, MessageBoxImage.Information);

            }
            catch (Exception)
            {
                if (ValidarCampos(fornecedor) == false)
                    return;
                System.Windows.MessageBox.Show("Erro ao Incluir Fornecedor ,Preencha todos os campos obrigatório", "AVISO", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void btnAlterarFornecedor_Click(object sender, RoutedEventArgs e)
        {
            Fornecedor fornecedor = new Fornecedor();
            try
            {
              
                fornecedor.IDFornecedor = int.Parse(txtCodigoFornecdor.Text);
                fornecedor.RazaoSocial = txtRazaoSocial.Text;
                fornecedor.NomeFantasia = txtNomeFantasia.Text;
                fornecedor.DataCadastroFornecedor = DateTime.Now;
                fornecedor.Cnpj = txtCnpj.Text;
                fornecedor.Representante = txtRepresentante.Text;
                fornecedor.Site = txtSite.Text;
                if (rdbAtivo.IsChecked == true)
                {
                    fornecedor.AtivoFornecedor = true;
                }
                else
                {
                    fornecedor.AtivoFornecedor = false;
                }

                fornecedor.Email = txtEmailFornecedor.Text;
                fornecedor.Cidade = txtCidadeFornecedor.Text;
                fornecedor.Bairro = txtBairroFornecedor.Text;
                fornecedor.Logradouro = txtEnderecoFornecedor.Text;
                fornecedor.Telefone = txtTelefoneFornecedor.Text;
                fornecedor.Celular = txtCelularFornecedor.Text;
                var estado = cboEstadoFornecedor.SelectedValue;
                fornecedor.Estado = estado.ToString();

                if (ValidarCampos(fornecedor) == false)
                {
                    return;
                }
                negocio.AlterarFornecedor(fornecedor);
                LimpaControles();
                Window_Loaded(sender, e);
                btnSalvarFornecedor.IsEnabled = false;
                System.Windows.MessageBox.Show("Fornecedor Alterado Código:  " + fornecedor.IDFornecedor, "Incluir Fornecedor", MessageBoxButton.OK, MessageBoxImage.Information);

            }
            catch (Exception)
            {
                if (ValidarCampos(fornecedor) == false)
                    return;
                System.Windows.MessageBox.Show("Erro ao Alterar Fornecedor ,Preencha todos os campos obrigatório", "AVISO", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        //private void btnExcluirFornecedor_Click(object sender, RoutedEventArgs e)
        //{
        //    if (txtCodigoFornecdor.Text != "")
        //    {
        //        Fornecedor fornecedor = new Fornecedor();
        //        fornecedor.IDFornecedor = int.Parse(txtCodigoFornecdor.Text);
        //        if (System.Windows.MessageBox.Show("Tem certeza que deseja excluir o código: " + fornecedor.IDFornecedor.ToString(), "Excluir Fornecedor", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
        //        {
        //            //appProduto.Excluir(produto.IDProduto);
        //            negocio.Excluir(fornecedor.IDFornecedor);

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

        private void txtCodigoFornecdor_LostKeyboardFocus(object sender, KeyboardFocusChangedEventArgs e)
        {
            try
            {
                var fornecedor = negocio.ListaPorCodigo(int.Parse(txtCodigoFornecdor.Text));
                if (txtCodigoFornecdor.Text == "" || fornecedor == null)
                {
                    System.Windows.MessageBox.Show("Não existe esse código no sistema", "Confirmar", MessageBoxButton.OK, MessageBoxImage.Question);
                    LimpaControles();
                }

                else
                {

                    txtRazaoSocial.Text = fornecedor.RazaoSocial;
                    txtNomeFantasia.Text = fornecedor.NomeFantasia;
                    txtCnpj.Text = fornecedor.Cnpj;
                    txtRepresentante.Text = fornecedor.Representante;
                    txtSite.Text = fornecedor.Site;

                    if (fornecedor.AtivoFornecedor == false)
                    {
                        rdbInativo.IsChecked = true;
                    }
                    else
                    {
                        rdbAtivo.IsChecked = true;
                    }
                    txtEmailFornecedor.Text = fornecedor.Email;
                    txtCidadeFornecedor.Text = fornecedor.Cidade;
                    txtBairroFornecedor.Text = fornecedor.Bairro;
                    txtEnderecoFornecedor.Text = fornecedor.Logradouro;
                    var estado = fornecedor.Estado;
                    cboEstadoFornecedor.Text = estado.ToString();
                    txtTelefoneFornecedor.Text = fornecedor.Telefone;
                    txtCelularFornecedor.Text = fornecedor.Celular;

                }
            }
            catch (Exception)
            {
                System.Windows.MessageBox.Show("Não existe esse Código no sistema  \n", "Confirmar", MessageBoxButton.OK);
                LimpaControles();
                btnNovoFornecedor.Focus();
            }
        }
        private void LimpaControles()
        {
            txtCodigoFornecdor.Text = "";
            txtRazaoSocial.Text = "";
            txtNomeFantasia.Text = "";
            txtCnpj.Text = "";
            txtEmailFornecedor.Text = "";
            txtSite.Text = "";
            txtRepresentante.Text = "";
            txtCidadeFornecedor.Text = "";
            txtBairroFornecedor.Text = "";
            txtEnderecoFornecedor.Text = "";
            txtTelefoneFornecedor.Text = "";
            txtCelularFornecedor.Text = "";
            cboEstadoFornecedor.SelectedIndex = -1;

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
            cboEstadoFornecedor.ItemsSource = lista;

        }

        private void txtCodigoFornecdor_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            Formatacao.FormatarSomenteNumero(ref e);
        }

        private void txtCnpj_KeyDown(object sender, KeyEventArgs e)
        {
            Formatacao.FormatarCnpj(ref txtCnpj);
        }

        private void txtCnpj_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            Formatacao.FormatarSomenteNumero(ref e);
        }

        private void txtTelefoneFornecedor_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            Formatacao.FormatarSomenteNumero(ref e);
        }

        private void txtCelularFornecedor_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            Formatacao.FormatarSomenteNumero(ref e);
        }

        private void txtTelefoneFornecedor_KeyDown(object sender, KeyEventArgs e)
        {
            Formatacao.FormatarTelefone(ref txtTelefoneFornecedor);
        }

        private void txtCelularFornecedor_KeyDown(object sender, KeyEventArgs e)
        {
            Formatacao.FormatarCelular(ref txtCelularFornecedor);
        }

        private void Validacao_CanExecute(object sender, CanExecuteRoutedEventArgs e)
        {
            e.CanExecute = erros == 0;
            e.Handled = true;
        }

        private void Validacao_Executed(object sender, ExecutedRoutedEventArgs e)
        {
            ValidaFornecedor = new ValidacaoFornecedor();
            GridFornecedor.DataContext = ValidaFornecedor;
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
