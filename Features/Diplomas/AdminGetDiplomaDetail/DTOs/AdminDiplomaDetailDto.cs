namespace exam_system.Features.Diplomas.AdminGetDiplomaDetail.DTOs;

public class AdminDiplomaDetailDto
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
}