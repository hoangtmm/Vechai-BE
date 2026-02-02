using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Vechai.Infrastructure.Persistence;

namespace Vechai.Api.Controllers;

[ApiController]
[Route("api/health")]
public class HealthController : ControllerBase
{
    private readonly AppDbContext _db;
    public HealthController(AppDbContext db) => _db = db;

    [HttpGet("db")]
    public async Task<IActionResult> Db()
        => Ok(new { canConnect = await _db.Database.CanConnectAsync() });

    [HttpGet("categories")]
    public async Task<IActionResult> Categories()
    {
        // đổi tên DbSet theo đúng scaffold của bạn
        var data = await _db.categories.AsNoTracking().ToListAsync();
        return Ok(data);
    }
}