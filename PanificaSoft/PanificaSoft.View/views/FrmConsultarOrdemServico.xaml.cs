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
    /// Interaction logic for FrmConcultarOrdemServico.xaml
    /// </summary>
    public partial class FrmConsultarOrdemServico : Window
    {
        OrdemServicoRepositorio negocioOS;
        public FrmConsultarOrdemServico()
        {
            InitializeComponent();
            negocioOS = new OrdemServicoRepositorio();
        }

        private void btnConsultarOrdemServico_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (txtDataFinal.Text.Trim() != "" && txtDataFinal.Text.Trim() != "")
                {
                    var listarTodos = negocioOS.PesquisarTodasOrdemServico(DateTime.Parse(txtDataInicial.Text),
                        DateTime.Parse(txtDataFinal.Text));
                    dgOrdemServicoConsultar.ItemsSource = listarTodos;
                }
                else
                {
                    MessageBox.Show("Tem que preencher DATA INICIAL e DATA FINAL ,para realizar a consulta");
                }
            }
            catch (Exception)
            {

                MessageBox.Show("Não é Uma DATA válida ,Por favor CONFIRA !");
            }
            
        }

        private void btnConsultarOSporCodigoNome_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (txtCodigoConsultar.Text == "" && txtDescricaoConsultar.Text == "")
                {
                    System.Windows.MessageBox.Show("Tem que preencher o CÓDIGO ou a MANUTENÇÃO para realizar uma consulta na ORDEM DE SERVIÇO", "Consultar", MessageBoxButton.OK, MessageBoxImage.Information);
                    return;
                }
                else
                {
                    if (txtCodigoConsultar.Text.Trim() != "")
                    {
                        var pesquisarPorCodigo = negocioOS.PesquisarOrdemServicoPorCodigo(int.Parse(txtCodigoConsultar.Text));
                        dgOrdemServicoConsultar.ItemsSource = pesquisarPorCodigo;
                        return;
                    }
                    if (txtDescricaoConsultar.Text != "")
                    {
                        var pesquisarPorNome = negocioOS.PesquisarOrdemServicoPorNome(txtDescricaoConsultar.Text);
                        dgOrdemServicoConsultar.ItemsSource = pesquisarPorNome;
                    }
                }
                txtCodigoConsultar.Text = "";
                txtDescricaoConsultar.Text = "";
            }
            catch (Exception)
            {
                System.Windows.MessageBox.Show("Aconteceu algum ERRO ao realizar uma consulta na ORDEM DE SERVIÇO", "Consultar", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void btnConsultarAtivo_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (txtDataFinal.Text.Trim() != "" && txtDataFinal.Text.Trim() != "")
                {
                    var listaEstornado = negocioOS.PesquisarOrdemServicoAtivo(DateTime.Parse(txtDataInicial.Text),
                        DateTime.Parse(txtDataFinal.Text));
                    dgOrdemServicoConsultar.ItemsSource = listaEstornado;
                }
                else
                {
                    MessageBox.Show("Tem que preencher DATA INICIAL e DATA FINAL ,para realizar a consulta");
                }
            }
            catch (Exception)
            {

                MessageBox.Show("Não é Uma DATA válida ,Por favor CONFIRA !");
            }
            
        }

        private void btnConsultarFinalizado_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (txtDataFinal.Text.Trim() != "" && txtDataFinal.Text.Trim() != "")
                {
                    var listaFinalizada = negocioOS.PesquisarOrdemServicoFinalizada(DateTime.Parse(txtDataInicial.Text),
                        DateTime.Parse(txtDataFinal.Text));
                    dgOrdemServicoConsultar.ItemsSource = listaFinalizada;
                }
                else
                {
                    MessageBox.Show("Tem que preencher DATA INICIAL e DATA FINAL ,para realizar a consulta");
                }
            }
            catch (Exception)
            {

                MessageBox.Show("Não é Uma DATA válida ,Por favor CONFIRA !");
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
    }
}
