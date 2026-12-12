using AutoMapper;
using Backend.Models;
using Backend.DTOs.Contato;
using Backend.DTOs.Endereco;
using Backend.DTOs.Cliente;
using Backend.DTOs.Veiculo;
using Backend.DTOs.Agendamento;
using Backend.DTOs.OrdemServico;
using Backend.DTOs.Estoque;
using Backend.DTOs.Fornecedor;
using Backend.DTOs.Funcionario;

using Backend.Enums;

namespace Backend.Mappings
{
    public class AutoMapperProfile : Profile
    {
        public AutoMapperProfile()
        {

            CreateMap<Cliente, ClienteResponseDto>()
                .ReverseMap();

            CreateMap<ClienteCreateDto, Cliente>();

            CreateMap<ClienteUpdateDto, Cliente>();

            CreateMap<Cliente, ClienteResumoDto>()
                .ForMember(dest => dest.Nome,
                    opt => opt.MapFrom(src => src.Nome));

            CreateMap<Contato, ContatoDto>()
                .ReverseMap();


            CreateMap<Endereco, EnderecoDto>()
                .ReverseMap();

            CreateMap<Veiculo, VeiculoResponseDto>()
                .ForMember(dest => dest.AnoVeiculo,
                    opt => opt.MapFrom(src => src.Ano))
                .ForMember(dest => dest.TipoVeiculo,
                    opt => opt.MapFrom(src => src.TipoVeiculo.ToString()));

            CreateMap<VeiculoCreateDto, Veiculo>()
                .ForMember(dest => dest.Ano,
                    opt => opt.MapFrom(src => src.AnoVeiculo))
                .ForMember(dest => dest.TipoVeiculo,
                    opt => opt.MapFrom(src =>
                        Enum.Parse<TipoVeiculo>(src.TipoVeiculo)))
                .ForMember(dest => dest.ClienteId,
                    opt => opt.MapFrom(src => src.ClienteId));


            CreateMap<VeiculoUpdateDto, Veiculo>()
                .ForMember(dest => dest.Ano,
                    opt => opt.MapFrom(src => src.AnoVeiculo))
                .ForMember(dest => dest.TipoVeiculo,
                    opt => opt.MapFrom(src =>
                        Enum.Parse<TipoVeiculo>(src.TipoVeiculo)));

            CreateMap<Veiculo, VeiculoResumoDto>()
                .ForMember(dest => dest.AnoVeiculo,
                    opt => opt.MapFrom(src => src.Ano))
                .ForMember(dest => dest.TipoVeiculo,
                    opt => opt.MapFrom(src => src.TipoVeiculo.ToString()));

            CreateMap<Agendamento, AgendamentoResponseDto>();
            
            CreateMap<AgendamentoCreateDto, Agendamento>();

            CreateMap<Agendamento, AgendamentoResumoDto>();

            CreateMap<AgendamentoUpdateDto, Agendamento>()
                .ForMember(dest => dest.StatusAgendamento,
                opt => opt.MapFrom(src => Enum.Parse<StatusAgendamento>(src.StatusAgendamento)));

            CreateMap<OrdemServico, OrdemServicoResponseDto>()
                .ForMember(dest => dest.Funcionario,
                    opt => opt.MapFrom(src => src.Funcionario))
                .ForMember(dest => dest.Cliente,
                    opt => opt.MapFrom(src => src.Cliente))
                .ForMember(dest => dest.Veiculo,
                    opt => opt.MapFrom(src => src.Veiculo));
            

            CreateMap<OrdemServicoCreateDto, OrdemServico>();
            CreateMap<OrdemServicoUpdateDto, OrdemServico>();

            CreateMap<Estoque, EstoqueResponseDto>()
                .ForMember(dest => dest.NomePeca,
                    opt => opt.MapFrom(src => src.NomePeca));

            CreateMap<EstoqueCreateDto, Estoque>();
            CreateMap<EstoqueUpdateDto, Estoque>();

            CreateMap<Estoque, EstoqueResumoDto>();

            CreateMap<Funcionario, FuncionarioResponseDto>();
                
            CreateMap<FuncionarioCreateDto, Funcionario>();

            CreateMap<FuncionarioUpdateDto, Funcionario>();


            CreateMap<FornecedorCreateDto, Fornecedor>();

            CreateMap<Fornecedor, FornecedorResumoDto>()
                .ForMember(dest => dest.NomeFantasia,
                    opt => opt.MapFrom(src => src.NomeFantasia));
                
            CreateMap<Fornecedor, FornecedorResponseDto>()
                .ForMember(dest => dest.NomeFantasia,
                    opt => opt.MapFrom(src => src.NomeFantasia));

            CreateMap<FornecedorUpdateDto, Fornecedor>();

            CreateMap<Funcionario, FuncionarioResponseDto>();

            CreateMap<Funcionario, FuncionarioResumoDto>()
                .ForMember(dest => dest.Nome,
                    opt => opt.MapFrom(src => src.Nome))
                .ForMember(dest => dest.Cargo,
                    opt => opt.MapFrom(src => src.Usuario.Funcionario.Cargo));

            CreateMap<FuncionarioCreateDto, Funcionario>();

            CreateMap<FuncionarioUpdateDto, Funcionario>();

            CreateMap<Contato, ContatoDto>().ReverseMap();

            CreateMap<Endereco, EnderecoDto>().ReverseMap();

            CreateMap<OrdemServico, OrdemServicoResumoDto>()
                .ForMember(dest => dest.StatusOrdem,
                    opt => opt.MapFrom(src => src.StatusOrdem.ToString()));

        }

    }

}
