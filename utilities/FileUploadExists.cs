using System.Runtime.CompilerServices;

namespace WebApplication18.utilities
{
    public static class FileUploadExists
    {
        public static string SaveImage(this IFormFile imageFile, IWebHostEnvironment env, string folder)
        {
            string path = Path.Combine(env.WebRootPath, folder);
            string fileName = imageFile.FileName;
            string fullpath = Path.Combine(path, fileName);
            if (!Directory.Exists(path))
            {
                Directory.CreateDirectory(path);
            }
            using (FileStream stream = new FileStream(fullpath, FileMode.Create))
            {
                imageFile.CopyTo(stream);
            }
            return fileName;
        }
    }
}
