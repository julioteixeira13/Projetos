using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Data.Entity.Core;
using System.Data.Entity.Infrastructure;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PanificaSoft.Dados
{
    public class FuncionarioRepositorio
    {
        PanificaEntities contexto = new PanificaEntities();
        public int Incluir(Funcionario Entidade)
        {
            try
            {
                contexto.Funcionario.Add(Entidade);
                contexto.SaveChanges();
                return Entidade.IDFuncionario;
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
        public int AlterarFuncionario(Funcionario Entidade)
        {

            try
            {
                Funcionario funcionario = contexto.Funcionario.First(x => x.IDFuncionario == Entidade.IDFuncionario);
                funcionario.IDFuncionario = Entidade.IDFuncionario;
                funcionario.Nome = Entidade.Nome;
                funcionario.DataCadastroFuncionario = Entidade.DataCadastroFuncionario;
                funcionario.Rg = Entidade.Rg;
                funcionario.Cpf = Entidade.Cpf;
                funcionario.Nascimento = Entidade.Nascimento;
                funcionario.Cargo = Entidade.Cargo;
                funcionario.Foto = Entidade.Foto;
                funcionario.AtivoFuncionario = Entidade.AtivoFuncionario;
                funcionario.Email = Entidade.Email;
                funcionario.Cidade = Entidade.Cidade;
                funcionario.Bairro = Entidade.Bairro;
                funcionario.Logradouro = Entidade.Logradouro;
                funcionario.Telefone = Entidade.Telefone;
                funcionario.Celular = Entidade.Celular;
                funcionario.Estado = Entidade.Estado;

                contexto.Entry(funcionario).State = EntityState.Modified;

                contexto.SaveChanges();
                return funcionario.IDFuncionario;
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
            try
            {
                Funcionario funcionario = contexto.Funcionario.Find(Id);
                contexto.Funcionario.Remove(funcionario);
                contexto.SaveChanges();
            }
            catch (Exception)
            {
                
                throw;
            }
           

        }

        public List<Funcionario> ListarTodos()
        {
            return contexto.Funcionario.ToList();
        }

        public Funcionario ListaPorCodigo(int id)
        {
            return contexto.Funcionario.First(x => x.IDFuncionario == id);
        }
        public int CarregaCodigo()
        {
            contexto.Configuration.ProxyCreationEnabled = false;
            int retornaCodigo = Convert.ToInt32(contexto.Database.SqlQuery<decimal>("Select IDENT_CURRENT('Funcionario')", new object[0]).FirstOrDefault());
            int contagem = contexto.Funcionario.Count();

            if(contagem==0)
            {
               return retornaCodigo;
            }
            else
            {
                return retornaCodigo + 1;
            }
           
        }
        public List<Funcionario> VerificarDuplicidade(string cpf)
        {
            contexto.Configuration.ProxyCreationEnabled = false;

            var res = from p in contexto.Funcionario select p;
            if (cpf.Trim() != "")
            {
                res = res.Where(p => p.Cpf.Equals(cpf));
            }
            return res.ToList();
        }
        public List<Funcionario> PesquisarFuncionarioPorNome(string Nome)
        {
            contexto.Configuration.ProxyCreationEnabled = false;

            var res = from p in contexto.Funcionario select p;
            if (Nome.Trim() != "")
            {
                res = res.Where(p => p.Nome.StartsWith(Nome));
            }
            return res.ToList();
        }
        public List<Funcionario> PesquisarFuncionarioPorCodigo(string codigo)
        {
            contexto.Configuration.ProxyCreationEnabled = false;

            var res = from p in contexto.Funcionario select p;
            if (codigo != "")
            {
                res = res.Where(p => p.Cpf.Equals(codigo));
            }
            return res.ToList();
        }
        public List<Funcionario> PesquisarFuncionarioAtivo()
        {
            return contexto.Funcionario.Where(x => x.AtivoFuncionario == true).ToList();
        }
        
    }
}
