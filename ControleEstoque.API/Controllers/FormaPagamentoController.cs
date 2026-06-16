using Estoque.API.DTOs;
using Estoque.API.Servicos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Estoque.API.Controladores
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class FormaPagamentoController : ControllerBase
    {
        private readonly IFormaPagamentoService _formaPagamentoService;

        public FormaPagamentoController(
            IFormaPagamentoService formaPagamentoService)
        {
            _formaPagamentoService = formaPagamentoService;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var formas =
                await _formaPagamentoService.ObterTodosAsync();

            return Ok(formas);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var forma =
                await _formaPagamentoService.ObterPorIdAsync(id);

            if (forma == null)
                return NotFound();

            return Ok(forma);
        }

        [HttpPost]
        [Authorize(Roles = "Gerente")]
        public async Task<IActionResult> Post(
            CriarFormaPagamentoDto dto)
        {
            var forma =
                await _formaPagamentoService.CriarAsync(dto);

            return Ok(forma);
        }

        [HttpPut]
        [Authorize(Roles = "Gerente")]
        public async Task<IActionResult> Put(
            AtualizarFormaPagamentoDto dto)
        {
            await _formaPagamentoService.AtualizarAsync(dto);

            return NoContent();
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Gerente")]
        public async Task<IActionResult> Delete(int id)
        {
            await _formaPagamentoService.RemoverAsync(id);

            return NoContent();
        }
    }
}