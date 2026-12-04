using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;

namespace PanificaSoft.View 
{
   public  class ValidacaoPropriedade : IDataErrorInfo
{
   
    public string Descricao { get; set; }
    //public string CodBarras { get; set; }
    public string MarcaProd { get; set; }
    public string FabricanteProd { get; set; }
    public string PrecoComprado { get; set; }
    public string UnidadeMedidaProd { get; set; }
    public string CategoriaProd { get; set; }
    public string estoqueMinimo { get; set; }

    public string Error
    {
        get { throw new NotImplementedException(); }
    }

    public string this[string columnName]
    {
        get 
        {
            string result = null;
            if (columnName == "Descricao")
            {
                if (string.IsNullOrEmpty(Descricao) || Descricao.Length < 3)
                    result = "A Descrição  está em branco !";
            }
            //if (columnName == "CodBarras")
            //{
            //    if (string.IsNullOrEmpty(CodBarras) || CodBarras.Length < 3)
            //        result = "O Código de Barras está em branco !";
            //}
            if (columnName == "MarcaProd")
            {
                if (string.IsNullOrEmpty(MarcaProd) || MarcaProd.Length < 3)
                    result = "O Código de Barras está em branco !";
            }
            if (columnName == "PrecoComprado")
            {
                if (string.IsNullOrEmpty(PrecoComprado) || PrecoComprado.Length < 3)
                    result = "Preco de compra está em branco !";
            }
            if (columnName == "UnidadeMedidaProd")
            {
                if (string.IsNullOrEmpty(UnidadeMedidaProd) || UnidadeMedidaProd.Length < 3)
                    result = "Unidade de Medida está em branco !";
            }
            if (columnName == "CategoriaProd")
            {
                if (string.IsNullOrEmpty(CategoriaProd) || CategoriaProd.Length < 3)
                    result = " Categoria está em branco !";
            }
            if (columnName == "estoqueMinimo")
            {
                if (string.IsNullOrEmpty(estoqueMinimo) )
                    result = " O Estoque Minímo está em branco !";
            }
            //if (columnName == "Salario")
            //{
            //    if (Salario <= 1000 || Salario >= 50000)
            //        result = "O Campo Está Vazio,Entre com um Valor Válido";
            //}
            return result;
        }
    }
}
}
