namespace ResumeBuilder.Web.Models;

public class Skill
{
    public int Id { get; set; }
    public int ResumeId { get; set; }
    public Resume? Resume { get; set; }
    public string Name { get; set; } = string.Empty;
    public int Level { get; set; }
}
