using System;
using System.Security.Cryptography;
using System.Text;
using SistemaGestionCitas.CapaDatos;
using SistemaGestionCitas.CapaEntidades;

namespace SistemaGestionCitas.CapaNegocio
{
    public class UsuarioBLL
    {
        private readonly UsuarioDAL _usuarioDAL = new UsuarioDAL();

        public Usuario IniciarSesion(string nombreUsuario, string clavePlana)
        {
            if (string.IsNullOrWhiteSpace(nombreUsuario) || string.IsNullOrWhiteSpace(clavePlana))
            {
                throw new ArgumentException("Debe ingresar el usuario y la contraseña.");
            }

            string claveHash = ConvertirSha256(clavePlana.Trim());
            return _usuarioDAL.ValidarAcceso(nombreUsuario.Trim(), claveHash);
        }

        private string ConvertirSha256(string texto)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(texto));
                StringBuilder sb = new StringBuilder();
                foreach (byte b in bytes)
                {
                    sb.Append(b.ToString("x2"));
                }
                return sb.ToString();
            }
        }
    }
}