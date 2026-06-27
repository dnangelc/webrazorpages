using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Webrazorpages.Data;

namespace Webrazorpages.Pages.Movies
{
    public class DetailsModel : PageModel
    {
        private readonly MoviesContext moviesContext;
        public DetailsModel(MoviesContext moviesContext)
        {
            this.moviesContext = moviesContext;
        }

        public Movie Movies { get; private set; }
        public IActionResult OnGet([FromRoute] string permalink)
        {
            if ( (permalink == null))
            {
                return NotFound();
            }

            var movie = moviesContext.Movies
                .FirstOrDefault(x => x.Permalink == permalink);
            if (movie == null)
            {
                return NotFound();
            }

            this.Movies = movie;

            return Page();
        }
    }
}
