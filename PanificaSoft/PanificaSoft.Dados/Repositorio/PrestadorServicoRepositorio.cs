using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PanificaSoft.Dados
{
    public class PrestadorServicoRepositorio
    {
        PanificaEntities contexto;
        public PrestadorServicoRepositorio()
        {
            contexto = new PanificaEntities();
        }
        public int Incluir(PrestadorServico Entidade)
        {
            try
            {
                contexto.PrestadorServico.Add(Entidade);
                contexto.SaveChanges();
                return Entidade.IDPrestadorServico;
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

        public void Alterar(PrestadorServico Entidade)
        {
            try
            {
                PrestadorServico Prestador = contexto.PrestadorServico.First(c => c.IDPrestadorServico == Entidade.IDPrestadorServico);
                Prestador.IDPrestadorServico = Entidade.IDPrestadorServico;
                Prestador.NomePrestador = Entidade.NomePrestador;
                Prestador.Documento = Entidade.Documento;
                Prestador.DataPrestador = Entidade.DataPrestador;
                Prestador.AtivoPrestador = Entidade.AtivoPrestador;
                Prestador.Email = Entidade.Email;
                Prestador.Cidade = Entidade.Cidade;
                Prestador.Bairro = Entidade.Bairro;
                Prestador.Logradouro = Entidade.Logradouro;
                Prestador.Telefone = Entidade.Telefone;
                Prestador.Celular = Entidade.Celular;
                Prestador.Estado = Entidade.Estado;


                contexto.Entry(Prestador).State = EntityState.Modified;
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
            PrestadorServico Prestador = contexto.PrestadorServico.Find(Id);
            //fornecedor.DadosFornecedor.ToList().ForEach(x => contexto.DadosFornecedor.Remove(x));
            contexto.PrestadorServico.Remove(Prestador);
            contexto.SaveChanges();

        }

        public List<PrestadorServico> ListarTodos()
        {
            return contexto.PrestadorServico.ToList();
        }

        public PrestadorServico ListaPorCodigo(int id)
        {
            return contexto.PrestadorServico.First(x => x.IDPrestadorServico == id);
        }
        public int CarregaCodigo()
        {
            contexto.Configuration.ProxyCreationEnabled = false;
            int retornaCodigo = Convert.ToInt32(contexto.Database.SqlQuery<decimal>("Select IDENT_CURRENT('PrestadorServico')", new object[0]).FirstOrDefault());
            int contagem = contexto.PrestadorServico.Count();
            if (contagem == 0)
            {
                return retornaCodigo;
            }
            else
            {
                return retornaCodigo + 1;
            }
        }
        public List<PrestadorServico> VerificarDuplicidade(string documento)
        {
            contexto.Configuration.ProxyCreationEnabled = false;

            var res = from p in contexto.PrestadorServico select p;
            if (documento.Trim() != "")
            {
                res = res.Where(p => p.Documento.Equals(documento));
            }
            return res.ToList();
        }
        public List<PrestadorServico> PesquisarPrestadorServicoPorNome(string Nome)
        {
            contexto.Configuration.ProxyCreationEnabled = false;

            var res = from p in contexto.PrestadorServico select p;
            if (Nome.Trim() != "")
            {
                res = res.Where(p => p.NomePrestador.StartsWith(Nome));
            }
            return res.ToList();
        }
        public List<PrestadorServico> PesquisarPrestadorServicoPorCodigo(int codigo)
        {
            contexto.Configuration.ProxyCreationEnabled = false;

            var res = from p in contexto.PrestadorServico select p;
            if (codigo != 0)
            {
                res = res.Where(p => p.IDPrestadorServico.Equals(codigo));
            }
            return res.ToList();
        }
        public List<PrestadorServico> PesquisarPrestadorServicoAtivo()
        {
            return contexto.PrestadorServico.Where(x => x.AtivoPrestador == true).ToList();
        }
        public void Dispose()
        {
            contexto.Dispose();
        }
    }
}
