using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniProject.API.Models;
using MiniProject.BLL.Services;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
namespace MiniProject.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CoursesController : ControllerBase
{
    private readonly ICourseService _courseService;
    private readonly IPurchaseService _purchaseService;

    public CoursesController(ICourseService courseService, IPurchaseService purchaseService)
    {
        _courseService = courseService;
        _purchaseService = purchaseService;
    }

    [HttpGet]
    public async Task<ActionResult<ApiResponse<IEnumerable<CourseDto>>>> GetAll(CancellationToken cancellationToken)
    {
        var courses = await _courseService.GetAllAsync(cancellationToken);
        var dtos = courses.Select(c => new CourseDto
        {
            Id = c.Id,
            Title = c.Title,
            Description = c.Description,
            Instructor = c.Instructor,
            Price = c.Price
        });
        return Ok(ApiResponse<IEnumerable<CourseDto>>.Ok(dtos));
    }

    [Authorize]
    [HttpPost("{id:guid}/purchase")]
    public async Task<ActionResult<ApiResponse<PurchaseResponseDto>>> Purchase(Guid id, [FromBody] PurchaseRequestDto request, CancellationToken cancellationToken)
    {
        var userId = GetUserIdFromClaims();
        if (userId == Guid.Empty)
        {
            return Unauthorized(ApiResponse<PurchaseResponseDto>.BadRequest("Invalid user", "AUTH_INVALID_USER"));
        }

        var success = await _purchaseService.PurchaseCourseAsync(userId, id, request.PaymentMethodNonce ?? string.Empty, cancellationToken);
        if (!success)
        {
            return BadRequest(ApiResponse<PurchaseResponseDto>.BadRequest("Purchase failed", "PURCHASE_FAILED"));
        }

        var response = new PurchaseResponseDto { Success = true, Message = "Purchase successful" };
        return Ok(ApiResponse<PurchaseResponseDto>.Ok(response, "Purchase successful", "PURCHASE_SUCCESS"));
    }

    [Authorize]
    [HttpGet("mine")]
    public async Task<ActionResult<ApiResponse<IEnumerable<CourseDto>>>> MyCourses(CancellationToken cancellationToken)
    {
        var userId = GetUserIdFromClaims();
        if (userId == Guid.Empty)
        {
            return Unauthorized(ApiResponse<IEnumerable<CourseDto>>.BadRequest("Invalid user", "AUTH_INVALID_USER"));
        }

        var courses = await _purchaseService.GetPurchasedCoursesAsync(userId, cancellationToken);

        var dtos = courses.Select(p => new CourseDto
        {
            Id = p.Id,
            Title = p.Title,
            Description = p.Description,
            Instructor = p.Instructor,
            Price = p.Price
        });

        return Ok(ApiResponse<IEnumerable<CourseDto>>.Ok(dtos));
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