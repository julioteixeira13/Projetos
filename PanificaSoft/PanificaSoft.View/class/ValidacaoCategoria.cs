using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PanificaSoft.View
{
    public class ValidacaoCategoria : IDataErrorInfo
    {
        public string nomeCategoria { get; set; }
        public string Error
        {
            get { throw new NotImplementedException(); }
        }

        public string this[string columnName]
        {
            get
            {
                string result = null;
                if (columnName == "nomeCategoria")
                {
                    if (string.IsNullOrEmpty(nomeCategoria) || nomeCategoria.Length < 3)
                        result = "O Nome da Categoria  Está em branco !";
                }

                return result;
            }
        }
    }
}
