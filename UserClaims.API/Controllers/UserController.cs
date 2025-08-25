// UserController.cs
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UserClaims.Application.Abstraction;
using UserClaims.Domain.DTOs;
using UserClaims.Domain.Models;

namespace UserClaims.API.Controllers;

[Route("api/[controller]/[action]")]
[ApiController]
// [Authorize]
public class UserController : Controller
{
    private readonly IUserService _service;

    public UserController(IUserService service)
    {
        _service = service;
    }



    [HttpPost]
    public async Task<IActionResult> Create([FromForm] UserDTO model)
    {
        var result = await _service.Create(model);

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
    public async Task<List<User>> GetAll()
    {
        return await _service.GetAll();
    }
}