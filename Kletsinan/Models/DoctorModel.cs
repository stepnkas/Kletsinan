using Mapster;
using System.ComponentModel.DataAnnotations;

namespace Kletsinan.Models
{
    public class DoctorModel
    {
        public readonly string Folder = "FileStorage\\ImageDoctor\\";
        public readonly string NoImage = "no-image.jpg";


        [Display(Name = "Картинка доктора")]
        [AdaptIgnore]
        public IFormFile? FileImage { get; set; }

        public long DoctorId { get; set; }

        [Required(ErrorMessage = "Введите имя")]
        [StringLength(100, ErrorMessage = "Максимум 100 символов")]
        [Display(Name = "Имя доктора")]
        public string FirstNameD { get; set; }

        [Required(ErrorMessage = "Введите фамилию")]
        [StringLength(100, ErrorMessage = "Максимум 100 символов")]
        [Display(Name = "Фамилия доктора")]
        public string LastNameD { get; set; }

        [StringLength(100, ErrorMessage = "Максимум 100 символов")]
        [Display(Name = "Отчество доктора")]
        public string? MiddleNameD { get; set; }

        [Required(ErrorMessage = "Введите специализацию")]
        [StringLength(200, ErrorMessage = "Максимум 200 символов")]
        [Display(Name = "Должность")]
        public string Specialization { get; set; }

        public string ImageUrl { get; set; }

        public string ImageSrc
        {
            get
            {
                if (String.IsNullOrEmpty(ImageUrl))
                {
                    return $"{Folder}\\{NoImage}";
                }
                else
                {
                    return $"{Folder}\\{ImageUrl}";
                }
            }
        }
    }
}
