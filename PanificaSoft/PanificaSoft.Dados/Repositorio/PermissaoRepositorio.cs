using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Data.Entity.Core.Objects;
using System.Data.Entity.Infrastructure;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PanificaSoft.Dados
{
    public class PermissaoRepositorio
    {
        PanificaEntities contexto;
        public PermissaoRepositorio()
        {
            contexto = new PanificaEntities();
        }
        public int Incluir(PermissaoUsuario Entidade)
        {

            try
            {
                contexto.PermissaoUsuario.Add(Entidade);
                contexto.SaveChanges();

                return Entidade.IDUsuario;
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

        public void Alterar(PermissaoUsuario Entidade)
        {
            bool alterar = false;
            do
            {
                try
                {
                    var nomePerfil= contexto.PermissaoUsuario.Include("Perfil").First(x => x.IDUsuario == Entidade.IDUsuario);
                    PermissaoUsuario permissao = contexto.PermissaoUsuario.First(x => x.IDUsuario == Entidade.IDUsuario );
                    permissao.IDUsuario = Entidade.IDUsuario;
                    permissao.IDPerfil = Entidade.IDPerfil;
                    permissao.DataPermissao = Entidade.DataPermissao;
                    permissao.Incluir = Entidade.Incluir;
                    permissao.Alterar = Entidade.Alterar;
                    permissao.Excluir = Entidade.Excluir;
                    permissao.Consultar = Entidade.Consultar;
                    //contexto.Entry(permissao).State = EntityState.Modified;
                    contexto.SaveChanges();
                    alterar = true;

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
                catch (System.Data.Entity.Infrastructure.DbUpdateConcurrencyException e)
                {
                    Console.WriteLine(e.Message);

                    foreach (var entry in e.Entries)
                    {

                        switch (entry.State)
                        {
                            case EntityState.Deleted:
                                //deleted on dados, modified in func
                                entry.Reload();
                                entry.State = EntityState.Deleted;
                                break;
                            case EntityState.Modified:
                                DbPropertyValues currentValues = entry.CurrentValues.Clone();
                                entry.Reload();
                                if (entry.State == EntityState.Detached)
                                {
                                    //modificado dados, deleted o func
                                    contexto.Set(ObjectContext.GetObjectType(entry.Entity.GetType())).Add(entry.Entity);
                                }

                                else
                                //Modified dados, Modified func
                                {
                                    entry.Reload();
                                    entry.CurrentValues.SetValues(currentValues);

                                }
                                break;
                            default:

                                entry.Reload();
                                break;
                        }
                    }
                }
                catch (Exception ex)
                {

                    IEnumerable<DbEntityEntry> Entries = ((DbUpdateException)ex).Entries;

                    foreach (DbEntityEntry entity in Entries)
                    {

                        Console.WriteLine("The record id of conflict row is " + ((PermissaoUsuario)entity.Entity).IDUsuario);

                    }

                }

            }
            while (!alterar);
        }

        public void Excluir(int Codigo)
        {
        //    PermissaoUsuario permissao= contexto.PermissaoUsuario.Find(Codigo);
        //    contexto.PermissaoUsuario.Remove(permissao);
        //    contexto.SaveChanges();

            PermissaoUsuario permissao = contexto.PermissaoUsuario.First(x => x.IDUsuario == Codigo);
            contexto.PermissaoUsuario.Remove(permissao);
            contexto.SaveChanges();

        }

        public List<PermissaoUsuario> ListarTodos()
        {
            try
            {
                contexto.Configuration.LazyLoadingEnabled = false;
                return contexto.PermissaoUsuario.ToList();
            }
            catch (System.Data.Entity.Validation.DbEntityValidationException validationException)
            {
                foreach (var error in validationException.EntityValidationErrors)
                {
                    var entry = error.Entry;
                    foreach (var err in error.ValidationErrors)
                    {
                        Debug.WriteLine(err.PropertyName + " " + err.ErrorMessage);
                    }
                }
            }
            catch (DbUpdateConcurrencyException concurrencyException)
            {
                //assume just one
                var dbEntityEntry = concurrencyException.Entries.First();
                //store wins
                dbEntityEntry.Reload();
                //OR client wins
                var dbPropertyValues = dbEntityEntry.GetDatabaseValues();
                dbEntityEntry.OriginalValues.SetValues(dbPropertyValues); //orig = db
            }
            catch (DbUpdateException updateException)
            {
                //often in innerException
                if (updateException.InnerException != null)
                    Debug.WriteLine(updateException.InnerException.Message);
                //which exceptions does it relate to
                foreach (var entry in updateException.Entries)
                {
                    Debug.WriteLine(entry.Entity);
                }
            }
            return contexto.PermissaoUsuario.ToList();
        }

        public PermissaoUsuario ListaPorCodigo(int id)
        {
            return contexto.PermissaoUsuario.First(x => x.IDUsuario == id);
        }
        public int CarregaCodigo()
        {
            contexto.Configuration.ProxyCreationEnabled = false;
            int retornaCodigo = Convert.ToInt32(contexto.Database.SqlQuery<decimal>("Select IDENT_CURRENT('PermissaoUsuario')", new object[0]).FirstOrDefault());
            int contagem = contexto.PermissaoUsuario.Count();
            if (contagem == 0)
            {
                return retornaCodigo;
            }
            else
            {
                return retornaCodigo + 1;
            }
        }
        public List<PermissaoUsuario> VerificarDuplicidade(int Id)
        {
            contexto.Configuration.ProxyCreationEnabled = false;

            var res = from p in contexto.PermissaoUsuario select p;
            if (Id != 0)
            {
                res = res.Where(p => p.IDUsuario.Equals(Id));
            }
            return res.ToList();
        }
        public List<View_Permissao> PesquisarPermissaoPorNome(string Nome)
        {
            contexto.Configuration.ProxyCreationEnabled = false;

            var res = from p in contexto.View_Permissao select p;
            if (Nome.Trim() != "")
            {
                res = res.Where(p => p.Login.StartsWith(Nome));
            }
            return res.ToList();
        }
        public List<View_Permissao> PesquisarPermissaoPorCodigo(int codigo)
        {
            contexto.Configuration.ProxyCreationEnabled = false;

            var res = from p in contexto.View_Permissao select p;
            if (codigo != 0)
            {
                res = res.Where(p => p.IDUsuario.Equals(codigo));
            }
            return res.ToList();
        }
        //public List<View_Permissao> PesquisarPermissaoAtivo()
        //{
        //    return contexto.View_Funcionario.Where(x => x.AtivoFuncionario == true).ToList();
        //}
        public List<View_Permissao> PesquisarTodasPermissao()
        {
            return contexto.View_Permissao.ToList();
        }

        public void Dispose()
        {
            contexto.Dispose();
        }
    }
}
