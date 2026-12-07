namespace exam_system.Features.Diplomas.AdminUpdateDiploma.Requests;

public class UpdateDiplomaRequest
{
    public string Title { get; set; } = string.Empty;

    public string? Description { get; set; }
}