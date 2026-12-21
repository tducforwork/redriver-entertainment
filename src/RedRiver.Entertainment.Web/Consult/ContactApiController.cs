using Microsoft.AspNetCore.Mvc;

namespace RedRiver.Entertainment.Web.Consult;

/// <summary>Đường gửi cho script của form; chỉ nhận, không đọc được yêu cầu nào.</summary>
[Route("api/contact")]
// Mã chống giả mạo được kiểm trong ConsultIntake, sau công tắc và giới hạn tần suất, để trả đúng thông báo.
[IgnoreAntiforgeryToken]
public sealed class ContactApiController(ConsultIntake intake) : Controller
{
    [HttpPost]
    public async Task<IActionResult> Post()
    {
        IntakeResult result = await intake.ProcessAsync(HttpContext);
        object body = result.Ok ? new { ok = true } : new { ok = false, code = result.Code, errors = result.Errors };
        return StatusCode(result.Status, body);
    }
}
