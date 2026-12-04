using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Data.Entity.Infrastructure;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PanificaSoft.Dados
{
    public class ProdutoRepositorio
    {
        PanificaEntities contexto;
        public ProdutoRepositorio()
        {
            contexto = new PanificaEntities();
        }
        public int Incluir(Produto Entidade)
        {          
            try
            {
                var c = contexto.Categoria.First(x => x.IDCategoria == Entidade.IDCategoria);
                var u = contexto.UnidadeMedida.First(p => p.IDUnidadeMedida == Entidade.IDUnidadeMedida);
                Entidade.IDUnidadeMedida = u.IDUnidadeMedida;
                Entidade.IDCategoria = c.IDCategoria;
                contexto.Produto.Add(Entidade);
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

        public void Alterar(Produto Entidade)
        {
            try
            {
                var ProdutoAlterar = contexto.Produto.First(x => x.IDProduto == Entidade.IDProduto);
                ProdutoAlterar.IDProduto = Entidade.IDProduto;
                ProdutoAlterar.CodigoBarras = Entidade.CodigoBarras;
                ProdutoAlterar.DataCadastro = Entidade.DataCadastro;
                ProdutoAlterar.DescricaoProduto = Entidade.DescricaoProduto;
                ProdutoAlterar.Marca = Entidade.Marca;
                ProdutoAlterar.Fabricante = Entidade.Fabricante;
                ProdutoAlterar.PrecoCompra = Entidade.PrecoCompra;
                ProdutoAlterar.AtivoProduto = Entidade.AtivoProduto;
                ProdutoAlterar.Foto = Entidade.Foto;
                ProdutoAlterar.EstoqueMinimo = Entidade.EstoqueMinimo;
                ProdutoAlterar.IDUnidadeMedida = Entidade.IDUnidadeMedida;
                ProdutoAlterar.IDCategoria = Entidade.IDCategoria;
                contexto.Entry(ProdutoAlterar).State = EntityState.Modified;
                contexto.SaveChanges();
            }
            catch (Exception ex)
            {
                IEnumerable<DbEntityEntry> Entries = ((DbUpdateException)ex).Entries;
                foreach (DbEntityEntry entity in Entries)
                {
                    Console.WriteLine("The record id of conflict row is " + ((Produto)entity.Entity).IDProduto);
                }
            }
        }

        public void Excluir(int Codigo)
        {
           
        }

        public List<View_Produto> ListarProdutoAtivo()
        {
            return contexto.View_Produto.Where(x => x.AtivoProduto == true).ToList();
        }
        public List<Produto> ListarProduto()
        {
            return contexto.Produto.Where(x => x.AtivoProduto == true).ToList();
        }
        //public List<Produto> PesquisarPorNome(string nome)
        //{
        //    contexto.Configuration.ProxyCreationEnabled = false;

        //    var res = from p in contexto.Produto select p;
        //    if (nome.Trim() != "")
        //    {
        //        res = res.Where(p => p.DescricaoProduto.StartsWith(nome));
        //    }
        //    return res.ToList();
        //}
       
        public List<View_Produto> ListarTodos()
        {
            return contexto.View_Produto.ToList();
        }
        public List<View_Produto> PesquisarProdutoPorNome(string descricao)
        {
            contexto.Configuration.ProxyCreationEnabled = false;

            var res = from p in contexto.View_Produto select p;
            if (descricao.Trim() != "")
            {
                res = res.Where(p => p.DescricaoProduto.StartsWith(descricao));
            }
            return res.ToList();
        }
        public List<View_Produto> PesquisarProdutoPorCodigo(int codigo)
        {
            contexto.Configuration.ProxyCreationEnabled = false;

            var res = from p in contexto.View_Produto select p;
            if (codigo != 0)
            {
                res = res.Where(p => p.IDProduto.Equals(codigo));
            }
            return res.ToList();
        }
       
        public Produto ListaPorCodigo(int id)
        {
            return contexto.Produto.Include("Categoria").Include("UnidadeMedida").First(x => x.IDProduto == id);
        }
        public Produto ListaPorCodigoBarras(string codigoBarra)
        {
            return contexto.Produto.First(x => x.CodigoBarras == codigoBarra);
        }

        public List<Produto> VerificarDuplicidade(string nome)
        {
            //List<Categoria> query;
            contexto.Configuration.ProxyCreationEnabled = false;

            var res = from p in contexto.Produto select p;
            if (nome.Trim() != "")
            {
                res = res.Where(p => p.DescricaoProduto.Equals(nome));
            }
            return res.ToList();
        }

        public int CarregaCodigo()
        {
            contexto.Configuration.ProxyCreationEnabled = false;
            int retornaCodigo = Convert.ToInt32(contexto.Database.SqlQuery<decimal>("Select IDENT_CURRENT('Produto')", new object[0]).FirstOrDefault());
            int contagem = contexto.Produto.Count();
            if (contagem == 0)
            {
                return retornaCodigo;
            }
            else
            {
                return retornaCodigo + 1;
            }
        }
        public Preco ListaPorCodigoProdutoPrecoVenda(int codigo)
        {
            return contexto.Preco.First(x => x.IDProduto == codigo);
        }

        //public int ReajustarPrecoDeUmProduto(Preco preco)
        //{
        //    Preco precoReajustado = contexto.Preco.First(x => x.IDProduto == preco.IDProduto);
        //    precoReajustado.PrecoVenda=precoReajustado.PrecoVenda*(1 +preco.Percentual/100) ;
        //    return precoReajustado.IDProduto;
        //}
        public List<Preco> ReajustarPrecoDeProdutos(decimal Percentual)
        {
            List<Preco> todosProdutos;
            todosProdutos = contexto.Preco.ToList();
            foreach (var reajustarTodos in todosProdutos)
            {
               reajustarTodos.Percentual = Percentual;
                reajustarTodos.PrecoVenda = reajustarTodos.PrecoVenda * (1 + Percentual / 100);
                contexto.Entry(reajustarTodos).State = EntityState.Modified;
                contexto.SaveChanges();
            }
            return todosProdutos;
        }
       public int IncluirPrecoProduto(Preco Entidade)
        {
            try
            {
                var produtoAlterar = contexto.Produto.First(x => x.IDProduto == Entidade.IDProduto);
                Preco precoAlterar = new Preco();
                precoAlterar.IDProduto = Entidade.IDProduto;
                precoAlterar.Percentual = Entidade.Percentual;
                precoAlterar.PrecoVenda = produtoAlterar.PrecoCompra * (1 + Entidade.Percentual / 100);
                contexto.Preco.Add(precoAlterar);
                contexto.SaveChanges();
                return precoAlterar.IDPreco;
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
       public void AlterarPrecoProduto(Preco Entidade)
       {
           try
           {
               var precoAlterar = contexto.Preco.First(x => x.IDProduto == Entidade.IDProduto);
               precoAlterar.IDProduto = Entidade.IDProduto;
               precoAlterar.Percentual = Entidade.Percentual;
               precoAlterar.PrecoVenda = precoAlterar.PrecoVenda * (1 + Entidade.Percentual / 100);
               contexto.Entry(precoAlterar).State = EntityState.Modified;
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
       public List<Preco> VerificarDuplicidadeCodigoPreco(int codigo)
       {
           contexto.Configuration.ProxyCreationEnabled = false;

           var res = from p in contexto.Preco select p;
           if (codigo!= 0)
           {
               res = res.Where(p => p.IDProduto.Equals(codigo));
           }
           return res.ToList();
       }
    }
}
