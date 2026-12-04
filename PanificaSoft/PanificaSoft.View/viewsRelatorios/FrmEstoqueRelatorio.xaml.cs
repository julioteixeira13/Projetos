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
using System.Windows.Controls.Primitives;
using PanificaSoft.View.dataSets;

namespace PanificaSoft.View
{
    /// <summary>
    /// Interaction logic for FrmEstoqueRelatorio.xaml
    /// </summary>
    public partial class FrmEstoqueRelatorio : Window
    {
        string DataInicialRelatorio, DataFinalRelatorio, UsuarioConectadoGerouRelatorio, CategoriaRelatorio;
        EstoqueRepositorio negocioEstoque;
        public FrmEstoqueRelatorio()
        {
            InitializeComponent();
        }
        private void txtDataInicial_KeyDown(object sender, KeyEventArgs e)
        {
            Formatacao.FormatarData(ref txtDataInicial);
        }

        private void txtDataInicial_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            Formatacao.FormatarSomenteNumero(ref e);
        }

        private void txtDataFinal_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            Formatacao.FormatarSomenteNumero(ref e);
        }

        private void txtDataFinal_KeyDown(object sender, KeyEventArgs e)
        {
            Formatacao.FormatarData(ref txtDataFinal);
        }

        private void btnFiltrarEstoque_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                negocioEstoque = new EstoqueRepositorio();
                if (txtDataInicial.Text.Trim() != "" && txtDataFinal.Text.Trim() != "" && txtCategoria.Text.Trim() != "")
                {
                    var listaDataCategoria = negocioEstoque.RelatorioEstoqueCategoria(DateTime.Parse(txtDataInicial.Text),
                        DateTime.Parse(txtDataFinal.Text), txtCategoria.Text);
                    var query = from j in listaDataCategoria
                                group j by new
                                {
                                    j.IDProduto,
                                    j.DataHora,
                                    j.DescricaoProduto,
                                    j.QuantidadeEstocada,
                                    j.EstoqueMinimo,
                                    j.NomeCategoria,
                                    j.TipoUnidadeMedida,
                                    j.EntrouSaiu,
                                    j.Login

                                } into f
                                select new
                                {
                                    IDProduto = f.First().IDProduto,
                                    DataHora = f.First().DataHora,
                                    DescricaoProduto = f.First().DescricaoProduto,
                                    QuantidadeEstocada = f.First().QuantidadeEstocada,
                                    EstoqueMinimo = f.First().EstoqueMinimo,
                                    NomeCategoria = f.First().NomeCategoria,
                                    TipoUnidadeMedida = f.First().TipoUnidadeMedida,
                                    EntrouSaiu = f.First().EntrouSaiu,
                                    Login = f.First().Login

                                };
                    dgEstoqueRelatorio.ItemsSource = query;
                }
                else if (txtDataInicial.Text.Trim() != "" && txtDataFinal.Text.Trim() != "")
                {
                    var listaData = negocioEstoque.RelatorioEstoqueData(DateTime.Parse(txtDataInicial.Text),
                    DateTime.Parse(txtDataFinal.Text));

                    var query = from j in listaData
                                group j by new
                                {
                                    j.IDProduto,
                                    j.DataHora,
                                    j.DescricaoProduto,
                                    j.QuantidadeEstocada,
                                    j.EstoqueMinimo,
                                    j.NomeCategoria,
                                    j.TipoUnidadeMedida,
                                    j.EntrouSaiu,
                                    j.Login

                                } into f
                                select new
                                {
                                    IDProduto = f.First().IDProduto,
                                    DataHora = f.First().DataHora,
                                    DescricaoProduto = f.First().DescricaoProduto,
                                    QuantidadeEstocada = f.First().QuantidadeEstocada,
                                    EstoqueMinimo = f.First().EstoqueMinimo,
                                    NomeCategoria = f.First().NomeCategoria,
                                    TipoUnidadeMedida = f.First().TipoUnidadeMedida,
                                    EntrouSaiu = f.First().EntrouSaiu,
                                    Login = f.First().Login
                                };
                    dgEstoqueRelatorio.ItemsSource = query;
                }

            }
            catch (Exception)
            {
                MessageBox.Show("Houve um erro ao FILTRAR o RELATÓRIO ,Por favor CONFIRA !");
            }
        }

        private void btnGerarRelatorio_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                DataInicialRelatorio = txtDataInicial.Text;
                DataFinalRelatorio = txtDataFinal.Text;
                CategoriaRelatorio = txtCategoria.Text;
                UsuarioConectadoGerouRelatorio = FrmLogin.UsuarioConectado;
                //limpaCampo();
                DataSetRelatorio ds = new DataSetRelatorio();
                //ds.DataSetName = "DsEntradaProduto";
                int linhas = dgEstoqueRelatorio.Items.Count;
                DataGridCell cellCodigo, cellData, cellProduto, cellQuantidadeEstocada, cellEstoqueMinimo,
                    cellCategoria, cellUndMedida, cellEntrouSaiu, cellLogin;
                TextBlock txtBlockCodigo, txtBlockData, txtBlockProduto, txtBlockQuantidadeEstocada,
                  txtBlockEstoqueMinimo, txtBlockCategoria, txtBlockUndMedida, txtBlockEntrouSaiu, txtBlockLogin;

                for (int i = 0; i <= linhas - 1; i++)
                {
                    cellCodigo = GetCell(i, 0);
                    cellData = GetCell(i, 1);
                    cellProduto = GetCell(i, 2);
                    cellQuantidadeEstocada = GetCell(i, 3);
                    cellEstoqueMinimo = GetCell(i, 4);
                    cellCategoria = GetCell(i, 5);
                    cellUndMedida = GetCell(i, 6);
                    cellEntrouSaiu = GetCell(i, 7);
                    cellLogin = GetCell(i, 8);


                    txtBlockCodigo = cellCodigo.Content as TextBlock;
                    txtBlockData = cellData.Content as TextBlock;
                    txtBlockProduto = cellProduto.Content as TextBlock;
                    txtBlockQuantidadeEstocada = cellQuantidadeEstocada.Content as TextBlock;
                    txtBlockEstoqueMinimo = cellEstoqueMinimo.Content as TextBlock;
                    txtBlockCategoria = cellCategoria.Content as TextBlock;
                    txtBlockUndMedida = cellUndMedida.Content as TextBlock;
                    txtBlockEntrouSaiu = cellEntrouSaiu.Content as TextBlock;
                    txtBlockLogin = cellLogin.Content as TextBlock;

                    ds.Tables[4].Rows.Add(new object[]{txtBlockCodigo.Text,txtBlockData.Text,txtBlockProduto.Text,
                    txtBlockQuantidadeEstocada.Text,txtBlockEstoqueMinimo.Text,txtBlockCategoria.Text,
                   txtBlockUndMedida.Text,txtBlockEntrouSaiu.Text,txtBlockLogin.Text});

                }

                ReportDocument oReporte = new ReportDocument();
                oReporte.Load(AppDomain.CurrentDomain.BaseDirectory + "Relatórios\\PanificaProdutosEstoque.rpt");
                oReporte.SetDataSource(ds);
                TextObject txtdatainicio = (TextObject)oReporte.ReportDefinition.ReportObjects["txtdatainicial"];
                txtdatainicio.Text = DataInicialRelatorio;
                TextObject txtdatafim = (TextObject)oReporte.ReportDefinition.ReportObjects["txtdatafinal"];
                txtdatafim.Text = DataFinalRelatorio;
                TextObject txtNomeCategoria = (TextObject)oReporte.ReportDefinition.ReportObjects["txtcategoria"];
                txtNomeCategoria.Text = CategoriaRelatorio;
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
        public DataGridCell GetCell(int row, int column)
        {
            DataGridRow rowContainer = GetRow(row);
            if (rowContainer != null)
            {
                DataGridCellsPresenter presenter = GetVisualChild<DataGridCellsPresenter>(rowContainer);

                if (presenter == null)
                {
                    dgEstoqueRelatorio.ScrollIntoView(rowContainer, dgEstoqueRelatorio.Columns[column]);
                    presenter = GetVisualChild<DataGridCellsPresenter>(rowContainer);
                }

                DataGridCell cell = (DataGridCell)presenter.ItemContainerGenerator.ContainerFromIndex(column);
                return cell;
            }
            return null;
        }
        public DataGridRow GetRow(int index)
        {
            DataGridRow row = (DataGridRow)dgEstoqueRelatorio.ItemContainerGenerator.ContainerFromIndex(index);
            if (row == null)
            {
                // May be virtualized, bring into view and try again.
                dgEstoqueRelatorio.UpdateLayout();
                dgEstoqueRelatorio.ScrollIntoView(dgEstoqueRelatorio.Items[index]);
                row = (DataGridRow)dgEstoqueRelatorio.ItemContainerGenerator.ContainerFromIndex(index);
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

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {

        }
    }
}
