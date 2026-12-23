namespace RedRiver.Entertainment.Core.Site;

/// <summary>
/// Dựng thuộc tính <c>srcset</c> cho ảnh tràn viền để điện thoại không phải tải ảnh dành cho màn hình rộng. Hàm thuần: URL của
/// từng bề rộng do người gọi cung cấp (Umbraco tạo URL cắt ảnh).
/// </summary>
public static class ResponsiveImages
{
    private static readonly int[] _steps = [480, 768, 1200];

    /// <summary>Thêm mốc cho màn hình máy tính phổ biến; chỉ dùng cho ảnh rộng hơn 1600 để HTML của ảnh khác không dài thêm.</summary>
    private static readonly int[] _wideSteps = [.. _steps, 1440, 1920];

    /// <summary>
    /// Danh sách ứng viên tăng dần theo bề rộng; bề rộng đích luôn là ứng viên cuối. Bỏ các mốc nhỏ hơn đích nhưng không nhỏ hơn
    /// bề rộng ảnh gốc (không phóng to). Null khi không có mốc nào nhỏ hơn đích, tức không cần <c>srcset</c>.
    /// </summary>
    public static string? SrcSet(int targetWidth, int sourceWidth, Func<int, string> urlFor)
    {
        List<int> widths = [.. (targetWidth > 1600 ? _wideSteps : _steps).Where(step => step < targetWidth && (sourceWidth <= 0 || step < sourceWidth))];
        if (widths.Count == 0)
        {
            return null;
        }

        widths.Add(targetWidth);
        return string.Join(", ", widths.Select(width => $"{urlFor(width)} {width}w"));
    }
}
