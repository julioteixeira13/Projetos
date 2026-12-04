using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data.Entity;
using System.Data.Entity.Infrastructure;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.Entity.Core.Objects;

namespace PanificaSoft.Dados
{
    public class RegistroEntradaRepositorio
    {

        PanificaEntities contexto;
        public RegistroEntradaRepositorio()
        {
            contexto = new PanificaEntities();
        }
        //public int Incluir(RegistroEntradaItem Entidade)
        //{
        //    try
        //    {
        //        contexto.RegistroEntradaItem.Add(Entidade);
        //        contexto.SaveChanges();
        //        return Entidade.IDRegistroEntrada;
        //    }
        //    catch (System.Data.Entity.Validation.DbEntityValidationException dbEx)
        //    {
        //        Exception raise = dbEx;
        //        foreach (var validationErrors in dbEx.EntityValidationErrors)
        //        {
        //            foreach (var validationError in validationErrors.ValidationErrors)
        //            {
        //                string message = string.Format("{0}:{1}",
        //                    validationErrors.Entry.Entity.ToString(),
        //                    validationError.ErrorMessage);
        //                // raise a new exception nesting  
        //                // the current instance as InnerException  
        //                raise = new InvalidOperationException(message, raise);
        //            }
        //        }
        //        throw raise;
        //    }

