namespace Contracts
{
    public interface IFileRepository
    {
        void SaveFile(Stream fileStream, string path);
        Stream GetFile(string path);

        /// <summary>
        /// Borra el archivo si existe (se usa al deshacer una transmisión que falló).
        /// </summary>
        void DeleteFile(string path);
    }
}
