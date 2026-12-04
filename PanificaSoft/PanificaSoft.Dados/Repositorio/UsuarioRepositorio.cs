using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Data.Entity.Infrastructure;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PanificaSoft.Dados
{
    public class UsuarioRepositorio
    {
        PanificaEntities contexto;
        public UsuarioRepositorio()
        {
            contexto = new PanificaEntities();
        }
        public int Incluir(Usuario Entidade)
        {
            try
            {
                contexto.Usuario.Add(Entidade);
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

        public void Alterar(Usuario Entidade)
        {
            try
            {
                var usuario = contexto.Usuario.First(c => c.IDUsuario==Entidade.IDUsuario);
                //usuario.IDUsuario = Entidade.IDUsuario;
                usuario.IDUsuario = Entidade.IDUsuario;
                usuario.Login = Entidade.Login;
                usuario.Senha = Entidade.Senha;
                usuario.AtivoUsuario = Entidade.AtivoUsuario;
                contexto.Entry(usuario).State = EntityState.Modified;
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
            try
            {

                //Usuario usuario = contexto.Usuario.Find(Id);

                //contexto.Usuario.Remove(usuario);
                //contexto.SaveChanges();
                Usuario usuario = contexto.Usuario.Find(Id);
                usuario.PermissaoUsuario.ToList().ForEach(x => contexto.PermissaoUsuario.Remove(x));
                contexto.Usuario.Remove(usuario);
                contexto.SaveChanges();
            }
            catch (Exception ex)
            {

                IEnumerable<DbEntityEntry> Entries = ((DbUpdateException)ex).Entries;

                foreach (DbEntityEntry entity in Entries)
                {

                    Console.WriteLine("The record id of conflict row is " + ((Usuario)entity.Entity).IDUsuario);

                }

            }
        }

        public List<Usuario> ListarTodos()
        {
            return contexto.Usuario.ToList();
        }

        public Usuario ListaPorCodigo(int id)
        {
            return contexto.Usuario.First(x => x.IDUsuario == id);
        }
        public int CarregaCodigo()
        {
            contexto.Configuration.ProxyCreationEnabled = false;
            int retornaCodigo = Convert.ToInt32(contexto.Database.SqlQuery<decimal>("Select IDENT_CURRENT('Usuario')", new object[0]).FirstOrDefault());
            int contagem = contexto.Usuario.Count();
            if (contagem == 0)
            {
                return retornaCodigo;
            }
            else
            {
                return retornaCodigo + 1;
            }
        }
        public List<Usuario> VerificarDuplicidade(int codigo)
        {
            contexto.Configuration.ProxyCreationEnabled = false;

            var res = from p in contexto.Usuario select p;
            if (codigo != 0)
            {
                res = res.Where(p => p.IDFuncionario.Equals(codigo));
            }
            return res.ToList();
        }
        public List<Funcionario> ListarTodosUsuarios()
        {
            return contexto.Funcionario.Where(x=>x.AtivoFuncionario==true).ToList();
        }

        public Usuario BuscarUsuarioAlterarSenha(string login, string senha)
        {
            contexto.Configuration.ProxyCreationEnabled = false;
            return contexto.Usuario.FirstOrDefault(p => p.Login == login && p.Senha == senha && p.AtivoUsuario == true);
           
        }
        public void AlterarSenha(Usuario Entidade)
        {
            try
            {
                var usuario = contexto.Usuario.First(c => c.IDUsuario == Entidade.IDUsuario);
                usuario.IDUsuario = Entidade.IDUsuario;
                usuario.Login = Entidade.Login;
                usuario.Senha = Entidade.Senha;
                contexto.Entry(usuario).State = EntityState.Modified;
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

    }
}
