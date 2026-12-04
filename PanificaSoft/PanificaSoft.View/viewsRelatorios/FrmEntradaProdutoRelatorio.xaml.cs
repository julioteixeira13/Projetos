using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;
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
using System.Windows.Controls.Primitives;
using PanificaSoft.View.dataSets;

namespace PanificaSoft.View
{
    /// <summary>
    /// Interaction logic for FrmEntradaProdutoRelatorio.xaml
    /// </summary>
    public partial class FrmEntradaProdutoRelatorio : Window
    {
        string DataInicialRelatorio,DataFinalRelatorio, UsuarioConectadoGerouRelatorio,RazaoSocilRelatorio;
        RegistroEntradaRepositorio regEntradaNegocio;
        public FrmEntradaProdutoRelatorio()
        {
            InitializeComponent();
        
        }
        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            
        }
        private void GerarRelatorio_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                DataInicialRelatorio = txtDataInicial.Text;
                DataFinalRelatorio = txtDataFinal.Text;
                RazaoSocilRelatorio = txtrazaoSocial.Text;
                UsuarioConectadoGerouRelatorio = FrmLogin.UsuarioConectado;
                limpaCampo();
                DataSetRelatorio ds = new DataSetRelatorio();
                //ds.DataSetName = "DsEntradaProduto";
                int linhas = dgEntradaProdutoRelatorio.Items.Count;
                DataGridCell cellCodigo, cellData, cellProduto, cellQtdEntrada, cellCategoria,
                    cellRazaoSocial, cellTelefone, cellCelular, cellLogradouro, cellLogin;
                TextBlock txtBlockCodigo, txtBlockData, txtBlockProduto, txtBlockQtdEntrada,
                    txtBlockCategoria, txtBlockRazaoSocial, txtBlockTelefone, txtBlockCelular,
                    txtBlockLogradouro, txtBlockLogin;
                for (int i = 0; i <= linhas - 1; i++)
                {
                    cellCodigo = GetCell(i, 0);
                    cellData = GetCell(i, 1);
                    cellProduto = GetCell(i, 2);
                    cellQtdEntrada = GetCell(i, 3);
                    //cellPrecoEntrada = GetCell(i, 4);
                    cellCategoria = GetCell(i, 4);
                    cellRazaoSocial = GetCell(i, 5);
                    cellTelefone = GetCell(i, 6);
                    cellCelular = GetCell(i, 7);
                    cellLogradouro = GetCell(i, 8);
                    cellLogin = GetCell(i, 9);

                    txtBlockCodigo = cellCodigo.Content as TextBlock;
                    txtBlockData = cellData.Content as TextBlock;
                    txtBlockProduto = cellProduto.Content as TextBlock;
                    txtBlockQtdEntrada = cellQtdEntrada.Content as TextBlock;
                    //txtBlockPrecoEntrada = cellPrecoEntrada.Content as TextBlock;
                    txtBlockCategoria = cellCategoria.Content as TextBlock;
                    txtBlockRazaoSocial = cellRazaoSocial.Content as TextBlock;
                    txtBlockTelefone = cellTelefone.Content as TextBlock;
                    txtBlockCelular = cellCelular.Content as TextBlock;
                    txtBlockLogradouro = cellLogradouro.Content as TextBlock;
                    txtBlockLogin = cellLogin.Content as TextBlock;

                    ds.Tables[1].Rows.Add(new object[]{txtBlockCodigo.Text,txtBlockData.Text,txtBlockProduto.Text,txtBlockQtdEntrada.Text,
                    txtBlockCategoria.Text,txtBlockRazaoSocial.Text,txtBlockTelefone.Text,txtBlockCelular.Text
                 ,txtBlockLogradouro.Text,txtBlockLogin.Text
                           
                });

                }
                ReportDocument oReporte = new ReportDocument();
                oReporte.Load(AppDomain.CurrentDomain.BaseDirectory + "Relatórios\\PanificaCompras.rpt");
                oReporte.SetDataSource(ds);
                TextObject txtdatainicio = (TextObject)oReporte.ReportDefinition.ReportObjects["txtdatainicial"];
                txtdatainicio.Text = DataInicialRelatorio;
                TextObject txtdatafim = (TextObject)oReporte.ReportDefinition.ReportObjects["txtdatafinal"];
                txtdatafim.Text = DataFinalRelatorio;
                TextObject txtrazaosocial = (TextObject)oReporte.ReportDefinition.ReportObjects["txtrazaosocial"];
                txtrazaosocial.Text = RazaoSocilRelatorio;
                TextObject txtusuarioRelatorio = (TextObject)oReporte.ReportDefinition.ReportObjects["usuarioRelatorio"];
                txtusuarioRelatorio.Text = UsuarioConectadoGerouRelatorio;

