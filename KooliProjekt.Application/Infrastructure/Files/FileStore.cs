using System.IO;

namespace KooliProjekt.Application.Infrastructure.Files
{
    public static class FileStore
    {
        // Juurkaust, kuhu ürituste pildid salvestatakse
        public const string Photos = "photos";

        // Lubatud pildifailide laiendid
        public static readonly string[] ImageExtensions = { ".jpg", ".jpeg", ".png", ".gif", ".webp" };

        // Iga ürituse pildid on oma kaustas: photos/{eventId}
        public static string EventPhotos(int eventId)
        {
            return Path.Combine(Photos, eventId.ToString());
        }
    }
}
