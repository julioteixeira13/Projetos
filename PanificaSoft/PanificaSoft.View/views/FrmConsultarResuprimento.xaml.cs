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
    /// Interaction logic for FrmConsultarResuprimento.xaml
    /// </summary>
    public partial class FrmConsultarResuprimento : Window
    {
        EstoqueRepositorio negocioEstoque;
        public FrmConsultarResuprimento()
        {
            InitializeComponent();
        }

        private void btnConsultarEstoqueNivelBaixo_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                negocioEstoque = new EstoqueRepositorio();
                if (txtCodigoConsultar.Text == "" && txtDescricaoConsultar.Text == "")
                {
                    System.Windows.MessageBox.Show("Tem que preencher o CÓDIGO ou NOME DO PRODUTO para realizar uma consulta ao ESTOQUE", "Consultar", MessageBoxButton.OK, MessageBoxImage.Information);
                    return;
                }
                else
                {
                    if (txtCodigoConsultar.Text.Trim() != "")
                    {
                        var pesquisarPorCodigo = negocioEstoque.PesquisarEstoqueNivelBaixoPorCodigo(int.Parse(txtCodigoConsultar.Text));
                        dgEstoqueResuprimentoConsultar.ItemsSource = pesquisarPorCodigo;
                        return;
                    }
                    if (txtDescricaoConsultar.Text != "")
                    {
                        var pesquisarPorNome = negocioEstoque.PesquisarEstoqueNivelBaixoPorNome(txtDescricaoConsultar.Text);
                        dgEstoqueResuprimentoConsultar.ItemsSource = pesquisarPorNome;
                    }
                }
                txtCodigoConsultar.Text = "";
                txtDescricaoConsultar.Text = "";
            }
            catch (Exception)
            {
                System.Windows.MessageBox.Show("Aconteceu algum ao realizar uma consulta de RESSUPRIMENTO DE PRODUTO", "Consultar", MessageBoxButton.OK, MessageBoxImage.Information);
            } 
        }

        private void btnConsultarResuprimento_Click(object sender, RoutedEventArgs e)
        {
            negocioEstoque = new EstoqueRepositorio();
            var listaEstoque = negocioEstoque.PesquisarTodosEstoqueAbaixoNivel();
            dgEstoqueResuprimentoConsultar.ItemsSource = listaEstoque;
        }
    }
}