                FrmVisualizaoRealatorio frm = new FrmVisualizaoRealatorio(oReporte);
                frm.Show();
            }
            catch (Exception)
            {
                MessageBox.Show("Houve um erro ao GERAR o RELATÓRIO ,Por favor CONFIRA !");
            }
             
        }
        private void txtDataInicial_KeyDown(object sender, KeyEventArgs e)
        {
            Formatacao.FormatarData(ref txtDataInicial);
        }

        private void txtDataInicial_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            Formatacao.FormatarSomenteNumero(ref e);
        }

        private void txtDataFinal_KeyDown(object sender, KeyEventArgs e)
        {
            Formatacao.FormatarData(ref txtDataFinal);
        }

        private void txtDataFinal_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            Formatacao.FormatarSomenteNumero(ref e);
        }
      
        private void btnFiltrarEntradaProduto_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                regEntradaNegocio = new RegistroEntradaRepositorio();
                if(txtDataInicial.Text.Trim()!=""&&txtDataFinal.Text.Trim()!=""&&txtrazaoSocial.Text.Trim()!="")
                {
                    var listaEntradaPorDataRazaoSocial = regEntradaNegocio.RelatorioEstradaDataFornecedor(DateTime.Parse(txtDataInicial.Text),
                        DateTime.Parse(txtDataFinal.Text), txtrazaoSocial.Text);
                    var query = from j in listaEntradaPorDataRazaoSocial
                                group j by new
                                {
                                    j.IDRegistroEntrada,
                                    j.DescricaoProduto,
                                    j.DataEntrada,
                                    j.NomeCategoria,
                                    j.RazaoSocial,
                                    j.Telefone,
                                    j.Celular,
                                    j.Logradouro,
                                    j.Login,

                                } into f
                                select new
                                {
                                    DescricaoProduto = f.First().DescricaoProduto,
                                    IDRegistroEntrada = f.First().IDRegistroEntrada,
                                    DataEntrada = f.First().DataEntrada,
                                    NomeCategoria = f.First().NomeCategoria,
                                    RazaoSocial = f.First().RazaoSocial,
                                    Telefone = f.First().Telefone,
                                    Celular = f.First().Celular,
                                    Logradouro = f.First().Logradouro,
                                    Login = f.First().Login,
                                    QuantidadeEntrada = f.Sum(x => x.QuantidadeEntrada)
                                };
                    dgEntradaProdutoRelatorio.ItemsSource = query;
                }
                else if (txtDataInicial.Text.Trim() != "" && txtDataFinal.Text.Trim() != "")
                {
                    var listaEntradaData = regEntradaNegocio.RelatorioEntradaData(DateTime.Parse(txtDataInicial.Text),
                    DateTime.Parse(txtDataFinal.Text));

                    var query = from j in listaEntradaData
                                group j by  new
                                {
                                    j.IDRegistroEntrada,
                                    j.DescricaoProduto,
                                    j.DataEntrada,
                                    j.NomeCategoria,
                                    j.RazaoSocial,
                                    j.Telefone,
                                    j.Celular,
                                    j.Logradouro,
                                    j.Login,
                                   
                                } into f
                                select  new
                                {
                                    DescricaoProduto = f.First().DescricaoProduto,
                                    IDRegistroEntrada = f.First().IDRegistroEntrada,
                                    DataEntrada = f.First().DataEntrada,
                                    NomeCategoria = f.First().NomeCategoria,
                                    RazaoSocial = f.First().RazaoSocial,
                                    Telefone = f.First().Telefone,
                                    Celular = f.First().Celular,
                                    Logradouro = f.First().Logradouro,
                                    Login = f.First().Login,
                                    QuantidadeEntrada = f.Sum(x=>x.QuantidadeEntrada)
                                };
                    dgEntradaProdutoRelatorio.ItemsSource = query;

                }
                
            }
            catch (Exception)
            {

                MessageBox.Show("Houve um erro ao FILTRAR o RELATÓRIO ,Por favor CONFIRA !");
            }
        }

        private void btnConsultarEstornado_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                regEntradaNegocio = new RegistroEntradaRepositorio();
                var listaEstornada = regEntradaNegocio.RelatorioEntradaEstornada(DateTime.Parse(txtDataInicial.Text),
                        DateTime.Parse(txtDataFinal.Text));
                var query = from j in listaEstornada
                            group j by new
                            {
                                j.IDRegistroEntrada,
                                j.DescricaoProduto,
                                j.DataEntrada,
                                j.NomeCategoria,
                                j.RazaoSocial,
                                j.Telefone,
                                j.Celular,
                                j.Logradouro,
                                j.Login,

                            } into f
                            select new
                            {
                                DescricaoProduto = f.First().DescricaoProduto,
                                IDRegistroEntrada = f.First().IDRegistroEntrada,
                                DataEntrada = f.First().DataEntrada,
                                NomeCategoria = f.First().NomeCategoria,
                                RazaoSocial = f.First().RazaoSocial,
                                Telefone = f.First().Telefone,
                                Celular = f.First().Celular,
                                Logradouro = f.First().Logradouro,
                                Login = f.First().Login,
                                QuantidadeEntrada = f.Sum(x => x.QuantidadeEntrada)
                            };
                dgEntradaProdutoRelatorio.ItemsSource = query;

            }
            catch (Exception)
            {
                MessageBox.Show("Houve um erro ao FILTRAR o RELATÓRIO ,Por favor CONFIRA !");
            }
        }

        private void btnConsultarEmAberto_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                 regEntradaNegocio = new RegistroEntradaRepositorio();
                var listaEmAberto= regEntradaNegocio.RelatorioEntradaEstornada(DateTime.Parse(txtDataInicial.Text),
                        DateTime.Parse(txtDataFinal.Text));
                var query = from j in listaEmAberto
                            group j by new
                            {
                                j.IDRegistroEntrada,
                                j.DescricaoProduto,
                                j.DataEntrada,
                                j.NomeCategoria,
                                j.RazaoSocial,
                                j.Telefone,
                                j.Celular,
                                j.Logradouro,
                                j.Login,

                            } into f
                            select new
                            {
                                DescricaoProduto = f.First().DescricaoProduto,
                                IDRegistroEntrada = f.First().IDRegistroEntrada,
                                DataEntrada = f.First().DataEntrada,
                                NomeCategoria = f.First().NomeCategoria,
                                RazaoSocial = f.First().RazaoSocial,
                                Telefone = f.First().Telefone,
                                Celular = f.First().Celular,
                                Logradouro = f.First().Logradouro,
                                Login = f.First().Login,
                                QuantidadeEntrada = f.Sum(x => x.QuantidadeEntrada)
                            };
                dgEntradaProdutoRelatorio.ItemsSource = query;
            }
            catch (Exception)
            {
                MessageBox.Show("Houve um erro ao FILTRAR o RELATÓRIO ,Por favor CONFIRA !");
            }
        }
        public DataGridCell GetCell(int row, int column)
        {
            DataGridRow rowContainer = GetRow(row);
            if (rowContainer != null)
            {
                DataGridCellsPresenter presenter = GetVisualChild<DataGridCellsPresenter>(rowContainer);

                if (presenter == null)
                {
                    dgEntradaProdutoRelatorio.ScrollIntoView(rowContainer, dgEntradaProdutoRelatorio.Columns[column]);
                    presenter = GetVisualChild<DataGridCellsPresenter>(rowContainer);
                }

                DataGridCell cell = (DataGridCell)presenter.ItemContainerGenerator.ContainerFromIndex(column);
                return cell;
            }
            return null;
        }
        public DataGridRow GetRow(int index)
        {
            DataGridRow row = (DataGridRow)dgEntradaProdutoRelatorio.ItemContainerGenerator.ContainerFromIndex(index);
            if (row == null)
            {
                // May be virtualized, bring into view and try again.
                dgEntradaProdutoRelatorio.UpdateLayout();
                dgEntradaProdutoRelatorio.ScrollIntoView(dgEntradaProdutoRelatorio.Items[index]);
                row = (DataGridRow)dgEntradaProdutoRelatorio.ItemContainerGenerator.ContainerFromIndex(index);
            }
            return row;
        }
        public static T GetVisualChild<T>(Visual parent) where T : Visual
        {
            T child = default(T);
            int numVisuals = VisualTreeHelper.GetChildrenCount(parent);
            for (int i = 0; i < numVisuals; i++)
            {
                Visual v = (Visual)VisualTreeHelper.GetChild(parent, i);
                child = v as T;
                if (child == null)
                {
                    child = GetVisualChild<T>(v);
                }
                if (child != null)
                {
                    break;
                }
            }
            return child;
        }
        private void limpaCampo()
        {
            txtDataInicial.Text = "";
            txtDataFinal.Text = "";
            txtrazaoSocial.Text = "";
        }
    }
}
