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

using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;
using CrystalDecisions.ReportSource;

using PanificaSoft.View.Relatórios;
using System.Windows.Controls.Primitives;
using PanificaSoft.View.dataSets;
using System.Data;



namespace PanificaSoft.View
{
    /// <summary>
    /// Interaction logic for FrmSaidaProdutoRelatorio.xaml
    /// </summary>
    public partial class FrmSaidaProdutoRelatorio : Window
    {
        string DataInicialRelatorio, DataFinalRelatorio, UsuarioConectadoGerouRelatorio, OperacaoRelatorio;
        RegistroSaidaRepositorio negocioRegSaida;
        public FrmSaidaProdutoRelatorio()
        {
            InitializeComponent();
            negocioRegSaida = new RegistroSaidaRepositorio();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {

        }

        private void btnFiltrarSaidaProduto_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                negocioRegSaida = new RegistroSaidaRepositorio();
                if (txtDataInicial.Text.Trim() != "" && txtDataFinal.Text.Trim() != "" && txtOperacao.Text.Trim() != "")
                {
                    var listaDataOperacao = negocioRegSaida.RelatorioSaidaDataOperacao(DateTime.Parse(txtDataInicial.Text),
                        DateTime.Parse(txtDataFinal.Text), txtOperacao.Text);
                    var query = from j in listaDataOperacao
                                group j by new
                                {
                                    j.IDRegistroSaida,
                                    j.DataSaida,
                                    j.DescricaoProduto,
                                    j.NomeCategoria,
                                    j.TipoUnidadeMedida,
                                    j.TipoOperacao,
                                    j.Login,

                                } into f
                                select new
                                {

                                    IDRegistroSaida = f.First().IDRegistroSaida,
                                    DataSaida = f.First().DataSaida,
                                    DescricaoProduto = f.First().DescricaoProduto,
                                    NomeCategoria = f.First().NomeCategoria,
                                    TipoUnidadeMedida = f.First().TipoUnidadeMedida,
                                    TipoOperacao = f.First().TipoOperacao,
                                    Login = f.First().Login,
                                    QuantidadeSaida = f.Sum(x => x.QuantidadeSaida)
                                };
                    dgSaidaProdutoRelatorio.ItemsSource = query;
                }
                else if (txtDataInicial.Text.Trim() != "" && txtDataFinal.Text.Trim() != "")
                {
                    var listaData = negocioRegSaida.RelatorioSaidaData(DateTime.Parse(txtDataInicial.Text),
                    DateTime.Parse(txtDataFinal.Text));

                    var query = from j in listaData
                                group j by new
                                {
                                    j.IDRegistroSaida,
                                    j.DataSaida,
                                    j.DescricaoProduto,
                                    j.NomeCategoria,
                                    j.TipoUnidadeMedida,
                                    j.TipoOperacao,
                                    j.Login,

                                } into f
                                select new
                                {

                                    IDRegistroSaida = f.First().IDRegistroSaida,
                                    DataSaida = f.First().DataSaida,
                                    DescricaoProduto = f.First().DescricaoProduto,
                                    NomeCategoria = f.First().NomeCategoria,
                                    TipoUnidadeMedida = f.First().TipoUnidadeMedida,
                                    TipoOperacao = f.First().TipoOperacao,
                                    Login = f.First().Login,
                                    QuantidadeSaida = f.Sum(x => x.QuantidadeSaida)
                                };
                    dgSaidaProdutoRelatorio.ItemsSource = query;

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
                negocioRegSaida = new RegistroSaidaRepositorio();
                var listaEstornada = negocioRegSaida.RelatorioSaidaEstornada(DateTime.Parse(txtDataInicial.Text),
                        DateTime.Parse(txtDataFinal.Text));
                var query = from j in listaEstornada
                            group j by new
                            {
                                j.IDRegistroSaida,
                                j.DataSaida,
                                j.DescricaoProduto,
                                j.NomeCategoria,
                                j.TipoUnidadeMedida,
                                j.TipoOperacao,
                                j.Login,

                            } into f
                            select new
                            {

                                IDRegistroSaida = f.First().IDRegistroSaida,
                                DataSaida = f.First().DataSaida,
                                DescricaoProduto = f.First().DescricaoProduto,
                                NomeCategoria = f.First().NomeCategoria,
                                TipoUnidadeMedida = f.First().TipoUnidadeMedida,
                                TipoOperacao = f.First().TipoOperacao,
                                Login = f.First().Login,
                                QuantidadeSaida = f.Sum(x => x.QuantidadeSaida)
                            };
                dgSaidaProdutoRelatorio.ItemsSource = query;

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
                negocioRegSaida = new RegistroSaidaRepositorio();
                var listaEmAberto = negocioRegSaida.RelatorioSaidaEmAberto(DateTime.Parse(txtDataInicial.Text),
                        DateTime.Parse(txtDataFinal.Text));
                var query = from j in listaEmAberto
                            group j by new
                            {
                                j.IDRegistroSaida,
                                j.DataSaida,
                                j.DescricaoProduto,
                                j.NomeCategoria,
                                j.TipoUnidadeMedida,
                                j.TipoOperacao,
                                j.Login,

                            } into f
                            select new
                            {

                                IDRegistroSaida = f.First().IDRegistroSaida,
                                DataSaida = f.First().DataSaida,
                                DescricaoProduto = f.First().DescricaoProduto,
                                NomeCategoria = f.First().NomeCategoria,
                                TipoUnidadeMedida = f.First().TipoUnidadeMedida,
                                TipoOperacao = f.First().TipoOperacao,
                                Login = f.First().Login,
                                QuantidadeSaida = f.Sum(x => x.QuantidadeSaida)
                            };
                dgSaidaProdutoRelatorio.ItemsSource = query;
            }
            catch (Exception)
            {
                MessageBox.Show("Houve um erro ao FILTRAR o RELATÓRIO ,Por favor CONFIRA !");
            }
        }

