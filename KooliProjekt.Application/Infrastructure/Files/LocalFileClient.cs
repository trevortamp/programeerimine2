using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace KooliProjekt.Application.Infrastructure.Files
{
    public class LocalFileClient : IFileClient
    {
        private readonly string _filesRoot;

        public LocalFileClient(string filesRoot)
        {
            _filesRoot = filesRoot;
        }

        public async Task Save(string fileName, string fileStore, Stream inputStream)
        {
            var folderPath = GetFolderPath(fileStore);
            var filePath = GetFilePath(folderPath, fileName);

            if (!Directory.Exists(folderPath))
            {
                Directory.CreateDirectory(folderPath);
            }

            using var fileStream = new FileStream(filePath, FileMode.Create);
            await inputStream.CopyToAsync(fileStream);
        }

        public Task Delete(string fileName, string fileStore)
        {
            var filePath = GetFilePath(GetFolderPath(fileStore), fileName);

            if (File.Exists(filePath))
            {
                File.Delete(filePath);
            }

            return Task.CompletedTask;
        }

        public Task<Stream> Get(string fileName, string fileStore)
        {
            var filePath = GetFilePath(GetFolderPath(fileStore), fileName);

            if (!File.Exists(filePath))
            {
                return Task.FromResult<Stream>(null);
            }

            Stream stream = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.Read, 4096, true);

            return Task.FromResult(stream);
        }

        public Task<IList<string>> List(string fileStore)
        {
            var folderPath = GetFolderPath(fileStore);

            IList<string> files = new List<string>();
            if (Directory.Exists(folderPath))
            {
                files = Directory.GetFiles(folderPath)
                    .Select(f => Path.GetFileName(f))
                    .OrderBy(name => name)
                    .ToList();
            }

            return Task.FromResult(files);
        }

        // Kaitse "../" tüüpi rünnete vastu: kaust peab jääma FilesRoot sisse
        private string GetFolderPath(string fileStore)
        {
            var root = Path.TrimEndingDirectorySeparator(Path.GetFullPath(_filesRoot));
            var folderPath = Path.TrimEndingDirectorySeparator(Path.GetFullPath(Path.Combine(root, fileStore)));

            var isInsideRoot = folderPath.Equals(root, StringComparison.OrdinalIgnoreCase) ||
                               folderPath.StartsWith(root + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase);
            if (!isInsideRoot)
            {
                throw new ArgumentException("Invalid file store.", nameof(fileStore));
            }

            return folderPath;
        }

        private static string GetFilePath(string folderPath, string fileName)
        {
            if (string.IsNullOrWhiteSpace(fileName) || Path.GetFileName(fileName) != fileName)
            {
                throw new ArgumentException("Invalid file name.", nameof(fileName));
            }

            return Path.Combine(folderPath, fileName);
        }
    }
}
