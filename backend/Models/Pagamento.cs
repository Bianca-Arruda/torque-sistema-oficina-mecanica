using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Backend.Enums;

namespace Backend.Models
{
    [Table("pagamento")]
    public class Pagamento
    {
        [Key]
        [Column("pagamento_id")]
        public int PagamentoId { get; set; }

        [Column("ordem_servico_id")]
        public int OrdemServicoId { get; set; }

        public OrdemServico OrdemServico { get; set; } = null!;

        [Column("asaas_payment_id")]
        public string AsaasPaymentId { get; set; } = string.Empty;

        [Column("invoice_url")]
        public string? InvoiceUrl { get; set; }

        [Column("pix_qrcode")]
        public string? PixQrCode { get; set; }

        [Column("pix_copia_cola")]
        public string? PixCopiaCola { get; set; }

        [Column("valor")]
        public decimal Valor { get; set; }

        [Column("status")]
        public string Status { get; set; } = "PENDING";

        [Column("tipo_pagamento")]
        public TipoPagamento TipoPagamento { get; set; }

        [Column("installment_count")]
        public int? InstallmentCount { get; set; }

        [Column("billing_type")]
        public string BillingType { get; set; } = string.Empty;

        [Column("data_criacao")]
        public DateTime DataCriacao { get; set; } = DateTime.UtcNow;
    }
}