        //}
        public int Incluir(RegistroEntrada Entidade)
        {
            try
            {
                contexto.RegistroEntrada.Add(Entidade);
                contexto.SaveChanges();
                return Entidade.IDRegistroEntrada;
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
        public void IncluirItem(RegistroEntradaItem Entidade)
        {
            try
            {
                contexto.RegistroEntradaItem.Add(Entidade);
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

        public void FinalizarEntrada(RegistroEntrada Entidade)
        {
            bool alterar = false;
            do
            {
                try
                {
                    RegistroEntrada registro = contexto.RegistroEntrada.First(x => x.IDRegistroEntrada == Entidade.IDRegistroEntrada);
                    registro.IDRegistroEntrada = Entidade.IDRegistroEntrada;
                    registro.DataEntrada = Entidade.DataEntrada;
                    registro.IDUsuario = Entidade.IDUsuario;
                    registro.IDFornecedor = Entidade.IDFornecedor;
                    registro.EstornoEntrada = Entidade.EstornoEntrada;
                    registro.SituacaoEntrada = Entidade.SituacaoEntrada;

                    contexto.Entry(registro).State = EntityState.Modified;
                    contexto.SaveChanges();
                    alterar = true;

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

                        Console.WriteLine("The record id of conflict row is " + ((RegistroEntrada)entity.Entity).IDRegistroEntrada);

                    }

                }

            }
            while (!alterar);
        }
        public void DesativarEntrada(RegistroEntrada Entidade)
        {
            bool alterar = false;
            do
            {
                try
                {
                    RegistroEntrada registro = contexto.RegistroEntrada.First(x => x.IDRegistroEntrada == Entidade.IDRegistroEntrada);
                    registro.IDRegistroEntrada = Entidade.IDRegistroEntrada;
                    registro.DataEntrada = Entidade.DataEntrada;
                    registro.IDUsuario = Entidade.IDUsuario;
                    registro.IDFornecedor = Entidade.IDFornecedor;
                    registro.EstornoEntrada = Entidade.EstornoEntrada;
                    //registro.SituacaoEntrada = Entidade.SituacaoEntrada;

                    contexto.Entry(registro).State = EntityState.Modified;
                    contexto.SaveChanges();
                    alterar = true;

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

                        Console.WriteLine("The record id of conflict row is " + ((RegistroEntrada)entity.Entity).IDRegistroEntrada);

                    }

                }

            }
            while (!alterar);
        }

        public void ExcluirItem(int Id)
        {
            RegistroEntradaItem registroItem = contexto.RegistroEntradaItem.First(x => x.IDRegistroEntradaItem == Id);
            //registroEntrada.RegistroEntradaItem.ToList().ForEach(x => contexto.RegistroEntrada.Remove(x));
            contexto.RegistroEntradaItem.Remove(registroItem);
            contexto.SaveChanges();

        }
        public List< RegistroEntradaItem> BuscarCodigoRollbackEstoque(int id)
        {
            contexto.Configuration.ProxyCreationEnabled = false;
            contexto.Configuration.LazyLoadingEnabled = false;
            var res = from p in contexto.RegistroEntradaItem where p.IDRegistroEntrada == id select p;
            var retorno = res.ToList();
            return retorno;
        }
        public List<View_EntradaProdutoItem> ListarTodos()
        {
            try
            {
                contexto.Configuration.LazyLoadingEnabled = false;
                return contexto.View_EntradaProdutoItem.ToList();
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
            return contexto.View_EntradaProdutoItem.ToList();
        }

        public RegistroEntrada ListaPorCodigo(int id)
        {
            return contexto.RegistroEntrada.First(x => x.IDRegistroEntrada == id);
        }
       
        public int CarregaCodigo()
        {
            contexto.Configuration.ProxyCreationEnabled = false;
            int retornaCodigo = Convert.ToInt32(contexto.Database.SqlQuery<decimal>("Select IDENT_CURRENT('RegistroEntrada')", new object[0]).FirstOrDefault());
            int contagem = contexto.RegistroEntrada.Count();
            if (contagem == 0)
            {
                return retornaCodigo;
            }
            else
            {
                return retornaCodigo + 1;
            }
        }
       
        public  List<View_EntradaProdutoItem> selecionaItensRegistroEntrada(int codigoRegistroEntrada)
        {
            try
            {
                contexto.Configuration.ProxyCreationEnabled = false;
                contexto.Configuration.LazyLoadingEnabled = false;
                var res = from p in contexto.View_EntradaProdutoItem where p.IDRegistroEntrada == codigoRegistroEntrada orderby p.IDRegistroEntradaItem select p;
                var retorno = res.ToList();
                return retorno;
            }


            catch (Exception)
            {

                throw;
            }
        }
        public bool VerificarEntradaFinalizada(bool situacao)
        {
            if(situacao==true)
            {
              contexto.RegistroEntrada.Where(x => x.SituacaoEntrada ==situacao).ToList();
              return true;
                
            }
            return false;
        }

        public List<View_RegistroEntrada> PesquisarEntradaProdutoPorNome(string Nome)
        {
            contexto.Configuration.ProxyCreationEnabled = false;

            var res = from p in contexto.View_RegistroEntrada select p;
            if (Nome.Trim() != "")
            {
                res = res.Where(p => p.Login.StartsWith(Nome));
            }
            return res.ToList();
        }
        public List<View_RegistroEntrada> PesquisarEntradaProdutoPorCodigo(int codigo)
        {
            contexto.Configuration.ProxyCreationEnabled = false;

            var res = from p in contexto.View_RegistroEntrada select p;
            if (codigo != 0)
            {
                res = res.Where(p => p.IDRegistroEntrada.Equals(codigo));
            }
            return res.ToList();
        }
        public List<View_RegistroEntrada> PesquisarEntradaProdutoEstornado(DateTime dataInicial, DateTime dataFinal)
        {
            return contexto.View_RegistroEntrada.Where(x =>x.DataEntrada>=dataInicial && x.DataEntrada<=dataFinal && x.EstornoEntrada == true).ToList();
        }
        public List<View_RegistroEntrada> PesquisarEntradaProdutoFinalizada(DateTime dataInicial, DateTime dataFinal)
        {
            return contexto.View_RegistroEntrada.Where(x =>x.DataEntrada>=dataInicial && x.DataEntrada<=dataFinal && x.SituacaoEntrada == true || x.EstornoEntrada==false).ToList();
        }
        public List<View_RegistroEntrada> PesquisarTodasEntradaProduto(DateTime dataInicial,DateTime dataFinal)
        {
            return contexto.View_RegistroEntrada.Where(x=>x.DataEntrada>=dataInicial && x.DataEntrada<=dataFinal).ToList();
        }

        //REPOSITÓRIOS para os relatorios de entrada de produtos

       
        public List<View_RelatorioEntradaProduto> RelatorioEstradaDataFornecedor(DateTime dataInicial, DateTime dataFinal, string raazaoSocial)
        {
            contexto.Configuration.ProxyCreationEnabled = false;
            return contexto.View_RelatorioEntradaProduto.
                Where(x => x.DataEntrada >= dataInicial && x.DataEntrada <= dataFinal && x.RazaoSocial==raazaoSocial ).ToList();
        }
        public List<View_RelatorioEntradaProduto> RelatorioEntradaData(DateTime dataInicial, DateTime dataFinal)
        {
            contexto.Configuration.ProxyCreationEnabled = false;
            List<View_RelatorioEntradaProduto> listaRelatorioEntradaProduto = contexto.View_RelatorioEntradaProduto.Where(x => x.DataEntrada >= dataInicial &&
                  x.DataEntrada <= dataFinal).ToList();
            return listaRelatorioEntradaProduto;

        
        }
        public List<View_RelatorioEntradaProduto> RelatorioEntradaEstornada(DateTime dataInicial, DateTime dataFinal)
        {
            contexto.Configuration.ProxyCreationEnabled = false;
            List<View_RelatorioEntradaProduto> listaRelatorioEntradaEstornada = contexto.View_RelatorioEntradaProduto.Where(x => x.DataEntrada >= dataInicial &&
                  x.DataEntrada <= dataFinal && x.EstornoEntrada==true).ToList();
            return listaRelatorioEntradaEstornada;

        }
        public List<View_RelatorioEntradaProduto> RelatorioEntradaEmAberto(DateTime dataInicial, DateTime dataFinal)
        {
            contexto.Configuration.ProxyCreationEnabled = false;
            List<View_RelatorioEntradaProduto> listaRelatorioEntradaEmAberto = contexto.View_RelatorioEntradaProduto.Where(x => x.DataEntrada >= dataInicial &&
                  x.DataEntrada <= dataFinal && x.SituacaoEntrada==false).ToList();
            return listaRelatorioEntradaEmAberto;

        }
       
    }
}
