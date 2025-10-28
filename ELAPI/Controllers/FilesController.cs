using MongoDB.Bson;
using MongoDB.Driver;
using MongoDB.Driver.GridFS; // Dòng này bây giờ sẽ hoạt động
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Authorization;

namespace ELAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class FilesController : ControllerBase
{
    private readonly IGridFSBucket _gridFsBucket;

    public FilesController(IMongoDatabase database)
    {
        // Khởi tạo GridFSBucket để làm việc với file
        _gridFsBucket = new GridFSBucket(database);
    }

    // Endpoint để tải file lên (yêu cầu quyền Admin)
    [HttpPost("upload")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Upload(IFormFile file)
    {
        if (file == null || file.Length == 0)
        {
            return BadRequest("Không có file nào được chọn.");
        }

        // Mở luồng đọc từ file được gửi lên
        using var stream = file.OpenReadStream();

        // Thiết lập các thông tin metadata cho file
        var options = new GridFSUploadOptions
        {
            Metadata = new BsonDocument
            {
                { "contentType", file.ContentType }
            }
        };

        // Upload file vào GridFS và nhận lại ID
        var fileId = await _gridFsBucket.UploadFromStreamAsync(file.FileName, stream, options);

        // Trả về ID của file vừa upload dưới dạng chuỗi
        return Ok(new { FileId = fileId.ToString() });
    }

    // Endpoint để tải file xuống (cho phép tất cả mọi người truy cập)
    [HttpGet("{id}")]
    [AllowAnonymous]
    public async Task<IActionResult> Download(string id)
    {
        if (!ObjectId.TryParse(id, out var objectId))
        {
            return BadRequest("ID file không hợp lệ.");
        }

        try
        {
            // Mở một luồng (stream) để đọc dữ liệu file từ GridFS
            var stream = await _gridFsBucket.OpenDownloadStreamAsync(objectId);

            // Lấy contentType từ metadata đã lưu lúc upload
            var contentType = stream.FileInfo.Metadata.GetValue("contentType", "application/octet-stream").AsString;

            // Trả về file. Trình duyệt sẽ tự động mở trình phát media
            return new FileStreamResult(stream, contentType)
            {
                
            };
        }
        catch (GridFSFileNotFoundException)
        {
            // Xử lý trường hợp không tìm thấy file
            return NotFound("Không tìm thấy file.");
        }
    }
}

