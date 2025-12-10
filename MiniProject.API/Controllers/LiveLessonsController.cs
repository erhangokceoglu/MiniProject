using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniProject.API.Models;
using MiniProject.BLL.DTOs.LiveLessonDtos;
using MiniProject.BLL.Services;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
namespace MiniProject.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class LiveLessonsController : ControllerBase
{
    private readonly ILiveLessonService _liveLessonService;

    public LiveLessonsController(ILiveLessonService liveLessonService)
    {
        _liveLessonService = liveLessonService;
    }

    [Authorize]
    [HttpPost]
    public async Task<ActionResult<ApiResponse<LiveLessonResponseDto>>> Create([FromBody] LiveLessonCreateRequestDto request, CancellationToken cancellationToken)
    {
        var userId = GetUserIdFromClaims();
        if (userId == Guid.Empty)
            return Unauthorized(ApiResponse<LiveLessonResponseDto>.BadRequest("Invalid user", "AUTH_INVALID_USER"));

        var created = await _liveLessonService.CreateRequestAsync(userId, request.Title, request.Description, request.PreferredAtUtc, cancellationToken);

        var dto = new LiveLessonResponseDto
        {
            Id = created.Id,
            Title = created.Title,
            Description = created.Description,
            PreferredAtUtc = created.PreferredAtUtc,
            Status = created.Status.ToString(),
            AssignedInstructorId = created.AssignedInstructorId,
            AssignedInstructorName = created.AssignedInstructorName,
            NotifiedAtUtc = created.NotifiedAtUtc,
            NotificationMessage = created.NotificationMessage
        };

        return Ok(ApiResponse<LiveLessonResponseDto>.Ok(dto, "Request created", "LL_REQUEST_CREATED"));
    }

    [Authorize]
    [HttpGet("mine")]
    public async Task<ActionResult<ApiResponse<IEnumerable<LiveLessonResponseDto>>>> MyRequests(CancellationToken cancellationToken)
    {
        var userId = GetUserIdFromClaims();
        if (userId == Guid.Empty)
            return Unauthorized(ApiResponse<IEnumerable<LiveLessonResponseDto>>.BadRequest("Invalid user", "AUTH_INVALID_USER"));

        var list = await _liveLessonService.GetRequestsByStudentAsync(userId, cancellationToken);
        var dtos = list.Select(l => new LiveLessonResponseDto
        {
            Id = l.Id,
            Title = l.Title,
            Description = l.Description,
            PreferredAtUtc = l.PreferredAtUtc,
            Status = l.Status.ToString(),
            AssignedInstructorId = l.AssignedInstructorId,
            AssignedInstructorName = l.AssignedInstructorName,
            NotifiedAtUtc = l.NotifiedAtUtc,
            NotificationMessage = l.NotificationMessage
        });

        return Ok(ApiResponse<IEnumerable<LiveLessonResponseDto>>.Ok(dtos));
    }

    [Authorize(Roles = "Instructor")]
    [HttpGet("assigned")]
    public async Task<ActionResult<ApiResponse<IEnumerable<LiveLessonResponseDto>>>> AssignedToMe(CancellationToken cancellationToken)
    {
        var instructorId = GetUserIdFromClaims();
        if (instructorId == Guid.Empty)
            return Unauthorized(ApiResponse<IEnumerable<LiveLessonResponseDto>>.BadRequest("Invalid user", "AUTH_INVALID_USER"));

        var list = await _liveLessonService.GetAssignedRequestsForInstructorAsync(instructorId, cancellationToken);
        var dtos = list.Select(l => new LiveLessonResponseDto
        {
            Id = l.Id,
            Title = l.Title,
            Description = l.Description,
            PreferredAtUtc = l.PreferredAtUtc,
            Status = l.Status.ToString(),
            AssignedInstructorId = l.AssignedInstructorId,
            AssignedInstructorName = l.AssignedInstructorName,
            NotifiedAtUtc = l.NotifiedAtUtc,
            NotificationMessage = l.NotificationMessage
        });

        return Ok(ApiResponse<IEnumerable<LiveLessonResponseDto>>.Ok(dtos));
    }

    private Guid GetUserIdFromClaims()
    {
        var sub = User.FindFirst(JwtRegisteredClaimNames.Sub)?.Value;
        if (Guid.TryParse(sub, out var id))
            return id;

        var nameId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (Guid.TryParse(nameId, out id))
            return id;

        return Guid.Empty;
    }
}