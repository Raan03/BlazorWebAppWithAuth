using BlazorWebAppWithAuth.Models;

namespace BlazorWebAppWithAuth.Helpers
{
    public static class ImageHelper
    {
        private static readonly string DefaultProfileImageUrl = "/images/undraw_person.svg";

        public static async Task<ImageUpload> GetImageUploadAsync(IFormFile file)
        {
            using var stream = new MemoryStream();
            await file.CopyToAsync(stream);
            byte[] data = stream.ToArray();

            if (stream.Length > 1 * 1024 * 1024)
            {
                throw new Exception("Image too large.");
            }

            var upload = new ImageUpload
            {
                Id = Guid.NewGuid(),
                Data = data,
                Type = file.ContentType
            };

            return upload;
        }
    }
}
