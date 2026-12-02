namespace exam_system.Features.Diplomas.AdminCreateDiploma.Requests;

public class CreateDiplomaRequest
{
    public string Title { get; set; } = string.Empty;

    public string? Description { get; set; }
}