using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Forms;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using PanificaSoft.Dados;
using System.Data.Linq;
using System.Collections;



namespace PanificaSoft.View
{
    /// <summary>
    /// Interaction logic for FrmFuncionario.xaml
    /// </summary>
    public partial class FrmFuncionario : Window
    {
        FuncionarioRepositorio negocio = new FuncionarioRepositorio();
        FileStream fs = null;
        byte[] funcionarioImagem = null;
        private int erros = 0;
        private ValidacaoFuncionario ValidaFuncionario = new ValidacaoFuncionario();
        public FrmFuncionario()
        {
            InitializeComponent();
            GridFuncionario.DataContext = ValidaFuncionario;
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
                    btnSalvarFuncionario.Visibility = System.Windows.Visibility.Collapsed;
                }
                if (permissao.Alterar == false)
                {
                    btnAlterarFuncionario.Visibility = System.Windows.Visibility.Collapsed;
                }
                //if (permissao.Excluir == false)
                //{
                //btnExcluir.Visibility = System.Windows.Visibility.Collapsed;
                //}
            }

        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            PreencheEstado();
            btnSalvarFuncionario.IsEnabled = false;
            AcessoPermitido();
        }

        private void btnNovoFuncionario_Click(object sender, RoutedEventArgs e)
        {
            LimpaControles();
            var codigo = negocio.CarregaCodigo();
            txtCodigoFuncionario.Text = codigo.ToString();

            btnSalvarFuncionario.IsEnabled = true;
            txtNomeFuncionario.Focus();
            //cboEstado.SelectedIndex = 18;

        }

        private void btnSalvarFuncionario_Click(object sender, RoutedEventArgs e)
        {
            Funcionario funcionario = new Funcionario();
            try
            {

                funcionario.Nome = txtNomeFuncionario.Text;
                funcionario.DataCadastroFuncionario = DateTime.Now;
                funcionario.Cpf = txtCpf.Text;
                funcionario.Rg = txtRg.Text;
                funcionario.Cargo = txtCargo.Text;
                if (rdbAtivo.IsChecked == true)
                {
                    funcionario.AtivoFuncionario = true;
                }
                else
                {
                    funcionario.AtivoFuncionario = false;
                }
                funcionario.Foto = funcionarioImagem;
                funcionario.Email = txtEmailFuncionario.Text;
                funcionario.Cidade = txtCidadeFuncionario.Text;
                funcionario.Bairro = txtBairroFuncionario.Text;
                funcionario.Logradouro = txtEnderecoFuncionario.Text;
                funcionario.Telefone = txtTelefoneFuncionario.Text;
                funcionario.Celular = txtCelularFuncionario.Text;
                funcionario.Nascimento = Convert.ToDateTime(dPdataNascimento.Text);
                var estado = cboEstado.SelectedValue;
                funcionario.Estado = estado.ToString();

                var cpf = negocio.VerificarDuplicidade(txtCpf.Text);

                if (ValidarCampos(funcionario) == false)
                {
                    return;
                }

                if (cpf.Count() > 0)
                {
                    System.Windows.MessageBox.Show("Já existe este CPF ", "Confirmar", MessageBoxButton.OK, MessageBoxImage.Information);
                    return;
                }
                var codigo = negocio.Incluir(funcionario);
                LimpaControles();
                Window_Loaded(sender, e);
                btnSalvarFuncionario.IsEnabled = false;
                System.Windows.MessageBox.Show("Funcionario incluido Código: " + codigo.ToString(), "Incluir Funcionario", MessageBoxButton.OK, MessageBoxImage.Information);

            }
            catch (Exception)
            {
                if (ValidarCampos(funcionario) == false)
                    return;
                System.Windows.MessageBox.Show("Erro ao Incluir Funcionário ,Preencha todos os campos obrigatório", "AVISO", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void btnAlterarFuncionario_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                Funcionario funcionario = new Funcionario();
                funcionario.IDFuncionario = int.Parse(txtCodigoFuncionario.Text);
                funcionario.Nome = txtNomeFuncionario.Text;
                funcionario.DataCadastroFuncionario = DateTime.Now;
                funcionario.Cpf = txtCpf.Text;
                funcionario.Rg = txtRg.Text;

                funcionario.Cargo = txtCargo.Text;
                if (rdbAtivo.IsChecked == true)
                {
                    funcionario.AtivoFuncionario = true;
                }
                else
                {
                    funcionario.AtivoFuncionario = false;
                }
                funcionario.Foto = funcionarioImagem;

                funcionario.Email = txtEmailFuncionario.Text;
                funcionario.Cidade = txtCidadeFuncionario.Text;
                funcionario.Bairro = txtBairroFuncionario.Text;
                funcionario.Logradouro = txtEnderecoFuncionario.Text;
                funcionario.Telefone = txtTelefoneFuncionario.Text;
                funcionario.Celular = txtCelularFuncionario.Text;
                funcionario.Nascimento = DateTime.Parse(dPdataNascimento.Text);
                var estado = cboEstado.SelectedItem;
                funcionario.Estado = estado.ToString();

                if (ValidarCampos(funcionario) == false)
                {
                    return;
                }

                negocio.AlterarFuncionario(funcionario);

                LimpaControles();
                Window_Loaded(sender, e);
                System.Windows.MessageBox.Show("Funcionario Alterado Código: " + funcionario.IDFuncionario.ToString(), "Incluir Funcionario", MessageBoxButton.OK, MessageBoxImage.Information);

            }
            catch (Exception)
            {
                Funcionario func = new Funcionario();
                if (ValidarCampos(func) == false)
                    return;
                System.Windows.MessageBox.Show("Erro ao Alterar Funcionário ,Preencha todos os campos obrigatório", "AVISO", MessageBoxButton.OK, MessageBoxImage.Information);
            }

        }

        //private void btnExcluirFuncionario_Click(object sender, RoutedEventArgs e)
        //{
        //    if (txtCodigoFuncionario.Text != "")
        //    {
        //        Funcionario func = new Funcionario();
        //        func.IDFuncionario = int.Parse(txtCodigoFuncionario.Text);
        //        if (System.Windows.MessageBox.Show("Tem certeza que deseja excluir o código: " + func.IDFuncionario.ToString(), "Excluir Produto", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
        //        {
        //            negocio.Excluir(func.IDFuncionario);
        //            CarregaDataGrid();
        //            LimpaControles();
        //        }

        //    }
        //    else
        //    {
        //        System.Windows.MessageBox.Show("Tem que informar o Código do Produto no campo CÓDIGO para realizar a  exclusão ", "Excluir Produto", MessageBoxButton.OK, MessageBoxImage.Information);
        //    }
        //}

        private void btnProcurar_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog dlg = new OpenFileDialog();
            dlg.ShowDialog();

            try
            {
                fs = new FileStream(dlg.FileName, FileMode.Open, FileAccess.Read);
                funcionarioImagem = new byte[fs.Length];
                fs.Read(funcionarioImagem, 0, System.Convert.ToInt32(fs.Length));
                fs.Close();

                ImageSourceConverter imgs = new ImageSourceConverter();
                ImagemVisualiza.SetValue(Image.SourceProperty, imgs.ConvertFromString(dlg.FileName.ToString()));

                //txtNome.Text = dlg.FileName.ToString();
            }
            catch (Exception)
            {
                System.Windows.MessageBox.Show("Erro ao procura a imagem na unidade do  COMPUTADOR :: ");

            }
        }

        private void txtCodigoFuncionario_LostKeyboardFocus(object sender, KeyboardFocusChangedEventArgs e)
        {
            try
            {
                var funcionario = negocio.ListaPorCodigo(int.Parse(txtCodigoFuncionario.Text));
                if (txtCodigoFuncionario.Text == "" || funcionario == null)
                {
                    System.Windows.MessageBox.Show("Não existe esse código no sistema", "Confirmar", MessageBoxButton.OK, MessageBoxImage.Question);
                    LimpaControles();
                }

                else
                {
                    txtNomeFuncionario.Text = funcionario.Nome;
                    dPdataNascimento.Text = funcionario.Nascimento.ToString();
                    txtCpf.Text = funcionario.Cpf;
                    txtRg.Text = funcionario.Rg;
                    txtEmailFuncionario.Text = funcionario.Email;
                    txtCargo.Text = funcionario.Cargo;
                    if (funcionario.AtivoFuncionario == false)
                    {
                        rdbInativo.IsChecked = true;
                    }
                    else
                    {
                        rdbAtivo.IsChecked = true;
                    }
                    txtCidadeFuncionario.Text = funcionario.Cidade;
                    txtBairroFuncionario.Text = funcionario.Bairro;
                    txtEnderecoFuncionario.Text = funcionario.Logradouro;
                    var categoriaNome = funcionario.Estado;
                    cboEstado.Text = categoriaNome.ToString();
                    txtTelefoneFuncionario.Text = funcionario.Telefone;
                    txtCelularFuncionario.Text = funcionario.Celular;

                    byte[] Foto = funcionario.Foto;
                    if (Foto != null)
                    {
                        MemoryStream strm = new MemoryStream();
                        //strm.Write(data, 0, data.Length);
                        strm.Write(Foto, 0, Foto.Length);
                        strm.Position = 0;
                        System.Drawing.Image img = System.Drawing.Image.FromStream(strm);
                        BitmapImage bi = new BitmapImage();
                        bi.BeginInit();
                        MemoryStream ms = new MemoryStream();
                        img.Save(ms, System.Drawing.Imaging.ImageFormat.Bmp);
                        ms.Seek(0, SeekOrigin.Begin);
                        bi.StreamSource = ms;
                        bi.EndInit();
                        ImagemVisualiza.Source = bi;
                    }
                    else
                    {
                        ImagemVisualiza.Source = null;
                    }

                }
            }
            catch (Exception)
            {
                System.Windows.MessageBox.Show("Não existe esse Código no sistema  \n", "Confirmar", MessageBoxButton.OK);
                LimpaControles();
                btnNovoFuncionario.Focus();
            }
        }
        private void LimpaControles()
        {
            txtCodigoFuncionario.Text = "";
            txtNomeFuncionario.Text = "";
            txtCpf.Text = "";
            txtRg.Text = "";
            txtEmailFuncionario.Text = "";
            txtCargo.Text = "";
            txtCidadeFuncionario.Text = "";
            txtBairroFuncionario.Text = "";
            txtEnderecoFuncionario.Text = "";
            txtTelefoneFuncionario.Text = "";
            txtCelularFuncionario.Text = "";
            dPdataNascimento.Text = "";
            cboEstado.SelectedIndex = -1;

            ImagemVisualiza.Source = null;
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

        private void btnSairFrmFuncionario_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void btnCancelarFuncionario_Click(object sender, RoutedEventArgs e)
        {
            btnSalvarFuncionario.IsEnabled = false;
            LimpaControles();
            Window_Loaded(sender, e);

            btnNovoFuncionario.Focus();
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
            cboEstado.ItemsSource = lista;
        }

        private void cboEstado_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {

        }



        private void txtCpf_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            Formatacao.FormatarSomenteNumero(ref e);
        }

        private void txtRg_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            Formatacao.FormatarSomenteNumero(ref e);
        }

        private void txtTelefoneFuncionario_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            Formatacao.FormatarSomenteNumero(ref e);
        }

        private void txtCelularFuncionario_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            Formatacao.FormatarSomenteNumero(ref e);
        }

        private void txtCodigoFuncionario_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            Formatacao.FormatarSomenteNumero(ref e);
        }

        private void dPdataNascimento_KeyDown(object sender, System.Windows.Input.KeyEventArgs e)
        {
            Formatacao.FormatarData(ref dPdataNascimento);
        }

        private void dPdataNascimento_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            Formatacao.FormatarSomenteNumero(ref e);
        }

        private void txtCpf_KeyDown(object sender, System.Windows.Input.KeyEventArgs e)
        {
            Formatacao.FormatarCpf(ref txtCpf);
        }

        private void txtTelefoneFuncionario_KeyDown(object sender, System.Windows.Input.KeyEventArgs e)
        {
            Formatacao.FormatarTelefone(ref txtTelefoneFuncionario);
        }

        private void txtCelularFuncionario_KeyDown(object sender, System.Windows.Input.KeyEventArgs e)
        {
            Formatacao.FormatarCelular(ref txtCelularFuncionario);
        }

        private void Validacao_CanExecute(object sender, CanExecuteRoutedEventArgs e)
        {
            e.CanExecute = erros == 0;
            e.Handled = true;
        }

        private void Validacao_Executed(object sender, ExecutedRoutedEventArgs e)
        {
            ValidaFuncionario = new ValidacaoFuncionario();
            GridFuncionario.DataContext = ValidaFuncionario;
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
