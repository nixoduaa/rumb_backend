using Contracts;
using Microsoft.Extensions.Configuration;

namespace Repository
{
    public class FileRepository : IFileRepository
    {
        private readonly IConfiguration _configuration;

        public FileRepository(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public void SaveFile(Stream fileStream, string path)
        {
            var fullPath = Path.Combine(ObtenerRutaBase(), path);
            var directorio = Path.GetDirectoryName(fullPath);

            if (!string.IsNullOrEmpty(directorio) && !Directory.Exists(directorio))
                Directory.CreateDirectory(directorio);

            using var file = File.Create(fullPath);
            fileStream.CopyTo(file);
        }

        public Stream GetFile(string path)
        {
            var fullPath = Path.Combine(ObtenerRutaBase(), path);
            return File.OpenRead(fullPath);
        }

        public void DeleteFile(string path)
        {
            var fullPath = Path.Combine(ObtenerRutaBase(), path);
            if (File.Exists(fullPath))
                File.Delete(fullPath);
        }

        private string ObtenerRutaBase() =>
            _configuration["Paths:BasePathArchivos"]
            ?? throw new InvalidOperationException("No se ha configurado 'Paths:BasePathArchivos'.");
    }
}
