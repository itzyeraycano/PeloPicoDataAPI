using MiniExcelLibs.Attributes;

public class SanitationExcelRowDto
{
    [ExcelColumnName("Tipo de Campaña")]
    public string CampaignType { get; set; } = string.Empty;

    [ExcelColumnName("Resultado Global")]
    public string OverallResult { get; set; } = string.Empty;

    [ExcelColumnName("Crotal del Animal")]
    public string EarTagNumber { get; set; } = string.Empty;

    [ExcelColumnName("Resultado Animal")]
    public string AnimalResult { get; set; } = string.Empty;
}