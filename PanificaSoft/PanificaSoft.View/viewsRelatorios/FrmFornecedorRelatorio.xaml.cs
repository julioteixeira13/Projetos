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
using PanificaSoft.View.dataSets;
using CrystalDecisions.CrystalReports.Engine;
using System.Windows.Controls.Primitives;
using PanificaSoft.View.Relatórios;

namespace PanificaSoft.View
{
    /// <summary>
    /// Interaction logic for FrmFornecedorRelatorio.xaml
    /// </summary>
    public partial class FrmFornecedorRelatorio : Window
    {
        FornecedorRepositorio negocioFornecedor;
        string UsuarioConectadoGerouRelatorio;
        public FrmFornecedorRelatorio()
        {
            InitializeComponent();
            negocioFornecedor = new FornecedorRepositorio();
        }

        private void btnConsultarInativo_Click(object sender, RoutedEventArgs e)
        {
            var listafornecedor = negocioFornecedor.ListarTodosInativo();
            dgFornecedorConsultar.ItemsSource = listafornecedor;
        }

        private void btnFiltrarFornecedor_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                //if (txtDataInicial.Text.Trim() != "" && txtDataFinal.Text.Trim() != "" && txtCidade.Text.Trim() != ""&&cboEstado.SelectedItem!=null)
                //{
                //    var listaTotal = negocioFornecedor.RelatorioFornecedorTotal(DateTime.Parse(txtDataInicial.Text),
                //   DateTime.Parse(txtDataFinal.Text), txtCidade.Text, estado);
                //    dgFornecedorConsultar.ItemsSource = listaTotal;
                //}
                //else if (txtDataInicial.Text.Trim() != "" && txtDataFinal.Text.Trim() != "" && cboEstado.SelectedItem!=null)
                //{
                //    var listaDatEstado = negocioFornecedor.RelatorioFornecedorDatEstado(DateTime.Parse(txtDataInicial.Text),
                //    DateTime.Parse(txtDataFinal.Text), estado);
                //    dgFornecedorConsultar.ItemsSource = listaDatEstado;
                //}
                if (txtDataInicial.Text.Trim() != "" && txtDataFinal.Text.Trim() != "" && txtCidade.Text.Trim() != "")
                {
                    var listafiltrada = negocioFornecedor.MontarRelatorioFornecedorFiltrado(DateTime.Parse(txtDataInicial.Text),
                    DateTime.Parse(txtDataFinal.Text), txtCidade.Text);
                    dgFornecedorConsultar.ItemsSource = listafiltrada;
                }
                else if (txtDataInicial.Text.Trim() != "" && txtDataFinal.Text.Trim() != "")
                {
                    var listaDataIniciFim = negocioFornecedor.RelatorioFornecedorDataInicioFim(DateTime.Parse(txtDataInicial.Text),
                    DateTime.Parse(txtDataFinal.Text));
                    dgFornecedorConsultar.ItemsSource = listaDataIniciFim;
                }
                else if (txtCidade.Text.Trim() != "")
                {
                    var listaCidade = negocioFornecedor.RelatorioFornecedorPorCidade(txtCidade.Text);
                    dgFornecedorConsultar.ItemsSource = listaCidade;
                }
                //else if(cboEstado.SelectedItem!=null)
                //{
                //    var listaEstado = negocioFornecedor.RelatorioFornecedorPorEstado(estado);
                //    dgFornecedorConsultar.ItemsSource = listaEstado;
                //}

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
                UsuarioConectadoGerouRelatorio = FrmLogin.UsuarioConectado;
                DataSetRelatorio ds = new DataSetRelatorio();
                int linhas = dgFornecedorConsultar.Items.Count;
                DataGridCell cellCodigo, cellData, cellRazaoSocial, cellCnpj, cellRepresentante, cellEmail, cellTelefone,
                    cellCelular, cellLogradouro, cellBairro, cellCidade, cellEstado;
                TextBlock txtBlockCodigo, txtBlockData, txtBlockRazaoSocial, txtBlockCnpj, txtBlockRepresentante,
                    txtBlockEmail, txtBlockTelefone, txtBlockCelular, txtBlockLogradouro, txtBlockBairro, txtBlockCidade, txtBlockEstado;
                for (int i = 0; i <= linhas - 1; i++)
                {
                    cellCodigo = GetCell(i, 0);
                    cellData = GetCell(i, 1);
                    cellRazaoSocial = GetCell(i, 2);
                    cellCnpj = GetCell(i, 3);
                    cellRepresentante = GetCell(i, 4);
                    //cellSite = GetCell(i, 5);
                    cellEmail = GetCell(i, 5);
                    cellTelefone = GetCell(i, 6);
                    cellCelular = GetCell(i, 7);
                    cellLogradouro = GetCell(i, 8);
                    cellBairro = GetCell(i, 9);
                    cellCidade = GetCell(i, 10);
                    cellEstado = GetCell(i, 11);
                    txtBlockCodigo = cellCodigo.Content as TextBlock;
                    txtBlockData = cellData.Content as TextBlock;
                    txtBlockRazaoSocial = cellRazaoSocial.Content as TextBlock;
                    txtBlockCnpj = cellCnpj.Content as TextBlock;
                    txtBlockRepresentante = cellRepresentante.Content as TextBlock;
                    //txtBlockSite = cellSite.Content as TextBlock;
                    txtBlockEmail = cellEmail.Content as TextBlock;
                    txtBlockTelefone = cellTelefone.Content as TextBlock;
                    txtBlockCelular = cellCelular.Content as TextBlock;
                    txtBlockLogradouro = cellLogradouro.Content as TextBlock;
                    txtBlockBairro = cellBairro.Content as TextBlock;
                    txtBlockCidade = cellCidade.Content as TextBlock;
                    txtBlockEstado = cellEstado.Content as TextBlock;
                    ds.Tables[0].Rows.Add(new object[]{txtBlockCodigo.Text,txtBlockData.Text,txtBlockRazaoSocial.Text,txtBlockCnpj.Text,
                    txtBlockRepresentante.Text,txtBlockEmail.Text,txtBlockTelefone.Text,txtBlockCelular.Text
                 ,txtBlockLogradouro.Text,txtBlockBairro.Text,txtBlockCidade.Text,txtBlockEstado.Text
                           
                });

                }
             
