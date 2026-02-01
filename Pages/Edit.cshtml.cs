using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using ASPNET_Core_Razor_DZ_1.Models;

namespace ASPNET_Core_Razor_DZ_1.Pages
{
    public class EditModel : PageModel
    {
        private readonly MovieContext _context;
        private readonly IWebHostEnvironment ae;

        public EditModel(MovieContext context, IWebHostEnvironment web)
        {
            _context = context;
            ae = web;
        }

        [BindProperty]
        public Movie Movie { get; set; } = default!;
        private bool MovieCheck(int id)
        {
            return _context.Movies.Any(e => e.Id == id);
        }

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var movie =  await _context.Movies.FirstOrDefaultAsync(m => m.Id == id);
            if (movie == null)
            {
                return NotFound();
            }
            Movie = movie;
            return Page();
        }
        public async Task<IActionResult> OnPostAsync(int id, [Bind("Id,Title,Genre,ReleaseYear,Director,Desc,Poster")] Movie movie, IFormFile file)
        {
            if (id != movie.Id)
            {
                return NotFound();
            }

            if (file == null)
            {
                ModelState.Remove("file");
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
                try
                {
                    if (file != null && file.Length > 0)
                    {
                        string path = "\\posters\\" + file.FileName;

                        using (var fileStream = new FileStream(Path.Combine(ae.WebRootPath, path.TrimStart('\\')), FileMode.Create))
                        {
                            await file.CopyToAsync(fileStream);
                        }

                        movie.Poster = path;
                    }
                    _context.Update(movie);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!MovieCheck(movie.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
            }
            return RedirectToPage("./Index");
        }
    }
}
