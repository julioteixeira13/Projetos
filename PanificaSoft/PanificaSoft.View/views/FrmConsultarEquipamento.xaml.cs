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
    /// Interaction logic for FrmConsultarEquipamento.xaml
    /// </summary>
    public partial class FrmConsultarEquipamento : Window
    {
        EquipamentoRepositorio negocioEquipamento;
        public FrmConsultarEquipamento()
        {
            InitializeComponent();
            negocioEquipamento = new EquipamentoRepositorio();
        }

        private void btnConsultarEquipamento_Click(object sender, RoutedEventArgs e)
        {
            var listarTodos = negocioEquipamento.ListarTodos();
            dgEquipamentoConsultar.ItemsSource = listarTodos;
        }

        private void btnConsultarEquipamentoPorCodigoNome_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (txtCodigoConsultar.Text == "" && txtDescricaoConsultar.Text == "")
                {
                    System.Windows.MessageBox.Show("Tem que preencher o CÓDIGO ou a DESCRIÇÃO para realizar uma consulta ao Equipamento", "Consultar", MessageBoxButton.OK, MessageBoxImage.Information);
                    return;
                }
                else
                {
                    if (txtCodigoConsultar.Text.Trim() != "")
                    {
                        var pesquisarPorCodigo = negocioEquipamento.PesquisarEquipamentoPorCodigo(int.Parse(txtCodigoConsultar.Text));
                        dgEquipamentoConsultar.ItemsSource = pesquisarPorCodigo;
                        return;
                    }
                    if (txtDescricaoConsultar.Text != "")
                    {
                        var pesquisarPorNome = negocioEquipamento.PesquisarEquipamentoPorNome(txtDescricaoConsultar.Text);
                        dgEquipamentoConsultar.ItemsSource = pesquisarPorNome;
                    }
                }
            }
            catch (Exception)
            {
                System.Windows.MessageBox.Show("Aconteceu alguma coisa ao realizar uma consulta ao EQUIPAMENTO", "Consultar", MessageBoxButton.OK, MessageBoxImage.Information);
            }      
        }

        private void btnConsultarAtivo_Click(object sender, RoutedEventArgs e)
        {
            var listaAtivo = negocioEquipamento.PesquisarEquipamentoAtivo();
            dgEquipamentoConsultar.ItemsSource = listaAtivo;
        }
    }
}
