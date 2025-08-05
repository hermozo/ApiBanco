using ApiBanco.Models;
using ApiBanco.Repositories;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ApiBanco.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ClienteController : ControllerBase
    {
        private readonly ClienteRepository _repo;
        public ClienteController(ClienteRepository repo) => _repo = repo;

        [HttpPost]
        public async Task<IActionResult> Add([FromBody] Cliente cliente)
        {
            var id = await _repo.AddClientAsync(cliente);
            return Ok(new { id });
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var lista = await _repo.GetAllAsync();
            return Ok(lista);
        }

    }
}
