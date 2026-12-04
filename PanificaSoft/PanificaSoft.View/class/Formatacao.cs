using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;
using System.Windows.Input;

namespace PanificaSoft.View
{
    public class Formatacao
    {
        public static void FormatarCelular(ref TextBox campo)
        {
            switch (campo.Text.Length)
            {
                case 0:
                    campo.Text = campo.Text + "(";
                    campo.SelectionStart = 2;
                    break;
                case 3:
                    campo.Text = campo.Text + ")";
                    campo.SelectionStart = 5;
                    break;
                case 9:
                    campo.Text = campo.Text + "-";
                    campo.SelectionStart = 11;
                    break;

            }
        }
        public static void FormatarTelefone(ref TextBox campo)
        {
            switch (campo.Text.Length)
            {
                case 0:
                    campo.Text = campo.Text + "(";
                    campo.SelectionStart = 2;
                    break;
                case 3:
                    campo.Text = campo.Text + ")";
                    campo.SelectionStart = 5;
                    break;
                case 8:
                    campo.Text = campo.Text + "-";
                    campo.SelectionStart = 10;
                    break;

            }
        }
        public static void FormatarMoeda(ref TextBox moeda)
        {
            string formatacao = string.Empty;
            double valor;
            try
            {
                formatacao = moeda.Text.Replace(",", "");
                if (formatacao.Equals(""))
                {
                    formatacao = "";
                }
                formatacao = formatacao.PadLeft(3, '0');
                if (formatacao.Length > 3 && formatacao.Substring(0, 1) == "0")
                {
                    formatacao = formatacao.Substring(1, formatacao.Length - 1);
                }
                valor = Convert.ToDouble(formatacao) / 100;
                moeda.Text = string.Format("{0:N}", valor);
                moeda.SelectionStart = moeda.Text.Length;


            }
            catch (Exception)
            {

                throw;
            }
        }
        public static void FormatarCpf(ref TextBox cpf)
        {
            switch (cpf.Text.Length)
            {
                case 0:
                    cpf.Text = "";
                    break;
                case 3:
                    cpf.Text = cpf.Text + ".";
                    cpf.SelectionStart = 5;
                    break;
                case 7:
                    cpf.Text = cpf.Text + ".";
                    cpf.SelectionStart = 9;
                    break;
                case 11:
                    cpf.Text = cpf.Text + "-";
                    cpf.SelectionStart = 15;
                    break;
            }
        }
        public static void FormatarCnpj(ref TextBox cnpj)
        {
            switch (cnpj.Text.Length)
            {
                case 0:
                    cnpj.Text = "";
                    break;
                case 2:
                    cnpj.Text = cnpj.Text + ".";
                    cnpj.SelectionStart = 4;
                    break;
                case 6:
                    cnpj.Text = cnpj.Text + ".";
                    cnpj.SelectionStart = 8;
                    break;
                case 10:
                    cnpj.Text = cnpj.Text + "/";
                    cnpj.SelectionStart = 12;
                    break;
                case 15:
                    cnpj.Text = cnpj.Text + "-";
                    cnpj.SelectionStart = 17;
                    break;
            }
        }
        public static void FormatarData(ref TextBox data)
        {
            switch (data.Text.Length)
            {
                case 0:
                    data.Text = "";
                    break;
                case 2:
                    data.Text = data.Text + "/";
                    data.SelectionStart = 4;
                    break;
                case 5:
                    data.Text = data.Text + "/";
                    data.SelectionStart = 9;
                    break;
            }
        }
        public static void FormatarSomenteNumero(ref TextCompositionEventArgs e)
        {
            if (!char.IsDigit(e.Text, e.Text.Length - 1))
            {
                e.Handled = true;
            }
        }

        //private void SomenteNumero_PreviewTextInput(object sender, TextCompositionEventArgs e)
        //{
        //    if (!char.IsDigit(e.Text, e.Text.Length - 1))
        //    {
        //        e.Handled = true;
        //    }
        //}
        //public  void SomenteNumero(ref TextBox campo)
        //{
        //    campo.TextInput += new TextCompositionEventHandler(this.SomenteNumero_PreviewTextInput);
        //}
    }
}
