using AdocaoPet.Models.Enuns;

namespace AdocaoPet.Models
{
    public class Usuario
    {
        public int Id { get; set; }
        public string Nome { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Cpf { get; set; } = string.Empty;
        public string Telefone { get; set; } = string.Empty;
        public string Cidade { get; set; } = string.Empty;
        public DateTime DataCadastro { get; set; }
        public TipoUsuarioEnum TipoUsuario { get; set; }

        private int ContarCaracteres(string dado)
        {
            return dado.Length;
        }

        public bool ValidarCpf()
        {
            return ContarCaracteres(Cpf) == 11;
        }
    }
}