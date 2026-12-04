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
using System.IO;
using PanificaSoft.View.dataSets;
using CrystalDecisions.CrystalReports.Engine;
using System.Data;
using PanificaSoft.View.Relatórios;
using System.Collections;
using System.Windows.Controls.Primitives;

//using iTextSharp.text;
//using iTextSharp.text.pdf;
//using iTextSharp.text.html;


namespace PanificaSoft.View
{
    /// <summary>
    /// Interaction logic for FrmConsultarFornecedor.xaml
    /// </summary>
    public partial class FrmConsultarFornecedor : Window
    {
        FornecedorRepositorio negocioFornecedor;
        public FrmConsultarFornecedor()
        {
            InitializeComponent();
            negocioFornecedor = new FornecedorRepositorio();
        }

        private void btnConsultarFornecedor_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (txtDataFinal.Text.Trim() != "" && txtDataFinal.Text.Trim() != "")
                {
                    var listaFornecedor = negocioFornecedor.ListarTodos(DateTime.Parse(txtDataInicial.Text),
                        DateTime.Parse(txtDataFinal.Text));
                    dgFornecedorConsultar.ItemsSource = listaFornecedor;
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

        private void btnConsultarFornecedorPorCodigoNome_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (txtCodigoConsultar.Text == "" && txtDescricaoConsultar.Text == "")
                {
                    System.Windows.MessageBox.Show("Tem que preencher o CÓDIGO ou a DESCRIÇÃO para realizar uma consulta ao FORNECEDOR", "Consultar", MessageBoxButton.OK, MessageBoxImage.Information);
                    return;
                }
                else
                {
                    if (txtCodigoConsultar.Text.Trim() != "")
                    {
                        var pesquisarPorCodigo = negocioFornecedor.PesquisarFornecedorPorCodigo(txtCodigoConsultar.Text);
                        dgFornecedorConsultar.ItemsSource = pesquisarPorCodigo;
                        return;
                    }
                    if (txtDescricaoConsultar.Text != "")
                    {
                        var pesquisarPorNome = negocioFornecedor.PesquisarFornecedorPorNome(txtDescricaoConsultar.Text);
                        dgFornecedorConsultar.ItemsSource = pesquisarPorNome;
                    }
                }
                txtCodigoConsultar.Text = "";
                txtDescricaoConsultar.Text = "";
            }
            catch (Exception)
            {
                System.Windows.MessageBox.Show("Aconteceu algum ao realizar uma consulta ao ESTOQUE", "Consultar", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void btnConsultarAtivo_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (txtDataFinal.Text.Trim() != "" && txtDataFinal.Text.Trim() != "")
                {
                    var listaFornecedor = negocioFornecedor.ListarTodosAtivo(DateTime.Parse(txtDataInicial.Text),
                        DateTime.Parse(txtDataFinal.Text));
                    dgFornecedorConsultar.ItemsSource = listaFornecedor;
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

        private void txtCodigoConsultar_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            Formatacao.FormatarSomenteNumero(ref e);
        }

        private void txtCodigoConsultar_KeyDown(object sender, KeyEventArgs e)
        {
            Formatacao.FormatarCnpj(ref txtCodigoConsultar);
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
        //private void GerarRelatorio_Click(object sender, RoutedEventArgs e)
        //{

        //}

    }
}
