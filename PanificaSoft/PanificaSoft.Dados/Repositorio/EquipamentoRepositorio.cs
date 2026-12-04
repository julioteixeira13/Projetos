using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Data.Entity.Infrastructure;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PanificaSoft.Dados
{
   public  class EquipamentoRepositorio
    {
       PanificaEntities contexto;
       public EquipamentoRepositorio()
       {
           contexto = new PanificaEntities();
       }
       public int Incluir(Equipamento Entidade)
       {
           try
           {
               contexto.Equipamento.Add(Entidade);
               contexto.SaveChanges();
               return Entidade.IDEquipamento;
           }
           catch (System.Data.Entity.Validation.DbEntityValidationException dbEx)
           {
               Exception raise = dbEx;
               foreach (var validationErrors in dbEx.EntityValidationErrors)
               {
                   foreach (var validationError in validationErrors.ValidationErrors)
                   {
                       string message = string.Format("{0}:{1}",
                           validationErrors.Entry.Entity.ToString(),
                           validationError.ErrorMessage);
                       // raise a new exception nesting  
                       // the current instance as InnerException  
                       raise = new InvalidOperationException(message, raise);
                   }
               }
               throw raise;
           }

       }

       public void Alterar(Equipamento Entidade)
       {
           try
           {
               var equipamento = contexto.Equipamento.First(c => c.IDEquipamento == Entidade.IDEquipamento);
               equipamento.IDEquipamento = Entidade.IDEquipamento;
               equipamento.NomeEquipamento = Entidade.NomeEquipamento;
               equipamento.MarcaEquipamento = Entidade.MarcaEquipamento;
               equipamento.DataCadastroEquipamento = Entidade.DataCadastroEquipamento;
               equipamento.DataAquisicao = Entidade.DataAquisicao;
               equipamento.NumeroSerie = Entidade.NumeroSerie;
               equipamento.Observacao = Entidade.Observacao;
               equipamento.AtivoEquipamento = Entidade.AtivoEquipamento;

               contexto.Entry(equipamento).State = EntityState.Modified;
               contexto.SaveChanges();

           }
           catch (System.Data.Entity.Validation.DbEntityValidationException dbEx)
           {
               Exception raise = dbEx;
               foreach (var validationErrors in dbEx.EntityValidationErrors)
               {
                   foreach (var validationError in validationErrors.ValidationErrors)
                   {
                       string message = string.Format("{0}:{1}",
                           validationErrors.Entry.Entity.ToString(),
                           validationError.ErrorMessage);
                       // raise a new exception nesting  
                       // the current instance as InnerException  
                       raise = new InvalidOperationException(message, raise);
                   }
               }
               throw raise;
           }
       }

       public List<Equipamento> ListarTodos()
       {
           return contexto.Equipamento.ToList();
       }

       public Equipamento ListaPorCodigo(int id)
       {
           return contexto.Equipamento.First(x => x.IDEquipamento == id);
       }
       public int CarregaCodigo()
       {
           contexto.Configuration.ProxyCreationEnabled = false;
           int retornaCodigo = Convert.ToInt32(contexto.Database.SqlQuery<decimal>("Select IDENT_CURRENT('Equipamento')", new object[0]).FirstOrDefault());
           int contagem = contexto.Equipamento.Count();
           if (contagem == 0)
           {
               return retornaCodigo;
           }
           else
           {
               return retornaCodigo + 1;
           }
       }
       public List<Equipamento> VerificarDuplicidade(string numeroSerie)
       {
           contexto.Configuration.ProxyCreationEnabled = false;

           var res = from p in contexto.Equipamento select p;
           if (numeroSerie.Trim() != "")
           {
               res = res.Where(p => p.NumeroSerie.Equals(numeroSerie));
           }
           return res.ToList();
       }
       public List<Equipamento> PesquisarEquipamentoPorNome(string Nome)
       {
           contexto.Configuration.ProxyCreationEnabled = false;

           var res = from p in contexto.Equipamento select p;
           if (Nome.Trim() != "")
           {
               res = res.Where(p => p.NomeEquipamento.StartsWith(Nome));
           }
           return res.ToList();
       }
       public List<Equipamento> PesquisarEquipamentoPorCodigo(int codigo)
       {
           contexto.Configuration.ProxyCreationEnabled = false;

           var res = from p in contexto.Equipamento select p;
           if (codigo != 0)
           {
               res = res.Where(p => p.IDEquipamento.Equals(codigo));
           }
           return res.ToList();
       }
       public List<Equipamento> PesquisarEquipamentoAtivo()
       {
           return contexto.Equipamento.Where(x => x.AtivoEquipamento == true).ToList();
       }


       //public void Excluir(int Id)
       //{
       //    Equipamento equipamento = contexto.Equipamento.Find(Id);
       //    //fornecedor.DadosFornecedor.ToList().ForEach(x => contexto.DadosFornecedor.Remove(x));
       //    contexto.Equipamento.Remove(equipamento);
       //    contexto.SaveChanges();

       //}

    }
}
