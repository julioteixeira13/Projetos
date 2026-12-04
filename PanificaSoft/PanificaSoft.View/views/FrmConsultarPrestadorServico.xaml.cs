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
    /// Interaction logic for FrmConsultarPrestadorServico.xaml
    /// </summary>
    public partial class FrmConsultarPrestadorServico : Window
    {
        PrestadorServicoRepositorio negocioPrestador;
        public FrmConsultarPrestadorServico()
        {
            InitializeComponent();
            negocioPrestador = new PrestadorServicoRepositorio();
        }

        private void btnConsultarPrestadorServico_Click(object sender, RoutedEventArgs e)
        {
            var listarTodos = negocioPrestador.ListarTodos();
            dgPrestadorServicoConsultar.ItemsSource = listarTodos;
        }

        private void btnConsultarPrestadorServicoPorCodigoNome_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (txtCodigoConsultar.Text == "" && txtDescricaoConsultar.Text == "")
                {
                    System.Windows.MessageBox.Show("Tem que preencher o CÓDIGO ou a DESCRIÇÃO para realizar uma consulta ao PRESTADOR DE SERVIÇO", "Consultar", MessageBoxButton.OK, MessageBoxImage.Information);
                    return;
                }
                else
                {
                    if (txtCodigoConsultar.Text.Trim() != "")
                    {
                        var pesquisarPorCodigo = negocioPrestador.PesquisarPrestadorServicoPorCodigo(int.Parse(txtCodigoConsultar.Text));
                        dgPrestadorServicoConsultar.ItemsSource = pesquisarPorCodigo;
                        return;
                    }
                    if (txtDescricaoConsultar.Text != "")
                    {
                        var pesquisarPorNome = negocioPrestador.PesquisarPrestadorServicoPorNome(txtDescricaoConsultar.Text);
                        dgPrestadorServicoConsultar.ItemsSource = pesquisarPorNome;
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
            var listaAtivo = negocioPrestador.PesquisarPrestadorServicoAtivo();
            dgPrestadorServicoConsultar.ItemsSource = listaAtivo;
        }
    }
}
