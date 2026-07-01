using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Processing;

namespace PhotoGalleryApp.Services.ImageProcessing
{
    public class ImageSharpProcessor : IImageProcessor
    {
        public async Task<ProcessedImageResult> ProcessUploadAsync(
            IFormFile file,
            ImageProcessingOptions options)
        {
            await using var inputStream = file.OpenReadStream();

            return await ProcessStreamAsync(inputStream, options);
        }

        public async Task<ProcessedImageResult> ProcessStreamAsync(
            Stream input,
            ImageProcessingOptions options)
        {
            if (input.CanSeek)
            {
                input.Position = 0;
            }

            using var image = await Image.LoadAsync(input);

            image.Mutate(context =>
            {
                var width = options.ResizeWidth.GetValueOrDefault();
                var height = options.ResizeHeight.GetValueOrDefault();

                if (width > 0 || height > 0)
                {
                    var targetWidth = width > 0 ? width : image.Width;
                    var targetHeight = height > 0 ? height : image.Height;

                    context.Resize(new ResizeOptions
                    {
                        Size = new Size(targetWidth, targetHeight),
                        Mode = ResizeMode.Max
                    });
                }

                if (options.Sepia)
                {
                    context.Sepia();
                }

                if (options.Blur)
                {
                    context.GaussianBlur();
                }
            });

            var output = new MemoryStream();

            var format = string.IsNullOrWhiteSpace(options.OutputFormat)
                ? "jpg"
                : options.OutputFormat.ToLower();

            string extension;
            string contentType;

            switch (format)
            {
                case "png":
                    await image.SaveAsPngAsync(output);
                    extension = ".png";
                    contentType = "image/png";
                    break;

                case "bmp":
                    await image.SaveAsBmpAsync(output);
                    extension = ".bmp";
                    contentType = "image/bmp";
                    break;

                default:
                    await image.SaveAsJpegAsync(output);
                    extension = ".jpg";
                    contentType = "image/jpeg";
                    break;
            }

            output.Position = 0;

            return new ProcessedImageResult
            {
                Data = output,
                Extension = extension,
                ContentType = contentType,
                Width = image.Width,
                Height = image.Height
            };
        }

        public async Task<MemoryStream> CreateThumbnailAsync(Stream input)
        {
            if (input.CanSeek)
            {
                input.Position = 0;
            }

            using var image = await Image.LoadAsync(input);

            image.Mutate(context =>
            {
                context.Resize(new ResizeOptions
                {
                    Size = new Size(300, 300),
                    Mode = ResizeMode.Max
                });
            });

            var output = new MemoryStream();

            await image.SaveAsJpegAsync(output);

            output.Position = 0;

            return output;
        }
    }
}