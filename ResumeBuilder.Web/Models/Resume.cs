using System.ComponentModel.DataAnnotations;

namespace ResumeBuilder.Web.Models
{
    public class Resume
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Укажите название должности")]
        [StringLength(100, ErrorMessage = "Название должности не должно превышать 100 символов")]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "Укажите ФИО")]
        [StringLength(150, ErrorMessage = "ФИО не должно превышать 150 символов")]
        public string FullName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Укажите Email")]
        [EmailAddress(ErrorMessage = "Введите корректный Email")]
        [StringLength(100)]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Укажите телефон")]
        [Phone(ErrorMessage = "Введите корректный номер телефона")]
        [StringLength(30)]
        public string Phone { get; set; } = string.Empty;

        [StringLength(2000, ErrorMessage = "Описание опыта слишком длинное")]
        public string ExperienceText { get; set; } = string.Empty;

        public int UserId { get; set; }

        public User? User { get; set; }

        public List<Experience> Experiences { get; set; } = new();

        public List<Skill> Skills { get; set; } = new();
    }
}