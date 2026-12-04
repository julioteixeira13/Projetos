using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PanificaSoft.Dados
{
    public class RegistroSaidaRepositorio
    {
        PanificaEntities contexto;
        public RegistroSaidaRepositorio()
        {
            contexto = new PanificaEntities();
        }
        public int IncluirRegistroSaida(RegistroSaida Entidade)
        {
            try
            {
                contexto.RegistroSaida.Add(Entidade);
                contexto.SaveChanges();
                return Entidade.IDRegistroSaida;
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
        public void IncluirItem(RegistroSaidaItem Entidade)
        {
            try
            {
                contexto.RegistroSaidaItem.Add(Entidade);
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

        public void FinalizarSaida(RegistroSaida Entidade)
        {
                try
                {
                    RegistroSaida registro = contexto.RegistroSaida.First(x => x.IDRegistroSaida == Entidade.IDRegistroSaida);
                    registro.IDRegistroSaida = Entidade.IDRegistroSaida;
                    registro.DataSaida = Entidade.DataSaida;
                    registro.IDUsuario = Entidade.IDUsuario;
                    registro.IDOperacao = Entidade.IDOperacao;
                    registro.EstornoSaida = Entidade.EstornoSaida;
                    registro.SituacaoSaida = Entidade.SituacaoSaida;

                    contexto.Entry(registro).State = EntityState.Modified;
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
        public void DesativarSaida(RegistroSaida Entidade)
        {
            try
            {
                RegistroSaida registro = contexto.RegistroSaida.First(x => x.IDRegistroSaida == Entidade.IDRegistroSaida);
                registro.IDRegistroSaida = Entidade.IDRegistroSaida;
                registro.DataSaida = Entidade.DataSaida;
                registro.IDUsuario = Entidade.IDUsuario;
                registro.IDOperacao = Entidade.IDOperacao;
                registro.EstornoSaida = Entidade.EstornoSaida;
                //registro.SituacaoSaida = Entidade.SituacaoSaida;

                contexto.Entry(registro).State = EntityState.Modified;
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
            RegistroSaidaItem registroItem = contexto.RegistroSaidaItem.First(x => x.IDRegistroSaidaItem == Id);
            contexto.RegistroSaidaItem.Remove(registroItem);
            contexto.SaveChanges();

        }
        public List<RegistroSaidaItem> BuscarCodigoRollbackEstoque(int id)
        {
            contexto.Configuration.ProxyCreationEnabled = false;
            contexto.Configuration.LazyLoadingEnabled = false;
            var res = from p in contexto.RegistroSaidaItem where p.IDRegistroSaida == id select p;
            var retorno = res.ToList();
            return retorno;
        }
        public List<View_SaidaProdutoItem> ListarTodos()
        {
            try
            {
                contexto.Configuration.LazyLoadingEnabled = false;
                return contexto.View_SaidaProdutoItem.ToList();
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

        public RegistroSaida ListaPorCodigo(int id)
        {
            return contexto.RegistroSaida.First(x => x.IDRegistroSaida == id);
        }
        public int CarregaCodigo()
        {
            contexto.Configuration.ProxyCreationEnabled = false;
            int retornaCodigo = Convert.ToInt32(contexto.Database.SqlQuery<decimal>("Select IDENT_CURRENT('RegistroSaida')", new object[0]).FirstOrDefault());
            int contagem = contexto.RegistroSaida.Count();
            if (contagem == 0)
            {
                return retornaCodigo;
            }
            else
            {
                return retornaCodigo + 1;
            }
        }

        public List<View_SaidaProdutoItem> selecionaItensRegistroSaida(int codigoRegistroSaida)
        {
            try
            {
                contexto.Configuration.ProxyCreationEnabled = false;
                contexto.Configuration.LazyLoadingEnabled = false;
                var res = from p in contexto.View_SaidaProdutoItem where p.IDRegistroSaida == codigoRegistroSaida orderby p.IDRegistroSaidaItem select p;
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
        public bool VerificarSaidaFinalizada(bool situacao)
        {
            if (situacao == true)
            {
                contexto.RegistroSaida.Where(x => x.SituacaoSaida == situacao).ToList();
                return true;

            }
            return false;
        }
        public List<View_RegistroSaida> PesquisarSaidaProdutoPorNome(string Nome)
        {
            contexto.Configuration.ProxyCreationEnabled = false;

            var res = from p in contexto.View_RegistroSaida select p;
            if (Nome.Trim() != "")
            {
                res = res.Where(p => p.Login.StartsWith(Nome));
            }
            return res.ToList();
        }
        public List<View_RegistroSaida> PesquisarSaidaProdutoPorCodigo(int codigo)
        {
            contexto.Configuration.ProxyCreationEnabled = false;

            var res = from p in contexto.View_RegistroSaida select p;
            if (codigo != 0)
            {
                res = res.Where(p => p.IDRegistroSaida.Equals(codigo));
            }
            return res.ToList();
        }
        public List<View_RegistroSaida> PesquisarSaidaProdutoEstornado(DateTime dataInicial, DateTime dataFinal)
        {
            return contexto.View_RegistroSaida.Where(x => x.DataSaida >= dataInicial && x.DataSaida <= dataFinal&& x.EstornoSaida == true).ToList();
        }
        public List<View_RegistroSaida> PesquisarSaidaProdutoFinalizada(DateTime dataInicial, DateTime dataFinal)
        {
            return contexto.View_RegistroSaida.Where(x => x.DataSaida >= dataInicial && x.DataSaida <= dataFinal && x.SituacaoSaida == true || x.EstornoSaida == false).ToList();
        }
        public List<View_RegistroSaida> PesquisarTodasSaidaProduto(DateTime dataInicial, DateTime dataFinal)
        {
            return contexto.View_RegistroSaida.Where(x => x.DataSaida >= dataInicial && x.DataSaida <= dataFinal).ToList();
        }
        public Operacao ListaOperacaoPorCodigo(int id)
        {
            return contexto.Operacao.First(x => x.IDOperacao == id);
        }
        public List<Operacao> ListarTodasOperacao()
        {
            return contexto.Operacao.ToList();
        }

        //REPOSITÓRIOS para os relatorios de saída de produtos

        public List<View_RelatorioSaidaProduto> RelatorioSaidaDataOperacao(DateTime dataInicial, DateTime dataFinal, string operacao)
        {
            contexto.Configuration.ProxyCreationEnabled = false;
            return contexto.View_RelatorioSaidaProduto.
                Where(x => x.DataSaida >= dataInicial && x.DataSaida <= dataFinal && x.TipoOperacao==operacao).ToList();
        }
        public List<View_RelatorioSaidaProduto> RelatorioSaidaData(DateTime dataInicial, DateTime dataFinal)
        {
            contexto.Configuration.ProxyCreationEnabled = false;
            List<View_RelatorioSaidaProduto> listaRelatorioSaidaProduto = contexto.View_RelatorioSaidaProduto.Where(x => x.DataSaida >= dataInicial &&
                  x.DataSaida <= dataFinal).ToList();
            return listaRelatorioSaidaProduto;


        }
        public List<View_RelatorioSaidaProduto> RelatorioSaidaEstornada(DateTime dataInicial, DateTime dataFinal)
        {
            contexto.Configuration.ProxyCreationEnabled = false;
            List<View_RelatorioSaidaProduto> listaRelatorioSaidaEstornada = contexto.View_RelatorioSaidaProduto.Where(x => x.DataSaida >= dataInicial &&
                  x.DataSaida <= dataFinal && x.EstornoSaida == true).ToList();
            return listaRelatorioSaidaEstornada;

        }
        public List<View_RelatorioSaidaProduto> RelatorioSaidaEmAberto(DateTime dataInicial, DateTime dataFinal)
        {
            contexto.Configuration.ProxyCreationEnabled = false;
            List<View_RelatorioSaidaProduto> listaRelatorioSaidaEmAberto = contexto.View_RelatorioSaidaProduto.Where(x => x.DataSaida >= dataInicial &&
                  x.DataSaida <= dataFinal && x.SituacaoSaida == false).ToList();
            return listaRelatorioSaidaEmAberto;

        }
    }
}
