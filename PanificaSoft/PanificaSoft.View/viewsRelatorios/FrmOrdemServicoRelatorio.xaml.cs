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
using PanificaSoft.View.dataSets;
using System.Windows.Controls.Primitives;

namespace PanificaSoft.View
{
    /// <summary>
    /// Interaction logic for FrmOrdemServicoRelatorio.xaml
    /// </summary>
    public partial class FrmOrdemServicoRelatorio : Window
    {
        string DataInicialRelatorio, DataFinalRelatorio, UsuarioConectadoGerouRelatorio, EquipamentoRelatorio;
        OrdemServicoRepositorio negocioOS;
        public FrmOrdemServicoRelatorio()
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
        private void btnFiltrarOrdemServico_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                negocioOS = new OrdemServicoRepositorio();
                if (txtDataInicial.Text.Trim() != "" && txtDataFinal.Text.Trim() != "" && txtEquipamento.Text.Trim() != "")
                {
                    var listaDataEquipamento = negocioOS.RelatorioOrdemServicoEquipamento(DateTime.Parse(txtDataInicial.Text),
                        DateTime.Parse(txtDataFinal.Text), txtEquipamento.Text);
                    var query = from j in listaDataEquipamento
                                group j by new
                                {
                                    j.IDOrdemServico,
                                    j.DataOS,
                                    j.NomeEquipamento,
                                    j.Defeito,
                                    j.DataAquisicao,
                                    j.NumeroSerie,
                                    j.NomePrestador,
                                    j.Documento,
                                    j.Cidade,
                                    j.Logradouro,
                                    j.Telefone,
                                    j.Celular,
                                    j.Login,

                                } into f
                                select new
                                {
                                    IDOrdemServico = f.First().IDOrdemServico,
                                    DataOS = f.First().DataOS,
                                    NomeEquipamento = f.First().NomeEquipamento,
                                    Defeito = f.First().Defeito,
                                    DataAquisicao = f.First().DataAquisicao,
                                    NumeroSerie = f.First().NumeroSerie,
                                    NomePrestador = f.First().NomePrestador,
                                    Documento = f.First().Documento,
                                    Cidade = f.First().Cidade,
                                    Logradouro = f.First().Logradouro,
                                    Telefone = f.First().Telefone,
                                    Celular = f.First().Celular,
                                    Login = f.First().Login
                                };
                    dgOSRelatorio.ItemsSource = query;
                }
                else if (txtDataInicial.Text.Trim() != "" && txtDataFinal.Text.Trim() != "")
                {
                    var listaData = negocioOS.RelatorioOrdemServicoData(DateTime.Parse(txtDataInicial.Text),
                    DateTime.Parse(txtDataFinal.Text));

                    var query = from j in listaData
                                group j by new
                                {
                                    j.IDOrdemServico,
                                    j.DataOS,
                                    j.NomeEquipamento,
                                    j.Defeito,
                                    j.DataAquisicao,
                                    j.NumeroSerie,
                                    j.NomePrestador,
                                    j.Documento,
                                    j.Cidade,
                                    j.Logradouro,
                                    j.Telefone,
                                    j.Celular,
                                    j.Login,

                                } into f
                                select new
                                {
                                    IDOrdemServico = f.First().IDOrdemServico,
                                    DataOS = f.First().DataOS,
                                    NomeEquipamento= f.First().NomeEquipamento,
                                    Defeito = f.First().Defeito,
                                    DataAquisicao = f.First().DataAquisicao,
                                    NumeroSerie = f.First().NumeroSerie,
                                    NomePrestador = f.First().NomePrestador,
                                    Documento = f.First().Documento,
                                    Cidade = f.First().Cidade,
                                    Logradouro = f.First().Logradouro,
                                    Telefone = f.First().Telefone,
                                    Celular = f.First().Celular,
                                    Login= f.First().Login
                                };
                    dgOSRelatorio.ItemsSource = query;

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
               negocioOS = new OrdemServicoRepositorio();
                var listaEstornada = negocioOS.RelatorioOrdemServicoEstornada(DateTime.Parse(txtDataInicial.Text),
                        DateTime.Parse(txtDataFinal.Text));
                var query = from j in listaEstornada
                            group j by new
                            {
                                j.IDOrdemServico,
                                j.DataOS,
                                j.NomeEquipamento,
                                j.Defeito,
                                j.DataAquisicao,
                                j.NumeroSerie,
                                j.NomePrestador,
                                j.Documento,
                                j.Cidade,
                                j.Logradouro,
                                j.Telefone,
                                j.Celular,
                                j.Login,

                            } into f
                            select new
                            {
                                IDOrdemServico = f.First().IDOrdemServico,
                                DataOS = f.First().DataOS,
                                NomeEquipamento = f.First().NomeEquipamento,
                                Defeito = f.First().Defeito,
                                DataAquisicao = f.First().DataAquisicao,
                                NumeroSerie = f.First().NumeroSerie,
                                NomePrestador = f.First().NomePrestador,
                                Documento = f.First().Documento,
                                Cidade = f.First().Cidade,
                                Logradouro = f.First().Logradouro,
                                Telefone = f.First().Telefone,
                                Celular = f.First().Celular,
                                Login = f.First().Login
                            };
                dgOSRelatorio.ItemsSource = query;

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
               negocioOS = new OrdemServicoRepositorio();
                var listaEmAberto = negocioOS.RelatorioOrdemServicoEmAberto(DateTime.Parse(txtDataInicial.Text),
                        DateTime.Parse(txtDataFinal.Text));
                var query = from j in listaEmAberto
                            group j by new
                            {
                                j.IDOrdemServico,
                                j.DataOS,
                                j.NomeEquipamento,
                                j.Defeito,
                                j.DataAquisicao,
                                j.NumeroSerie,
                                j.NomePrestador,
                                j.Documento,
                                j.Cidade,
                                j.Logradouro,
                                j.Telefone,
                                j.Celular,
                                j.Login,

                            } into f
                            select new
                            {
                                IDOrdemServico = f.First().IDOrdemServico,
                                DataOS = f.First().DataOS,
                                NomeEquipamento = f.First().NomeEquipamento,
                                Defeito = f.First().Defeito,
                                DataAquisicao = f.First().DataAquisicao,
                                NumeroSerie = f.First().NumeroSerie,
                                NomePrestador = f.First().NomePrestador,
                                Documento = f.First().Documento,
                                Cidade = f.First().Cidade,
                                Logradouro = f.First().Logradouro,
                                Telefone = f.First().Telefone,
                                Celular = f.First().Celular,
                                Login = f.First().Login
                            };
                dgOSRelatorio.ItemsSource = query;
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
            EquipamentoRelatorio = txtEquipamento.Text;
            UsuarioConectadoGerouRelatorio = FrmLogin.UsuarioConectado;
            //limpaCampo();
            DataSetRelatorio ds = new DataSetRelatorio();
            //ds.DataSetName = "DsEntradaProduto";
            int linhas = dgOSRelatorio.Items.Count;
            DataGridCell cellCodigo, cellData, cellEquipamento, cellDefeito, cellDataAquisicao,
                cellNumeroSerie, cellPrestador, cellDocumento,cellCidade,cellEndereco,cellTelefone,
                cellCelular,cellLogin;
            TextBlock txtBlockCodigo, txtBlockData, txtBlockEquipamento, txtBlockDefeito,
                txtBlockDataAquisicao, txtBlockNumeroSerie, txtBlockPrestador,txtBlockDocumento,
                txtBlockCidade, txtBlockEndereco, txtBlockTelefone, txtBlockCelular, txtBlockLogin;

            for (int i = 0; i <= linhas - 1; i++)
            {
                cellCodigo = GetCell(i, 0);
                cellData = GetCell(i, 1);
                cellEquipamento = GetCell(i, 2);
                cellDefeito = GetCell(i, 3);
                cellDataAquisicao = GetCell(i, 4);
                cellNumeroSerie = GetCell(i, 5);
                cellPrestador = GetCell(i, 6);
                cellDocumento = GetCell(i, 7);
                cellCidade = GetCell(i, 8);
                cellEndereco = GetCell(i, 9);
                cellTelefone = GetCell(i, 10);
                cellCelular = GetCell(i, 11);
                cellLogin = GetCell(i, 12);

                txtBlockCodigo = cellCodigo.Content as TextBlock;
                txtBlockData = cellData.Content as TextBlock;
                txtBlockEquipamento = cellEquipamento.Content as TextBlock;
                txtBlockDefeito = cellDefeito.Content as TextBlock;
                txtBlockDataAquisicao = cellDataAquisicao.Content as TextBlock;
                txtBlockNumeroSerie = cellNumeroSerie.Content as TextBlock;
                txtBlockPrestador = cellPrestador.Content as TextBlock;
                txtBlockDocumento = cellDocumento.Content as TextBlock;
                txtBlockCidade = cellCidade.Content as TextBlock;
                txtBlockEndereco = cellEndereco.Content as TextBlock;
                txtBlockTelefone = cellTelefone.Content as TextBlock;
                txtBlockCelular = cellCelular.Content as TextBlock;
                txtBlockLogin = cellLogin.Content as TextBlock;
                ds.Tables[3].Rows.Add(new object[]{txtBlockCodigo.Text,txtBlockData.Text,txtBlockEquipamento.Text,
                    txtBlockDefeito.Text,txtBlockDataAquisicao.Text,txtBlockNumeroSerie.Text,
                    txtBlockPrestador.Text,txtBlockDocumento.Text,txtBlockCidade.Text,txtBlockEndereco.Text,
                txtBlockTelefone.Text,txtBlockCelular.Text,txtBlockLogin.Text});

            }

            ReportDocument oReporte = new ReportDocument();
            oReporte.Load(AppDomain.CurrentDomain.BaseDirectory + "Relatórios\\PanificaOrdemServiço.rpt");
            oReporte.SetDataSource(ds);
            TextObject txtdatainicio = (TextObject)oReporte.ReportDefinition.ReportObjects["txtdatainicial"];
            txtdatainicio.Text = DataInicialRelatorio;
            TextObject txtdatafim = (TextObject)oReporte.ReportDefinition.ReportObjects["txtdatafinal"];
            txtdatafim.Text = DataFinalRelatorio;
            TextObject txtNomeEquipamento = (TextObject)oReporte.ReportDefinition.ReportObjects["txtequipamento"];
            txtNomeEquipamento.Text = EquipamentoRelatorio;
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
                    dgOSRelatorio.ScrollIntoView(rowContainer, dgOSRelatorio.Columns[column]);
                    presenter = GetVisualChild<DataGridCellsPresenter>(rowContainer);
                }

                DataGridCell cell = (DataGridCell)presenter.ItemContainerGenerator.ContainerFromIndex(column);
                return cell;
            }
            return null;
        }
        public DataGridRow GetRow(int index)
        {
            DataGridRow row = (DataGridRow)dgOSRelatorio.ItemContainerGenerator.ContainerFromIndex(index);
            if (row == null)
            {
                // May be virtualized, bring into view and try again.
                dgOSRelatorio.UpdateLayout();
                dgOSRelatorio.ScrollIntoView(dgOSRelatorio.Items[index]);
                row = (DataGridRow)dgOSRelatorio.ItemContainerGenerator.ContainerFromIndex(index);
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
