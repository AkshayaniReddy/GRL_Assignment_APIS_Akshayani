using Microsoft.AspNetCore.Mvc;
using TaskHub.Interfaces;
// using TaskHub.Models;

[ApiController]
[Route("api/users")]
public class UsersController : ControllerBase
{
    private readonly IUserService _service;

    public UsersController(IUserService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll() => Ok(await _service.GetAllUsersAsync());

    [HttpGet("{id}")]
    public async Task<IActionResult> Get(int id)
    {
        var user = await _service.GetUserByIdAsync(id);
        return user == null ? NotFound() : Ok(user);
    }

    [HttpPost]
    public async Task<IActionResult> Create(UserDTO dto)
    {
        var user = await _service.CreateUserAsync(dto);
        return CreatedAtAction(nameof(Get), new { id = user.Id }, user);
    }

   [HttpPut("{id}")]
public async Task<IActionResult> Update(int id, [FromBody] UserDTO dto)
{
    var success = await _service.UpdateUserAsync(id, dto);
    return success ? NoContent() : NotFound();
}

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var success = await _service.DeleteUserAsync(id);
        return success ? NoContent() : NotFound();
    }
}
