using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PanificaSoft.View
{
    public class ValidacaoEquipamento:IDataErrorInfo
    {
        public string nomeEquipamento { get; set; }
        public string dataAquisicao { get; set; }
        public string marcaEquipamento { get; set; }
        public string numeroSerie { get; set; }

        public string Error
        {
            get { throw new NotImplementedException(); }
        }

        public string this[string columnName]
        {
            get
            {
                string result = null;
                if (columnName == "nomeEquipamento")
                {
                    if (string.IsNullOrEmpty(nomeEquipamento) || nomeEquipamento.Length < 3)
                        result = "O Nome do Equipamento  Está em branco !";
                }
                if (columnName == "dataAquisicao")
                {
                    if (string.IsNullOrEmpty(dataAquisicao) || dataAquisicao.Length < 3)
                        result = "A Data de Aquisição está em branco !";
                }
                if (columnName == "marcaEquipamento")
                {
                    if (string.IsNullOrEmpty(marcaEquipamento) || marcaEquipamento.Length < 3)
                        result = "A Marca do Equipamento está em branco !";
                }

                if (columnName == "numeroSerie")
                {
                    if (string.IsNullOrEmpty(numeroSerie) || numeroSerie.Length < 3)
                        result = "O Número de Série está em branco!";
                }              
                return result;
            }
        }

    }
}
