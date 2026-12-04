using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PanificaSoft.View
{
    public class ValidacaoPerfil : IDataErrorInfo
    {

        public string nomePerfil { get; set; }
       
        public string Error
        {
            get { throw new NotImplementedException(); }
        }

        public string this[string columnName]
        {
            get
            {
                string result = null;
                if (columnName == "nomePerfil")
                {
                    if (string.IsNullOrEmpty(nomePerfil) || nomePerfil.Length < 3)
                        result = "O nome do Perfil  Está em branco !";
                }
               
                return result;
            }
        }
    }
}
