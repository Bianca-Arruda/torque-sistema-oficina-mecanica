using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace backend.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Configuracoes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    EstoqueMinimo = table.Column<int>(type: "integer", nullable: false),
                    EstoqueReposicao = table.Column<int>(type: "integer", nullable: false),
                    EstoqueCritico = table.Column<int>(type: "integer", nullable: false),
                    NotificacaoAgendamento = table.Column<bool>(type: "boolean", nullable: false),
                    NotificacaoOrdemServico = table.Column<bool>(type: "boolean", nullable: false),
                    NotificacaoEstoqueBaixo = table.Column<bool>(type: "boolean", nullable: false),
                    NotificacaoWhatsapp = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Configuracoes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "contato",
                columns: table => new
                {
                    contato_id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    telefone = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    email = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: true),
                    cpf = table.Column<string>(type: "character varying(14)", maxLength: 14, nullable: true),
                    rg = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    cnpj = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_contato", x => x.contato_id);
                });

            migrationBuilder.CreateTable(
                name: "endereco",
                columns: table => new
                {
                    endereco_id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    rua = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: true),
                    numero = table.Column<int>(type: "integer", nullable: true),
                    bairro = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    cidade = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    estado = table.Column<string>(type: "text", nullable: true),
                    cep = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_endereco", x => x.endereco_id);
                });

            migrationBuilder.CreateTable(
                name: "Usuarios",
                columns: table => new
                {
                    usuario_id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    nome_usuario = table.Column<string>(type: "text", nullable: false),
                    senha_hash = table.Column<string>(type: "text", nullable: false),
                    AvatarUrl = table.Column<string>(type: "text", nullable: true),
                    ativo = table.Column<bool>(type: "boolean", nullable: false),
                    PrimeiroAcesso = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Usuarios", x => x.usuario_id);
                });

            migrationBuilder.CreateTable(
                name: "cliente",
                columns: table => new
                {
                    cliente_id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    nome = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    contato_id = table.Column<int>(type: "integer", nullable: false),
                    endereco_id = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_cliente", x => x.cliente_id);
                    table.ForeignKey(
                        name: "FK_cliente_contato_contato_id",
                        column: x => x.contato_id,
                        principalTable: "contato",
                        principalColumn: "contato_id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_cliente_endereco_endereco_id",
                        column: x => x.endereco_id,
                        principalTable: "endereco",
                        principalColumn: "endereco_id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "fornecedor",
                columns: table => new
                {
                    fornecedor_id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    razao_social = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    nome_fantasia = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    contato_id = table.Column<int>(type: "integer", nullable: false),
                    endereco_id = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_fornecedor", x => x.fornecedor_id);
                    table.ForeignKey(
                        name: "FK_fornecedor_contato_contato_id",
                        column: x => x.contato_id,
                        principalTable: "contato",
                        principalColumn: "contato_id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_fornecedor_endereco_endereco_id",
                        column: x => x.endereco_id,
                        principalTable: "endereco",
                        principalColumn: "endereco_id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "funcionario",
                columns: table => new
                {
                    funcionario_id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Nome = table.Column<string>(type: "text", nullable: false),
                    usuario_id = table.Column<int>(type: "integer", nullable: true),
                    Cargo = table.Column<int>(type: "integer", nullable: false),
                    contato_id = table.Column<int>(type: "integer", nullable: false),
                    endereco_id = table.Column<int>(type: "integer", nullable: true),
                    NotificacaoAgendamento = table.Column<bool>(type: "boolean", nullable: false),
                    NotificacaoOrdemServico = table.Column<bool>(type: "boolean", nullable: false),
                    NotificacaoEstoqueBaixo = table.Column<bool>(type: "boolean", nullable: false),
                    NotificacaoWhatsapp = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_funcionario", x => x.funcionario_id);
                    table.ForeignKey(
                        name: "FK_funcionario_Usuarios_usuario_id",
                        column: x => x.usuario_id,
                        principalTable: "Usuarios",
                        principalColumn: "usuario_id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_funcionario_contato_contato_id",
                        column: x => x.contato_id,
                        principalTable: "contato",
                        principalColumn: "contato_id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_funcionario_endereco_endereco_id",
                        column: x => x.endereco_id,
                        principalTable: "endereco",
                        principalColumn: "endereco_id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "veiculo",
                columns: table => new
                {
                    veiculo_id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    marca = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    modelo = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    ano = table.Column<int>(type: "integer", nullable: false),
                    placa = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    tipo_veiculo = table.Column<string>(type: "text", nullable: false),
                    cliente_id = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_veiculo", x => x.veiculo_id);
                    table.ForeignKey(
                        name: "FK_veiculo_cliente_cliente_id",
                        column: x => x.cliente_id,
                        principalTable: "cliente",
                        principalColumn: "cliente_id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "estoque",
                columns: table => new
                {
                    estoque_id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    nome_peca = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    codigo_referencia_peca = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    quantidade_disponivel_peca = table.Column<int>(type: "integer", nullable: false),
                    preco_unitario_peca = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: true),
                    fornecedor_id = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_estoque", x => x.estoque_id);
                    table.ForeignKey(
                        name: "FK_estoque_fornecedor_fornecedor_id",
                        column: x => x.fornecedor_id,
                        principalTable: "fornecedor",
                        principalColumn: "fornecedor_id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "agendamento",
                columns: table => new
                {
                    agendamento_id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    servico_desejado = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    data_hora_agendamento = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    status_agendamento = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    cliente_id = table.Column<int>(type: "integer", nullable: false),
                    veiculo_id = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_agendamento", x => x.agendamento_id);
                    table.ForeignKey(
                        name: "FK_agendamento_cliente_cliente_id",
                        column: x => x.cliente_id,
                        principalTable: "cliente",
                        principalColumn: "cliente_id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_agendamento_veiculo_veiculo_id",
                        column: x => x.veiculo_id,
                        principalTable: "veiculo",
                        principalColumn: "veiculo_id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ordem_servico",
                columns: table => new
                {
                    ordem_servico_id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    nome_servico = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    data_abertura_ordem = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    data_previsao_conclusao_ordem = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    status_ordem = table.Column<string>(type: "text", nullable: false),
                    valor_total_ordem = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    observacao_ordem = table.Column<string>(type: "text", nullable: true),
                    cliente_id = table.Column<int>(type: "integer", nullable: false),
                    veiculo_id = table.Column<int>(type: "integer", nullable: false),
                    funcionario_id = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ordem_servico", x => x.ordem_servico_id);
                    table.ForeignKey(
                        name: "FK_ordem_servico_cliente_cliente_id",
                        column: x => x.cliente_id,
                        principalTable: "cliente",
                        principalColumn: "cliente_id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ordem_servico_funcionario_funcionario_id",
                        column: x => x.funcionario_id,
                        principalTable: "funcionario",
                        principalColumn: "funcionario_id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ordem_servico_veiculo_veiculo_id",
                        column: x => x.veiculo_id,
                        principalTable: "veiculo",
                        principalColumn: "veiculo_id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "pagamento",
                columns: table => new
                {
                    pagamento_id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    ordem_servico_id = table.Column<int>(type: "integer", nullable: false),
                    asaas_payment_id = table.Column<string>(type: "text", nullable: false),
                    invoice_url = table.Column<string>(type: "text", nullable: true),
                    pix_qrcode = table.Column<string>(type: "text", nullable: true),
                    pix_copia_cola = table.Column<string>(type: "text", nullable: true),
                    valor = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    status = table.Column<string>(type: "text", nullable: false),
                    tipo_pagamento = table.Column<int>(type: "integer", nullable: false),
                    installment_count = table.Column<int>(type: "integer", nullable: true),
                    billing_type = table.Column<string>(type: "text", nullable: false),
                    data_criacao = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_pagamento", x => x.pagamento_id);
                    table.ForeignKey(
                        name: "FK_pagamento_ordem_servico_ordem_servico_id",
                        column: x => x.ordem_servico_id,
                        principalTable: "ordem_servico",
                        principalColumn: "ordem_servico_id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Usuarios",
                columns: new[] { "usuario_id", "ativo", "AvatarUrl", "nome_usuario", "PrimeiroAcesso", "senha_hash" },
                values: new object[] { 1, true, null, "admin", false, "$2a$11$jIvNwLo7NL9Dc8x82SxIY.HGh3Zdj1x9m3T6swaHodSn7TELSUUV6" });

            migrationBuilder.InsertData(
                table: "contato",
                columns: new[] { "contato_id", "cnpj", "cpf", "email", "rg", "telefone" },
                values: new object[] { 1, null, null, "bividal.vidal.arruda@gmail.com.com", null, "996716263" });

            migrationBuilder.InsertData(
                table: "endereco",
                columns: new[] { "endereco_id", "bairro", "cep", "cidade", "estado", "numero", "rua" },
                values: new object[] { 1, null, "79760-000", "Dourados", "ms", 1020, "Rua Principal" });

            migrationBuilder.InsertData(
                table: "funcionario",
                columns: new[] { "funcionario_id", "Cargo", "contato_id", "endereco_id", "Nome", "NotificacaoAgendamento", "NotificacaoEstoqueBaixo", "NotificacaoOrdemServico", "NotificacaoWhatsapp", "usuario_id" },
                values: new object[] { 1, 1, 1, 1, "Administrador", false, false, false, false, 1 });

            migrationBuilder.CreateIndex(
                name: "IX_agendamento_cliente_id",
                table: "agendamento",
                column: "cliente_id");

            migrationBuilder.CreateIndex(
                name: "IX_agendamento_veiculo_id",
                table: "agendamento",
                column: "veiculo_id");

            migrationBuilder.CreateIndex(
                name: "IX_cliente_contato_id",
                table: "cliente",
                column: "contato_id",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_cliente_endereco_id",
                table: "cliente",
                column: "endereco_id",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_contato_cnpj",
                table: "contato",
                column: "cnpj",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_contato_cpf",
                table: "contato",
                column: "cpf",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_estoque_fornecedor_id",
                table: "estoque",
                column: "fornecedor_id");

            migrationBuilder.CreateIndex(
                name: "IX_fornecedor_contato_id",
                table: "fornecedor",
                column: "contato_id");

            migrationBuilder.CreateIndex(
                name: "IX_fornecedor_endereco_id",
                table: "fornecedor",
                column: "endereco_id");

            migrationBuilder.CreateIndex(
                name: "IX_funcionario_contato_id",
                table: "funcionario",
                column: "contato_id",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_funcionario_endereco_id",
                table: "funcionario",
                column: "endereco_id");

            migrationBuilder.CreateIndex(
                name: "IX_funcionario_usuario_id",
                table: "funcionario",
                column: "usuario_id",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ordem_servico_cliente_id",
                table: "ordem_servico",
                column: "cliente_id");

            migrationBuilder.CreateIndex(
                name: "IX_ordem_servico_funcionario_id",
                table: "ordem_servico",
                column: "funcionario_id");

            migrationBuilder.CreateIndex(
                name: "IX_ordem_servico_veiculo_id",
                table: "ordem_servico",
                column: "veiculo_id");

            migrationBuilder.CreateIndex(
                name: "IX_pagamento_ordem_servico_id",
                table: "pagamento",
                column: "ordem_servico_id");

            migrationBuilder.CreateIndex(
                name: "IX_veiculo_cliente_id",
                table: "veiculo",
                column: "cliente_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "agendamento");

            migrationBuilder.DropTable(
                name: "Configuracoes");

            migrationBuilder.DropTable(
                name: "estoque");

            migrationBuilder.DropTable(
                name: "pagamento");

            migrationBuilder.DropTable(
                name: "fornecedor");

            migrationBuilder.DropTable(
                name: "ordem_servico");

            migrationBuilder.DropTable(
                name: "funcionario");

            migrationBuilder.DropTable(
                name: "veiculo");

            migrationBuilder.DropTable(
                name: "Usuarios");

            migrationBuilder.DropTable(
                name: "cliente");

            migrationBuilder.DropTable(
                name: "contato");

            migrationBuilder.DropTable(
                name: "endereco");
        }
    }
}
