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
    /// Interaction logic for FrmConsultarSaidaProduto.xaml
    /// </summary>
    public partial class FrmConsultarSaidaProduto : Window
    {
        RegistroSaidaRepositorio negocioRegSaida;
        public FrmConsultarSaidaProduto()
        {
            InitializeComponent();
            negocioRegSaida = new RegistroSaidaRepositorio();
        }

        private void btnConsultarSaidaProduto_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (txtDataFinal.Text.Trim() != "" && txtDataFinal.Text.Trim() != "")
                {
                    var listarTodos = negocioRegSaida.PesquisarTodasSaidaProduto(DateTime.Parse(txtDataInicial.Text),
                        DateTime.Parse(txtDataFinal.Text));
                    dgSaidaProdutoConsultar.ItemsSource = listarTodos;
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

        private void btnConsultarSaidaPorCodigoNome_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (txtCodigoConsultar.Text == "" && txtDescricaoConsultar.Text == "")
                {
                    System.Windows.MessageBox.Show("Tem que preencher o CÓDIGO ou a DESCRIÇÃO para realizar uma consulta na SAÍDA DE PRODUTO", "Consultar", MessageBoxButton.OK, MessageBoxImage.Information);
                    return;
                }
                else
                {
                    if (txtCodigoConsultar.Text.Trim() != "")
                    {
                        var pesquisarPorCodigo = negocioRegSaida.PesquisarSaidaProdutoPorCodigo(int.Parse(txtCodigoConsultar.Text));
                        dgSaidaProdutoConsultar.ItemsSource = pesquisarPorCodigo;
                        return;
                    }
                    if (txtDescricaoConsultar.Text != "")
                    {
                        var pesquisarPorNome = negocioRegSaida.PesquisarSaidaProdutoPorNome(txtDescricaoConsultar.Text);
                        dgSaidaProdutoConsultar.ItemsSource = pesquisarPorNome;
                    }
                    txtCodigoConsultar.Text = "";
                    txtDescricaoConsultar.Text = "";
                }
            }
            catch (Exception)
            {
                System.Windows.MessageBox.Show("Aconteceu algum ERRO ao realizar uma consulta na SAÍDA DE PRODUTO ", "Consultar", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void btnConsultarFinalizado_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (txtDataFinal.Text.Trim() != "" && txtDataFinal.Text.Trim() != "")
                {
                    var listaFinalizado = negocioRegSaida.PesquisarSaidaProdutoFinalizada(DateTime.Parse(txtDataInicial.Text),
                        DateTime.Parse(txtDataFinal.Text));
                    dgSaidaProdutoConsultar.ItemsSource = listaFinalizado;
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

        private void btnConsultarEstornado_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (txtDataFinal.Text.Trim() != "" && txtDataFinal.Text.Trim() != "")
                {
                    var listaEstornado = negocioRegSaida.PesquisarSaidaProdutoEstornado(DateTime.Parse(txtDataInicial.Text),
                        DateTime.Parse(txtDataFinal.Text));
                    dgSaidaProdutoConsultar.ItemsSource = listaEstornado;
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
