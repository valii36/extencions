

namespace exception
{
    internal interface IMovieService
    {
        Movie GEtMovie(int id);
        void AddMovie(Movie movie);

        Movie GetMovieName(string name);

    }
}
