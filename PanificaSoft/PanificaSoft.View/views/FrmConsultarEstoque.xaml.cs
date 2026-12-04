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
    /// Interaction logic for FrmConsultarEstoque.xaml
    /// </summary>
    public partial class FrmConsultarEstoque : Window
    {
        EstoqueRepositorio negocioEstoque;
        public FrmConsultarEstoque()
        {
            InitializeComponent();
            negocioEstoque = new EstoqueRepositorio();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {

        }

        private void btnConsultarEstoque_Click(object sender, RoutedEventArgs e)
        {
                var listaEstoque = negocioEstoque.PesquisarQuantidadeEstoque();
            dgEstoqueConsultar.ItemsSource = listaEstoque;
            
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
                        var pesquisarPorCodigo = negocioEstoque.PesquisarEstoquePorCodigo(int.Parse(txtCodigoConsultar.Text));
                        dgEstoqueConsultar.ItemsSource = pesquisarPorCodigo;
                        return;
                    }
                    if (txtDescricaoConsultar.Text != "")
                    {
                        var pesquisarPorNome = negocioEstoque.PesquisarEstoquePorNome(txtDescricaoConsultar.Text);
                        dgEstoqueConsultar.ItemsSource = pesquisarPorNome;
                    }
                }
            }
            catch (Exception)
            {
                System.Windows.MessageBox.Show("Aconteceu algum ao realizar uma consulta ao ESTOQUE", "Consultar", MessageBoxButton.OK, MessageBoxImage.Information);
            }            
        }
        
    }
}
