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
    /// Interaction logic for FrmConsultarFuncionario.xaml
    /// </summary>
    public partial class FrmConsultarFuncionario : Window
    {
        FuncionarioRepositorio negocioFuncionario;
        public FrmConsultarFuncionario()
        {
            InitializeComponent();
            negocioFuncionario = new FuncionarioRepositorio();
        }

        private void btnConsultarFuncionario_Click(object sender, RoutedEventArgs e)
        {
            var listaFuncionario = negocioFuncionario.ListarTodos();
            dgFuncionarioConsultar.ItemsSource = listaFuncionario;
        }

        private void btnConsultarFuncionarioPorCodigoNome_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (txtCodigoConsultar.Text == "" && txtDescricaoConsultar.Text == "")
                {
                    System.Windows.MessageBox.Show("Tem que preencher o CÓDIGO ou a DESCRIÇÃO para realizar uma consulta ao FUNCIONÁRIO", "Consultar", MessageBoxButton.OK, MessageBoxImage.Information);
                    return;
                }
                else
                {
                    if (txtCodigoConsultar.Text.Trim() != "")
                    {
                        var pesquisarPorCodigo = negocioFuncionario.PesquisarFuncionarioPorCodigo(txtCodigoConsultar.Text);
                        dgFuncionarioConsultar.ItemsSource = pesquisarPorCodigo;
                        return;
                    }
                    if (txtDescricaoConsultar.Text != "")
                    {
                        var pesquisarPorNome = negocioFuncionario.PesquisarFuncionarioPorNome(txtDescricaoConsultar.Text);
                        dgFuncionarioConsultar.ItemsSource = pesquisarPorNome;
                    }
                }
                txtCodigoConsultar.Text = "";
                txtDescricaoConsultar.Text = "";
            }
            catch (Exception)
            {
                System.Windows.MessageBox.Show("Aconteceu algum ao realizar uma consulta ao Funcionário", "Consultar", MessageBoxButton.OK, MessageBoxImage.Information);
            }      
        }

        private void btnConsultarAtivo_Click(object sender, RoutedEventArgs e)
        {
            var listaFuncionario = negocioFuncionario.PesquisarFuncionarioAtivo();
            dgFuncionarioConsultar.ItemsSource = listaFuncionario;
        }

        private void txtCodigoConsultar_KeyDown(object sender, KeyEventArgs e)
        {
            Formatacao.FormatarCpf(ref txtCodigoConsultar);
        }

        private void txtCodigoConsultar_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            Formatacao.FormatarSomenteNumero(ref e);
        }
    }
}
