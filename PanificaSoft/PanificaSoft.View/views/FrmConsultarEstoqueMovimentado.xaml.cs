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
    /// Interaction logic for FrmConsultarEstoqueMovimentado.xaml
    /// </summary>
    public partial class FrmConsultarEstoqueMovimentado : Window
    {
        EstoqueRepositorio negocioEstoque;
        public FrmConsultarEstoqueMovimentado()
        {
            InitializeComponent();
            negocioEstoque = new EstoqueRepositorio();
        }

        private void btnConsultarEstoqueMovimentado_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (txtDataFinal.Text.Trim() != "" && txtDataFinal.Text.Trim() != "")
                {
                    var listaEstoque = negocioEstoque.PesquisarEstoqueMovimentado(DateTime.Parse(txtDataInicial.Text),
                            DateTime.Parse(txtDataFinal.Text)); ;
                    dgEstoqueMovimentadoConsultar.ItemsSource = listaEstoque;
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

        private void btnConsultarEstoquePorCodigoNome_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (txtCodigoConsultar.Text == "" && txtDescricaoConsultar.Text == "")
                {
                    System.Windows.MessageBox.Show("Tem que preencher o CÓDIGO ou a DESCRIÇÃO para realizar uma consulta ao ESTOQUE", "Consultar", MessageBoxButton.OK, MessageBoxImage.Information);
                    return;
                }
                else
                {
                    if (txtCodigoConsultar.Text.Trim() != "")
                    {
                        var pesquisarPorCodigo = negocioEstoque.PesquisarEstoqueMovimentadoPorCodigo(int.Parse(txtCodigoConsultar.Text));
                        dgEstoqueMovimentadoConsultar.ItemsSource = pesquisarPorCodigo;
                        return;
                    }
                    if (txtDescricaoConsultar.Text != "")
                    {
                        var pesquisarPorNome = negocioEstoque.PesquisarEstoqueMovimentadoPorNome(txtDescricaoConsultar.Text);
                        dgEstoqueMovimentadoConsultar.ItemsSource = pesquisarPorNome;
                    }
                }
            }
            catch (Exception)
            {
                System.Windows.MessageBox.Show("Aconteceu algum ao realizar uma consulta ao ESTOQUE MOVIMENTADO", "Consultar", MessageBoxButton.OK, MessageBoxImage.Information);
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
