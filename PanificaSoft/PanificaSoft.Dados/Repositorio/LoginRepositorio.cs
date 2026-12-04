using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PanificaSoft.Dados
{
    public class LoginRepositorio
    {
        PanificaEntities contexto;
        public LoginRepositorio()
        {
            contexto = new PanificaEntities();
        }
        public  bool LogarSistema(string login, string senha)
        {          
            contexto.Configuration.ProxyCreationEnabled = false;
            var Usuario = contexto.Usuario.FirstOrDefault(p => p.Login == login && p.Senha == senha && p.AtivoUsuario==true);
            if (Usuario != null)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        public  PermissaoUsuario PermisaoAcessoSistema(string usuarioConectado)
        {
            try
            {
                contexto.Configuration.ProxyCreationEnabled = false;
                //var permissao = contexto.PermissaoUsuario.FirstOrDefault(p => p.IDUsuario == IdUsuario && p.IDPerfil == IdPerfil);
                var usuario = contexto.PermissaoUsuario.Include("Usuario").Include("Perfil").Where(u => u.Usuario.Login == usuarioConectado).First();
                return usuario;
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
        public Usuario StatusTelaPrincipalUsuario(string usuarioConectado)
        {
            try
            {
                contexto.Configuration.ProxyCreationEnabled = false;               
                var usuario = contexto.Usuario.Where(u => u.Login == usuarioConectado).First();
                return usuario;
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
        //public Perfil StatusTelaPrincipalPerfil(string perfilConectado)
        //{
        //    try
        //    {
        //        contexto.Configuration.ProxyCreationEnabled = false;
        //        var perfil = contexto.Perfil.Where(u => u.NomePerfil == perfilConectado).First();
        //        return perfil;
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
        public List<Perfil> VerificarPerfil(string nomePerfil)
        {
            contexto.Configuration.ProxyCreationEnabled = false;

            var res = from p in contexto.Perfil select p;
            if (nomePerfil.Trim() != "")
            {
                res = res.Where(p => p.NomePerfil.Equals(nomePerfil));
            }
            return res.ToList();
        }
    }
}
