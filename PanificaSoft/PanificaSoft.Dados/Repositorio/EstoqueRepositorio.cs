using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PanificaSoft.Dados
{
    public class EstoqueRepositorio
    {
        PanificaEntities contexto;
        public EstoqueRepositorio()
        {
            contexto = new PanificaEntities();
        }
        public int InserirEntradaEstoque(Estoque Entidade)
        {
            try
            {
                contexto.Estoque.Add(Entidade);
                contexto.SaveChanges();
                return Entidade.IDProduto;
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
        public int SomaEntradaEstoque(Estoque Entidade)
        {
            try
            {
                Estoque estoque = contexto.Estoque.First(x => x.IDProduto == Entidade.IDProduto);
                estoque.IDProduto = Entidade.IDProduto;
                estoque.QuantidadeEstocada = estoque.QuantidadeEstocada + Entidade.QuantidadeEstocada;
                contexto.SaveChanges();
                return Entidade.IDProduto;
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
        public int SubtraiEntradaEstoque(Estoque Entidade)
        {
            try
            {
                Estoque estoque = contexto.Estoque.First(x => x.IDProduto == Entidade.IDProduto);
                estoque.IDProduto = Entidade.IDProduto;
                estoque.QuantidadeEstocada = estoque.QuantidadeEstocada - Entidade.QuantidadeEstocada;
                contexto.SaveChanges();
                return Entidade.IDProduto;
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
        public List<Estoque> VerificarDuplicidade(int codigo)
        {
            contexto.Configuration.ProxyCreationEnabled = false;

            var res = from p in contexto.Estoque select p;
            if (codigo != 0)
            {
                res = res.Where(p => p.IDProduto.Equals(codigo));
            }
            return res.ToList();
        }
        public List<Estoque> QuantidadeDisponivel(int Qtde, int IdProduto)
        {
            contexto.Configuration.ProxyCreationEnabled = false;
            return contexto.Estoque.Where(x => x.IDProduto == IdProduto && x.QuantidadeEstocada >= Qtde).ToList();
            //var estoqueDisponivel = from p in contexto.Estoque where p.IDProduto == IdProduto && p.QuantidadeEstocada > Qtde select p ;

        }
        public void InserirExtratoEstoqueMovimentado(EstoqueMovimentado Entidade)
        {
            try
            {
                contexto.EstoqueMovimentado.Add(Entidade);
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
        public List<View_Estoque> PesquisarQuantidadeEstoque()
        {
            return contexto.View_Estoque.ToList();
        }
        public List<View_Estoque> PesquisarEstoquePorNome(string descricao)
        {
            contexto.Configuration.ProxyCreationEnabled = false;

            var res = from p in contexto.View_Estoque select p;
            if (descricao.Trim()!="")
            {
                res = res.Where(p => p.DescricaoProduto.StartsWith(descricao));
            }
            return res.ToList();
        }
        public List<View_Estoque> PesquisarEstoquePorCodigo(int codigo)
        {
            contexto.Configuration.ProxyCreationEnabled = false;

            var res = from p in contexto.View_Estoque select p;
            if (codigo != 0)
            {
                res = res.Where(p => p.IDProduto.Equals(codigo));
            }
            return res.ToList();
        }
        public List<View_EstoqueMovimentado> PesquisarEstoqueMovimentadoPorNome(string descricao)
        {
            contexto.Configuration.ProxyCreationEnabled = false;

            var res = from p in contexto.View_EstoqueMovimentado select p;
            if (descricao.Trim() != "")
            {
                res = res.Where(p => p.DescricaoProduto.StartsWith(descricao));
            }
            return res.ToList();
        }
        public List<View_EstoqueMovimentado> PesquisarEstoqueMovimentadoPorCodigo(int codigo)
        {
            contexto.Configuration.ProxyCreationEnabled = false;

            var res = from p in contexto.View_EstoqueMovimentado select p;
            if (codigo != 0)
            {
                res = res.Where(p => p.IDProduto.Equals(codigo));
            }
            return res.ToList();
        }
        public List<View_EstoqueMovimentado> PesquisarEstoqueMovimentado(DateTime dataInicial, DateTime dataFinal)
        {
            return contexto.View_EstoqueMovimentado.Where(x =>x.DataHora>=dataInicial && x.DataHora<=dataFinal).ToList();
        }
        public List<View_EstoqueNivelBaixo> PesquisarTodosEstoqueAbaixoNivel()
        {
            return contexto.View_EstoqueNivelBaixo.Where(x => x.EstoqueMinimo > x.QuantidadeEstocada).ToList();
        }
        public List<View_EstoqueNivelBaixo> PesquisarEstoqueNivelBaixoPorNome(string descricao)
        {
            contexto.Configuration.ProxyCreationEnabled = false;

            var res = from p in contexto.View_EstoqueNivelBaixo select p;
            if (descricao.Trim() != "")
            {
                res = res.Where(p => p.DescricaoProduto.StartsWith(descricao));
            }
            return res.ToList();
        }
        public List<View_EstoqueNivelBaixo> PesquisarEstoqueNivelBaixoPorCodigo(int codigo)
        {
            contexto.Configuration.ProxyCreationEnabled = false;

            var res = from p in contexto.View_EstoqueNivelBaixo select p;
            if (codigo != 0)
            {
                res = res.Where(p => p.IDProduto.Equals(codigo));
            }
            return res.ToList();
        }
        //REPOSITÓRIOS para os relatorios de ESTOQUE

        public List<View_RelatorioQtdEstoque> RelatorioEstoqueCategoria(DateTime dataInicial, DateTime dataFinal, string categoria)
        {
            contexto.Configuration.ProxyCreationEnabled = false;
            return contexto.View_RelatorioQtdEstoque.
                Where(x => x.DataHora >= dataInicial && x.DataHora <= dataFinal && x.NomeCategoria == categoria).ToList();
        }
        public List<View_RelatorioQtdEstoque> RelatorioEstoqueData(DateTime dataInicial, DateTime dataFinal)
        {
            contexto.Configuration.ProxyCreationEnabled = false;
            return contexto.View_RelatorioQtdEstoque.Where(x => x.DataHora >= dataInicial &&
                    x.DataHora <= dataFinal).ToList();

        }
      
    }
}
