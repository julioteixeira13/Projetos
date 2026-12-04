using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Data.Entity.Core.Objects;
using System.Data.Entity.Infrastructure;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PanificaSoft.Dados
{
    public class FornecedorRepositorio
    {
        PanificaEntities contexto;
        public FornecedorRepositorio()
        {
            contexto = new PanificaEntities();
        }
        public int Incluir(Fornecedor Entidade)
        {
            try
            {
                contexto.Fornecedor.Add(Entidade);
                contexto.SaveChanges();
                return Entidade.IDFornecedor;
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

        public void AlterarFornecedor(Fornecedor Entidade)
        {
            try
            {
                Fornecedor fornecedor = contexto.Fornecedor.First(x => x.IDFornecedor == Entidade.IDFornecedor);
                fornecedor.IDFornecedor = Entidade.IDFornecedor;
                fornecedor.RazaoSocial = Entidade.RazaoSocial;
                fornecedor.NomeFantasia = Entidade.NomeFantasia;
                fornecedor.DataCadastroFornecedor = Entidade.DataCadastroFornecedor;
                fornecedor.Cnpj = Entidade.Cnpj;
                fornecedor.Representante = Entidade.Representante;
                fornecedor.Site = Entidade.Site;
                fornecedor.AtivoFornecedor = Entidade.AtivoFornecedor;
                fornecedor.Email = Entidade.Email;
                fornecedor.Cidade = Entidade.Cidade;
                fornecedor.Bairro = Entidade.Bairro;
                fornecedor.Logradouro = Entidade.Logradouro;
                fornecedor.Telefone = Entidade.Telefone;
                fornecedor.Celular = Entidade.Celular;
                fornecedor.Estado = Entidade.Estado;

                contexto.Entry(fornecedor).State = EntityState.Modified;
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
            Fornecedor fornecedor = contexto.Fornecedor.Find(Id);
            contexto.Fornecedor.Remove(fornecedor);
            contexto.SaveChanges();

        }

        public List<Fornecedor> ListarTodosAtivo(DateTime dataInicial, DateTime dataFinal)
        {
            return contexto.Fornecedor.Where(x => x.DataCadastroFornecedor >= dataInicial && x.DataCadastroFornecedor <= dataFinal && x.AtivoFornecedor == true).ToList();

        }
        public List<Fornecedor> ListarTodosInativo()
        {
            return contexto.Fornecedor.Where(f => f.AtivoFornecedor == false).ToList();

        }
        public Fornecedor ListaPorCodigo(int id)
        {
            return contexto.Fornecedor.First(x => x.IDFornecedor == id);
        }
        public int CarregaCodigo()
        {
            contexto.Configuration.ProxyCreationEnabled = false;
            int retornaCodigo = Convert.ToInt32(contexto.Database.SqlQuery<decimal>("Select IDENT_CURRENT('Fornecedor')", new object[0]).FirstOrDefault());
            int contagem = contexto.Fornecedor.Count();
            if (contagem == 0)
            {
                return retornaCodigo;
            }
            else
            {
                return retornaCodigo + 1;
            }
        }
        public List<Fornecedor> VerificarDuplicidade(string cnpj)
        {
            contexto.Configuration.ProxyCreationEnabled = false;

            var res = from p in contexto.Fornecedor select p;
            if (cnpj.Trim() != "")
            {
                res = res.Where(p => p.Cnpj.Equals(cnpj));
            }
            return res.ToList();
        }
        public List<Fornecedor> PesquisarFornecedorPorNome(string razaoSocial)
        {
            contexto.Configuration.ProxyCreationEnabled = false;

            var res = from p in contexto.Fornecedor select p;
            if (razaoSocial.Trim() != "")
            {
                res = res.Where(p => p.RazaoSocial.StartsWith(razaoSocial));
            }
            return res.ToList();
        }
        public List<Fornecedor> PesquisarFornecedorPorCodigo(string codigo)
        {
            contexto.Configuration.ProxyCreationEnabled = false;

            var res = from p in contexto.Fornecedor select p;
            if (codigo != "")
            {
                res = res.Where(p => p.Cnpj.Equals(codigo));
            }
            return res.ToList();
        }
        public List<Fornecedor> ListarTodos(DateTime dataInicial, DateTime dataFinal)
        {
            return contexto.Fornecedor.Where(x => x.DataCadastroFornecedor >= dataInicial && x.DataCadastroFornecedor <= dataFinal).ToList();
        }

        //REPOSITÓRIOS para os relatorios de fornecedores
        public List<Fornecedor> RelatorioFornecedorTotal(DateTime dataInicial, DateTime dataFinal, string cidade,string estado)
        {
            contexto.Configuration.ProxyCreationEnabled = false;
            return contexto.Fornecedor.Where(x => x.DataCadastroFornecedor >= dataInicial && x.DataCadastroFornecedor <= dataFinal && x.Cidade == cidade &&x.Estado==estado &&x.AtivoFornecedor==true).ToList();
        }
        public List<Fornecedor> RelatorioFornecedorDatEstado(DateTime dataInicial, DateTime dataFinal, string estado)
        {
            contexto.Configuration.ProxyCreationEnabled = false;
            return contexto.Fornecedor.Where(x => x.DataCadastroFornecedor >= dataInicial && x.DataCadastroFornecedor <= dataFinal && x.Cidade == estado && x.AtivoFornecedor == true).ToList();
        }
        public List<Fornecedor> MontarRelatorioFornecedorFiltrado(DateTime dataInicial,DateTime dataFinal,string cidade)
        {
            contexto.Configuration.ProxyCreationEnabled=false;
            return contexto.Fornecedor.Where(x => x.DataCadastroFornecedor >= dataInicial && x.DataCadastroFornecedor <= dataFinal && x.Cidade == cidade && x.AtivoFornecedor == true).ToList();
        }
        public List<Fornecedor> RelatorioFornecedorDataInicioFim(DateTime dataInicial, DateTime dataFinal)
        {
            contexto.Configuration.ProxyCreationEnabled = false;
            return contexto.Fornecedor.Where(x => x.DataCadastroFornecedor >= dataInicial && x.DataCadastroFornecedor <= dataFinal && x.AtivoFornecedor == true).ToList();
        }
        public List<Fornecedor> RelatorioFornecedorPorCidade(string cidade)
        {
            contexto.Configuration.ProxyCreationEnabled = false;
            return contexto.Fornecedor.Where(x => x.Cidade == cidade && x.AtivoFornecedor == true).ToList();
        }
        public List<Fornecedor> RelatorioFornecedorPorEstado(string estado)
        {
            contexto.Configuration.ProxyCreationEnabled = false;
            return contexto.Fornecedor.Where(x => x.Estado == estado && x.AtivoFornecedor == true).ToList();
        }
    }
}
