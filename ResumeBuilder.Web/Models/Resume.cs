using System.Collections.Generic;

namespace ResumeBuilder.Web.Models;

public class Resume
{
    public int Id { get; set; }
    
    public int UserId { get; set; }
    public User? User { get; set; } 

    public string Title { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    
    // Переименовали поле, чтобы не конфликтовало с классом Experience
    public string ExperienceText { get; set; } = string.Empty; 
    
    // Связи с таблицами
    public ICollection<Experience> Experiences { get; set; } = new List<Experience>();
    public ICollection<Skill> Skills { get; set; } = new List<Skill>();
}
