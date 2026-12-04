using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PanificaSoft.View
{
    public class ValidacaoFornecedor:IDataErrorInfo
    {
        public string razaoSocial { get; set; }
        public string cnpj { get; set; }
        public string representante { get; set; }
        public string email { get; set; }
        public string logradouro { get; set; }
        public string bairro { get; set; }
        public string cidade { get; set; }
        public string telefone { get; set; }

        public string estado { get; set; }

        public string Error
        {
            get { throw new NotImplementedException(); }
        }

        public string this[string columnName]
        {
            get
            {
                string result = null;
                if (columnName == "razaoSocial")
                {
                    if (string.IsNullOrEmpty(razaoSocial) || razaoSocial.Length < 3)
                        result = "A Razão Social  Está em branco !";
                }
                if (columnName == "cnpj")
                {
                    if (string.IsNullOrEmpty(cnpj) || cnpj.Length < 3)
                        result = "O Cnpj está em branco !";
                }
                if (columnName == "representante")
                {
                    if (string.IsNullOrEmpty(representante) || representante.Length < 3)
                        result = "O Representante está em branco !";
                }

                if (columnName == "email")
                {
                    if (string.IsNullOrEmpty(email) || email.Length < 3)
                        result = "O Email está em branco!";
                }
                if (columnName == "logradouro")
                {
                    if (string.IsNullOrEmpty(logradouro) || logradouro.Length < 3)
                        result = "O Endereço está em branco !";
                }
                
                if (columnName == "bairro")
                {
                    if (string.IsNullOrEmpty(bairro) || bairro.Length < 3)
                        result = "O Bairro está em branco !";
                }
                if (columnName == "cidade")
                {
                    if (string.IsNullOrEmpty(cidade) || cidade.Length < 3)
                        result = "A Cidade esta em Branco !";
                }
                if (columnName == "telefone")
                {
                    if (string.IsNullOrEmpty(telefone) ||telefone.Length < 3)
                        result = "O telefone está em branco !";
                }
                if (columnName == "estado")
                {
                    if (string.IsNullOrEmpty(estado) || estado.Length < 3)
                        result = "O estado está em branco !";
                }
                return result;
            }
        }
    }
}
