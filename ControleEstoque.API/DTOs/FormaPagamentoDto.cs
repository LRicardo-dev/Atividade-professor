namespace Estoque.API.DTOs
{
    public class FormaPagamentoDto
    {
        public int Id { get; set; }

        public string Nome { get; set; } = string.Empty;

        public bool Ativo { get; set; }
    }

    public class CriarFormaPagamentoDto
    {
        public string Nome { get; set; } = string.Empty;

        public bool Ativo { get; set; } = true;
    }

    public class AtualizarFormaPagamentoDto
    {
        public int Id { get; set; }

        public string Nome { get; set; } = string.Empty;

        public bool Ativo { get; set; }
    }
}