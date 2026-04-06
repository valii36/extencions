
namespace exception
{
    internal class MovieService : IMovieService
    {
        private static Movie[] movies = new Movie[0];
        public void AddMovie(Movie movie)
        {
            foreach (var item in movies)
            {
                if (item.Name.Equals(movie.Name , StringComparison.OrdinalIgnoreCase)) 
                { 
                    throw new Exception($"{movie.Name} bu adli filim siyahida movcuddur");
                }
            }
            Array.Resize( ref movies, movies.Length + 1);

            movies[movies.Length - 1] = movie;

            Console.WriteLine($"{movie.Name} ugurla elave edildi");
        }

        public Movie GEtMovie(int id)
        {
            foreach (var movie in movies)
            {
                if (movie.Id == id)
                {
                    return movie;
                }
            }
            Console.WriteLine($"{id} bu id filim tapilmadi");
            return null;
             
        }

        public Movie GetMovieName(string name)
        {
            foreach (var movie in movies)
            {
                if (movie.Name == name)
                {
                    return movie;
                }
            }
            Console.WriteLine($"{name} bu ad elave olnubdur");
            return null;
            
        }
    }
}
