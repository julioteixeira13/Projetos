using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PanificaSoft.View
{
    public  class ValidacaoUsuario:IDataErrorInfo
    {

        public string nomeFuncionario { get; set; }
        public string loginUsu { get; set; }
        public string senhaUsu { get; set; }

        public string Error
        {
            get { throw new NotImplementedException(); }
        }

        public string this[string columnName]
        {
            get
            {
                string result = null;
                if (columnName == "nomeFuncionario")
                {
                    if (string.IsNullOrEmpty(nomeFuncionario) || nomeFuncionario.Length < 3)
                        result = "O Nome do Funcionário  Está em branco !";
                }
                if (columnName == "loginUsu")
                {
                    if (string.IsNullOrEmpty(loginUsu) || loginUsu.Length < 3)
                        result = "O Login está em branco !";
                }
                if (columnName == "senhaUsu")
                {
                    if (string.IsNullOrEmpty(senhaUsu) || senhaUsu.Length < 3)
                        result = "A Senha está em branco !";
                }
                return result;
            }
        }
    }
}