                ReportDocument oReporte = new ReportDocument();
                oReporte.Load(AppDomain.CurrentDomain.BaseDirectory + "Relatórios\\PanificaFornecedor.rpt");
                oReporte.SetDataSource(ds);
                TextObject txtdatainicio = (TextObject)oReporte.ReportDefinition.ReportObjects["txtDataInicio"];
                txtdatainicio.Text = txtDataInicial.Text;
                TextObject txtdatafim = (TextObject)oReporte.ReportDefinition.ReportObjects["txtDataFim"];
                txtdatafim.Text = txtDataFinal.Text;
                TextObject txtcidade = (TextObject)oReporte.ReportDefinition.ReportObjects["txtcidade"];
                txtcidade.Text = txtCidade.Text;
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
        public DataGridCell GetCell(int row, int column)
        {
            DataGridRow rowContainer = GetRow(row);
            if (rowContainer != null)
            {
                DataGridCellsPresenter presenter = GetVisualChild<DataGridCellsPresenter>(rowContainer);

                if (presenter == null)
                {
                    dgFornecedorConsultar.ScrollIntoView(rowContainer, dgFornecedorConsultar.Columns[column]);
                    presenter = GetVisualChild<DataGridCellsPresenter>(rowContainer);
                }

                DataGridCell cell = (DataGridCell)presenter.ItemContainerGenerator.ContainerFromIndex(column);
                return cell;
            }
            return null;
        }
        public DataGridRow GetRow(int index)
        {
            DataGridRow row = (DataGridRow)dgFornecedorConsultar.ItemContainerGenerator.ContainerFromIndex(index);
            if (row == null)
            {
                // May be virtualized, bring into view and try again.
                dgFornecedorConsultar.UpdateLayout();
                dgFornecedorConsultar.ScrollIntoView(dgFornecedorConsultar.Items[index]);
                row = (DataGridRow)dgFornecedorConsultar.ItemContainerGenerator.ContainerFromIndex(index);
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

        //private void cboEstado_SelectionChanged(object sender, SelectionChangedEventArgs e)
        //{
        //    if(cboEstado.SelectedItem!=null)
        //    {
        //        string estadoSelecionado = (string)cboEstado.SelectedItem;
        //        estado = estadoSelecionado;
        //    }
        //}

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {

        }


    }
}
