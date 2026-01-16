namespace Ticket4.Helpers
{
    public static class ExtensionMethods
    {
        public static bool CheckSize(this IFormFile file, int mb)
        {
            return file.Length <= 1024 * 1024 * mb;
        }

        public static bool CheckType(this IFormFile file , string type)
        {
            return file.ContentType.Contains(type);
        }

        public static string SaveFile(this IFormFile file, string folderPath)
        {
            string imagepath = Guid.NewGuid().ToString() + file.FileName;
            string path = Path.Combine(folderPath, imagepath);

            using FileStream stream = new FileStream(path, FileMode.Create);
            file.CopyTo(stream);

            return imagepath;
        }

    }
}
