using Backend.Enums;

namespace Backend.DTOs.Funcionario
{
    public class FuncionarioResumoDto
    {
        public int FuncionarioId { get; set; }

        public string Nome { get; set; } = string.Empty;

        public CargoFuncionario Cargo { get; set; }
    }
}
