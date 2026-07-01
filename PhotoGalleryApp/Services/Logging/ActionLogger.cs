using System.Security.Claims;
using PhotoGalleryApp.Data;
using PhotoGalleryApp.Models;

namespace PhotoGalleryApp.Services.Logging
{
    public class ActionLogger : IActionLogger
    {
        private readonly ApplicationDbContext _context;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public ActionLogger(
            ApplicationDbContext context,
            IHttpContextAccessor httpContextAccessor)
        {
            _context = context;
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task LogAsync(
            string operation,
            string entityName,
            string? entityId = null)
        {
            var httpContext = _httpContextAccessor.HttpContext;
            var user = httpContext?.User;

            var log = new ActionLog
            {
                UserId = user?.FindFirstValue(ClaimTypes.NameIdentifier),
                UserName = user?.Identity?.IsAuthenticated == true
                    ? user.Identity.Name ?? "Unknown"
                    : "Anonymous",
                Operation = operation,
                EntityName = entityName,
                EntityId = entityId,
                CreatedAt = DateTime.UtcNow,
                IpAddress = httpContext?.Connection.RemoteIpAddress?.ToString()
            };

            _context.ActionLogs.Add(log);
            await _context.SaveChangesAsync();
        }
    }
}