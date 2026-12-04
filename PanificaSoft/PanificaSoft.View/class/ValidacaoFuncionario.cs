using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PanificaSoft.View
{
    public class ValidacaoFuncionario : IDataErrorInfo
    {
       
  
        public string NomeFunc { get; set; }
        public string NascimentoFunc { get; set; }
        public string CpfFunc { get; set; }
        public string CargoFunc { get; set; }

        //public string EmailFunc { get; set; }
        public string LogradouroFunc { get; set; }
        public string BairroFunc { get; set; }
        public string CidadeFunc { get; set; }
        public string TelefoneFunc { get; set; }
        public string EstadoFunc { get; set; }

        public string Error
        {
            get { throw new NotImplementedException(); }
        }

        public string this[string columnName]
        {
            get
            {
                string result = null;
                if (columnName == "NomeFunc")
                {
                    if (string.IsNullOrEmpty(NomeFunc) || NomeFunc.Length < 3)
                        result = "O Nome  Está Vazio !";
                }
                if (columnName == "NascimentoFunc")
                {
                    if (string.IsNullOrEmpty(NascimentoFunc) || NascimentoFunc.Length < 3)
                        result = "A Data de nascimento está em branco !";
                }
                if (columnName == "CpfFunc")
                {
                    if (string.IsNullOrEmpty(CpfFunc) || CpfFunc.Length < 3)
                        result = "O Código de Barras está em branco !";
                }
                
                if (columnName == "CargoFunc")
                {
                    if (string.IsNullOrEmpty(CargoFunc) || CargoFunc.Length < 3)
                        result = "O Cargo está em branco!";
                }
                //if (columnName == "EmailFunc")
                //{
                //    if (string.IsNullOrEmpty(EmailFunc) || EmailFunc.Length < 3)
                //        result = "O Email está em branco !";
                //}
                if (columnName == "LogradouroFunc")
                {
                    if (string.IsNullOrEmpty(LogradouroFunc) || LogradouroFunc.Length < 3)
                        result = "O Endereço está em Branco !";
                }
                if (columnName == "BairroFunc")
                {
                    if (string.IsNullOrEmpty(BairroFunc) || BairroFunc.Length < 3)
                        result = "O Bairro está em branco !";
                }
                if (columnName == "CidadeFunc")
                {
                    if (string.IsNullOrEmpty(CidadeFunc) || CidadeFunc.Length < 3)
                        result = "A Cidade esta em Branco !";
                }
                if (columnName == "TelefoneFunc")
                {
                    if (string.IsNullOrEmpty(TelefoneFunc) || TelefoneFunc.Length < 3)
                        result = "O telefone está em branco !";
                }
                if (columnName == "EstadoFunc")
                {
                    if (string.IsNullOrEmpty(EstadoFunc) || EstadoFunc.Length < 3)
                        result = "O estado está em branco !";
                }
                return result;
            }
        }
    }
}
