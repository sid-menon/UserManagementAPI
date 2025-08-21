using Microsoft.AspNetCore.Mvc;
using UserManagementAPI.Models;

namespace UserManagementAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UsersController : ControllerBase
{
    // In-memory store for demo; replace with DB in real apps.
    private static readonly List<User> Users = new();

    [HttpGet]                   // GET /api/users
    public IActionResult GetAll() => Ok(Users);

    [HttpGet("{id:int}")]       // GET /api/users/1
    public IActionResult Get(int id)
        => Users.FirstOrDefault(u => u.Id == id) is { } u ? Ok(u) : NotFound();

    [HttpPost]                  // POST /api/users
    public IActionResult Create([FromBody] User input)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);    // validation
        input.Id = Users.Count == 0 ? 1 : Users.Max(u => u.Id) + 1;
        Users.Add(input);
        return CreatedAtAction(nameof(Get), new { id = input.Id }, input);
    }

    [HttpPut("{id:int}")]       // PUT /api/users/1
    public IActionResult Update(int id, [FromBody] User input)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);
        var user = Users.FirstOrDefault(u => u.Id == id);
        if (user is null) return NotFound();
        user.Name = input.Name; user.Email = input.Email;
        return NoContent();
    }

    [HttpDelete("{id:int}")]    // DELETE /api/users/1
    public IActionResult Delete(int id)
    {
        var user = Users.FirstOrDefault(u => u.Id == id);
        if (user is null) return NotFound();
        Users.Remove(user);
        return NoContent();
    }
}
