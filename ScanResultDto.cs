public class ScanResultDto
{
    public string MachineName { get; set; } = default!;
    public string Base64Image { get; set; } = default!;
    public string FileName { get; set; } = default!;
    public string Description { get; set; } = default!;
    public long RefId { get; set; }
    public int AttachmentType { get; set; }
    public string Token { get; set; } = ""; // التوكن المرسل من Cloud

}
