using ControleEstoque.API.Data;

using Estoque.API.DTOs;
using Estoque.API.Models;
using Microsoft.EntityFrameworkCore;

namespace Estoque.API.Servicos
{
    public class FormaPagamentoService : IFormaPagamentoService
    {
        private readonly AppDbContext _contexto;

        public FormaPagamentoService(AppDbContext contexto)
        {
            _contexto = contexto;
        }

        public async Task<IEnumerable<FormaPagamentoDto>> ObterTodosAsync()
        {
            return await _contexto.FormasPagamento
                .Select(f => new FormaPagamentoDto
                {
                    Id = f.Id,
                    Nome = f.Nome,
                    Ativo = f.Ativo
                })
                .ToListAsync();
        }

        public async Task<FormaPagamentoDto?> ObterPorIdAsync(int id)
        {
            return await _contexto.FormasPagamento
                .Where(f => f.Id == id)
                .Select(f => new FormaPagamentoDto
                {
                    Id = f.Id,
                    Nome = f.Nome,
                    Ativo = f.Ativo
                })
                .FirstOrDefaultAsync();
        }

        public async Task<FormaPagamentoDto> CriarAsync(CriarFormaPagamentoDto dto)
        {
            var forma = new FormaPagamento
            {
                Nome = dto.Nome,
                Ativo = dto.Ativo
            };

            _contexto.FormasPagamento.Add(forma);

            await _contexto.SaveChangesAsync();

            return new FormaPagamentoDto
            {
                Id = forma.Id,
                Nome = forma.Nome,
                Ativo = forma.Ativo
            };
        }

        public async Task AtualizarAsync(AtualizarFormaPagamentoDto dto)
        {
            var forma = await _contexto.FormasPagamento
                .FirstOrDefaultAsync(f => f.Id == dto.Id);

            if (forma == null)
                return;

            forma.Nome = dto.Nome;
            forma.Ativo = dto.Ativo;

            await _contexto.SaveChangesAsync();
        }

        public async Task RemoverAsync(int id)
        {
            var forma = await _contexto.FormasPagamento
                .FirstOrDefaultAsync(f => f.Id == id);

            if (forma == null)
                return;

            _contexto.FormasPagamento.Remove(forma);

            await _contexto.SaveChangesAsync();
        }
    }
}