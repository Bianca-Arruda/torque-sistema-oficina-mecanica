using Backend.DTOs.Agendamento;
using Backend.DTOs.Funcionario;
using Backend.DTOs.Estoque;
using Backend.DTOs.Fornecedor;
using Backend.DTOs.Veiculo;
using Backend.DTOs.OrdemServico;
using Backend.DTOs.Cliente;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using Backend.Services.Interfaces;

namespace Backend.Services
{
    public class PdfService : IPdfService
    {
        public byte[] GerarAgendamento(AgendamentoResponseDto agendamento)
        {
            var logo = File.ReadAllBytes("Assets/logo-torque.png");

            return Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Margin(30);

                    page.Header()
                        .Row(row =>
                        {
                            row.ConstantItem(40)
                                .Height(38)
                                .Image(logo);

                            row.RelativeItem()
                                .Column(col =>
                                {
                                    col.Item()
                                        .Text("TORQUE")
                                        .FontSize(20)
                                        .Bold();

                                    col.Item()
                                        .Text("Comprovante de Agendamento")
                                        .FontSize(12);
                                });
                        });

                    page.Content()
                        .PaddingVertical(20)
                        .Column(col =>
                        {
                            col.Spacing(10);

                            col.Item().Text($"Serviço: {agendamento.ServicoDesejado}");

                            col.Item().Text(
                                $"Data/Hora: {agendamento.DataHoraAgendamento:dd/MM/yyyy HH:mm}");

                            col.Item().Text(
                                $"Status: {agendamento.StatusAgendamento}");

                            col.Item().Text(
                                $"Cliente: {agendamento.Cliente?.Nome}");

                            col.Item().Text(
                                $"Veículo: {agendamento.Veiculo?.Marca} {agendamento.Veiculo?.Modelo}");

                            col.Item().Text(
                                $"Placa: {agendamento.Veiculo?.Placa}");
                        });

                    page.Footer()
                        .AlignCenter()
                        .Text(text =>
                        {
                            text.Span("Torque - Sistema de Gestão para Oficinas");
                        });
                });
            })
            .GeneratePdf();
        }
        
        public byte[] GerarFuncionario(FuncionarioResponseDto funcionario)
        {
            var logo = File.ReadAllBytes("Assets/logo-torque.png");

            return Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Margin(30);

                    page.Header()
                        .Row(row =>
                        {
                            row.ConstantItem(40)
                                .Height(38)
                                .Image(logo);

                            row.RelativeItem()
                                .Column(col =>
                                {
                                    col.Item()
                                        .Text("TORQUE")
                                        .FontSize(20)
                                        .Bold();

                                    col.Item()
                                        .Text("Ficha de Funcionário")
                                        .FontSize(12);
                                });
                        });

                    page.Content()
                        .PaddingVertical(20)
                        .Column(col =>
                        {
                            col.Spacing(10);

                            col.Item().Text(
                                $"Nome: {funcionario.Nome}");

                            col.Item().Text(
                                $"Cargo: {funcionario.Cargo}");

                            col.Item().Text(
                                $"Email: {funcionario.Contato?.Email}");

                            col.Item().Text(
                                $"Telefone: {funcionario.Contato?.Telefone}");

                            col.Item().Text(
                                $"CPF: {funcionario.Contato?.Cpf}");

                            col.Item().Text(
                                $"RG: {funcionario.Contato?.Rg}");

                            col.Item().Text(
                                $"Endereço: {funcionario.Endereco?.Rua}, {funcionario.Endereco?.Numero}");

                            col.Item().Text(
                                $"Bairro: {funcionario.Endereco?.Bairro}");

                            col.Item().Text(
                                $"Cidade: {funcionario.Endereco?.Cidade}");

                            col.Item().Text(
                                $"Estado: {funcionario.Endereco?.Estado}");
                        });

                    page.Footer()
                        .AlignCenter()
                        .Text("Torque - Sistema de Gestão para Oficinas");
                });
            })
            .GeneratePdf();
        }
    
        public byte[] GerarEstoque(EstoqueResponseDto estoque)
        {
            var logo = File.ReadAllBytes("Assets/logo-torque.png");

            return Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Margin(30);

                    page.Header()
                        .Row(row =>
                        {
                            row.ConstantItem(40)
                                .Height(38)
                                .Image(logo);

                            row.RelativeItem()
                                .Column(col =>
                                {
                                    col.Item()
                                        .Text("TORQUE")
                                        .FontSize(20)
                                        .Bold();

                                    col.Item()
                                        .Text("Relatório de Estoque")
                                        .FontSize(12);
                                });
                        });

                    page.Content()
                        .PaddingVertical(20)
                        .Column(col =>
                        {
                            col.Spacing(10);

                            col.Item().Text(
                                $"Nome da Peça: {estoque.NomePeca}");

                            col.Item().Text(
                                $"Código: {estoque.CodigoReferenciaPeca}");

                            col.Item().Text(
                                $"Quantidade Disponível: {estoque.QuantidadeDisponivelPeca}");

                            col.Item().Text(
                                $"Preço Unitário: R$ {estoque.PrecoUnitarioPeca:N2}");

                            col.Item().Text(
                                $"Fornecedor: {estoque.Fornecedor?.NomeFantasia}");
                        });

                    page.Footer()
                        .AlignCenter()
                        .Text(text =>
                        {
                            text.Span("Torque - Sistema de Gestão para Oficinas");
                        });
                });
            })
            .GeneratePdf();
        }
    
        public byte[] GerarFornecedor(FornecedorResponseDto fornecedor)
        {
            var logo = File.ReadAllBytes("Assets/logo-torque.png");

            return Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Margin(30);

                    page.Header()
                        .Row(row =>
                        {
                            row.ConstantItem(40)
                                .Height(38)
                                .Image(logo);

                            row.RelativeItem()
                                .Column(col =>
                                {
                                    col.Item()
                                        .Text("TORQUE")
                                        .FontSize(20)
                                        .Bold();

                                    col.Item()
                                        .Text("Relatório de Fornecedor")
                                        .FontSize(12);
                                });
                        });

                    page.Content()
                        .PaddingVertical(20)
                        .Column(col =>
                        {
                            col.Spacing(10);

                            col.Item().Text(
                                $"Razão Social: {fornecedor.RazaoSocial}");

                            col.Item().Text(
                                $"Nome Fantasia: {fornecedor.NomeFantasia}");

                            col.Item().Text(
                                $"Email: {fornecedor.Contato?.Email}");

                            col.Item().Text(
                                $"Telefone: {fornecedor.Contato?.Telefone}");

                            col.Item().Text(
                                $"CPF: {fornecedor.Contato?.Cpf}");

                            col.Item().Text(
                                $"CNPJ: {fornecedor.Contato?.Cnpj}");

                            col.Item().Text(
                                $"Rua: {fornecedor.Endereco?.Rua}");

                            col.Item().Text(
                                $"Número: {fornecedor.Endereco?.Numero}");

                            col.Item().Text(
                                $"Bairro: {fornecedor.Endereco?.Bairro}");

                            col.Item().Text(
                                $"Cidade: {fornecedor.Endereco?.Cidade}");

                            col.Item().Text(
                                $"Estado: {fornecedor.Endereco?.Estado}");

                            col.Item().Text(
                                $"CEP: {fornecedor.Endereco?.Cep}");
                        });

                    page.Footer()
                        .AlignCenter()
                        .Text(text =>
                        {
                            text.Span("Torque - Sistema de Gestão para Oficinas");
                        });
                });
            })
            .GeneratePdf();
        }
    
        public byte[] GerarVeiculo(VeiculoResponseDto veiculo)
        {
            var logo = File.ReadAllBytes("Assets/logo-torque.png");

            return Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Margin(30);

                    page.Header()
                        .Row(row =>
                        {
                            row.ConstantItem(40)
                                .Height(38)
                                .Image(logo);

                            row.RelativeItem()
                                .Column(col =>
                                {
                                    col.Item()
                                        .Text("TORQUE")
                                        .FontSize(20)
                                        .Bold();

                                    col.Item()
                                        .Text("Relatório de Veículo")
                                        .FontSize(12);
                                });
                        });

                    page.Content()
                        .PaddingVertical(20)
                        .Column(col =>
                        {
                            col.Spacing(10);

                            col.Item().Text(
                                $"Marca: {veiculo.Marca}");

                            col.Item().Text(
                                $"Modelo: {veiculo.Modelo}");

                            col.Item().Text(
                                $"Ano: {veiculo.AnoVeiculo}");

                            col.Item().Text(
                                $"Placa: {veiculo.Placa}");

                            col.Item().Text(
                                $"Tipo: {veiculo.TipoVeiculo}");

                            col.Item().Text(
                                $"Cliente: {veiculo.Cliente?.Nome}");
                        });

                    page.Footer()
                        .AlignCenter()
                        .Text(text =>
                        {
                            text.Span(
                                "Torque - Sistema de Gestão para Oficinas");
                        });
                });
            })
            .GeneratePdf();
        }

        public byte[] GerarOrdemServico(
            OrdemServicoResponseDto ordem)
        {
            var logo = File.ReadAllBytes("Assets/logo-torque.png");

            return Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Margin(30);

                    page.Header()
                        .Row(row =>
                        {
                            row.ConstantItem(40)
                                .Height(38)
                                .Image(logo);

                            row.RelativeItem()
                                .Column(col =>
                                {
                                    col.Item()
                                        .Text("TORQUE")
                                        .FontSize(20)
                                        .Bold();

                                    col.Item()
                                        .Text("Ordem de Serviço")
                                        .FontSize(12);
                                });
                        });

                    page.Content()
                        .PaddingVertical(20)
                        .Column(col =>
                        {
                            col.Spacing(10);

                            col.Item().Text(
                                $"Serviço: {ordem.NomeServico}");

                            col.Item().Text(
                                $"Data de Abertura: {ordem.DataAbertura:dd/MM/yyyy}");

                            col.Item().Text(
                                $"Previsão de Conclusão: {ordem.DataPrevisaoConclusao:dd/MM/yyyy}");

                            col.Item().Text(
                                $"Status: {ordem.StatusOrdem}");

                            col.Item().Text(
                                $"Valor Total: R$ {ordem.ValorTotalOrdem:N2}");

                            col.Item().Text(
                                $"Observação: {ordem.Observacao}");

                            col.Item().Text(
                                $"Cliente: {ordem.Cliente?.Nome}");

                            col.Item().Text(
                                $"Veículo: {ordem.Veiculo?.Marca} {ordem.Veiculo?.Modelo}");

                            col.Item().Text(
                                $"Funcionário: {ordem.Funcionario?.Nome}");
                        });

                    page.Footer()
                        .AlignCenter()
                        .Text(text =>
                        {
                            text.Span(
                                "Torque - Sistema de Gestão para Oficinas");
                        });
                });
            })
            .GeneratePdf();
        }

        public byte[] GerarEstoquesFornecedor(
            FornecedorResponseDto fornecedor)
        {
            var logo = File.ReadAllBytes("Assets/logo-torque.png");

            return Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Margin(30);

                    page.Header()
                        .Row(row =>
                        {
                            row.ConstantItem(40)
                                .Height(38)
                                .Image(logo);

                            row.RelativeItem()
                                .Column(col =>
                                {
                                    col.Item()
                                        .Text("TORQUE")
                                        .FontSize(20)
                                        .Bold();

                                    col.Item()
                                        .Text("Estoques do Fornecedor")
                                        .FontSize(12);
                                });
                        });

                    page.Content()
                        .Column(col =>
                        {
                            col.Spacing(10);

                            col.Item().Text(
                                $"Fornecedor: {fornecedor.NomeFantasia}"
                            ).Bold();

                            foreach (var estoque in fornecedor.Estoques)
                            {
                                col.Item().Border(1).Padding(5)
                                    .Column(item =>
                                    {
                                        item.Item().Text(
                                            $"Peça: {estoque.NomePeca}");
            
                                        item.Item().Text(                               
                                            $"Quantidade: {estoque.QuantidadeDisponivelPeca}");

                                        item.Item().Text(
                                            $"Preço: R$ {estoque.PrecoUnitarioPeca:N2}");
                                    });
                            }
                        });

                    page.Footer()
                        .AlignCenter()
                        .Text("Torque - Sistema de Gestão para Oficinas");
                });
            })
            .GeneratePdf();
        }           

        public byte[] GerarAgendamentosVeiculo(
            VeiculoResponseDto veiculo)
        {
            var logo = File.ReadAllBytes("Assets/logo-torque.png");

            return Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Margin(30);
        
                    page.Header()
                        .Text($"Agendamentos - {veiculo.Placa}")
                        .Bold()
                        .FontSize(18);

                    page.Content()
                        .Column(col =>
                        {
                            foreach (var a in veiculo.Agendamentos)
                            {
                                col.Item()
                                    .Border(1)
                                    .Padding(5)
                                    .Column(item =>
                                    {
                                        item.Item().Text(
                                            $"Data: {a.DataHoraAgendamento:dd/MM/yyyy HH:mm}");

                                        item.Item().Text(
                                            $"Serviço: {a.ServicoDesejado}");

                                        item.Item().Text(
                                            $"Status: {a.StatusAgendamento}");
                                    });
                            }
                        });
                });
            })
            .GeneratePdf();
        }

        public byte[] GerarOrdensVeiculo(
            VeiculoResponseDto veiculo)
        {
            var logo = File.ReadAllBytes("Assets/logo-torque.png");

            return Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Margin(30);

                    page.Header()
                        .Text($"Ordens de Serviço - {veiculo.Placa}")
                        .Bold()
                        .FontSize(18);

                    page.Content()
                        .Column(col =>
                        {
                            foreach (var o in veiculo.OrdemServicos)
                            {
                                col.Item()
                                    .Border(1)
                                    .Padding(5)
                                    .Column(item =>
                                    {
                                        item.Item().Text(
                                            $"Abertura: {o.DataAbertura:dd/MM/yyyy}");

                                        item.Item().Text(
                                            $"Previsão: {o.DataPrevisaoConclusao:dd/MM/yyyy}");

                                        item.Item().Text(
                                            $"Status: {o.StatusOrdem}");

                                        item.Item().Text(
                                            $"Valor: R$ {o.ValorTotalOrdem:N2}");
                                    });
                            }
                        });
                });
            })
            .GeneratePdf();
        }

        public byte[] GerarAgendamentosCliente(
            ClienteResponseDto cliente)
        {
            var logo = File.ReadAllBytes("Assets/logo-torque.png");

            return Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Margin(30);

                    page.Header().Row(row =>
                    {
                        row.ConstantItem(40)
                            .Height(38)
                            .Image(logo);

                        row.RelativeItem().Column(col =>
                        {
                            col.Item().Text("TORQUE")
                                .FontSize(20)
                                .Bold();

                            col.Item()
                                .Text("Agendamentos do Cliente");
                        });
                    });

                    page.Content().Column(col =>
                    {
                        col.Spacing(10);

                        col.Item()
                            .Text($"Cliente: {cliente.Nome}")
                            .Bold();

                        foreach (var agendamento in cliente.Agendamentos)
                        {
                            col.Item()
                                .Border(1)
                                .Padding(5)
                                .Column(item =>
                                {
                                    item.Item().Text(
                                        $"Data: {agendamento.DataHoraAgendamento:dd/MM/yyyy HH:mm}");

                                    item.Item().Text(
                                        $"Serviço: {agendamento.ServicoDesejado}");

                                    item.Item().Text(
                                        $"Status: {agendamento.StatusAgendamento}");
                                });
                        }
                    });

                    page.Footer()
                        .AlignCenter()
                        .Text("Torque - Sistema de Gestão para Oficinas");
                });
            })
            .GeneratePdf();
        }

        public byte[] GerarOrdensCliente(
            ClienteResponseDto cliente)
        {
            var logo = File.ReadAllBytes("Assets/logo-torque.png");

            return Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Margin(30);

                    page.Header().Row(row =>
                    {
                        row.ConstantItem(40)
                            .Height(38)
                            .Image(logo);

                        row.RelativeItem().Column(col =>
                        {
                            col.Item().Text("TORQUE")
                                .FontSize(20)
                                .Bold();

                            col.Item()
                                .Text("Ordens de Serviço do Cliente");
                        });
                    });

                    page.Content().Column(col =>
                    {
                        col.Spacing(10);

                        col.Item()
                            .Text($"Cliente: {cliente.Nome}")
                            .Bold();

                        foreach (var ordem in cliente.OrdemServicos)
                        {
                            col.Item()
                                .Border(1)
                                .Padding(5)
                                .Column(item =>
                                {
                                    item.Item().Text(
                                        $"Abertura: {ordem.DataAbertura:dd/MM/yyyy}");

                                    item.Item().Text(
                                        $"Previsão: {ordem.DataPrevisaoConclusao:dd/MM/yyyy}");

                                    item.Item().Text(
                                        $"Status: {ordem.StatusOrdem}");

                                    item.Item().Text(
                                        $"Valor: R$ {ordem.ValorTotalOrdem:N2}");
                                });
                        }
                    });

                    page.Footer()
                        .AlignCenter()
                        .Text("Torque - Sistema de Gestão para Oficinas");
                });
            })
            .GeneratePdf();
        }

        public byte[] GerarVeiculosCliente(
            ClienteResponseDto cliente)
        {
            var logo = File.ReadAllBytes("Assets/logo-torque.png");

            return Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Margin(30);

                    page.Header().Row(row =>
                    {
                        row.ConstantItem(40)
                            .Height(38)
                            .Image(logo);

                        row.RelativeItem().Column(col =>
                        {
                            col.Item().Text("TORQUE")
                                .FontSize(20)
                                .Bold();

                            col.Item()
                                .Text("Veículos do Cliente");
                        });
                    });

                    page.Content().Column(col =>
                    {
                        col.Spacing(10);

                        col.Item()
                            .Text($"Cliente: {cliente.Nome}")
                            .Bold();

                        foreach (var veiculo in cliente.Veiculos)
                        {
                            col.Item()
                                .Border(1)
                                .Padding(5)
                                .Column(item =>
                                {
                                    item.Item().Text(
                                        $"Marca: {veiculo.Marca}");

                                    item.Item().Text(
                                        $"Modelo: {veiculo.Modelo}");

                                    item.Item().Text(
                                        $"Ano: {veiculo.AnoVeiculo}");

                                    item.Item().Text(
                                        $"Placa: {veiculo.Placa}");

                                    item.Item().Text(
                                        $"Tipo: {veiculo.TipoVeiculo}");
                                });
                        }
                    });

                    page.Footer()
                        .AlignCenter()
                        .Text("Torque - Sistema de Gestão para Oficinas");
                });
            })
            .GeneratePdf();
        }

        public byte[] GerarCliente(
            ClienteResponseDto cliente)
        {
            var logo = File.ReadAllBytes("Assets/logo-torque.png");

            return Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Margin(30);

                    page.Header()
                        .Row(row =>
                        {
                            row.ConstantItem(40)
                                .Height(38)
                                .Image(logo);

                            row.RelativeItem()
                                .Column(col =>
                                {
                                    col.Item()
                                        .Text("TORQUE")
                                        .FontSize(20)
                                        .Bold();

                                    col.Item()
                                        .Text("Relatório de Cliente")
                                        .FontSize(12);
                                });
                        });

                    page.Content()
                        .Column(col =>
                        {
                            col.Spacing(8);

                            col.Item().Text(
                                $"Nome: {cliente.Nome}"
                            ).Bold();

                            col.Item().Text(
                                $"Email: {cliente.Contato?.Email}"
                            );

                            col.Item().Text(
                                $"Telefone: {cliente.Contato?.Telefone}"
                            );

                            col.Item().Text(
                                $"CPF: {cliente.Contato?.Cpf}"
                            );

                            col.Item().Text(
                                $"Cidade: {cliente.Endereco?.Cidade}"
                            );

                            col.Item().Text(
                                $"Estado: {cliente.Endereco?.Estado}"
                            );
                        });

                    page.Footer()
                        .AlignCenter()
                        .Text(
                            "Torque - Sistema de Gestão para Oficinas"
                        );
                });
            })
            .GeneratePdf();
        }
    }
}