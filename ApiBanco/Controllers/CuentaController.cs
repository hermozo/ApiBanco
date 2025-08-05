using ApiBanco.Models;
using ApiBanco.Repositories;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ApiBanco.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CuentaController : ControllerBase
    {
        private readonly CuentaRepository _repo;
        public CuentaController(CuentaRepository repo) => _repo = repo;

        [HttpPost]
        public async Task<IActionResult> Add([FromBody] Cuenta cuenta)
        {
            var id = await _repo.AddCuentaAsync(cuenta);
            return Ok(new { id });
        }

        [HttpPost("abonar")]
        public async Task<IActionResult> Abonar(int cuentaId, decimal monto)
        {
            var ok = await _repo.AbonarAsync(cuentaId, monto);
            return ok ? Ok("Abono exitoso") : BadRequest("Error al abonar");
        }

        [HttpPost("retirar")]
        public async Task<IActionResult> Retirar(int cuentaId, decimal monto)
        {
            var ok = await _repo.RetirarAsync(cuentaId, monto);
            return ok ? Ok("Retiro exitoso") : BadRequest("Saldo insuficiente o cuenta no encontrada");
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var cuenta = await _repo.GetCuentaAsync(id);
            return cuenta == null ? NotFound() : Ok(cuenta);
        }

    }
}
