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

using CrystalDecisions.Shared;
using CrystalDecisions.ReportSource;
using CrystalDecisions.CrystalReports.Engine;
using PanificaSoft.View.Relatórios;

namespace PanificaSoft.View
{
    /// <summary>
    /// Interaction logic for FrmVisualizaoRealatorio.xaml
    /// </summary>
    public partial class FrmVisualizaoRealatorio : Window
    {
        public FrmVisualizaoRealatorio(ReportDocument oReport)
        {
            InitializeComponent();
            VisaoRelatorioWpf.ViewerCore.ReportSource = oReport;
            //VisaoRelatorio.ViewerCore.ReportSource = oReport;
        }
        public FrmVisualizaoRealatorio(PanificaFornecedor oReport)
        {
            InitializeComponent();
            VisaoRelatorioWpf.ViewerCore.ReportSource = oReport;
            //VisaoRelatorio.ViewerCore.ReportSource = oReport;
        }
    }
}
