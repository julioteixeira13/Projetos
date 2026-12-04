using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Data.Entity.Infrastructure;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PanificaSoft.Dados
{
    public  class CategoriaRepositorio
    {
        PanificaEntities contexto;
        public CategoriaRepositorio()
        {
            contexto = new PanificaEntities();
        }
        public int Incluir(Categoria Entidade)
        {
            try
            {
                contexto.Categoria.Add(Entidade);
                contexto.SaveChanges();
                return Entidade.IDCategoria;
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

        public void Alterar(Categoria Entidade)
        {
            try
            {
                var categoria = contexto.Categoria.First(c => c.IDCategoria == Entidade.IDCategoria);
                categoria.IDCategoria = Entidade.IDCategoria;
                categoria.NomeCategoria = Entidade.NomeCategoria;
                categoria.DataCategoria = Entidade.DataCategoria;
                categoria.DataCategoria = Entidade.DataCategoria;
                categoria.AtivoCategoria = Entidade.AtivoCategoria;
                contexto.Entry(categoria).State = EntityState.Modified;
                contexto.SaveChanges();

            }
            catch (Exception ex)
            {

                IEnumerable<DbEntityEntry> Entries = ((DbUpdateException)ex).Entries;

                foreach (DbEntityEntry entity in Entries)
                {

                    Console.WriteLine("The record id of conflict row is " + ((Categoria)entity.Entity).IDCategoria);

                }

            }

        }

        public List<Categoria> ListarTodos()
        {
            return contexto.Categoria.ToList();
        }
        public List<Categoria> ListarTodasCategoriaAtivo()
        {
            return contexto.Categoria.Where(c => c.AtivoCategoria == true).ToList();
        }
        public Categoria ListaPorCodigo(int id)
        {
            return contexto.Categoria.First(x => x.IDCategoria == id);
        }
        public int CarregaCodigo()
        {
            contexto.Configuration.ProxyCreationEnabled = false;
            int retornaCodigo = Convert.ToInt32(contexto.Database.SqlQuery<decimal>("Select IDENT_CURRENT('Categoria')", new object[0]).FirstOrDefault());
            int contagem = contexto.Categoria.Count();
            if (contagem == 0)
            {
                return retornaCodigo;
            }
            else
            {
                return retornaCodigo + 1;
            }
        }
        public List<Categoria> VerificarDuplicidade(string Descricao)
        {
            contexto.Configuration.ProxyCreationEnabled = false;

            var res = from p in contexto.Categoria select p;
            if (Descricao.Trim() != "")
            {
                res = res.Where(p => p.NomeCategoria.Equals(Descricao));
            }
            return res.ToList();
        }
        public List<UnidadeMedida> ListarUnidadeMedida()
        {
            return contexto.UnidadeMedida.ToList();
        }
        //public void Excluir(int Id)
        //{
        //    Categoria categoria = contexto.Categoria.Find(Id);
        //    //fornecedor.DadosFornecedor.ToList().ForEach(x => contexto.DadosFornecedor.Remove(x));
        //    contexto.Categoria.Remove(categoria);
        //    contexto.SaveChanges();

        //}
      
    }
}
