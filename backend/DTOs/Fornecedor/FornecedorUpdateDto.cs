using Backend.DTOs.Contato;
using Backend.DTOs.Endereco;    
using System.ComponentModel.DataAnnotations;

namespace Backend.DTOs.Fornecedor
{
    public class FornecedorUpdateDto
    {
        [Required]
        public string RazaoSocial { get; set; } = string.Empty;

        public string NomeFantasia { get; set; } = string.Empty;

        [Required]
        public EnderecoDto Endereco { get; set; } = null!;

        [Required]
        public ContatoDto Contato { get; set; } = null!;
    }
}
