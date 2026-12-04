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
using System.IO;
using System.Windows.Forms;
using PanificaSoft.Dados;




namespace PanificaSoft.View
{
    /// <summary>
    /// Interaction logic for FrmProduto.xaml
    /// </summary>
    public partial class FrmProduto : Window
    {
        ProdutoRepositorio negocioProduto;
        FileStream fs = null;
        byte[] dadosImagem = null;

        int codigoCATEGORIA;
        int codigoUndMedida;

        static string login;
        static string perfil;
        private int erros = 0;
        private ValidacaoPropriedade ValidaProduto = new ValidacaoPropriedade();
        public FrmProduto()
        {
            InitializeComponent();
            negocioProduto = new ProdutoRepositorio();
            GridProduto.DataContext = ValidaProduto;
        }
       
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
                    btnSalvarProduto.Visibility = System.Windows.Visibility.Collapsed;
                }
                if (permissao.Alterar == false)
                {
                    btnAlterarProduto.Visibility = System.Windows.Visibility.Collapsed;
                }
                //if (permissao.Excluir == false)
                //{
                //    btnExcluirProduto.Visibility = System.Windows.Visibility.Collapsed;
                //}
            }

        }
        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            AcessoPermitido();
            CarregaCombo();
            btnSalvarProduto.IsEnabled = false;
        }

        private void btnNovo_Click(object sender, RoutedEventArgs e)
        {
            LimpaControles();
            var codigo = negocioProduto.CarregaCodigo();
            txtCodigo.Text = codigo.ToString();
            btnSalvarProduto.IsEnabled = true;
            txtCodigoBarras.Focus();
           
        }

        private void btnCancelar_Click(object sender, RoutedEventArgs e)
        {

            btnSalvarProduto.IsEnabled = false;
            LimpaControles();
            Window_Loaded(sender, e);
            btnNovo.Focus();
        }

        private void btnSalvarProduto_Click(object sender, RoutedEventArgs e)
        {
            Produto produto = new Produto();
            try
            {
              
                produto.CodigoBarras = txtCodigoBarras.Text;
                produto.DataCadastro = DateTime.Now;
                produto.DescricaoProduto = txtDescricao.Text;
                produto.Marca = txtMarca.Text;
                produto.Fabricante = txtFabricante.Text;
                produto.PrecoCompra = decimal.Parse(txtPrecoCompra.Text);
                produto.EstoqueMinimo = int.Parse(txtEstoqueMinimo.Text);
                if (rdbAtivo.IsChecked == true)
                {
                    produto.AtivoProduto = true;
                }
                else
                {
                    produto.AtivoProduto = false;
                }
                produto.Foto = dadosImagem;

                produto.IDUnidadeMedida = codigoUndMedida;
                produto.IDCategoria = codigoCATEGORIA;

                var descricao = negocioProduto.VerificarDuplicidade(txtDescricao.Text);
                if (ValidarCampos(produto) == false)
                {
                  
                    return;
                }

                if (descricao.Count() > 0)
                {
                    System.Windows.MessageBox.Show("Já existe está Descrição ", "Confirmar", MessageBoxButton.OK, MessageBoxImage.Information);
                    return;
                }

                var codigo = negocioProduto.Incluir(produto);
                LimpaControles();
                Window_Loaded(sender, e);
                btnSalvarProduto.IsEnabled = false;
                System.Windows.MessageBox.Show("Produto incluido Código:  "+ codigo, "Incluir Produto", MessageBoxButton.OK, MessageBoxImage.Information);



            }
            catch (Exception )
            {
                if (ValidarCampos(produto) == false)
                    return;
                if (cboCategoria.SelectedItem == null)
                {
                    System.Windows.MessageBox.Show("A Categoria está em branco ", "Confirmar", MessageBoxButton.OK, MessageBoxImage.Information);
                    return;
                }
                    
                if(cboUnidadeMedida.SelectedItem==null)
                {
                    System.Windows.MessageBox.Show("A Unidade de Medida está em branco ", "Confirmar", MessageBoxButton.OK, MessageBoxImage.Information);
                    return;
                }
                System.Windows.MessageBox.Show("Erro ao Incluir Produto ,Preencha todos os campos obrigatório", "ERRO", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void btnAlterarProduto_Click(object sender, RoutedEventArgs e)
        {
            Produto produto = new Produto();
            try
            {
             
                produto.IDProduto = int.Parse(txtCodigo.Text);
                produto.DescricaoProduto = txtDescricao.Text;
                produto.CodigoBarras = txtCodigoBarras.Text;
                produto.DataCadastro = DateTime.Now;

                produto.Marca = txtMarca.Text;
                produto.Fabricante = txtFabricante.Text;
                produto.PrecoCompra = decimal.Parse(txtPrecoCompra.Text);
                produto.EstoqueMinimo = int.Parse(txtEstoqueMinimo.Text);
                if (rdbAtivo.IsChecked == true)
                {
                    produto.AtivoProduto = true;
                }
                else
                {
                    produto.AtivoProduto = false;
                }
                produto.Foto = dadosImagem;

                produto.IDUnidadeMedida = codigoUndMedida;
                produto.IDCategoria = codigoCATEGORIA;

                if(ValidarCampos(produto)==false)
                {
                    return;
                }

                negocioProduto.Alterar(produto);
                LimpaControles();
                Window_Loaded(sender, e);
                btnSalvarProduto.IsEnabled = false;
                System.Windows.MessageBox.Show("Produto alterado Código  " + produto.IDProduto.ToString(), "Alterar Categoria", MessageBoxButton.OK, MessageBoxImage.Information);
      
            }
            catch (Exception ex)
            {
                if (ValidarCampos(produto) == false)
                    return;
                if (cboCategoria.SelectedItem == null)
                {
                    System.Windows.MessageBox.Show("A Categoria está em branco ", "Confirmar", MessageBoxButton.OK, MessageBoxImage.Information);
                    return;
                }

                if (cboUnidadeMedida.SelectedItem == null)
                {
                    System.Windows.MessageBox.Show("A Unidade de Medida está em branco ", "Confirmar", MessageBoxButton.OK, MessageBoxImage.Information);
                    return;
                }
                System.Windows.MessageBox.Show("Erro ao alterar a categoria" + ex.Message, "ERRO", MessageBoxButton.OK, MessageBoxImage.Exclamation);
            }
        }

        //private void btnExcluirProduto_Click(object sender, RoutedEventArgs e)
        //{
        //    if (txtCodigo.Text != "")
        //    {
        //        Produto produto = new Produto();
        //        produto.IDProduto = int.Parse(txtCodigo.Text);              
        //        if (System.Windows.MessageBox.Show("Tem certeza que deseja excluir o código: " + produto.IDProduto.ToString(), "Excluir Produto", MessageBoxButton.YesNoCancel, MessageBoxImage.Question) == MessageBoxResult.Yes)
        //        {
        //            negocioProduto.Excluir(produto.IDProduto);
        //            CarregaDataGrid();
        //            LimpaControles();
        //        }

        //    }
        //    else
        //    {
        //        System.Windows.MessageBox.Show("Tem que informar o Código do Produto no campo CÓDIGO para realizar a  exclusão ", "Excluir Produto", MessageBoxButton.OK, MessageBoxImage.Information);
        //    }
        //}

        private void cboUnidadeMedida_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            //codigoUndMedida = (int)cboUnidadeMedida.SelectedValue;
            if (cboUnidadeMedida.SelectedItem != null)
            {
                UnidadeMedida unidade = (UnidadeMedida)cboUnidadeMedida.SelectedItem;
                codigoUndMedida = unidade.IDUnidadeMedida;
            }
        }

        private void cboCategoria_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            //codigoCATEGORIA = (int)cboCategoria.SelectedValue;
            if (cboCategoria.SelectedItem != null)
            {

                Categoria categoria = (Categoria)cboCategoria.SelectedItem;
                codigoCATEGORIA = categoria.IDCategoria;
                //cboCategoria.Text = categoria.Descricao;
            }

        }

        private void CarregaCombo()
        {
            CategoriaRepositorio negocioCatgoria = new CategoriaRepositorio();
            var lista = negocioCatgoria.ListarTodasCategoriaAtivo();
            cboCategoria.ItemsSource = lista;
            cboCategoria.DisplayMemberPath = "NomeCategoria";
            cboCategoria.SelectedValuePath = "IDCategoria";

            var listaUndMedida = negocioCatgoria.ListarUnidadeMedida();
            cboUnidadeMedida.ItemsSource = listaUndMedida;
            cboUnidadeMedida.DisplayMemberPath = "TipoUnidadeMedida";
            cboUnidadeMedida.SelectedValuePath = "IDUnidadeMedida";

        }

        private void txtCodigo_LostKeyboardFocus(object sender, KeyboardFocusChangedEventArgs e)
        {
            try
            {
                var produto = negocioProduto.ListaPorCodigo(int.Parse(txtCodigo.Text));
                if (txtCodigo.Text == "" || produto == null)
                {
                    System.Windows.MessageBox.Show("Não existe esse código no sistema", "Confirmar", MessageBoxButton.OK, MessageBoxImage.Question);
                    LimpaControles();
                }

                else
                {
                    txtCodigoBarras.Text = produto.CodigoBarras;
                    txtDescricao.Text = produto.DescricaoProduto;
                    //txtData.Text = produto.DataCadastro.ToString();
                    txtMarca.Text = produto.Marca;
                    txtFabricante.Text = produto.Fabricante;
                    txtPrecoCompra.Text = produto.PrecoCompra.ToString();
                    txtEstoqueMinimo.Text = produto.EstoqueMinimo.ToString();
                    var categoriaNome = produto.Categoria.NomeCategoria;
                    var UndMedTipo = produto.UnidadeMedida.TipoUnidadeMedida;
                    cboCategoria.Text = categoriaNome.ToString();
                    cboUnidadeMedida.Text = UndMedTipo.ToString();
                    if (produto.AtivoProduto == false)
                    {
                        rdbInativo.IsChecked = true;
                    }
                    else
                    {
                        rdbAtivo.IsChecked = true;
                    }
                    byte[] Foto = produto.Foto;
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
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show("Não existe esse Código no sistema  \n" + ex.Message, "Confirmar", MessageBoxButton.OK);
                LimpaControles();
                btnNovo.Focus();
            }
        }

        private void btnProcurar_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog dlg = new OpenFileDialog();
            dlg.ShowDialog();

            try
            {
                fs = new FileStream(dlg.FileName, FileMode.Open, FileAccess.Read);
                dadosImagem = new byte[fs.Length];
                fs.Read(dadosImagem, 0, System.Convert.ToInt32(fs.Length));
                fs.Close();

                ImageSourceConverter imgs = new ImageSourceConverter();
                ImagemVisualiza.SetValue(Image.SourceProperty, imgs.ConvertFromString(dlg.FileName.ToString()));

                //txtNome.Text = dlg.FileName.ToString();
            }
            catch (Exception )
            {
                System.Windows.MessageBox.Show("Não foi Selecionada nenhuma imagem para o produto" );

            }
        }
        private void LimpaControles()
        {
            txtCodigo.Text = "";
            txtCodigoBarras.Text = "";
            txtDescricao.Text = "";
            txtMarca.Text = "";
            txtFabricante.Text = "";
            txtPrecoCompra.Text = "";
            txtEstoqueMinimo.Text = "";
            cboCategoria.SelectedIndex = -1;
            cboUnidadeMedida.SelectedIndex = -1;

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

        private void btnSair_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void txtCodigo_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            Formatacao.FormatarSomenteNumero(ref e);
        }

        private void txtCodigoBarras_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            Formatacao.FormatarSomenteNumero(ref e);
        }

        private void txtPrecoCompra_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            Formatacao.FormatarSomenteNumero(ref e);
        }

        private void txtPrecoCompra_KeyUp(object sender, System.Windows.Input.KeyEventArgs e)
        {
            Formatacao.FormatarMoeda(ref txtPrecoCompra);
        }

        private void Validacao_CanExecute(object sender, CanExecuteRoutedEventArgs e)
        {
            e.CanExecute = erros == 0;
            e.Handled = true;
        }

        private void Validacao_Executed(object sender, ExecutedRoutedEventArgs e)
        {
            ValidaProduto = new ValidacaoPropriedade();
            GridProduto.DataContext =ValidaProduto;
            e.Handled = true;
        }
        private void Validation_Error(object sender, ValidationErrorEventArgs e)
        {
            if (e.Action == ValidationErrorEventAction.Added)
                erros++;
            else
                erros--;
        }

        private void txtEstoqueMinimo_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            Formatacao.FormatarSomenteNumero(ref e);
        }

   
    }
}
