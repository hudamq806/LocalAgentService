
// DTO يطابق ما أرسلناه من API
public class StartScanRequestDto
{
    public string MachineName { get; set; } = default!;
    public long RefId { get; set; }
    public string FileName { get; set; } = default!;
    public string Description { get; set; } = default!;
    public int AttachmentType { get; set; }
    public string Token { get; set; } = ""; // التوكن المرسل من Cloud

}
