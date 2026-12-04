using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Data.Entity.Infrastructure;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PanificaSoft.Dados
{
    public class OrdemServicoRepositorio
    {
        PanificaEntities contexto;
        public OrdemServicoRepositorio()
        {
            contexto = new PanificaEntities();
        }
        public int IncluirOS(OrdemServico Entidade)
        {
            try
            {
                contexto.OrdemServico.Add(Entidade);
                contexto.SaveChanges();
                return Entidade.IDOrdemServico;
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
        public void IncluirItem(OrdemServicoItem Entidade)
        {
            try
            {
                contexto.OrdemServicoItem.Add(Entidade);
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
            catch (Exception ex)
            {
                IEnumerable<DbEntityEntry> Entries = ((DbUpdateException)ex).Entries;
                foreach (DbEntityEntry entity in Entries)
                {
                    Console.WriteLine("The record id of conflict row is " + ((OrdemServicoItem)entity.Entity).IDEquipamento);
                }
            }
        }

        public void FinalizarOS(OrdemServico Entidade)
        {
            try
            {
                OrdemServico Ordem = contexto.OrdemServico.First(x => x.IDOrdemServico == Entidade.IDOrdemServico);
                Ordem.IDOrdemServico = Entidade.IDOrdemServico;
                Ordem.DataOS = Entidade.DataOS;
                Ordem.IDUsuario = Entidade.IDUsuario;
                Ordem.IDPrestadorServico = Entidade.IDPrestadorServico;
                Ordem.EstornoOS = Entidade.EstornoOS;
                Ordem.SituacaoOS = Entidade.SituacaoOS;

                contexto.Entry(Ordem).State = EntityState.Modified;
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
        public void DesativarOS(OrdemServico Entidade)
        {
            try
            {
                OrdemServico Ordem = contexto.OrdemServico.First(x => x.IDOrdemServico == Entidade.IDOrdemServico);
                Ordem.IDOrdemServico = Entidade.IDOrdemServico;
                Ordem.DataOS = Entidade.DataOS;
                Ordem.IDUsuario = Entidade.IDUsuario;
                Ordem.IDPrestadorServico = Entidade.IDPrestadorServico;
                Ordem.EstornoOS = Entidade.EstornoOS;
                //Ordem.SituacaoSaida = Entidade.SituacaoSaida;

                contexto.Entry(Ordem).State = EntityState.Modified;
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

        public void ExcluirItem(int Id)
        {
            OrdemServicoItem OrdemItem = contexto.OrdemServicoItem.First(x => x.IDEquipamento == Id);
            contexto.OrdemServicoItem.Remove(OrdemItem);
            contexto.SaveChanges();

        }
        //public List<OrdemServicoItem> BuscarCodigoRollbackEstoque(int id)
        //{
        //    contexto.Configuration.ProxyCreationEnabled = false;
        //    contexto.Configuration.LazyLoadingEnabled = false;
        //    var res = from p in contexto.OrdemServicoItem where p.IDOrdemServico == id select p;
        //    var retorno = res.ToList();
        //    return retorno;
        //}
        public List<View_OrdemServicoItem> ListarTodos()
        {
            try
            {
                contexto.Configuration.LazyLoadingEnabled = false;
                return contexto.View_OrdemServicoItem.ToList();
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

        public OrdemServico ListaPorCodigo(int id)
        {
            return contexto.OrdemServico.First(x => x.IDOrdemServico == id);
        }
        public int CarregaCodigo()
        {
            contexto.Configuration.ProxyCreationEnabled = false;
            int retornaCodigo = Convert.ToInt32(contexto.Database.SqlQuery<decimal>("Select IDENT_CURRENT('OrdemServico')", new object[0]).FirstOrDefault());
            int contagem = contexto.OrdemServico.Count();
            if (contagem == 0)
            {
                return retornaCodigo;
            }
            else
            {
                return retornaCodigo + 1;
            }
        }

        public List<View_OrdemServicoItem> selecionaItensOrdemServico(int codigoOrdemSaida)
        {
            try
            {
                contexto.Configuration.ProxyCreationEnabled = false;
                contexto.Configuration.LazyLoadingEnabled = false;
                var res = from p in contexto.View_OrdemServicoItem where p.IDOrdemServico == codigoOrdemSaida orderby p.IDOrdemServico select p;
                var retorno = res.ToList();
                return retorno;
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
        public bool VerificarOrdemServicoFinalizada(bool situacao)
        {
            if (situacao == true)
            {
                contexto.OrdemServico.Where(x => x.SituacaoOS == situacao).ToList();
                return true;

            }
            return false;
        }
        public List<View_OrdemServico> PesquisarOrdemServicoPorNome(string Nome)
        {
            contexto.Configuration.ProxyCreationEnabled = false;

            var res = from p in contexto.View_OrdemServico select p;
            if (Nome.Trim() != "")
            {
                res = res.Where(p => p.Defeito.StartsWith(Nome));
            }
            return res.ToList();
        }
        public List<View_OrdemServico> PesquisarOrdemServicoPorCodigo(int codigo)
        {
            contexto.Configuration.ProxyCreationEnabled = false;

            var res = from p in contexto.View_OrdemServico select p;
            if (codigo != 0)
            {
                res = res.Where(p => p.IDOrdemServico.Equals(codigo));
            }
            return res.ToList();
        }
        public List<View_OrdemServico> PesquisarOrdemServicoAtivo(DateTime dataInicial, DateTime dataFinal)
        {
            return contexto.View_OrdemServico.Where(x => x.DataOS >= dataInicial && x.DataOS <= dataFinal && x.EstornoOS == true).ToList();
        }
        public List<View_OrdemServico> PesquisarOrdemServicoFinalizada(DateTime dataInicial, DateTime dataFinal)
        {
            return contexto.View_OrdemServico.Where(x => x.DataOS >= dataInicial && x.DataOS <= dataFinal && x.SituacaoOS == true || x.EstornoOS == false).ToList();
        }
        public List<View_OrdemServico> PesquisarTodasOrdemServico(DateTime dataInicial, DateTime dataFinal)
        {
            return contexto.View_OrdemServico.Where(x => x.DataOS >= dataInicial && x.DataOS <= dataFinal).ToList();
        }
        //REPOSITÓRIOS para os relatorios de ORDEM SERVIÇO

        public List<View_RelatorioOrdemServico> RelatorioOrdemServicoEquipamento(DateTime dataInicial, DateTime dataFinal, string equipamento)
        {
            contexto.Configuration.ProxyCreationEnabled = false;
            return contexto.View_RelatorioOrdemServico.
                Where(x => x.DataOS >= dataInicial && x.DataOS <= dataFinal && x.NomeEquipamento == equipamento).ToList();
        }
        public List<View_RelatorioOrdemServico> RelatorioOrdemServicoData(DateTime dataInicial, DateTime dataFinal)
        {
            contexto.Configuration.ProxyCreationEnabled = false;
          return  contexto.View_RelatorioOrdemServico.Where(x => x.DataOS >= dataInicial &&
                  x.DataOS <= dataFinal).ToList();
          
        }
        public List<View_RelatorioOrdemServico> RelatorioOrdemServicoEstornada(DateTime dataInicial, DateTime dataFinal)
        {
            contexto.Configuration.ProxyCreationEnabled = false;
           return  contexto.View_RelatorioOrdemServico.Where(x => x.DataOS >= dataInicial &&
                  x.DataOS <= dataFinal && x.EstornoOS == true).ToList();
           

        }
        public List<View_RelatorioOrdemServico> RelatorioOrdemServicoEmAberto(DateTime dataInicial, DateTime dataFinal)
        {
            contexto.Configuration.ProxyCreationEnabled = false;
          return contexto.View_RelatorioOrdemServico.Where(x => x.DataOS >= dataInicial &&
                  x.DataOS <= dataFinal && x.SituacaoOS == false).ToList();

        }
    }
}
