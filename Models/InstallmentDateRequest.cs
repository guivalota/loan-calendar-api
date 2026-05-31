using System.ComponentModel.DataAnnotations;

public class InstallmentDateRequest
{
    [Required]
    [Range(1, 360, ErrorMessage = "QuantidadeParcelas deve ser entre 1 e 360.")]
    public int QuantidadeParcelas { get; set; }

    [Required]
    [Range(1, 31, ErrorMessage = "DiaDoMes deve ser entre 1 e 31.")]
    public int DiaDoMes { get; set; }

    [Required]
    public DateOnly DataInicial { get; set; }
}
