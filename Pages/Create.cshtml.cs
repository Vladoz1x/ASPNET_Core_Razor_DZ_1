using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ASPNET_Core_Razor_DZ_1.Models;

namespace ASPNET_Core_Razor_DZ_1.Pages
{
    public class CreateModel : PageModel
    {
        private readonly MovieContext _context;
        private readonly IWebHostEnvironment ae;

        public CreateModel(MovieContext context, IWebHostEnvironment web)
        {
            _context = context;
            ae = web;
        }

        public IActionResult OnGet()
        {
            return Page();
        }

        [BindProperty]
        public Movie Movie { get; set; } = default!;
        public async Task<IActionResult> OnPostAsync(IFormFile file, [Bind("Title,Genre,ReleaseYear,Director,Desc,Poster")] Movie movie)
        {
            if (file == null)
            {
                ModelState.AddModelError("", "Завантажте постер");
            }

            else if (file.Length > 5242880)
            {
                ModelState.AddModelError("", "Розмір постера мусить бути менше за 5 мегабайт");
            }
            else if (!file.FileName.EndsWith(".png") && !file.FileName.EndsWith(".jpg"))
            {
                ModelState.AddModelError("", "Неправильний формат постера");
            }

            if (ModelState.IsValid)
            {
                string path = "\\posters\\" + file.FileName;

                using (var fileStream = new FileStream(ae.WebRootPath + path, FileMode.Create))
                {
                    await file.CopyToAsync(fileStream);
                }

                movie.Poster = path;

                _context.Add(movie);
                await _context.SaveChangesAsync();
            }

            return RedirectToPage("./Index");
        }
    }
}
