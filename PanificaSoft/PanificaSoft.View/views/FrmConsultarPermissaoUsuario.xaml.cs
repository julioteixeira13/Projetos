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
    /// Interaction logic for FrmConsultarPermissaoUsuario.xaml
    /// </summary>
    public partial class FrmConsultarPermissaoUsuario : Window
    {
        PermissaoRepositorio negocioPermissao;
        public FrmConsultarPermissaoUsuario()
        {
            InitializeComponent();
            negocioPermissao = new PermissaoRepositorio();
        }

        private void btnConsultarPermissao_Click(object sender, RoutedEventArgs e)
        {
            var listarTodos = negocioPermissao.PesquisarTodasPermissao();
            dgPermissaoConsultar.ItemsSource = listarTodos;
        }

        private void btnConsultarPermissaoPorCodigoNome_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (txtCodigoConsultar.Text == "" && txtDescricaoConsultar.Text == "")
                {
                    System.Windows.MessageBox.Show("Tem que preencher o CÓDIGO ou a DESCRIÇÃO para realizar uma consulta a PERMISSÃO DE USUÁRIO", "Consultar", MessageBoxButton.OK, MessageBoxImage.Information);
                    return;
                }
                else
                {
                    if (txtCodigoConsultar.Text.Trim() != "")
                    {
                        var pesquisarPorCodigo = negocioPermissao.PesquisarPermissaoPorCodigo(int.Parse(txtCodigoConsultar.Text));
                        dgPermissaoConsultar.ItemsSource = pesquisarPorCodigo;
                        return;
                    }
                    if (txtDescricaoConsultar.Text != "")
                    {
                        var pesquisarPorNome = negocioPermissao.PesquisarPermissaoPorNome(txtDescricaoConsultar.Text);
                        dgPermissaoConsultar.ItemsSource = pesquisarPorNome;
                    }
                }
            }
            catch (Exception)
            {
                System.Windows.MessageBox.Show("Aconteceu algum ao realizar uma consulta a PERMISSÃO DE USUÁRIO", "Consultar", MessageBoxButton.OK, MessageBoxImage.Information);
            }      
        }
    }
}
