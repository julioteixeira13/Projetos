using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;

namespace PanificaSoft.View
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        private void Application_Startup(object sender, StartupEventArgs e)
        {

            FrmLogin frm = new FrmLogin();
            Application.Current.MainWindow = frm;
            frm.Show();

            //FrmPrincipal frm = new FrmPrincipal();
            //Application.Current.MainWindow = frm;
            //frm.Show();

            //ValidacaoTeste frm = new ValidacaoTeste();
            //Application.Current.MainWindow = frm;
            //frm.Show();
                      
        }

            
    }
}