        private void GerarRelatorio_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                DataInicialRelatorio = txtDataInicial.Text;
                DataFinalRelatorio = txtDataFinal.Text;
                OperacaoRelatorio = txtOperacao.Text;
                UsuarioConectadoGerouRelatorio = FrmLogin.UsuarioConectado;
                //limpaCampo();
                DataSetRelatorio ds = new DataSetRelatorio();
                //ds.DataSetName = "DsEntradaProduto";
                int linhas = dgSaidaProdutoRelatorio.Items.Count;
                DataGridCell cellCodigo, cellData, cellProduto, cellQtdSaida, cellCategoria,
                    cellTipoUnidadeMedida, cellOperacao, cellLogin;
                TextBlock txtBlockCodigo, txtBlockData, txtBlockProduto, txtBlockQtdSaida,
                    txtBlockCategoria, txtBlockTipoUnidadeMedida, txtBlockOperacao, txtBlockLogin;


                //for (int j = 0; j < dgSaidaProdutoRelatorio.Columns.Count; j++)
                //{
                    //for (int i = 0; i < dgSaidaProdutoRelatorio.Items.Count - 1; i++)
                    //{
                    //    //TextBox b = (dgSaidaProdutoRelatorio.Items[i] as DataRowView).Row.ItemArray[j] as TextBox;
                    //    //TextBlock b = dgSaidaProdutoRelatorio.Columns[0].GetCellContent(dgSaidaProdutoRelatorio.Items[i]) as TextBlock;
                    //  TextBlock   txtBlockCodigo = dgSaidaProdutoRelatorio.Columns[0].GetCellContent(dgSaidaProdutoRelatorio.Items[i]) as TextBlock;
                    //  TextBlock txtBlockData = dgSaidaProdutoRelatorio.Columns[1].GetCellContent(dgSaidaProdutoRelatorio.Items[i]) as TextBlock;
                    //  TextBlock txtBlockProduto = dgSaidaProdutoRelatorio.Columns[2].GetCellContent(dgSaidaProdutoRelatorio.Items[i]) as TextBlock;
                    //  TextBlock txtBlockQtdSaida = dgSaidaProdutoRelatorio.Columns[3].GetCellContent(dgSaidaProdutoRelatorio.Items[i]) as TextBlock;

                    //  TextBlock txtBlockCategoria = dgSaidaProdutoRelatorio.Columns[4].GetCellContent(dgSaidaProdutoRelatorio.Items[i]) as TextBlock;
                    //  TextBlock txtBlockTipoUnidadeMedida = dgSaidaProdutoRelatorio.Columns[5].GetCellContent(dgSaidaProdutoRelatorio.Items[i]) as TextBlock;
                    //  TextBlock txtBlockOperacao = dgSaidaProdutoRelatorio.Columns[6].GetCellContent(dgSaidaProdutoRelatorio.Items[i]) as TextBlock;
                    //  TextBlock txtBlockLogin = dgSaidaProdutoRelatorio.Columns[7].GetCellContent(dgSaidaProdutoRelatorio.Items[i]) as TextBlock;

                    //  ds.Tables[2].Rows.Add(new object[]{txtBlockCodigo.Text,txtBlockData.Text,txtBlockProduto.Text,
                    //txtBlockQtdSaida.Text,txtBlockCategoria.Text,txtBlockTipoUnidadeMedida.Text,
                    //txtBlockOperacao.Text,txtBlockLogin.Text });
                    //}
                //}

