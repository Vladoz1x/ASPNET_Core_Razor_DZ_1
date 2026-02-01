using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using ASPNET_Core_Razor_DZ_1.Models;

namespace ASPNET_Core_Razor_DZ_1.Pages
{
    public class IndexModel : PageModel
    {
        private readonly MovieContext _context;
        public IndexModel(MovieContext context)
        {
            _context = context;
        }
        public IList<Movie> Movie { get; set; } = default!;
        public async Task OnGetAsync()
        {
            if (_context.Movies != null)
            {
                Movie = await _context.Movies.ToListAsync();
            }
        }
    }
}
