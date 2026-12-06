namespace exam_system.Features.Diplomas.AdminBrowseDiplomas.DTOs;

public class AdminDiplomaListItemDto
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
}