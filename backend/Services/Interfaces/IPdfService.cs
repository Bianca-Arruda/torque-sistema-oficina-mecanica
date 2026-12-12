using Backend.DTOs.Agendamento;
using Backend.DTOs.Funcionario;
using Backend.DTOs.Estoque;
using Backend.DTOs.Fornecedor;
using Backend.DTOs.Veiculo;
using Backend.DTOs.OrdemServico;
using Backend.DTOs.Cliente;


namespace Backend.Services.Interfaces
{
    public interface IPdfService
    {
        byte[] GerarAgendamento(
            AgendamentoResponseDto agendamento
        );

        byte[] GerarFuncionario(
            FuncionarioResponseDto funcionario
        );

        byte[] GerarEstoque(
            EstoqueResponseDto estoque
        );

        byte[] GerarFornecedor(
            FornecedorResponseDto fornecedor
        );

        byte[] GerarVeiculo(VeiculoResponseDto veiculo);

        byte[] GerarOrdemServico(OrdemServicoResponseDto ordem);
    
        byte[] GerarEstoquesFornecedor(FornecedorResponseDto fornecedor);
    
        byte[] GerarAgendamentosVeiculo(
            VeiculoResponseDto veiculo
        );

        byte[] GerarOrdensVeiculo(
            VeiculoResponseDto veiculo
        );

        byte[] GerarCliente(
            ClienteResponseDto cliente
        );

        byte[] GerarAgendamentosCliente(
            ClienteResponseDto cliente);

        byte[] GerarOrdensCliente(
            ClienteResponseDto cliente);

        byte[] GerarVeiculosCliente(
            ClienteResponseDto cliente);
    }
}