using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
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
//using PanificaSoft.Dados;

namespace PanificaSoft.View
{
    /// <summary>
    /// Interaction logic for FrmGerarCodigoBarras.xaml
    /// </summary>
    public partial class FrmGerarCodigoBarras : Window
    {
        CodigoBarras codBarras;
        public FrmGerarCodigoBarras()
        {
            InitializeComponent();
            txtCodigoPais.Text = "789";
            txtCodigoFabrica.Text = "0001";
            txtCodigoProduto.Text = "1401";
            txtDigitoVerificador.Text = "7";
            cboEscalaImpressao.SelectedIndex = 5;
           
        }
        //static string login;
        //static string perfil;
        //public void AcessoPermitido()
        //{

        //    LoginRepositorio negocioLogar = new LoginRepositorio();
        //    PermissaoUsuario permissao = new PermissaoUsuario();
        //    permissao = negocioLogar.PermisaoAcessoSistema(FrmLogin.UsuarioConectado);

        //    if (permissao != null)
        //    {
        //        login = permissao.Usuario.Login;
        //        perfil = permissao.Perfil.NomePerfil;
        //        if (permissao.Incluir == false)
        //        {
        //            btnSalvarFuncionario.Visibility = System.Windows.Visibility.Collapsed;
        //        }
        //        if (permissao.Alterar == false)
        //        {
        //            btnAlterarFuncionario.Visibility = System.Windows.Visibility.Collapsed;
        //        }
        //        //if (permissao.Excluir == false)
        //        //{
        //        //btnExcluir.Visibility = System.Windows.Visibility.Collapsed;
        //        //}
        //    }

        //}
        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            carregaCombo();
        }
       
        private void CriarCodBarraEan13()
        {
            codBarras = new CodigoBarras();
            codBarras.CodigoPais=txtCodigoPais.Text;
            codBarras.CodigoFabrica=txtCodigoFabrica.Text;
            codBarras.CodigoProduto=txtCodigoProduto.Text;
             if (txtDigitoVerificador.Text.Length > 0)
                 codBarras.ChecarSomaDigito = txtDigitoVerificador.Text;
           
        }
        private void btnGerarCodigoBarras_Click(object sender, RoutedEventArgs e)
        {
            System.Drawing.Graphics grafico = this.picCodigoBarra.CreateGraphics();
            grafico.FillRectangle(new System.Drawing.SolidBrush(System.Drawing.SystemColors.Control),
                new System.Drawing.Rectangle(0, 0, picCodigoBarra.Width, picCodigoBarra.Height));

           CriarCodBarraEan13();
           codBarras.Escala = (float)Convert.ToDecimal(cboEscalaImpressao.Items[cboEscalaImpressao.SelectedIndex]);
           codBarras.DesenharCodigoBarrasEan13(grafico, new System.Drawing.Point(0, 0));

           txtDigitoVerificador.Text = codBarras.ChecarSomaDigito;
           grafico.Dispose();
        }
        private void pd_PrintPage(object sender, System.Drawing.Printing.PrintPageEventArgs ev)
        {
            CriarCodBarraEan13();
            codBarras.Escala = (float)Convert.ToDecimal(cboEscalaImpressao.Items[cboEscalaImpressao.SelectedIndex]);
            codBarras.DesenharCodigoBarrasEan13(ev.Graphics, new System.Drawing.Point(0, 0));
            txtDigitoVerificador.Text = codBarras.ChecarSomaDigito;
          
            // Add Code here to print other information.
            ev.Graphics.Dispose();
        }
        private void btnGeraImageCodBarras_Click(object sender, RoutedEventArgs e)
        {
            CriarCodBarraEan13();
            codBarras.Escala = (float)Convert.ToDecimal(cboEscalaImpressao.Items[cboEscalaImpressao.SelectedIndex]);

            System.Drawing.Bitmap bmp = codBarras.CriarBitmapCodigoBarras();
            this.picCodigoBarra.Image = bmp;


             //System.Drawing.Image img = ean13.CreateBitmap();

             //// ImageSource ...
             //BitmapImage bi = new BitmapImage();

             //bi.BeginInit();

             //MemoryStream ms = new MemoryStream();

             //// Salvar em um fluxo de memória ...
             //img.Save(ms, ImageFormat.Bmp);

             //// Rebobine a corrente ...
             //ms.Seek(0, SeekOrigin.Begin);

             //// Diz a imagem WPF para usar este fluxo ...
             //bi.StreamSource = ms;

             //bi.EndInit();
             //visualizaCodBarras.Source = bi;
        }

        private void btnImprimiCodigoBarras_Click(object sender, RoutedEventArgs e)
        {
            System.Drawing.Printing.PrintDocument pd = new System.Drawing.Printing.PrintDocument();
            pd.PrintPage += new System.Drawing.Printing.PrintPageEventHandler(this.pd_PrintPage);
            pd.Print();
        }
        private void carregaCombo()
        {
            List<string> lista = new List<string> {
                "0,8",
                "0,9",
                "1,0",
                "1,1",
                "1,2",                
                "1,3",
                "1,4",
                "1,5",
                "1,6",
                "1,7",
                "1,8",
                "1,9",
                "2,0"};
            cboEscalaImpressao.ItemsSource = lista;

        }

        private void btnSair_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

       
    }
}
