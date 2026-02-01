using ASPNET_Core_Razor_DZ_1.Annotations;
using System.ComponentModel.DataAnnotations;

namespace ASPNET_Core_Razor_DZ_1.Models
{
    public class Movie
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "Введіть назву")]
        [Display(Name = "Назва")]
        public string? Title { get; set; }
        [Required(ErrorMessage = "Введіть ім'я режисера")]
        [Display(Name = "Режисер")]
        public string? Director { get; set; }
        [Required(ErrorMessage = "Введіть рік виходу фільму")]
        [Display(Name = "Рік випуску")]
        [Range(1930, 2026, ErrorMessage = "Рік не підходить (Введіть рік від 1930 до 2026)")]
        public int ReleaseYear { get; set; }
        [Display(Name = "Жанр")]
        [Required(ErrorMessage = "Введіть жанр")]
        [AllowedGenres(["Наукова фантастика", "Драма", "Кіберпанк", "Трилер", "Бойовик", "Комедійна драма", "Історичний епос", "Мелодрама", "Фентезі", "Комедія", "Хоррор", "Трилер", "Супергероїка" ], ErrorMessage = "Неприпустимий жанр")]
        public string? Genre { get; set; }
        [Required(ErrorMessage = "Введіть опис")]
        [MinLength(10, ErrorMessage = "Опис потрібен мати не менше 10 символів")]
        [Display(Name = "Опис")]
        public string? Desc { get; set; }
        public string? Poster { get; set; }
    }
}
