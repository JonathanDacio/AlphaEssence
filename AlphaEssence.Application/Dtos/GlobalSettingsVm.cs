using System.ComponentModel.DataAnnotations;

namespace AlphaEssence.Application.DTOs
{
    public class GlobalSettingsVm
    {
        public PaymentsSettings Payments { get; set; } = new();
        public ShippingSettings Shipping { get; set; } = new();
        public DomainSettings Domain { get; set; } = new();
        public BackupSettings Backup { get; set; } = new();
    }

    public class PaymentsSettings
    {
        [StringLength(40)]
        public string? Gateway { get; set; } = "Pix";

        [StringLength(8)]
        public string? MoedaPadrao { get; set; } = "BRL";

        [Range(1, 24)]
        public int ParcelamentoMaximo { get; set; } = 12;

        // Usado pelo log do controller
        public bool EnablePix { get; set; } = true;
    }

    public class ShippingSettings
    {
        [StringLength(60)]
        public string? Transportadora { get; set; } = "Correios";

        [Range(0, 100000)]
        public decimal FreteGratisAcimaDe { get; set; } = 0m;

        [StringLength(12)]
        public string? CepOrigem { get; set; } = "00000-000";

        [Range(0, 60)]
        public int PrazoAdicionalDias { get; set; } = 0;

        // Usado pelo log do controller
        public bool EnableCorreios { get; set; } = true;
    }

    public class DomainSettings
    {
        [StringLength(120)]
        public string? DominioPrincipal { get; set; }

        public bool CertificadoSsl { get; set; } = true;

        public bool ForcarHttps { get; set; } = true;

        [StringLength(120)]
        public string? Redirecionamento { get; set; }

        // Usado pelo log do controller
        [StringLength(120)]
        public string? Host { get; set; }
    }

    public class BackupSettings
    {
        [StringLength(20)]
        public string? Periodicidade { get; set; } = "Diário";

        [StringLength(60)]
        public string? Destino { get; set; } = "Local";

        public bool Criptografia { get; set; } = true;
    }
}
