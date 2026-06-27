using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Webrazorpages.Data;

namespace Webrazorpages.Pages.Movies
{
    public class IndexModel : PageModel
    {
        private readonly MoviesContext moviesContext;
        public IndexModel(MoviesContext moviesContext)
        {
            this.moviesContext = moviesContext;
        }

        public ICollection<Movie> Movies { get; private set; }

        public void OnGet()
        {
            Movies = moviesContext.Movies.ToList();
        }
    }
}
