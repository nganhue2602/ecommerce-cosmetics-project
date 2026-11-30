using Microsoft.AspNetCore.Http;

namespace Washup.Web.Services;

public static class ReviewImageStorage
{
    public const int MaxImages = 5;
    public const long MaxSize = 5 * 1024 * 1024;

    public static string? Validate(
        List<IFormFile> images)
    {
        if (images.Count > MaxImages)
            return "Chỉ được tải tối đa 5 ảnh.";

        foreach (var image in images)
        {
            if (image.Length <= 0 ||
                image.Length > MaxSize)
                return "Mỗi ảnh phải có dung lượng từ 1 byte đến 5 MB.";

            if (DetectExtension(image) == null)
                return "Chỉ chấp nhận ảnh JPG, PNG hoặc WEBP hợp lệ.";
        }

        return null;
    }

    public static string? DetectExtension(IFormFile file)
    {
        using var stream = file.OpenReadStream();

        var header = new byte[12];
        var count = stream.ReadAtLeast(
            header, 12, false);

        if (count >= 3 &&
            header[0] == 0xFF &&
            header[1] == 0xD8 &&
            header[2] == 0xFF)
            return ".jpg";

        byte[] png = {
            137, 80, 78, 71, 13, 10, 26, 10
        };

        if (count >= 8 &&
            header.Take(8).SequenceEqual(png))
            return ".png";

        if (count >= 12 &&
            System.Text.Encoding.ASCII
                .GetString(header, 0, 4) == "RIFF" &&
            System.Text.Encoding.ASCII
                .GetString(header, 8, 4) == "WEBP")
            return ".webp";

        return null;
    }
}

