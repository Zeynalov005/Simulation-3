using WebApplication1.Areas.Admin.Utilities.Enums;

namespace WebApplication1.Areas.Admin.Utilities.Extentions
{
    public static class FileValidator
    {
        public static bool ValidateType (this IFormFile file, string type)
        {
            if (file == null) return false;
            if (file.ContentType.Contains(type))
            {
                return true;
            }
            return false;
        }
        public static bool ValidateSize(this IFormFile file, int size, FileSizeType sizeType) 
        {
            switch (sizeType)
            {
                case FileSizeType.KB:
                    return file.Length <= size * 1024;
                case FileSizeType.MB:
                    return file.Length <= size * 1024 * 1024;
                case FileSizeType.GB:
                    return file.Length <= size * 1024 * 1024 * 1024;
                case FileSizeType.TB:
                    return file.Length <= size * 1024 * 1024 * 1024 * 1024;
            }
            return false;
        }

        public static async Task<string> CreateFileAsync(this IFormFile file, params string[] roots)
        {
            string fileName = Guid.NewGuid().ToString() + file.FileName;
            string path = string.Empty;
            for(int i = 0; i < roots.Length; i++)
            {
                path = Path.Combine(path, roots[i]);
            }
            path = Path.Combine(path , fileName);

            using (FileStream fileStream = new FileStream(path, FileMode.Create))
            {
                await file.CopyToAsync(fileStream);
            }
            return fileName;
        }

        public static void DeleteFile(this string fileName, params string[] roots)
        {
            string path = string.Empty;
            for(int i = 0; i < roots.Length; i++)
            {
                path = Path.Combine (path, roots[i]);
            }
            path = Path.Combine(path, fileName);
            File.Delete(path);
        }
    }
}
