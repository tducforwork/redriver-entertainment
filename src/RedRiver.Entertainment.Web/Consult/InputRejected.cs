namespace RedRiver.Entertainment.Web.Consult;

/// <summary>
/// Phản hồi 400 của API tư vấn. Giao diện Backoffice thay mọi phản hồi lỗi thiếu <c>type</c>, <c>title</c>, <c>status</c>
/// bằng lỗi chung, làm mất danh sách mục sai; ba trường này giữ nguyên phần còn lại.
/// </summary>
public abstract record InputRejected
{
    public string Type => "Error";

    public string Title => "Dữ liệu chưa hợp lệ";

    public int Status => StatusCodes.Status400BadRequest;
}
