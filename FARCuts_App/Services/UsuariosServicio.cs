using Microsoft.Maui.Storage;
using System.Security.Cryptography;
using System.Text.Json;
using FARCuts_App.Models;

namespace FARCuts_App.Services
{
    public class UsuariosServicio
    {
        private readonly string rutaArchivo =
            Path.Combine(FileSystem.AppDataDirectory, "usuarios.json");

        private const string ClaveSesion = "farcuts_usuario_id";

        private const int Iteraciones = 210000;

        private readonly SemaphoreSlim bloqueo = new(1, 1);

        private async Task<List<Usuario>> ObtenerUsuariosAsync()
        {
            if (!File.Exists(rutaArchivo))
            {
                return new List<Usuario>();
            }

            string json = await File.ReadAllTextAsync(rutaArchivo);

            return JsonSerializer.Deserialize<List<Usuario>>(json)
                   ?? new List<Usuario>();
        }

        private async Task GuardarUsuariosAsync(List<Usuario> usuarios)
        {
            string json = JsonSerializer.Serialize(
                usuarios,
                new JsonSerializerOptions
                {
                    WriteIndented = true
                });

            await File.WriteAllTextAsync(rutaArchivo, json);
        }

        public async Task<(bool Exito, string Mensaje, Usuario? Usuario)>
            RegistrarAsync(string nombre, string correo, string contrasena)
        {
            await bloqueo.WaitAsync();

            try
            {
                nombre = nombre.Trim();
                correo = correo.Trim().ToLowerInvariant();

                if (nombre.Length == 0 ||
                    correo.Length == 0 ||
                    contrasena.Length == 0)
                {
                    return (false, "Completa todos los campos.", null);
                }

                if (!correo.Contains("@") || !correo.Contains("."))
                {
                    return (false, "Escribe un correo válido.", null);
                }

                if (contrasena.Length < 6)
                {
                    return (false,
                        "La contraseña debe tener al menos 6 caracteres.",
                        null);
                }

                List<Usuario> usuarios = await ObtenerUsuariosAsync();

                bool correoExiste = usuarios.Any(u =>
                    u.Correo.Equals(
                        correo,
                        StringComparison.OrdinalIgnoreCase));

                if (correoExiste)
                {
                    return (false,
                        "Ya existe una cuenta con ese correo.",
                        null);
                }

                byte[] salt = RandomNumberGenerator.GetBytes(16);

                byte[] hash = Rfc2898DeriveBytes.Pbkdf2(
                    contrasena,
                    salt,
                    Iteraciones,
                    HashAlgorithmName.SHA256,
                    32);

                Usuario nuevoUsuario = new Usuario
                {
                    Id = Guid.NewGuid().ToString(),
                    Nombre = nombre,
                    Correo = correo,
                    ContrasenaSalt = Convert.ToBase64String(salt),
                    ContrasenaHash = Convert.ToBase64String(hash)
                };

                usuarios.Add(nuevoUsuario);

                await GuardarUsuariosAsync(usuarios);

                await SecureStorage.Default.SetAsync(
                    ClaveSesion,
                    nuevoUsuario.Id);

                return (true, "Cuenta creada correctamente.", nuevoUsuario);
            }
            finally
            {
                bloqueo.Release();
            }
        }

        public async Task<(bool Exito, string Mensaje, Usuario? Usuario)>
            IniciarSesionAsync(string correo, string contrasena)
        {
            await bloqueo.WaitAsync();

            try
            {
                correo = correo.Trim().ToLowerInvariant();

                if (correo.Length == 0 || contrasena.Length == 0)
                {
                    return (false, "Completa todos los campos.", null);
                }

                List<Usuario> usuarios = await ObtenerUsuariosAsync();

                Usuario? usuario = usuarios.FirstOrDefault(u =>
                    u.Correo.Equals(
                        correo,
                        StringComparison.OrdinalIgnoreCase));

                if (usuario == null)
                {
                    return (false, "El correo o la contraseña son incorrectos.", null);
                }

                byte[] salt = Convert.FromBase64String(
                    usuario.ContrasenaSalt);

                byte[] hashGuardado = Convert.FromBase64String(
                    usuario.ContrasenaHash);

                byte[] hashIngresado = Rfc2898DeriveBytes.Pbkdf2(
                    contrasena,
                    salt,
                    Iteraciones,
                    HashAlgorithmName.SHA256,
                    32);

                if (!CryptographicOperations.FixedTimeEquals(
                    hashGuardado,
                    hashIngresado))
                {
                    return (false,
                        "El correo o la contraseña son incorrectos.",
                        null);
                }

                await SecureStorage.Default.SetAsync(
                    ClaveSesion,
                    usuario.Id);

                return (true, "Sesión iniciada correctamente.", usuario);
            }
            finally
            {
                bloqueo.Release();
            }
        }

        public async Task<string?> ObtenerSesionAsync()
        {
            return await SecureStorage.Default.GetAsync(ClaveSesion);
        }

        public void CerrarSesion()
        {
            SecureStorage.Default.Remove(ClaveSesion);
        }

        public async Task<Usuario?> ObtenerUsuarioPorIdAsync(string id)
        {
            await bloqueo.WaitAsync();

            try
            {
                List<Usuario> usuarios = await ObtenerUsuariosAsync();

                return usuarios.FirstOrDefault(u => u.Id == id);
            }
            finally
            {
                bloqueo.Release();
            }
        }
    }
}
