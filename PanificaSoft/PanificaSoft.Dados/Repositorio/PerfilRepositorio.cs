using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Data.Entity.Infrastructure;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PanificaSoft.Dados
{
    public class PerfilRepositorio
    {
        PanificaEntities contexto;
        public PerfilRepositorio()
        {
            contexto = new PanificaEntities();
        }
        public int Incluir(Perfil Entidade)
        {
            try
            {
                contexto.Perfil.Add(Entidade);
                contexto.SaveChanges();
                return Entidade.IDPerfil;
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

        public void Alterar(Perfil Entidade)
        {
            try
            {
                var perfil = contexto.Perfil.First(c => c.IDPerfil == Entidade.IDPerfil);
                perfil.IDPerfil = Entidade.IDPerfil;
                perfil.NomePerfil = Entidade.NomePerfil;
                perfil.DataPerfil = Entidade.DataPerfil;
                perfil.AtivoPerfil = Entidade.AtivoPerfil;
              
                contexto.Entry(perfil).State = EntityState.Modified;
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

        public void Excluir(int Id)
        {
            Perfil perfil = contexto.Perfil.Find(Id);
            //fornecedor.DadosFornecedor.ToList().ForEach(x => contexto.DadosFornecedor.Remove(x));
            contexto.Perfil.Remove(perfil);
            contexto.SaveChanges();

        }

        public List<Perfil> ListarTodos()
        {
            return contexto.Perfil.ToList();
        }

        public Perfil ListaPorCodigo(int id)
        {
            return contexto.Perfil.First(x => x.IDPerfil == id);
        }
        public int CarregaCodigo()
        {
            contexto.Configuration.ProxyCreationEnabled = false;
            int retornaCodigo = Convert.ToInt32(contexto.Database.SqlQuery<decimal>("Select IDENT_CURRENT('Perfil')", new object[0]).FirstOrDefault());
            int contagem = contexto.Perfil.Count();
            if (contagem == 0)
            {
                return retornaCodigo;
            }
            else
            {
                return retornaCodigo + 1;
            }
        }
        public List<Perfil> VerificarDuplicidade(string descricao)
        {
            contexto.Configuration.ProxyCreationEnabled = false;

            var res = from p in contexto.Perfil select p;
            if (descricao.Trim() != "")
            {
                res = res.Where(p => p.NomePerfil.Equals(descricao));
            }
            return res.ToList();
        }
        public void Commit()
        {
            contexto.SaveChanges();
        }

        public void Dispose()
        {
            contexto.Dispose();
        }
    }
}