                for (int i = 0; i <= linhas - 1; i++)
                {
                    cellCodigo = GetCell( i, 0);
                    cellData = GetCell(i, 1);
                    cellProduto = GetCell(i, 2);
                    cellQtdSaida = GetCell(i, 3);
                    //cellPrecoEntrada = GetCell(i, 4);
                    cellCategoria = GetCell(i, 4);
                    cellTipoUnidadeMedida = GetCell(i, 5);
                    cellOperacao = GetCell(i, 6);
                    cellLogin = GetCell(i, 7);

                    txtBlockCodigo = cellCodigo.Content as TextBlock;
                    txtBlockData = cellData.Content as TextBlock;
                    txtBlockProduto = cellProduto.Content as TextBlock;
                    txtBlockQtdSaida = cellQtdSaida.Content as TextBlock;
                    //txtBlockPrecoEntrada = cellPrecoEntrada.Content as TextBlock;
                    txtBlockCategoria = cellCategoria.Content as TextBlock;
                    txtBlockTipoUnidadeMedida = cellTipoUnidadeMedida.Content as TextBlock;
                    txtBlockOperacao = cellOperacao.Content as TextBlock;
                    txtBlockLogin = cellLogin.Content as TextBlock;

                    ds.Tables[2].Rows.Add(new object[]{txtBlockCodigo.Text,txtBlockData.Text,txtBlockProduto.Text,
                    txtBlockQtdSaida.Text,txtBlockCategoria.Text,txtBlockTipoUnidadeMedida.Text,
                    txtBlockOperacao.Text,txtBlockLogin.Text});

                }

                ReportDocument oReporte = new ReportDocument();
                oReporte.Load(AppDomain.CurrentDomain.BaseDirectory + "Relatórios\\PanificaSaidaProdutos.rpt");
                oReporte.SetDataSource(ds);
                TextObject txtdatainicio = (TextObject)oReporte.ReportDefinition.ReportObjects["txtdatainicial"];
                txtdatainicio.Text = DataInicialRelatorio;
                TextObject txtdatafim = (TextObject)oReporte.ReportDefinition.ReportObjects["txtdatafinal"];
                txtdatafim.Text = DataFinalRelatorio;
                TextObject txtTipoOperacao = (TextObject)oReporte.ReportDefinition.ReportObjects["txtoperacao"];
                txtTipoOperacao.Text = OperacaoRelatorio;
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

        
        public  DataGridCell GetCell(int row, int column)
        {
            DataGridRow rowContainer = GetRow(row);
            if (rowContainer != null)
            {
                DataGridCellsPresenter presenter = GetVisualChild<DataGridCellsPresenter>(rowContainer);

                if (presenter == null)
                {
                    dgSaidaProdutoRelatorio.ScrollIntoView(rowContainer, dgSaidaProdutoRelatorio.Columns[column]);
                    presenter = GetVisualChild<DataGridCellsPresenter>(rowContainer);
                }

                DataGridCell cell = (DataGridCell)presenter.ItemContainerGenerator.ContainerFromIndex(column);
                return cell;
            }
            return null;
        }
        public DataGridRow GetRow(int index)
        {
            DataGridRow row = (DataGridRow)dgSaidaProdutoRelatorio.ItemContainerGenerator.ContainerFromIndex(index);
            if (row == null)
            {
                // May be virtualized, bring into view and try again.
               dgSaidaProdutoRelatorio.UpdateLayout();
               dgSaidaProdutoRelatorio.ScrollIntoView(dgSaidaProdutoRelatorio.Items[index]);
                row = (DataGridRow)dgSaidaProdutoRelatorio.ItemContainerGenerator.ContainerFromIndex(index);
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

        //public DataGridCell GetCell(int row, int column)
        //{
        //    DataGridRow rowContainer = GetRow(row);

        //    if (rowContainer != null)
        //    {
        //        DataGridCellsPresenter presenter = GetVisualChild<DataGridCellsPresenter>(rowContainer);

        //        DataGridCell cell = (DataGridCell)presenter.ItemContainerGenerator.ContainerFromIndex(column);
        //        if (cell == null)
        //        {
        //            dgSaidaProdutoRelatorio.ScrollIntoView(rowContainer, dgSaidaProdutoRelatorio.Columns[column]);
        //            cell = (DataGridCell)presenter.ItemContainerGenerator.ContainerFromIndex(column);
        //        }
        //        return cell;
        //    }
        //    return null;
        //}

        //public DataGridRow GetRow(int index)
        //{
        //    DataGridRow row = (DataGridRow)dgSaidaProdutoRelatorio.ItemContainerGenerator.ContainerFromIndex(index);
        //    if (row == null)
        //    {
        //        dgSaidaProdutoRelatorio.UpdateLayout();
        //        dgSaidaProdutoRelatorio.ScrollIntoView(dgSaidaProdutoRelatorio.Items[index]);
        //        row = (DataGridRow)dgSaidaProdutoRelatorio.ItemContainerGenerator.ContainerFromIndex(index);
        //    }
        //    return row;
        //}

        //public static T GetVisualChild<T>(Visual parent) where T : Visual
        //{
        //    T child = default(T);
        //    int numVisuals = VisualTreeHelper.GetChildrenCount(parent);
        //    for (int i = 0; i < numVisuals; i++)
        //    {
        //        Visual v = (Visual)VisualTreeHelper.GetChild(parent, i);
        //        child = v as T;
        //        if (child == null)
        //        {
        //            child = GetVisualChild<T>(v);
        //        }
        //        if (child != null)
        //        {
        //            break;
        //        }
        //    }
        //    return child;
        //}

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
    }
}
