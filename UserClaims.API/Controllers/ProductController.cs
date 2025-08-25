using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UserClaims.Application.Abstraction;
using UserClaims.Domain.DTOs;
using UserClaims.Domain.Models;

namespace UserClaims.API.Controllers;

[Route("api/[controller]/[action]")]
[ApiController]
[Authorize]
public class ProductController : Controller
{
    private readonly IProductService _service;

    public ProductController(IProductService service)
    {
        _service = service;
    }
    
    
    [HttpPost]
    public async Task<IActionResult> Create([FromForm] ProductDTO model)
    {

        if (model.Photo != null)
        {
            return BadRequest("Photo is required!");
        }

        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        if (string.IsNullOrWhiteSpace(userId))
        {
            return BadRequest("UserId da xatolik!");
        }

        var id = Guid.Parse(userId);
        
        var result = await _service.Create(id, model);

        if (string.IsNullOrWhiteSpace(result) || result == null)
        {
            return BadRequest("Xatolik!");
        }

        return Ok(result);
    }


    [HttpDelete]
    public async Task<ActionResult<string>> Delete([FromForm] Guid id)
    {
        var result = await _service.Delete(id);

        if (string.IsNullOrWhiteSpace(result) || result == null)
        {
            return BadRequest("Bunday user yo'q");
        }

        return result;
    }


    [HttpGet]
    public async Task<List<Product>> GetAll()
    {
        return await _service.GetAll();
    }
}